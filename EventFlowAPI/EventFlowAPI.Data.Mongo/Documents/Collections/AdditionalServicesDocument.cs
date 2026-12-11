namespace EventFlowAPI.Data.Mongo.Documents
{
    internal sealed class AdditionalServicesDocument
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public decimal Price { get; set; }
        public bool IsDeleted { get; set; }
        public DateTime? DeleteDate { get; set; }
    }
}
