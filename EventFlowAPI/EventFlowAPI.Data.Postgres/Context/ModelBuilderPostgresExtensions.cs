using EventFlowAPI.DB.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NpgsqlTypes;

namespace EventFlowAPI.Data.Postgres.Context
{
    internal static class ModelBuilderPostgresExtensions
    {
        internal const string MoneyDomain = "money_amount";
        internal const string PercentageDomain = "percentage";
        internal const string PeriodColumn = "Period";

        internal static void AddPostgresDomains(this ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<AdditionalServices>().Property(x => x.Price).HasColumnType(MoneyDomain);
            modelBuilder.Entity<EventPassType>().Property(x => x.Price).HasColumnType(MoneyDomain);
            modelBuilder.Entity<Ticket>().Property(x => x.Price).HasColumnType(MoneyDomain);
            modelBuilder.Entity<Hall>().Property(x => x.RentalPricePerHour).HasColumnType(MoneyDomain);
            modelBuilder.Entity<EventPass>().Property(x => x.PaymentAmount).HasColumnType(MoneyDomain);
            modelBuilder.Entity<EventPass>().Property(x => x.TotalDiscount).HasColumnType(MoneyDomain);
            modelBuilder.Entity<Reservation>().Property(x => x.PaymentAmount).HasColumnType(MoneyDomain);
            modelBuilder.Entity<Reservation>().Property(x => x.TotalDiscount).HasColumnType(MoneyDomain);
            modelBuilder.Entity<Reservation>().Property(x => x.TotalAdditionalPaymentAmount).HasColumnType(MoneyDomain);
            modelBuilder.Entity<HallRent>().Property(x => x.PaymentAmount).HasColumnType(MoneyDomain);

            modelBuilder.Entity<SeatType>().Property(x => x.AddtionalPaymentPercentage).HasColumnType(PercentageDomain);
            modelBuilder.Entity<EventPassType>().Property(x => x.RenewalDiscountPercentage).HasColumnType(PercentageDomain);
            modelBuilder.Entity<EventPass>().Property(x => x.TotalDiscountPercentage).HasColumnType(PercentageDomain);
        }

        internal static void AddPostgresPeriods(this ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Event>().HasPeriod();
            modelBuilder.Entity<Festival>().HasPeriod();
            modelBuilder.Entity<EventPass>().HasPeriod();
            modelBuilder.Entity<Reservation>().HasPeriod();
            modelBuilder.Entity<HallRent>().HasPeriod();
        }

        private static void HasPeriod<TEntity>(this EntityTypeBuilder<TEntity> entity) where TEntity : class
        {
            entity.Property<NpgsqlRange<DateTime>>(PeriodColumn)
                .HasColumnType("tsrange")
                .HasComputedColumnSql("tsrange(\"StartDate\", \"EndDate\")", stored: true);
            entity.HasIndex(PeriodColumn).HasMethod("gist");
        }
    }
}
