namespace EventFlowAPI.Data.Mongo.Documents
{
    internal sealed class ReservationTicketDocument
    {
        public int TicketId { get; set; }
        public int TypeId { get; set; }
        public string TypeName { get; set; } = string.Empty;
        public decimal Price { get; set; }
    }
}
