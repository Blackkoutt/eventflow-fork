using EventFlowAPI.Data.EfCore.Repositories;
using EventFlowAPI.DB.Entities;
using Microsoft.EntityFrameworkCore;

namespace EventFlowAPI.Data.Postgres.Repositories
{
    internal sealed class PostgresHallRentRepository(DbContext context) : HallRentRepository(context)
    {
        protected override IQueryable<HallRent> WhereOverlaps(IQueryable<HallRent> query, DateTime startDate, DateTime endDate)
        {
            if (!PostgresPeriods.CanUseRange(startDate, endDate))
            {
                return base.WhereOverlaps(query, startDate, endDate);
            }

            return query.WherePeriodOverlaps(startDate, endDate);
        }
    }
}
