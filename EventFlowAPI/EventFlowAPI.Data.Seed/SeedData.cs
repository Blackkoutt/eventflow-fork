using EventFlowAPI.Data.Seed.Seeds;
using EventFlowAPI.DB.Entities;

namespace EventFlowAPI.Data.Seed
{
    public sealed class SeedData
    {
        public static readonly DateTime Today = new(2026, 10, 12);

        public IReadOnlyList<User> Users { get; } = UserSeed.Create(Today);
        public IReadOnlyList<FAQ> FAQs { get; } = FAQSeed.Create();
        public IReadOnlyList<News> News { get; } = NewsSeed.Create(Today);
        public IReadOnlyList<Partner> Partners { get; } = PartnerSeed.Create();
        public IReadOnlyList<AdditionalServices> AdditionalServices { get; } = AdditionalServicesSeed.Create();
        public IReadOnlyList<Equipment> Equipment { get; } = EquipmentSeed.Create();
        public IReadOnlyList<EventCategory> EventCategories { get; } = EventCategorySeed.Create();
        public IReadOnlyList<EventPassType> EventPassTypes { get; } = EventPassTypeSeed.Create();
        public IReadOnlyList<HallType> HallTypes { get; } = HallTypeSeed.Create();
        public IReadOnlyList<SeatType> SeatTypes { get; } = SeatTypeSeed.Create();
        public IReadOnlyList<TicketType> TicketTypes { get; } = TicketTypeSeed.Create();
        public IReadOnlyList<Festival> Festivals { get; } = FestivalSeed.Create(Today);
        public IReadOnlyList<Hall> Halls { get; } = HallSeed.Create();
        public IReadOnlyList<HallType_Equipment> HallTypeEquipment { get; } = HallType_EquipmentSeed.Create();
        public IReadOnlyList<Festival_Partner> FestivalPartners { get; } = Festival_PartnerSeed.Create();
        public IReadOnlyList<Event> Events { get; } = EventSeed.Create(Today);
        public IReadOnlyList<Seat> Seats { get; } = SeatSeed.Create();
        public IReadOnlyList<EventPass> EventPasses { get; } = EventPassSeed.Create(Today);
        public IReadOnlyList<HallRent> HallRents { get; } = HallRentSeed.Create(Today);
        public IReadOnlyList<Ticket> Tickets { get; } = TicketSeed.Create();
        public IReadOnlyList<Festival_Event> FestivalEvents { get; } = Festival_EventSeed.Create();
        public IReadOnlyList<HallRent_AdditionalServices> HallRentAdditionalServices { get; } = HallRent_AdditionalServicesSeed.Create();
        public IReadOnlyList<Reservation> Reservations { get; } = ReservationSeed.Create(Today);
        public IReadOnlyList<Reservation_Seat> ReservationSeats { get; } = Reservation_SeatSeed.Create();
    }
}
