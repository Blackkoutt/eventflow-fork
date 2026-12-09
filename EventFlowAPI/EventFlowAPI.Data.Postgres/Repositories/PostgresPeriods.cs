using EventFlowAPI.Data.Postgres.Context;
using Microsoft.EntityFrameworkCore;
using NpgsqlTypes;

namespace EventFlowAPI.Data.Postgres.Repositories
{
    internal static class PostgresPeriods
    {
        internal static bool CanUseRange(DateTime startDate, DateTime endDate)
        {
            return startDate < endDate;
        }

        internal static IQueryable<TEntity> WherePeriodOverlaps<TEntity>(this IQueryable<TEntity> query, DateTime startDate, DateTime endDate) where TEntity : class
        {
            var period = new NpgsqlRange<DateTime>(
                DateTime.SpecifyKind(startDate, DateTimeKind.Unspecified), true,
                DateTime.SpecifyKind(endDate, DateTimeKind.Unspecified), false);
            return query.Where(entity => EF.Property<NpgsqlRange<DateTime>>(entity, ModelBuilderPostgresExtensions.PeriodColumn).Overlaps(period));
        }
    }
}
