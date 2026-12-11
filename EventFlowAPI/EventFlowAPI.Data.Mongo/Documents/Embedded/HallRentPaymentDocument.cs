using EventFlowAPI.DB.Entities.Enums;

namespace EventFlowAPI.Data.Mongo.Documents
{
    internal sealed class HallRentPaymentDocument
    {
        public PaymentType PaymentType { get; set; }
        public decimal Amount { get; set; }
        public DateTime PaidAt { get; set; }
    }
}
