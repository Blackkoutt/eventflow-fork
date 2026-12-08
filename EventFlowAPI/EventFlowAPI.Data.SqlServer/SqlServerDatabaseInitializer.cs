using EventFlowAPI.Data.SqlServer.Context;
using EventFlowAPI.Logic.UnitOfWork;
using Microsoft.EntityFrameworkCore;

namespace EventFlowAPI.Data.SqlServer
{
    internal sealed class SqlServerDatabaseInitializer(APIContext context) : IDatabaseInitializer
    {
        public async Task InitializeAsync(CancellationToken cancellationToken = default)
        {
            context.Database.SetCommandTimeout(TimeSpan.FromMinutes(5));
            await context.Database.MigrateAsync(cancellationToken);
        }
    }
}
