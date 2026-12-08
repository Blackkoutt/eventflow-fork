namespace EventFlowAPI.Tests.Infrastructure
{
    public abstract class TestDatabase
    {
        public const string ProviderVariable = "EVENTFLOW_TEST_DB_PROVIDER";

        public abstract string Provider { get; }

        public abstract string ConnectionStringName { get; }

        public abstract string ConnectionString { get; }

        public abstract Task CreateAsync();

        public abstract Task DropAsync();

        public abstract Task ShiftSeedDatesAsync(IServiceProvider services, int days);

        public abstract Task<Dictionary<string, int>> CountRowsAsync(IServiceProvider services);

        public static TestDatabase Create()
        {
            var provider = Environment.GetEnvironmentVariable(ProviderVariable);
            if (string.IsNullOrWhiteSpace(provider) || provider.Equals(SqlServerTestDatabase.ProviderName, StringComparison.OrdinalIgnoreCase))
            {
                return new SqlServerTestDatabase();
            }

            throw new NotSupportedException($"The test database for provider '{provider}' is not implemented yet.");
        }
    }
}
