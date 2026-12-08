using EventFlowAPI.Data.EfCore.Repositories.BaseRepositories;
using EventFlowAPI.DB.Entities;
using EventFlowAPI.Data.EfCore.Queries;
using EventFlowAPI.Logic.Query;
using EventFlowAPI.Logic.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace EventFlowAPI.Data.EfCore.Repositories
{
    public sealed class EventCategoryRepository(DbContext context) : EntityRepository<EventCategory>(context), IEventCategoryRepository
    {
        public Task<IReadOnlyList<EventCategory>> GetPageAsync(EventCategoryQuery query)
        {
            return ToListAsync(Table.Where(ec => !ec.IsDeleted)
                                    .ByName(query)
                                    .SortBy(query.SortBy, query.SortDirection)
                                    .GetPage(query.PageNumber, query.PageSize));
        }

        public Task<bool> ActiveNameExistsAsync(string name, int? excludedId = null)
        {
            return Table.AnyAsync(ec => ec.Id != excludedId && !ec.IsDeleted && ec.Name.ToLower() == name.ToLower());
        }

        public Task<bool> IsUsedAsync(int id)
        {
            return _context.Set<Event>().AnyAsync(e => e.CategoryId == id);
        }
    }
}
