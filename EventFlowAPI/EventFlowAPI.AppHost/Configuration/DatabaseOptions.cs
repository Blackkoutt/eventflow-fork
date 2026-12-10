namespace EventFlowAPI.AppHost.Configuration
{
    internal sealed class DatabaseOptions
    {
        public const string Section = "Database";

        public DatabaseProvider Provider { get; init; }
    }
}
