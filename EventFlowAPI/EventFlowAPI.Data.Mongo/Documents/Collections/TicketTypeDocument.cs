namespace EventFlowAPI.Data.Mongo.Documents
{
    internal sealed class TicketTypeDocument
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public bool IsDeleted { get; set; }
        public DateTime? DeleteDate { get; set; }
    }
}
