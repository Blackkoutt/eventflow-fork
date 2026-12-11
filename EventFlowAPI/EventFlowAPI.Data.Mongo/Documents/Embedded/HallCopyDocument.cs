namespace EventFlowAPI.Data.Mongo.Documents
{
    internal sealed class HallCopyDocument
    {
        public int HallId { get; set; }
        public int? DefaultHallId { get; set; }
        public int HallNr { get; set; }
        public int Floor { get; set; }
        public decimal RentalPricePerHour { get; set; }
        public string? HallViewFileName { get; set; }
        public int MaxNumberOfSeats { get; set; }
        public int NumberOfSeats { get; set; }
        public int MaxSeatsRows { get; set; }
        public int MaxSeatsColumns { get; set; }
        public HallSizeDocument Size { get; set; } = new();
        public HallTypeReferenceDocument Type { get; set; } = new();
        public List<SeatDocument> Seats { get; set; } = [];
    }
}
