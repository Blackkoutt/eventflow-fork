using EventFlowAPI.DB.Entities;
using EventFlowAPI.Logic.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace EventFlowAPI.Data.EfCore.Repositories
{
    public sealed class SeatRepository(DbContext context) : ISeatRepository
    {
        public async Task<IReadOnlyList<Seat>> GetByIdsAsync(IEnumerable<int> ids)
        {
            var idList = ids.Distinct().ToList();
            return await context.Set<Seat>()
                                .Include(s => s.Hall)
                                .Include(s => s.SeatType)
                                .AsSplitQuery()
                                .Where(s => idList.Contains(s.Id))
                                .ToListAsync();
        }

        public Task<bool> ExistsAsync(int id)
        {
            return context.Set<Seat>().AnyAsync(s => s.Id == id);
        }
    }
}
