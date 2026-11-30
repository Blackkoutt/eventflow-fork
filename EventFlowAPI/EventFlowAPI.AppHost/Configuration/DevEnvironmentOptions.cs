namespace EventFlowAPI.AppHost.Configuration
{
    internal sealed class DevEnvironmentOptions
    {
        public const string Section = "DevEnvironment";

        public bool AutoStartDocker { get; init; }

        public int StartTimeoutMinutes { get; init; }

        public int PollIntervalSeconds { get; init; }

        public int InfoTimeoutSeconds { get; init; }
    }
}
