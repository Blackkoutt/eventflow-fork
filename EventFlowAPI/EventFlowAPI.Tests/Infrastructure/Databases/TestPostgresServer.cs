using Testcontainers.PostgreSql;

namespace EventFlowAPI.Tests.Infrastructure
{
    public static class TestPostgresServer
    {
        public const string ConnectionVariable = "EVENTFLOW_TEST_POSTGRES";

        private static readonly Lazy<Task<string>> ConnectionString = new(StartAsync);

        public static Task<string> GetConnectionStringAsync()
        {
            return ConnectionString.Value;
        }

        private static async Task<string> StartAsync()
        {
            var configured = Environment.GetEnvironmentVariable(ConnectionVariable);
            if (!string.IsNullOrWhiteSpace(configured))
            {
                return configured;
            }

            var container = new PostgreSqlBuilder("postgres:18").Build();
            await container.StartAsync();
            return container.GetConnectionString();
        }
    }
}
