namespace EventFlowAPI.Data.Mongo.Documents
{
    internal sealed class HallRentServiceDocument
    {
        public int ServiceId { get; set; }
        public string Name { get; set; } = string.Empty;
        public decimal Price { get; set; }
    }
}
