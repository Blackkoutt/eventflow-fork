using EventFlowAPI.DB.Entities;
using EventFlowAPI.Logic.Query;
using EventFlowAPI.Logic.Repositories.Interfaces.BaseInterfaces;

namespace EventFlowAPI.Logic.Repositories.Interfaces
{
    public interface IEventPassRepository : IEntityRepository<EventPass>
    {
        Task<IReadOnlyList<EventPass>> GetPageAsync(EventPassQuery query, string? userId = null);
        Task<EventPass?> GetActiveForUserAsync(string userId);
    }
}
