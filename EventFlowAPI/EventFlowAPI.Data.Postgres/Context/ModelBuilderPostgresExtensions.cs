using EventFlowAPI.DB.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NpgsqlTypes;

namespace EventFlowAPI.Data.Postgres.Context
{
    internal static class ModelBuilderPostgresExtensions
    {
        internal const string PeriodColumn = "Period";

        internal static void AddPostgresSchemaMapping(this ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<SeatType>().Property(x => x.AddtionalPaymentPercentage).HasColumnName("AdditionalPaymentPercentage");

            modelBuilder.Entity<Event>().HasPeriod();
            modelBuilder.Entity<Festival>().HasPeriod();
            modelBuilder.Entity<EventPass>().HasPeriod();
            modelBuilder.Entity<Reservation>().HasPeriod();
            modelBuilder.Entity<HallRent>().HasPeriod();

            foreach (var entityType in modelBuilder.Model.GetEntityTypes())
            {
                entityType.SetIsTableExcludedFromMigrations(true);
            }
        }

        private static void HasPeriod<TEntity>(this EntityTypeBuilder<TEntity> entity) where TEntity : class
        {
            var period = entity.Property<NpgsqlRange<DateTime>>(PeriodColumn).HasColumnType("tstzrange");
            period.Metadata.SetBeforeSaveBehavior(PropertySaveBehavior.Ignore);
            period.Metadata.SetAfterSaveBehavior(PropertySaveBehavior.Ignore);
        }
    }
}
