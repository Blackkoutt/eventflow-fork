namespace EventFlowAPI.Data.Mongo.Documents
{
    internal sealed class SeatDocument
    {
        public int SeatId { get; set; }
        public int SeatNr { get; set; }
        public int Row { get; set; }
        public int Column { get; set; }
        public int GridRow { get; set; }
        public int GridColumn { get; set; }
        public SeatTypeReferenceDocument SeatType { get; set; } = new();
    }
}
