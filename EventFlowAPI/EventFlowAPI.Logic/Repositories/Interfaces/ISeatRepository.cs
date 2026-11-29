using EventFlowAPI.DB.Entities;
using EventFlowAPI.Logic.Repositories.Interfaces.BaseInterfaces;

namespace EventFlowAPI.Logic.Repositories.Interfaces
{
    public interface ISeatRepository : IRepository
    {
        Task<IReadOnlyList<Seat>> GetByIdsAsync(IEnumerable<int> ids);
        Task<bool> ExistsAsync(int id);
    }
}
