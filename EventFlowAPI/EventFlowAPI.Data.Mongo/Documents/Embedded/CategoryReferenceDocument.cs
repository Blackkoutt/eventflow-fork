namespace EventFlowAPI.Data.Mongo.Documents
{
    internal sealed class CategoryReferenceDocument
    {
        public int CategoryId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Icon { get; set; } = string.Empty;
        public string Color { get; set; } = string.Empty;
    }
}
