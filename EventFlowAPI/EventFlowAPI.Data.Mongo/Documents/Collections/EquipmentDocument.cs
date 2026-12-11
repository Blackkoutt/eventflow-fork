namespace EventFlowAPI.Data.Mongo.Documents
{
    internal sealed class EquipmentDocument
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
    }
}
