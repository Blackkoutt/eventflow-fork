namespace EventFlowAPI.Data.Mongo.Documents
{
    internal sealed class EquipmentReferenceDocument
    {
        public int EquipmentId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
    }
}
