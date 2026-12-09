using EventFlowAPI.Data.Postgres.Context;
using EventFlowAPI.Logic.UnitOfWork;
using Microsoft.EntityFrameworkCore;

namespace EventFlowAPI.Data.Postgres
{
    internal sealed class PostgresDatabaseInitializer(PostgresContext context) : IDatabaseInitializer
    {
        public async Task InitializeAsync(CancellationToken cancellationToken = default)
        {
            context.Database.SetCommandTimeout(TimeSpan.FromMinutes(5));
            await context.Database.MigrateAsync(cancellationToken);
        }
    }
}
