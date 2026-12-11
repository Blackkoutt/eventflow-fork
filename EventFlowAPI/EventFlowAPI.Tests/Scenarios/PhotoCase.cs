namespace EventFlowAPI.Tests.Scenarios
{
    public record PhotoCase(string Route, string CreatePhotoField, string UpdatePhotoField, string NameField, bool Updatable = true, bool HasSeededImage = true, string? Kind = null);
}
