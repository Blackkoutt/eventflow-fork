using Testcontainers.MongoDb;

namespace EventFlowAPI.Tests.Infrastructure
{
    public static class TestMongoServer
    {
        public const string ConnectionVariable = "EVENTFLOW_TEST_MONGODB";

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

            var container = new MongoDbBuilder("mongo:8").WithReplicaSet().Build();
            await container.StartAsync();
            return container.GetConnectionString();
        }
    }
}
