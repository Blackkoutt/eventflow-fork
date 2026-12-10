using EventFlowAPI.Data.Mongo.Documents;
using EventFlowAPI.DB.Entities;
using MongoDB.Bson;
using MongoDB.Driver;

namespace EventFlowAPI.Data.Mongo.Context
{
    internal sealed partial class MongoContext
    {
        private readonly Dictionary<object, BsonDocument> _snapshots = new(ReferenceEqualityComparer.Instance);
        private readonly Dictionary<object, object> _documents = new(ReferenceEqualityComparer.Instance);
        private readonly HashSet<object> _added = new(ReferenceEqualityComparer.Instance);
        private readonly HashSet<object> _deleted = new(ReferenceEqualityComparer.Instance);
        private readonly Dictionary<(object Entity, string Key), object?> _originalKeys = [];
        private bool _dictionariesLoaded;

        public MongoContext(IMongoDatabase database)
        {
            Database = database;
            Users = database.GetCollection<UserDocument>(CollectionNames.Users);
            TicketTypes = database.GetCollection<TicketTypeDocument>(CollectionNames.TicketTypes);
            SeatTypes = database.GetCollection<SeatTypeDocument>(CollectionNames.SeatTypes);
            EventPassTypes = database.GetCollection<EventPassTypeDocument>(CollectionNames.EventPassTypes);
            EventCategories = database.GetCollection<EventCategoryDocument>(CollectionNames.EventCategories);
            AdditionalServices = database.GetCollection<AdditionalServicesDocument>(CollectionNames.AdditionalServices);
            Equipment = database.GetCollection<EquipmentDocument>(CollectionNames.Equipment);
            HallTypes = database.GetCollection<HallTypeDocument>(CollectionNames.HallTypes);
            Halls = database.GetCollection<HallDocument>(CollectionNames.Halls);
            Events = database.GetCollection<EventDocument>(CollectionNames.Events);
            Festivals = database.GetCollection<FestivalDocument>(CollectionNames.Festivals);
            Partners = database.GetCollection<PartnerDocument>(CollectionNames.Partners);
            Reservations = database.GetCollection<ReservationDocument>(CollectionNames.Reservations);
            EventPasses = database.GetCollection<EventPassDocument>(CollectionNames.EventPasses);
            HallRents = database.GetCollection<HallRentDocument>(CollectionNames.HallRents);
            News = database.GetCollection<NewsDocument>(CollectionNames.News);
            Faq = database.GetCollection<FaqDocument>(CollectionNames.Faq);
            Counters = database.GetCollection<CounterDocument>(CollectionNames.Counters);
        }

        public IMongoDatabase Database { get; }

        public IClientSessionHandle? Session { get; private set; }

        public IMongoCollection<UserDocument> Users { get; }
        public IMongoCollection<TicketTypeDocument> TicketTypes { get; }
        public IMongoCollection<SeatTypeDocument> SeatTypes { get; }
        public IMongoCollection<EventPassTypeDocument> EventPassTypes { get; }
        public IMongoCollection<EventCategoryDocument> EventCategories { get; }
        public IMongoCollection<AdditionalServicesDocument> AdditionalServices { get; }
        public IMongoCollection<EquipmentDocument> Equipment { get; }
        public IMongoCollection<HallTypeDocument> HallTypes { get; }
        public IMongoCollection<HallDocument> Halls { get; }
        public IMongoCollection<EventDocument> Events { get; }
        public IMongoCollection<FestivalDocument> Festivals { get; }
        public IMongoCollection<PartnerDocument> Partners { get; }
        public IMongoCollection<ReservationDocument> Reservations { get; }
        public IMongoCollection<EventPassDocument> EventPasses { get; }
        public IMongoCollection<HallRentDocument> HallRents { get; }
        public IMongoCollection<NewsDocument> News { get; }
        public IMongoCollection<FaqDocument> Faq { get; }
        public IMongoCollection<CounterDocument> Counters { get; }

        public Dictionary<string, User> TrackedUsers { get; } = [];
        public Dictionary<int, TicketType> TrackedTicketTypes { get; } = [];
        public Dictionary<int, SeatType> TrackedSeatTypes { get; } = [];
        public Dictionary<int, EventPassType> TrackedEventPassTypes { get; } = [];
        public Dictionary<int, EventCategory> TrackedEventCategories { get; } = [];
        public Dictionary<int, AdditionalServices> TrackedAdditionalServices { get; } = [];
        public Dictionary<int, Equipment> TrackedEquipment { get; } = [];
        public Dictionary<int, HallType> TrackedHallTypes { get; } = [];
        public Dictionary<int, Hall> TrackedHalls { get; } = [];
        public Dictionary<int, Seat> TrackedSeats { get; } = [];
        public Dictionary<int, Ticket> TrackedTickets { get; } = [];
        public Dictionary<int, Event> TrackedEvents { get; } = [];
        public Dictionary<int, Festival> TrackedFestivals { get; } = [];
        public Dictionary<int, Partner> TrackedPartners { get; } = [];
        public Dictionary<int, Reservation> TrackedReservations { get; } = [];
        public Dictionary<int, EventPass> TrackedEventPasses { get; } = [];
        public Dictionary<int, HallRent> TrackedHallRents { get; } = [];
        public Dictionary<int, News> TrackedNews { get; } = [];
        public Dictionary<int, FAQ> TrackedFaqs { get; } = [];

        public bool IsDeleted(object entity)
        {
            return _deleted.Contains(entity);
        }

        public async Task<IUnitOfWorkSession> BeginTransactionAsync(CancellationToken cancellationToken)
        {
            if (Session != null)
            {
                throw new InvalidOperationException("A MongoDB transaction is already in progress.");
            }

            var session = await Database.Client.StartSessionAsync(cancellationToken: cancellationToken);
            session.StartTransaction();
            Session = session;
            return new UnitOfWorkSession(this, session);
        }

        internal void EndTransaction(IClientSessionHandle session)
        {
            if (ReferenceEquals(Session, session))
            {
                Session = null;
            }
        }

        public void Add(object entity)
        {
            _deleted.Remove(entity);
            _added.Add(entity);
            LinkNew(entity);
        }

        public void Update(object entity)
        {
            _deleted.Remove(entity);
            if (!_snapshots.ContainsKey(entity))
            {
                _added.Add(entity);
            }
        }

        public void Remove(object entity)
        {
            if (_added.Remove(entity) && !_snapshots.ContainsKey(entity))
            {
                Untrack(entity);
                return;
            }

            _deleted.Add(entity);
        }

        public void Detach(Hall hall)
        {
            TrackedHalls.Remove(hall.Id);
            foreach (var seat in hall.Seats)
            {
                TrackedSeats.Remove(seat.Id);
            }

            _snapshots.Remove(hall);
            _documents.Remove(hall);
            _added.Remove(hall);
            _deleted.Remove(hall);
        }

        public async Task<int> NextIdAsync(string counter, int count = 1)
        {
            var update = Builders<CounterDocument>.Update.Inc(document => document.Seq, count);
            var options = new FindOneAndUpdateOptions<CounterDocument> { IsUpsert = true, ReturnDocument = ReturnDocument.After };
            var result = await Counters.FindOneAndUpdateAsync(document => document.Id == counter, update, options);
            return result.Seq - count + 1;
        }

        private void Untrack(object entity)
        {
            _added.Remove(entity);
            _deleted.Remove(entity);
            _snapshots.Remove(entity);
            _documents.Remove(entity);
        }
    }

    internal interface IUnitOfWorkSession : IAsyncDisposable
    {
        Task CommitAsync(CancellationToken cancellationToken);

        Task RollbackAsync(CancellationToken cancellationToken);
    }

    internal sealed class UnitOfWorkSession(MongoContext context, IClientSessionHandle session) : IUnitOfWorkSession
    {
        private bool _completed;

        public async Task CommitAsync(CancellationToken cancellationToken)
        {
            await session.CommitTransactionAsync(cancellationToken);
            _completed = true;
            context.EndTransaction(session);
        }

        public async Task RollbackAsync(CancellationToken cancellationToken)
        {
            if (session.IsInTransaction)
            {
                await session.AbortTransactionAsync(cancellationToken);
            }

            _completed = true;
            context.EndTransaction(session);
        }

        public async ValueTask DisposeAsync()
        {
            if (!_completed && session.IsInTransaction)
            {
                await session.AbortTransactionAsync();
            }

            context.EndTransaction(session);
            session.Dispose();
        }
    }

    internal static class CollectionNames
    {
        public const string Users = "users";
        public const string TicketTypes = "ticketTypes";
        public const string SeatTypes = "seatTypes";
        public const string EventPassTypes = "eventPassTypes";
        public const string EventCategories = "eventCategories";
        public const string AdditionalServices = "additionalServices";
        public const string Equipment = "equipment";
        public const string HallTypes = "hallTypes";
        public const string Halls = "halls";
        public const string Events = "events";
        public const string Festivals = "festivals";
        public const string Partners = "partners";
        public const string Reservations = "reservations";
        public const string EventPasses = "eventPasses";
        public const string HallRents = "hallRents";
        public const string News = "news";
        public const string Faq = "faq";
        public const string Counters = "counters";
    }
}
