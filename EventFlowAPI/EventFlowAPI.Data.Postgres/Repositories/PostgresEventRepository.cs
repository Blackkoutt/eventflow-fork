using EventFlowAPI.Data.EfCore.Repositories;
using EventFlowAPI.DB.Entities;
using Microsoft.EntityFrameworkCore;

namespace EventFlowAPI.Data.Postgres.Repositories
{
    internal sealed class PostgresEventRepository(DbContext context) : EventRepository(context)
    {
        protected override IQueryable<Event> WhereOverlaps(IQueryable<Event> query, DateTime startDate, DateTime endDate)
        {
            if (!PostgresPeriods.CanUseRange(startDate, endDate))
            {
                return base.WhereOverlaps(query, startDate, endDate);
            }

            return query.WherePeriodOverlaps(startDate, endDate);
        }
    }
}
