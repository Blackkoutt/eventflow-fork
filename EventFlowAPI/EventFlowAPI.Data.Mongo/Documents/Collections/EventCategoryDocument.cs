namespace EventFlowAPI.Data.Mongo.Documents
{
    internal sealed class EventCategoryDocument
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Icon { get; set; } = string.Empty;
        public string Color { get; set; } = string.Empty;
        public bool IsDeleted { get; set; }
        public DateTime? DeleteDate { get; set; }
    }
}
