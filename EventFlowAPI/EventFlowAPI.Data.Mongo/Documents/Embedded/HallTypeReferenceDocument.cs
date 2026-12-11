namespace EventFlowAPI.Data.Mongo.Documents
{
    internal sealed class HallTypeReferenceDocument
    {
        public int TypeId { get; set; }
        public string Name { get; set; } = string.Empty;
    }
}
