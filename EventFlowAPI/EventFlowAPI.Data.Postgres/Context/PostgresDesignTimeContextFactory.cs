using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace EventFlowAPI.Data.Postgres.Context
{
    internal sealed class PostgresDesignTimeContextFactory : IDesignTimeDbContextFactory<PostgresContext>
    {
        public PostgresContext CreateDbContext(string[] args)
        {
            var options = new DbContextOptionsBuilder<PostgresContext>();
            options.UsePostgres("Host=localhost;Database=EventFlow");
            return new PostgresContext(options.Options);
        }
    }
}
