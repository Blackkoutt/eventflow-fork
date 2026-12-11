namespace EventFlowAPI.Data.Mongo.Documents
{
    internal sealed class AddressDocument
    {
        public string? Street { get; set; }
        public int? HouseNumber { get; set; }
        public int? FlatNumber { get; set; }
        public string? ZipCode { get; set; }
        public string? City { get; set; }
        public string? PhoneNumber { get; set; }
    }
}
