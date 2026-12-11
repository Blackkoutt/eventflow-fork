namespace EventFlowAPI.Data.Mongo.Documents
{
    internal sealed class NewsDocument
    {
        public int Id { get; set; }
        public Guid Guid { get; set; }
        public string Title { get; set; } = string.Empty;
        public DateTime PublicationDate { get; set; }
        public string ShortDescription { get; set; } = string.Empty;
        public string LongDescription { get; set; } = string.Empty;
        public string PhotoName { get; set; } = string.Empty;
    }
}
