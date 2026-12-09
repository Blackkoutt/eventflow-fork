using EventFlowAPI.Data.Postgres.Context;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Npgsql;

namespace EventFlowAPI.Tests.Infrastructure
{
    public sealed class PostgresTestDatabase : TestDatabase
    {
        public const string ProviderName = "PostgreSql";

        private readonly string _name = $"eventflowtests_{Guid.NewGuid():N}".Substring(0, 30);
        private string _serverConnectionString = "";

        public override string Provider => ProviderName;

        public override string ConnectionStringName => "PostgresEventFlowDB";

        public override string ConnectionString => new NpgsqlConnectionStringBuilder(_serverConnectionString) { Database = _name, Timeout = 60, MaxPoolSize = 1000 }.ConnectionString;

        public override async Task CreateAsync()
        {
            _serverConnectionString = await TestPostgresServer.GetConnectionStringAsync();
            await ExecuteOnServerAsync($"CREATE DATABASE \"{_name}\"");
        }

        public override async Task DropAsync()
        {
            NpgsqlConnection.ClearAllPools();
            await ExecuteOnServerAsync($"DROP DATABASE IF EXISTS \"{_name}\" WITH (FORCE)");
        }

        public override async Task ShiftSeedDatesAsync(IServiceProvider services, int days)
        {
            var context = services.GetRequiredService<PostgresContext>();
            foreach (var (table, columns) in SeedDateColumns)
            {
                var assignments = string.Join(", ", columns.Select(column => $"\"{column}\" = \"{column}\" + make_interval(days => {days})"));
                await context.Database.ExecuteSqlRawAsync($"UPDATE \"{table}\" SET {assignments}");
            }
        }

        public override async Task<Dictionary<string, int>> CountRowsAsync(IServiceProvider services)
        {
            using var scope = services.CreateScope();
            return await EfCoreRowCounter.CountAsync(scope.ServiceProvider.GetRequiredService<PostgresContext>());
        }

        private async Task ExecuteOnServerAsync(string sql)
        {
            await using var connection = new NpgsqlConnection(_serverConnectionString);
            await connection.OpenAsync();
            await using var command = connection.CreateCommand();
            command.CommandText = sql;
            await command.ExecuteNonQueryAsync();
        }
    }
}
