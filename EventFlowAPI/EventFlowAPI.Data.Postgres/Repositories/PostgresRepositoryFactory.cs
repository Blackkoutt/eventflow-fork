using EventFlowAPI.Data.EfCore;
using EventFlowAPI.Logic.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace EventFlowAPI.Data.Postgres.Repositories
{
    internal sealed class PostgresRepositoryFactory : EfCoreRepositoryFactory
    {
        public override IEventRepository CreateEvents(DbContext context)
        {
            return new PostgresEventRepository(context);
        }

        public override IHallRentRepository CreateHallRents(DbContext context)
        {
            return new PostgresHallRentRepository(context);
        }
    }
}
