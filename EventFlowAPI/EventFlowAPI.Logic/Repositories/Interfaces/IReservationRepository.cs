using EventFlowAPI.DB.Entities;
using EventFlowAPI.Logic.Query;
using EventFlowAPI.Logic.Repositories.Interfaces.BaseInterfaces;

namespace EventFlowAPI.Logic.Repositories.Interfaces
{
    public interface IReservationRepository : IEntityRepository<Reservation>
    {
        Task<IReadOnlyList<Reservation>> GetPageAsync(ReservationQuery query, string? userId = null);
        Task<IReadOnlyList<Reservation>> GetByGuidAsync(Guid reservationGuid);
        Task<IReadOnlyList<Reservation>> GetOtherFestivalReservationsAsync(int excludedReservationId, string userId, int festivalId);
        Task<IReadOnlyList<Reservation>> GetActiveForEventAsync(int eventId);
        Task<IReadOnlyList<Reservation>> GetActiveForFestivalAsync(int festivalId);
        Task<IReadOnlyList<Reservation>> GetFinishedForFestivalAsync(int festivalId);
        Task<IReadOnlyList<Reservation>> GetActiveInHallsAsync(IEnumerable<int> hallIds);
        Task<IReadOnlyList<Reservation>> GetActiveForDefaultHallAsync(int? defaultHallId);
        Task<IReadOnlyList<Reservation>> GetActiveForEventPassAsync(int eventPassId);

        // Statistics
        /// <summary>Reservations made in the period, not cancelled and not paid with a pass.</summary>
        Task<PaymentSummary> GetPaymentSummaryAsync(DateTime startDate, DateTime endDate);
        /// <summary>Reservations made in the period and not cancelled, with ticket types and seat types.</summary>
        Task<IReadOnlyList<Reservation>> GetMadeInPeriodAsync(DateTime startDate, DateTime endDate);
        Task<int> CountCancelledAsync();
        /// <summary>Paid reservations for single-event tickets, per event id.</summary>
        Task<IReadOnlyDictionary<int, TicketIncome>> GetEventTicketIncomeAsync(IEnumerable<int> eventIds);
        /// <summary>Paid reservations for festival tickets, per festival id.</summary>
        Task<IReadOnlyDictionary<int, TicketIncome>> GetFestivalTicketIncomeAsync(IEnumerable<int> festivalIds);
    }
}
