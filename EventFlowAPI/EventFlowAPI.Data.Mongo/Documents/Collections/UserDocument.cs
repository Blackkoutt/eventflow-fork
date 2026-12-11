using EventFlowAPI.DB.Entities.Enums;

namespace EventFlowAPI.Data.Mongo.Documents
{
    internal sealed class UserDocument
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Surname { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string PasswordHash { get; set; } = string.Empty;
        public Roles Role { get; set; }
        public DateTime RegisteredDate { get; set; }
        public DateTime DateOfBirth { get; set; }
        public string PhotoName { get; set; } = string.Empty;
        public AddressDocument Address { get; set; } = new();
    }
}
