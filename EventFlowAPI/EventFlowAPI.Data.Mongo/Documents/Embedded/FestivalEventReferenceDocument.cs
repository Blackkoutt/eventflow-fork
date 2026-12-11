namespace EventFlowAPI.Data.Mongo.Documents
{
    internal sealed class FestivalEventReferenceDocument
    {
        public int EventId { get; set; }
        public string Name { get; set; } = string.Empty;
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
    }
}
