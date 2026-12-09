using EventFlowAPI.Data.EfCore.Repositories.BaseRepositories;
using EventFlowAPI.DB.Entities;
using EventFlowAPI.Data.EfCore.Queries;
using EventFlowAPI.Logic.Query;
using EventFlowAPI.Logic.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace EventFlowAPI.Data.EfCore.Repositories
{
    public class HallRentRepository(DbContext context) : EntityRepository<HallRent>(context), IHallRentRepository
    {
        private IQueryable<HallRent> WithDetails => _context.Set<HallRent>()
                                                        .Include(hr => hr.User)
                                                        .Include(hr => hr.Hall)
                                                            .ThenInclude(h => h.Type)
                                                                .ThenInclude(t => t.Equipments)
                                                        .Include(hr => hr.AdditionalServices)
                                                        .AsSplitQuery();

        private IQueryable<HallRent> Active => WithDetails.Where(hr => !hr.IsDeleted && hr.EndDate > DateTime.Now);
        public override Task<HallRent?> GetByIdAsync(int id)
        {
            return WithDetails.FirstOrDefaultAsync(hr => hr.Id == id);
        }

        public Task<IReadOnlyList<HallRent>> GetPageAsync(HallRentQuery query)
        {
            return ToListAsync(WithDetails.ByQuery(query).GetPage(query.PageNumber, query.PageSize));
        }

        public Task<IReadOnlyList<HallRent>> GetUserPageAsync(HallRentQuery query, string userId)
        {
            return ToListAsync(WithDetails.ByStatus(query.Status)
                                          .Where(hr => hr.UserId == userId)
                                          .SortBy(query.SortBy, query.SortDirection)
                                          .GetPage(query.PageNumber, query.PageSize));
        }

        public Task<int> CountActiveForUserStartingThisMonthAsync(string userId)
        {
            return _context.Set<HallRent>().CountAsync(hr => hr.UserId == userId &&
                                                      !hr.IsDeleted &&
                                                      hr.EndDate > DateTime.Now &&
                                                      hr.StartDate.Month == DateTime.Now.Month);
        }

        public Task<IReadOnlyList<HallRent>> GetActiveForDefaultHallAsync(int? defaultHallId)
        {
            return ToListAsync(Active.Where(hr => hr.Hall.DefaultId == defaultHallId));
        }

        public Task<IReadOnlyList<HallRent>> GetStartingAfterInHallsAsync(IEnumerable<int> hallIds, DateTime after)
        {
            var idList = hallIds.Distinct().ToList();
            return ToListAsync(WithDetails.Where(hr => !hr.IsDeleted && hr.StartDate > after && idList.Contains(hr.HallId)));
        }

        public Task<bool> HasCollisionAsync(int defaultHallId, DateTime startDate, DateTime endDate, int? excludedHallRentId = null)
        {
            return WhereOverlaps(Table.Where(hr => hr.Id != excludedHallRentId &&
                                                   !hr.IsDeleted &&
                                                   hr.EndDate >= DateTime.Now &&
                                                   hr.Hall.DefaultId == defaultHallId), startDate, endDate).AnyAsync();
        }

        public async Task<PaymentSummary> GetPaymentSummaryAsync(DateTime startDate, DateTime endDate)
        {
            var groups = await Table.Where(hr => hr.RentDate >= startDate && hr.RentDate <= endDate && !hr.IsDeleted)
                                    .GroupBy(hr => hr.PaymentType)
                                    .Select(g => new { Type = g.Key, Count = g.Count(), Total = g.Sum(hr => hr.PaymentAmount) })
                                    .ToListAsync();
            return new PaymentSummary(groups.Sum(g => g.Total), groups.Sum(g => g.Count), groups.ToDictionary(g => g.Type, g => g.Count));
        }

        public Task<IReadOnlyList<HallRent>> GetTakingPlaceInPeriodAsync(DateTime startDate, DateTime endDate)
        {
            return ToListAsync(WhereOverlaps(WithDetails.AsNoTracking().Where(hr => !hr.IsDeleted), startDate, endDate));
        }

        public Task<int> CountCancelledInPeriodAsync(DateTime startDate, DateTime endDate)
        {
            return Table.CountAsync(hr => hr.DeleteDate >= startDate && hr.DeleteDate <= endDate && hr.IsDeleted);
        }

        protected virtual IQueryable<HallRent> WhereOverlaps(IQueryable<HallRent> query, DateTime startDate, DateTime endDate)
        {
            return query.Where(hr => startDate < hr.EndDate && endDate > hr.StartDate);
        }
    }
}
