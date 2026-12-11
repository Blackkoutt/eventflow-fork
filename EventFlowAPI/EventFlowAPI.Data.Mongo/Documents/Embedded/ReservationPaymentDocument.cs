using EventFlowAPI.DB.Entities.Enums;

namespace EventFlowAPI.Data.Mongo.Documents
{
    internal sealed class ReservationPaymentDocument
    {
        public PaymentType PaymentType { get; set; }
        public decimal Amount { get; set; }
        public decimal Discount { get; set; }
        public decimal AdditionalAmount { get; set; }
        public decimal AdditionalPercentage { get; set; }
        public DateTime PaidAt { get; set; }
    }
}
