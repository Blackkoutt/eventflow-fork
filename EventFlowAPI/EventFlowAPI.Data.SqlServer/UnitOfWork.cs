using EventFlowAPI.Data.SqlServer.Context;
using EventFlowAPI.Data.SqlServer.Repositories;
using EventFlowAPI.Logic.Repositories.Interfaces;
using EventFlowAPI.Logic.UnitOfWork;

namespace EventFlowAPI.Data.SqlServer
{
    public class UnitOfWork : IDisposable, IUnitOfWork
    {
        private readonly APIContext _context;
        public UnitOfWork(APIContext context)
        {
            _context = context;

            _additionalServices = new AdditionalServicesRepository(_context);
            _equipments = new EquipmentRepository(_context);
            _eventCategories = new EventCategoryRepository(_context);
            _eventPasses = new EventPassRepository(_context);
            _eventPassTypes = new EventPassTypeRepository(_context);
            _events = new EventRepository(_context);
            _tickets = new TicketRepository(_context);
            _festivals = new FestivalRepository(_context);
            _hallRents = new HallRentRepository(_context);
            _halls = new HallRepository(_context);
            _hallTypes = new HallTypeRepository(_context);
            _reservations = new ReservationRepository(_context);
            _seats = new SeatRepository(_context);
            _seatTypes = new SeatTypeRepository(_context);
            _ticketTypes = new TicketTypeRepository(_context);
            _users = new UserRepository(_context);
            _news = new NewsRepository(_context);
            _partners = new PartnerRepository(_context);
            _faqs = new FAQRepository(_context);
        }

        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }

        public void Dispose()
        {
            _context.Dispose();
            GC.SuppressFinalize(this);
        }

        public async Task<IUnitOfWorkTransaction> BeginTransactionAsync(CancellationToken cancellationToken = default)
        {
            var transaction = await _context.Database.BeginTransactionAsync(cancellationToken);
            return new SqlServerTransaction(transaction);
        }

        public IUserRepository Users { get { return _users; } }
        public IAdditionalServicesRepository AdditionalServices { get { return _additionalServices; } }
        public IEquipmentRepository Equipments { get { return _equipments; } }
        public IEventCategoryRepository EventCategories { get { return _eventCategories; } }
        public IEventPassTypeRepository EventPassTypes { get { return _eventPassTypes; } }
        public IHallTypeRepository HallTypes { get { return _hallTypes; } }
        public ISeatTypeRepository SeatTypes { get { return _seatTypes; } }
        public ITicketTypeRepository TicketTypes { get { return _ticketTypes; } }
        public IPartnerRepository Partners { get { return _partners; } }
        public INewsRepository News { get { return _news; } }
        public IFAQRepository FAQs { get { return _faqs; } }
        public IHallRepository Halls { get { return _halls; } }
        public ISeatRepository Seats { get { return _seats; } }
        public IEventRepository Events { get { return _events; } }
        public IFestivalRepository Festivals { get { return _festivals; } }
        public ITicketRepository Tickets { get { return _tickets; } }
        public IReservationRepository Reservations { get { return _reservations; } }
        public IEventPassRepository EventPasses { get { return _eventPasses; } }
        public IHallRentRepository HallRents { get { return _hallRents; } }

        private readonly IAdditionalServicesRepository _additionalServices;
        private readonly IEquipmentRepository _equipments;
        private readonly IEventCategoryRepository _eventCategories;
        private readonly IEventPassRepository _eventPasses;
        private readonly IEventPassTypeRepository _eventPassTypes;
        private readonly IEventRepository _events;
        private readonly ITicketRepository _tickets;
        private readonly IFestivalRepository _festivals;
        private readonly IHallRentRepository _hallRents;
        private readonly IHallRepository _halls;
        private readonly IHallTypeRepository _hallTypes;
        private readonly IReservationRepository _reservations;
        private readonly ISeatRepository _seats;
        private readonly ISeatTypeRepository _seatTypes;
        private readonly ITicketTypeRepository _ticketTypes;
        private readonly IUserRepository _users;
        private readonly INewsRepository _news;
        private readonly IPartnerRepository _partners;
        private readonly IFAQRepository _faqs;
    }
}
