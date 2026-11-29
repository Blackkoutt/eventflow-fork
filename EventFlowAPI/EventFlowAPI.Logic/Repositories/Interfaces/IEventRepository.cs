using EventFlowAPI.DB.Entities;
using EventFlowAPI.Logic.Query;
using EventFlowAPI.Logic.Repositories.Interfaces.BaseInterfaces;

namespace EventFlowAPI.Logic.Repositories.Interfaces
{
    public interface IEventRepository : IEntityRepository<Event>
    {
        Task<IReadOnlyList<Event>> GetPageAsync(EventQuery query);
        Task<IReadOnlyList<Event>> GetByIdsAsync(IEnumerable<int> ids);
        Task<IReadOnlyList<Event>> GetActiveByIdsAsync(IEnumerable<int> ids);
        Task<IReadOnlyList<Event>> GetActiveInHallsAsync(IEnumerable<int> hallIds);
        Task<bool> ActiveNameExistsAsync(string name, int? excludedId = null);
        Task<bool> HasCollisionAsync(int defaultHallId, DateTime startDate, DateTime endDate, int? excludedEventId = null);

        // Statistics
        /// <summary>Not deleted events whose time overlaps the period.</summary>
        Task<IReadOnlyList<Event>> GetTakingPlaceInPeriodAsync(DateTime startDate, DateTime endDate);
        Task<int> CountAddedInPeriodAsync(DateTime startDate, DateTime endDate);
        Task<int> CountCancelledInPeriodAsync(DateTime startDate, DateTime endDate);
    }
}
