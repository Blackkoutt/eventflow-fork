namespace EventFlowAPI.Data.Mongo.Documents
{
    internal sealed class SeatTypeDocument
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public decimal AdditionalPaymentPercentage { get; set; }
        public string SeatColor { get; set; } = string.Empty;
        public bool IsDeleted { get; set; }
        public DateTime? DeleteDate { get; set; }
    }
}
