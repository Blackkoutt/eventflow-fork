namespace EventFlowAPI.Data.Mongo.Documents
{
    internal sealed class CounterDocument
    {
        public string Id { get; set; } = string.Empty;
        public int Seq { get; set; }
    }
}
