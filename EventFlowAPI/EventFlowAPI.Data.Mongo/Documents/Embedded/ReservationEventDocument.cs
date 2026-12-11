namespace EventFlowAPI.Data.Mongo.Documents
{
    internal sealed class ReservationEventDocument
    {
        public string Name { get; set; } = string.Empty;
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public int HallNr { get; set; }
    }
}
