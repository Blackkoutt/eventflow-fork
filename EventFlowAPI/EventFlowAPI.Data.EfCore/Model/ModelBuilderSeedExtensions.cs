using EventFlowAPI.Data.Seed;
using EventFlowAPI.DB.Entities;
using Microsoft.EntityFrameworkCore;

namespace EventFlowAPI.Data.EfCore.Model
{
    public static class ModelBuilderSeedExtensions
    {
        public static void Seed(this ModelBuilder modelBuilder)
        {
            var seed = new SeedData();

            modelBuilder.Entity<User>().HasData(seed.Users);
            modelBuilder.Entity<FAQ>().HasData(seed.FAQs);
            modelBuilder.Entity<News>().HasData(seed.News);
            modelBuilder.Entity<Partner>().HasData(seed.Partners);
            modelBuilder.Entity<AdditionalServices>().HasData(seed.AdditionalServices);
            modelBuilder.Entity<Equipment>().HasData(seed.Equipment);
            modelBuilder.Entity<EventCategory>().HasData(seed.EventCategories);
            modelBuilder.Entity<EventPassType>().HasData(seed.EventPassTypes);
            modelBuilder.Entity<HallType>().HasData(seed.HallTypes);
            modelBuilder.Entity<SeatType>().HasData(seed.SeatTypes);
            modelBuilder.Entity<TicketType>().HasData(seed.TicketTypes);
            modelBuilder.Entity<Festival>().HasData(seed.Festivals);
            modelBuilder.Entity<Hall>().HasData(seed.Halls);
            modelBuilder.Entity<HallType_Equipment>().HasData(seed.HallTypeEquipment);
            modelBuilder.Entity<Festival_Partner>().HasData(seed.FestivalPartners);
            modelBuilder.Entity<Event>().HasData(seed.Events);
            modelBuilder.Entity<Seat>().HasData(seed.Seats);
            modelBuilder.Entity<EventPass>().HasData(seed.EventPasses);
            modelBuilder.Entity<HallRent>().HasData(seed.HallRents);
            modelBuilder.Entity<Ticket>().HasData(seed.Tickets);
            modelBuilder.Entity<Festival_Event>().HasData(seed.FestivalEvents);
            modelBuilder.Entity<HallRent_AdditionalServices>().HasData(seed.HallRentAdditionalServices);
            modelBuilder.Entity<Reservation>().HasData(seed.Reservations);
            modelBuilder.Entity<Reservation_Seat>().HasData(seed.ReservationSeats);
        }
    }
}
