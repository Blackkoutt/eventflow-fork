namespace EventFlowAPI.Data.Mongo.Documents
{
    internal sealed class FaqDocument
    {
        public int Id { get; set; }
        public string Question { get; set; } = string.Empty;
        public string Answer { get; set; } = string.Empty;
    }
}
