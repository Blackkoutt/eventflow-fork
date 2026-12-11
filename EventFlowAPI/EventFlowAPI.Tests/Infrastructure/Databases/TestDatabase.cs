namespace EventFlowAPI.Tests.Infrastructure
{
    public abstract class TestDatabase
    {
        public const string ProviderVariable = "EVENTFLOW_TEST_DB_PROVIDER";

        protected static readonly Dictionary<string, string[]> SeedDateColumns = new()
        {
            ["Event"] = ["StartDate", "EndDate"],
            ["Festival"] = ["StartDate", "EndDate"],
            ["EventPass"] = ["StartDate", "EndDate"],
            ["HallRent"] = ["StartDate", "EndDate", "RentDate"],
            ["Reservation"] = ["ReservationDate", "StartDate", "EndDate"],
            ["News"] = ["PublicationDate"],
            ["Users"] = ["RegisteredDate", "DateOfBirth"],
        };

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

            if (provider.Equals(PostgresTestDatabase.ProviderName, StringComparison.OrdinalIgnoreCase))
            {
                return new PostgresTestDatabase();
            }

            if (provider.Equals(MongoTestDatabase.ProviderName, StringComparison.OrdinalIgnoreCase))
            {
                return new MongoTestDatabase();
            }

            throw new NotSupportedException($"The test database for provider '{provider}' is not implemented yet.");
        }
    }
}
