using EventFlowAPI.DB.Entities.Enums;

namespace EventFlowAPI.Logic.Repositories.Interfaces
{
    public sealed record PaymentSummary(decimal Total, int Count, IReadOnlyDictionary<PaymentType, int> CountByType)
    {
        public static PaymentSummary Empty { get; } = new(0, 0, new Dictionary<PaymentType, int>());
    }

    public sealed record TicketIncome(int ReservationsCount, decimal Total);
}
