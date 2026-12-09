using EventFlowAPI.Data.EfCore.Model;
using EventFlowAPI.DB.Entities;
using Microsoft.EntityFrameworkCore;

namespace EventFlowAPI.Data.Postgres.Context
{
    public class PostgresContext(DbContextOptions<PostgresContext> options) : DbContext(options)
    {
        public DbSet<AdditionalServices> AdditionalServices { get; set; }
        public DbSet<Equipment> Equipment { get; set; }
        public DbSet<Event> Event { get; set; }
        public DbSet<EventCategory> EventCategory { get; set; }
        public DbSet<EventPass> EventPass { get; set; }
        public DbSet<EventPassType> EventPassType { get; set; }
        public DbSet<Ticket> Ticket { get; set; }
        public DbSet<TicketType> TicketType { get; set; }
        public DbSet<Festival> Festival { get; set; }
        public DbSet<Partner> Partner { get; set; }
        public DbSet<Festival_Event> Festival_Event { get; set; }
        public DbSet<Festival_Partner> Festival_Partner { get; set; }
        public DbSet<Hall> Hall { get; set; }
        public DbSet<HallRent> HallRent { get; set; }
        public DbSet<HallRent_AdditionalServices> HallRent_AdditionalServices { get; set; }
        public DbSet<HallType> HallType { get; set; }
        public DbSet<HallType_Equipment> HallType_Equipment { get; set; }
        public DbSet<Reservation> Reservation { get; set; }
        public DbSet<Seat> Seat { get; set; }
        public DbSet<SeatType> SeatType { get; set; }
        public DbSet<Reservation_Seat> Reservation_Seat { get; set; }
        public DbSet<User> Users { get; set; }

        protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder)
        {
            configurationBuilder.Properties<DateTime>().HaveColumnType("timestamp without time zone").HaveConversion<UnspecifiedDateTimeConverter>();
            configurationBuilder.Properties<DateTime?>().HaveColumnType("timestamp without time zone").HaveConversion<UnspecifiedDateTimeConverter>();
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.AddEntitiesPrimaryKeys();
            modelBuilder.AddEntitiesConstraints();
            modelBuilder.AddManyToManyRelations();
            modelBuilder.AddPostgresDomains();
            modelBuilder.AddPostgresPeriods();
            modelBuilder.Seed();
        }
    }
}
