using EventFlowAPI.DB.Entities.Enums;

namespace EventFlowAPI.Data.Mongo.Documents
{
    internal sealed class FestivalPartnerReferenceDocument
    {
        public int PartnerId { get; set; }
        public string Name { get; set; } = string.Empty;
        public PartnerKind Kind { get; set; }
        public string PhotoName { get; set; } = string.Empty;
    }
}
