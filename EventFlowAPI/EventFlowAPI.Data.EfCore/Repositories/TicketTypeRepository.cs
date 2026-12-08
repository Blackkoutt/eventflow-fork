using EventFlowAPI.Data.EfCore.Repositories.BaseRepositories;
using EventFlowAPI.DB.Entities;
using EventFlowAPI.Data.EfCore.Queries;
using EventFlowAPI.Logic.Query;
using EventFlowAPI.Logic.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace EventFlowAPI.Data.EfCore.Repositories
{
    public sealed class TicketTypeRepository(DbContext context) : EntityRepository<TicketType>(context), ITicketTypeRepository
    {
        public Task<IReadOnlyList<TicketType>> GetPageAsync(TicketTypeQuery query)
        {
            return ToListAsync(Table.Where(tt => !tt.IsDeleted)
                                    .ByName(query)
                                    .SortBy(query.SortBy, query.SortDirection)
                                    .GetPage(query.PageNumber, query.PageSize));
        }

        public Task<IReadOnlyList<TicketType>> GetActiveAsync()
        {
            return ToListAsync(Table.Where(tt => !tt.IsDeleted));
        }

        public Task<bool> ActiveNameExistsAsync(string name, int? excludedId = null)
        {
            return Table.AnyAsync(tt => tt.Id != excludedId && !tt.IsDeleted && tt.Name.ToLower() == name.ToLower());
        }

        public Task<bool> IsUsedAsync(int id)
        {
            return _context.Set<Ticket>().AnyAsync(t => t.TicketTypeId == id);
        }
    }
}
