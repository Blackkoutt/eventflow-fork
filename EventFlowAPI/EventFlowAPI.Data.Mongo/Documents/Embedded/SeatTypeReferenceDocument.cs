namespace EventFlowAPI.Data.Mongo.Documents
{
    internal sealed class SeatTypeReferenceDocument
    {
        public int TypeId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Color { get; set; } = string.Empty;
        public decimal AdditionalPaymentPercentage { get; set; }
    }
}
