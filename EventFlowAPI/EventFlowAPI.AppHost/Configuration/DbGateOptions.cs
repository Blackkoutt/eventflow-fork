namespace EventFlowAPI.AppHost.Configuration
{
    internal sealed class DbGateOptions
    {
        public const string Section = "DbGate";

        public int Port { get; init; }
    }
}
