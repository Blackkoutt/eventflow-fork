namespace EventFlowAPI.Data.Mongo.Documents
{
    internal sealed class EventPassDocument
    {
        public int Id { get; set; }
        public Guid Guid { get; set; }
        public Guid UserId { get; set; }
        public PassTypeSnapshotDocument PassType { get; set; } = new();
        public DateTime StartDate { get; set; }
        public DateTime? RenewalDate { get; set; }
        public DateTime EndDate { get; set; }
        public string? EventPassJPGName { get; set; }
        public string? EventPassPDFName { get; set; }
        public EventPassPaymentDocument Payment { get; set; } = new();
        public bool IsDeleted { get; set; }
        public DateTime? DeleteDate { get; set; }
    }
}
