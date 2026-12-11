using EventFlowAPI.DB.Entities.Enums;

namespace EventFlowAPI.Data.Mongo.Documents
{
    internal sealed class EventPassPaymentDocument
    {
        public PaymentType PaymentType { get; set; }
        public decimal Amount { get; set; }
        public decimal Discount { get; set; }
        public decimal DiscountPercentage { get; set; }
        public DateTime PaidAt { get; set; }
    }
}
