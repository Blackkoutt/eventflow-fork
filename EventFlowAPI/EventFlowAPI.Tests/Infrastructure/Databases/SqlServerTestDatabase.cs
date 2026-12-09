using EventFlowAPI.Data.SqlServer.Context;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace EventFlowAPI.Tests.Infrastructure
{
    public sealed class SqlServerTestDatabase : TestDatabase
    {
        public const string ProviderName = "SqlServer";
        public const string Collation = "Polish_CI_AS";

        private readonly string _name = $"EventFlowTests_{Guid.NewGuid():N}".Substring(0, 28);
        private string _serverConnectionString = "";

        public override string Provider => ProviderName;

        public override string ConnectionStringName => "MSSQLEventFlowDB";

        public override string ConnectionString => new SqlConnectionStringBuilder(_serverConnectionString) { InitialCatalog = _name, ConnectTimeout = 60, MaxPoolSize = 1000 }.ConnectionString;

        public override async Task CreateAsync()
        {
            _serverConnectionString = await TestSqlServer.GetConnectionStringAsync();
            await DropStaleAsync();
            await ExecuteOnServerAsync($"CREATE DATABASE [{_name}] COLLATE {Collation}");
        }

        public override async Task DropAsync()
        {
            SqlConnection.ClearAllPools();
            await DropAsync(_name);
        }

        public override async Task ShiftSeedDatesAsync(IServiceProvider services, int days)
        {
            var context = services.GetRequiredService<APIContext>();
            foreach (var (table, columns) in SeedDateColumns)
            {
                foreach (var column in columns)
                {
                    var sql = $"UPDATE [{table}] SET [{column}] = DATEADD(day, {days}, [{column}]) WHERE [{column}] IS NOT NULL";
                    await context.Database.ExecuteSqlRawAsync(sql);
                }
            }
        }

        public override async Task<Dictionary<string, int>> CountRowsAsync(IServiceProvider services)
        {
            using var scope = services.CreateScope();
            return await EfCoreRowCounter.CountAsync(scope.ServiceProvider.GetRequiredService<APIContext>());
        }

        private async Task DropStaleAsync()
        {
            var staleNames = new List<string>();
            await using (var connection = new SqlConnection(_serverConnectionString))
            {
                await connection.OpenAsync();
                await using var command = connection.CreateCommand();
                command.CommandText =
                    "SELECT name FROM sys.databases WHERE name LIKE 'EventFlowTests[_]%' AND create_date < DATEADD(hour, -1, GETDATE())";
                await using var reader = await command.ExecuteReaderAsync();
                while (await reader.ReadAsync())
                {
                    staleNames.Add(reader.GetString(0));
                }
            }

            foreach (var name in staleNames)
            {
                await DropAsync(name);
            }
        }

        private Task DropAsync(string name)
        {
            return ExecuteOnServerAsync(
                $"IF DB_ID('{name}') IS NOT NULL BEGIN ALTER DATABASE [{name}] SET SINGLE_USER WITH ROLLBACK IMMEDIATE; DROP DATABASE [{name}]; END");
        }

        private async Task ExecuteOnServerAsync(string sql)
        {
            await using var connection = new SqlConnection(_serverConnectionString);
            await connection.OpenAsync();
            await using var command = connection.CreateCommand();
            command.CommandText = sql;
            await command.ExecuteNonQueryAsync();
        }
    }
}
