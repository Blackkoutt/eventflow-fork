namespace EventFlowAPI.AppHost.Configuration
{
    internal sealed class FrontendOptions
    {
        public const string Section = "Frontend";

        public int Port { get; init; }
    }
}
