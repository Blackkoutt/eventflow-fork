namespace EventFlowAPI.Data.Mongo.Documents
{
    internal sealed class PassTypeSnapshotDocument
    {
        public int TypeId { get; set; }
        public string Name { get; set; } = string.Empty;
        public int ValidityPeriodInMonths { get; set; }
        public decimal Price { get; set; }
        public decimal RenewalDiscountPercentage { get; set; }
    }
}
