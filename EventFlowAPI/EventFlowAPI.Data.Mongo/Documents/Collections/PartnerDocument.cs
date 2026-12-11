using EventFlowAPI.DB.Entities.Enums;

namespace EventFlowAPI.Data.Mongo.Documents
{
    internal sealed class PartnerDocument
    {
        public int Id { get; set; }
        public Guid Guid { get; set; }
        public string Name { get; set; } = string.Empty;
        public PartnerKind Kind { get; set; }
        public string PhotoName { get; set; } = string.Empty;
        public bool IsDeleted { get; set; }
        public DateTime? DeleteDate { get; set; }
    }
}
