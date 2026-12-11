namespace EventFlowAPI.Data.Mongo.Documents
{
    internal sealed class EventPassTypeDocument
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public int ValidityPeriodInMonths { get; set; }
        public decimal Price { get; set; }
        public decimal RenewalDiscountPercentage { get; set; }
        public bool IsDeleted { get; set; }
        public DateTime? DeleteDate { get; set; }
    }
}
