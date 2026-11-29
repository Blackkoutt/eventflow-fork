using EventFlowAPI.DB.Entities.Enums;

namespace EventFlowAPI.Logic.Repositories.Interfaces
{
    /// <summary>Payments of one kind of order in a period, aggregated by the database.</summary>
    public sealed record PaymentSummary(decimal Total, int Count, IReadOnlyDictionary<PaymentType, int> CountByType)
    {
        public static PaymentSummary Empty { get; } = new(0, 0, new Dictionary<PaymentType, int>());
    }

    /// <summary>Paid reservations (not cancelled, not paid with a pass) for one event or festival.</summary>
    public sealed record TicketIncome(int ReservationsCount, decimal Total);
}
