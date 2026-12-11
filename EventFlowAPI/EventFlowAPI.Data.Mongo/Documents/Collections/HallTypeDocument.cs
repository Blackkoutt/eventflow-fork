namespace EventFlowAPI.Data.Mongo.Documents
{
    internal sealed class HallTypeDocument
    {
        public int Id { get; set; }
        public Guid Guid { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string PhotoName { get; set; } = string.Empty;
        public List<EquipmentReferenceDocument> Equipment { get; set; } = [];
        public bool IsDeleted { get; set; }
        public DateTime? DeleteDate { get; set; }
    }
}
