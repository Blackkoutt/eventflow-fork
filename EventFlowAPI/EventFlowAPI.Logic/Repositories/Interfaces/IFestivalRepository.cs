using EventFlowAPI.DB.Entities;
using EventFlowAPI.Logic.Query;
using EventFlowAPI.Logic.Repositories.Interfaces.BaseInterfaces;

namespace EventFlowAPI.Logic.Repositories.Interfaces
{
    /// <summary>
    /// Festivals are returned with their events (with category and hall), partners and tickets (with ticket types).
    /// The events and partners of a festival are changed through the festival.
    /// </summary>
    public interface IFestivalRepository : IEntityRepository<Festival>
    {
        Task<IReadOnlyList<Festival>> GetPageAsync(FestivalQuery query);
        /// <summary>Festivals that are not deleted or finished and contain any of the events.</summary>
        Task<IReadOnlyList<Festival>> GetActiveWithAnyEventAsync(IEnumerable<int> eventIds);
        Task<bool> ActiveNameExistsAsync(string name, int? excludedId = null);

        // Statistics
        /// <summary>Not deleted festivals whose time overlaps the period.</summary>
        Task<IReadOnlyList<Festival>> GetTakingPlaceInPeriodAsync(DateTime startDate, DateTime endDate);
        Task<int> CountAddedInPeriodAsync(DateTime startDate, DateTime endDate);
        Task<int> CountCancelledInPeriodAsync(DateTime startDate, DateTime endDate);
    }
}
