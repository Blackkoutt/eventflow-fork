namespace EventFlowAPI.Data.Mongo.Documents
{
    internal sealed class ReservationDocument
    {
        public int Id { get; set; }
        public Guid Guid { get; set; }
        public Guid UserId { get; set; }
        public int EventId { get; set; }
        public int? FestivalId { get; set; }
        public int? EventPassId { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public string? TicketImagesFolder { get; set; }
        public string? TicketPDFFileName { get; set; }
        public ReservationEventDocument Event { get; set; } = new();
        public ReservationTicketDocument Ticket { get; set; } = new();
        public List<SeatDocument> Seats { get; set; } = [];
        public ReservationPaymentDocument Payment { get; set; } = new();
        public bool IsDeleted { get; set; }
        public DateTime? DeleteDate { get; set; }
    }
}
