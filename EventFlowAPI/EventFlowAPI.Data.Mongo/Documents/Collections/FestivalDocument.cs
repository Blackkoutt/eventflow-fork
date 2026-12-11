namespace EventFlowAPI.Data.Mongo.Documents
{
    internal sealed class FestivalDocument
    {
        public int Id { get; set; }
        public Guid Guid { get; set; }
        public string Name { get; set; } = string.Empty;
        public string ShortDescription { get; set; } = string.Empty;
        public string? LongDescription { get; set; }
        public DateTime AddDate { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public string PhotoName { get; set; } = string.Empty;
        public bool IsDeleted { get; set; }
        public DateTime? DeleteDate { get; set; }
        public List<FestivalEventReferenceDocument> Events { get; set; } = [];
        public List<FestivalPartnerReferenceDocument> Partners { get; set; } = [];
    }
}
