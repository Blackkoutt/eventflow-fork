using EventFlowAPI.Data.Mongo.Context;
using EventFlowAPI.Data.Mongo.Repositories;
using EventFlowAPI.Logic.Repositories.Interfaces;
using EventFlowAPI.Logic.UnitOfWork;

namespace EventFlowAPI.Data.Mongo
{
    internal sealed class MongoUnitOfWork(MongoContext context) : IUnitOfWork
    {
        public IUserRepository Users { get; } = new MongoUserRepository(context);
        public IAdditionalServicesRepository AdditionalServices { get; } = new MongoAdditionalServicesRepository(context);
        public IEquipmentRepository Equipments { get; } = new MongoEquipmentRepository(context);
        public IEventCategoryRepository EventCategories { get; } = new MongoEventCategoryRepository(context);
        public IEventPassTypeRepository EventPassTypes { get; } = new MongoEventPassTypeRepository(context);
        public IHallTypeRepository HallTypes { get; } = new MongoHallTypeRepository(context);
        public ISeatTypeRepository SeatTypes { get; } = new MongoSeatTypeRepository(context);
        public ITicketTypeRepository TicketTypes { get; } = new MongoTicketTypeRepository(context);
        public IPartnerRepository Partners { get; } = new MongoPartnerRepository(context);
        public INewsRepository News { get; } = new MongoNewsRepository(context);
        public IFAQRepository FAQs { get; } = new MongoFAQRepository(context);
        public IHallRepository Halls { get; } = new MongoHallRepository(context);
        public ISeatRepository Seats { get; } = new MongoSeatRepository(context);
        public IEventRepository Events { get; } = new MongoEventRepository(context);
        public IFestivalRepository Festivals { get; } = new MongoFestivalRepository(context);
        public ITicketRepository Tickets { get; } = new MongoTicketRepository(context);
        public IReservationRepository Reservations { get; } = new MongoReservationRepository(context);
        public IEventPassRepository EventPasses { get; } = new MongoEventPassRepository(context);
        public IHallRentRepository HallRents { get; } = new MongoHallRentRepository(context);

        public Task SaveChangesAsync()
        {
            return context.SaveChangesAsync();
        }

        public async Task<IUnitOfWorkTransaction> BeginTransactionAsync(CancellationToken cancellationToken = default)
        {
            var session = await context.BeginTransactionAsync(cancellationToken);
            return new MongoTransaction(session);
        }
    }

    internal sealed class MongoTransaction(IUnitOfWorkSession session) : IUnitOfWorkTransaction
    {
        public Task CommitAsync(CancellationToken cancellationToken = default)
        {
            return session.CommitAsync(cancellationToken);
        }

        public Task RollbackAsync(CancellationToken cancellationToken = default)
        {
            return session.RollbackAsync(cancellationToken);
        }

        public ValueTask DisposeAsync()
        {
            return session.DisposeAsync();
        }
    }
}
