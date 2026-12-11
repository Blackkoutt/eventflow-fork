namespace EventFlowAPI.Data.Mongo.Documents
{
    internal sealed class TicketDocument
    {
        public int TicketId { get; set; }
        public int TypeId { get; set; }
        public string TypeName { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public int? FestivalId { get; set; }
        public bool IsDeleted { get; set; }
        public DateTime? DeleteDate { get; set; }
    }
}
