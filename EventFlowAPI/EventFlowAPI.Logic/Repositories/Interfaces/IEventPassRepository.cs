using EventFlowAPI.DB.Entities;
using EventFlowAPI.Logic.Query;
using EventFlowAPI.Logic.Repositories.Interfaces.BaseInterfaces;

namespace EventFlowAPI.Logic.Repositories.Interfaces
{
    public interface IEventPassRepository : IEntityRepository<EventPass>
    {
        Task<IReadOnlyList<EventPass>> GetPageAsync(EventPassQuery query, string? userId = null);
        Task<EventPass?> GetActiveForUserAsync(string userId);

        // Statistics
        /// <summary>Passes bought or renewed in the period and not cancelled.</summary>
        Task<PaymentSummary> GetPaymentSummaryAsync(DateTime startDate, DateTime endDate);
        /// <summary>Passes bought (not renewed) in the period and not cancelled, with pass types.</summary>
        Task<IReadOnlyList<EventPass>> GetBoughtInPeriodAsync(DateTime startDate, DateTime endDate);
        /// <summary>Passes renewed in the period and not cancelled, with pass types.</summary>
        Task<IReadOnlyList<EventPass>> GetRenewedInPeriodAsync(DateTime startDate, DateTime endDate);
        Task<int> CountCancelledInPeriodAsync(DateTime startDate, DateTime endDate);
    }
}
