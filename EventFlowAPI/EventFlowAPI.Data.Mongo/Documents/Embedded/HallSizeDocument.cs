namespace EventFlowAPI.Data.Mongo.Documents
{
    internal sealed class HallSizeDocument
    {
        public decimal TotalLength { get; set; }
        public decimal TotalWidth { get; set; }
        public decimal? StageLength { get; set; }
        public decimal? StageWidth { get; set; }
    }
}
