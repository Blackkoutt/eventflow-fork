using EventFlowAPI.Logic.Repositories.Interfaces;

namespace EventFlowAPI.Logic.UnitOfWork
{
    /// <summary>
    /// Gives access to every repository of one database and saves their changes together.
    /// Each database (relational, object-relational, NoSQL) has its own implementation.
    /// </summary>
    public interface IUnitOfWork
    {
        IUserRepository Users { get; }

        IAdditionalServicesRepository AdditionalServices { get; }
        IEquipmentRepository Equipments { get; }
        IEventCategoryRepository EventCategories { get; }
        IEventPassTypeRepository EventPassTypes { get; }
        IHallTypeRepository HallTypes { get; }
        ISeatTypeRepository SeatTypes { get; }
        ITicketTypeRepository TicketTypes { get; }
        IPartnerRepository Partners { get; }
        INewsRepository News { get; }
        IFAQRepository FAQs { get; }
        IHallRepository Halls { get; }
        ISeatRepository Seats { get; }
        IEventRepository Events { get; }
        IFestivalRepository Festivals { get; }
        ITicketRepository Tickets { get; }
        IReservationRepository Reservations { get; }
        IEventPassRepository EventPasses { get; }
        IHallRentRepository HallRents { get; }

        Task SaveChangesAsync();

        /// <summary>
        /// Starts a transaction for changes that span several records or collections
        /// (a SQL transaction for the relational databases, a session for MongoDB).
        /// </summary>
        Task<IUnitOfWorkTransaction> BeginTransactionAsync(CancellationToken cancellationToken = default);
    }
}
