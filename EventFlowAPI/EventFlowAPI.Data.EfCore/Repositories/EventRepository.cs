using EventFlowAPI.Data.EfCore.Repositories.BaseRepositories;
using EventFlowAPI.DB.Entities;
using EventFlowAPI.Data.EfCore.Queries;
using EventFlowAPI.Logic.Query;
using EventFlowAPI.Logic.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace EventFlowAPI.Data.EfCore.Repositories
{
    public class EventRepository(DbContext context) : EntityRepository<Event>(context), IEventRepository
    {
        private IQueryable<Event> WithDetails => Table.Include(e => e.Hall)
                                                      .Include(e => e.Category)
                                                      .Include(e => e.Festivals)
                                                      .Include(e => e.Tickets)
                                                          .ThenInclude(t => t.TicketType);

        private IQueryable<Event> Active => WithDetails.Where(e => !e.IsDeleted && e.EndDate > DateTime.Now);

        public override Task<Event?> GetByIdAsync(int id)
        {
            return WithDetails.FirstOrDefaultAsync(e => e.Id == id);
        }

        public Task<IReadOnlyList<Event>> GetPageAsync(EventQuery query)
        {
            return ToListAsync(WithDetails.ByQuery(query).GetPage(query.PageNumber, query.PageSize));
        }

        public Task<IReadOnlyList<Event>> GetByIdsAsync(IEnumerable<int> ids)
        {
            var idList = ids.Distinct().ToList();
            return ToListAsync(WithDetails.Where(e => idList.Contains(e.Id)));
        }

        public Task<IReadOnlyList<Event>> GetActiveByIdsAsync(IEnumerable<int> ids)
        {
            var idList = ids.Distinct().ToList();
            return ToListAsync(Active.Where(e => idList.Contains(e.Id)).OrderBy(e => e.StartDate));
        }

        public Task<IReadOnlyList<Event>> GetActiveInHallsAsync(IEnumerable<int> hallIds)
        {
            var idList = hallIds.Distinct().ToList();
            return ToListAsync(Active.Where(e => idList.Contains(e.HallId)));
        }

        public Task<bool> ActiveNameExistsAsync(string name, int? excludedId = null)
        {
            return Table.AnyAsync(e => e.Id != excludedId && !e.IsDeleted && e.EndDate >= DateTime.Now &&
                                       e.Name.ToLower() == name.ToLower());
        }

        public Task<bool> HasCollisionAsync(int defaultHallId, DateTime startDate, DateTime endDate, int? excludedEventId = null)
        {
            return WhereOverlaps(Table.Where(e => e.Id != excludedEventId &&
                                                  !e.IsDeleted &&
                                                  e.EndDate >= DateTime.Now &&
                                                  e.Hall.DefaultId == defaultHallId), startDate, endDate).AnyAsync();
        }

        public Task<IReadOnlyList<Event>> GetTakingPlaceInPeriodAsync(DateTime startDate, DateTime endDate)
        {
            return ToListAsync(WhereOverlaps(Table.AsNoTracking()
                                                  .Include(e => e.Hall)
                                                  .Include(e => e.Category)
                                                  .Where(e => !e.IsDeleted), startDate, endDate));
        }

        public Task<int> CountAddedInPeriodAsync(DateTime startDate, DateTime endDate)
        {
            return Table.CountAsync(e => e.AddDate >= startDate && e.AddDate <= endDate && !e.IsDeleted);
        }

        public Task<int> CountCancelledInPeriodAsync(DateTime startDate, DateTime endDate)
        {
            return Table.CountAsync(e => e.DeleteDate >= startDate && e.DeleteDate <= endDate && e.IsDeleted);
        }

        protected virtual IQueryable<Event> WhereOverlaps(IQueryable<Event> query, DateTime startDate, DateTime endDate)
        {
            return query.Where(e => startDate < e.EndDate && endDate > e.StartDate);
        }
    }
}
