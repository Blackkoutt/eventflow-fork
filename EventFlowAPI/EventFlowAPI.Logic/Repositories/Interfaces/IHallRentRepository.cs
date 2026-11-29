using EventFlowAPI.DB.Entities;
using EventFlowAPI.Logic.Query;
using EventFlowAPI.Logic.Repositories.Interfaces.BaseInterfaces;

namespace EventFlowAPI.Logic.Repositories.Interfaces
{
    public interface IHallRentRepository : IEntityRepository<HallRent>
    {
        Task<IReadOnlyList<HallRent>> GetPageAsync(HallRentQuery query);
        Task<IReadOnlyList<HallRent>> GetUserPageAsync(HallRentQuery query, string userId);
        Task<int> CountActiveForUserStartingThisMonthAsync(string userId);
        Task<IReadOnlyList<HallRent>> GetActiveForDefaultHallAsync(int? defaultHallId);
        Task<IReadOnlyList<HallRent>> GetStartingAfterInHallsAsync(IEnumerable<int> hallIds, DateTime after);
        Task<bool> HasCollisionAsync(int defaultHallId, DateTime startDate, DateTime endDate, int? excludedHallRentId = null);

        Task<PaymentSummary> GetPaymentSummaryAsync(DateTime startDate, DateTime endDate);
        Task<IReadOnlyList<HallRent>> GetTakingPlaceInPeriodAsync(DateTime startDate, DateTime endDate);
        Task<int> CountCancelledInPeriodAsync(DateTime startDate, DateTime endDate);
    }
}
