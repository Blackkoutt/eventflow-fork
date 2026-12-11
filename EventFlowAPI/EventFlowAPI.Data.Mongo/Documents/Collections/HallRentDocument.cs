namespace EventFlowAPI.Data.Mongo.Documents
{
    internal sealed class HallRentDocument
    {
        public int Id { get; set; }
        public Guid Guid { get; set; }
        public Guid UserId { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public string? HallRentPDFName { get; set; }
        public HallCopyDocument Hall { get; set; } = new();
        public List<HallRentServiceDocument> Services { get; set; } = [];
        public HallRentPaymentDocument Payment { get; set; } = new();
        public bool IsDeleted { get; set; }
        public DateTime? DeleteDate { get; set; }
    }
}
