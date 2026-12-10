using EventFlowAPI.DB.Entities;
using EventFlowAPI.Data.Mongo.Context;
using EventFlowAPI.Data.Mongo.Documents;
using EventFlowAPI.Logic.Query;
using EventFlowAPI.Logic.Repositories.Interfaces.BaseInterfaces;
using EventFlowAPI.Logic.Repositories.Interfaces;
using MongoDB.Bson;
using MongoDB.Driver;

namespace EventFlowAPI.Data.Mongo.Repositories
{
    internal sealed class MongoReservationRepository(MongoContext context) : MongoRootRepository<Reservation, ReservationDocument>(context), IReservationRepository
    {
        protected override IMongoCollection<ReservationDocument> Collection => Context.Reservations;

        protected override IReadOnlyDictionary<int, Reservation> Tracked => Context.TrackedReservations;

        private static SortDefinition<ReservationDocument> ById => Sort.Ascending(document => document.Id);

        private static FilterDefinition<ReservationDocument> Active => Filter.Eq(document => document.IsDeleted, false) & Filter.Gt(document => document.EndDate, DateTime.Now);

        protected override Reservation Materialize(ReservationDocument document)
        {
            return Context.Materialize(document);
        }

        public async Task<IReadOnlyList<Reservation>> GetPageAsync(ReservationQuery query, string? userId = null)
        {
            var filter = userId == null ? Filter.Empty : Filter.Eq(document => document.UserId, UserIds.ToDocumentId(userId));
            var reservations = await FindAsync(filter, ById);
            return reservations.AsQueryable()
                               .ByQuery(query)
                               .GetPage(query.PageNumber, query.PageSize)
                               .ToList();
        }

        public async Task<IReadOnlyList<Reservation>> GetByGuidAsync(Guid reservationGuid)
        {
            return await FindAsync(Filter.Eq(document => document.Guid, reservationGuid), ById);
        }

        public async Task<IReadOnlyList<Reservation>> GetOtherFestivalReservationsAsync(int excludedReservationId, string userId, int festivalId)
        {
            var filter = Filter.Ne(document => document.Id, excludedReservationId) &
                         Filter.Eq(document => document.UserId, UserIds.ToDocumentId(userId)) &
                         Filter.Eq(document => document.FestivalId, festivalId);
            return await FindAsync(filter, ById);
        }

        public async Task<IReadOnlyList<Reservation>> GetActiveForEventAsync(int eventId)
        {
            return await FindAsync(Active & Filter.Eq(document => document.EventId, eventId), ById);
        }

        public async Task<IReadOnlyList<Reservation>> GetActiveForFestivalAsync(int festivalId)
        {
            return await FindAsync(Active & Filter.Eq(document => document.FestivalId, festivalId), ById);
        }

        public async Task<IReadOnlyList<Reservation>> GetFinishedForFestivalAsync(int festivalId)
        {
            var filter = Filter.Lt(document => document.EndDate, DateTime.Now) &
                         Filter.Eq(document => document.IsDeleted, false) &
                         Filter.Eq(document => document.FestivalId, festivalId);
            return await FindAsync(filter, ById);
        }

        public async Task<IReadOnlyList<Reservation>> GetActiveInHallsAsync(IEnumerable<int> hallIds)
        {
            var idList = hallIds.Distinct().ToList();
            var eventIds = await GetEventIdsAsync(Builders<EventDocument>.Filter.In(document => document.Hall.HallId, idList));
            if (eventIds.Count == 0)
            {
                return [];
            }

            return await FindAsync(Active & Filter.In(document => document.EventId, eventIds), ById);
        }

        public async Task<IReadOnlyList<Reservation>> GetActiveForDefaultHallAsync(int? defaultHallId)
        {
            if (defaultHallId == null)
            {
                return [];
            }

            var eventIds = await GetEventIdsAsync(Builders<EventDocument>.Filter.Eq(document => document.Hall.DefaultHallId, defaultHallId.Value));
            if (eventIds.Count == 0)
            {
                return [];
            }

            return await FindAsync(Active & Filter.In(document => document.EventId, eventIds), ById);
        }

        public async Task<IReadOnlyList<Reservation>> GetActiveForEventPassAsync(int eventPassId)
        {
            return await FindAsync(Active & Filter.Eq(document => document.EventPassId, eventPassId), ById);
        }

        public async Task<IReadOnlySet<int>> GetActiveReservedSeatIdsAsync(int eventId)
        {
            var filter = Filter.Eq(document => document.IsDeleted, false) &
                         Filter.Gte(document => document.EndDate, DateTime.Now) &
                         Filter.Eq(document => document.EventId, eventId);
            var field = new StringFieldDefinition<ReservationDocument, int>("seats.seatId");
            var cursor = Context.Session == null
                ? await Collection.DistinctAsync(field, filter)
                : await Collection.DistinctAsync(Context.Session, field, filter);
            return (await cursor.ToListAsync()).ToHashSet();
        }

        public async Task<PaymentSummary> GetPaymentSummaryAsync(DateTime startDate, DateTime endDate)
        {
            var filter = Filter.Gte(document => document.Payment.PaidAt, startDate) &
                         Filter.Lte(document => document.Payment.PaidAt, endDate) &
                         Filter.Eq(document => document.IsDeleted, false) &
                         Filter.Eq(document => document.EventPassId, null);
            var pipeline = new EmptyPipelineDefinition<ReservationDocument>()
                .Match(filter)
                .Group(document => document.Payment.PaymentType, group => new { Type = group.Key, Count = group.Count(), Total = group.Sum(document => document.Payment.Amount) });
            var groups = await Context.AggregateAsync(Collection, pipeline);
            return new PaymentSummary(groups.Sum(group => group.Total), groups.Sum(group => group.Count), groups.ToDictionary(group => group.Type, group => group.Count));
        }

        public async Task<IReadOnlyList<Reservation>> GetMadeInPeriodAsync(DateTime startDate, DateTime endDate)
        {
            var filter = Filter.Gte(document => document.Payment.PaidAt, startDate) &
                         Filter.Lte(document => document.Payment.PaidAt, endDate) &
                         Filter.Eq(document => document.IsDeleted, false);
            return await FindAsync(filter, ById);
        }

        public async Task<int> CountCancelledAsync()
        {
            return await CountAsync(Filter.Eq(document => document.IsDeleted, true));
        }

        public async Task<IReadOnlyDictionary<int, TicketIncome>> GetEventTicketIncomeAsync(IEnumerable<int> eventIds)
        {
            var idList = new BsonArray(eventIds.Distinct());
            var eventMatch = new BsonDocument("_id", new BsonDocument("$in", idList));
            var ticketMatch = new BsonDocument
            {
                { "tickets.isDeleted", new BsonDocument("$ne", true) },
                { "tickets.festivalId", BsonNull.Value }
            };
            var owners = await GetTicketOwnersAsync(eventMatch, ticketMatch, "$_id");
            return await GetTicketIncomeAsync(owners);
        }

        public async Task<IReadOnlyDictionary<int, TicketIncome>> GetFestivalTicketIncomeAsync(IEnumerable<int> festivalIds)
        {
            var idList = new BsonArray(festivalIds.Distinct());
            var eventMatch = new BsonDocument("tickets.festivalId", new BsonDocument("$in", idList));
            var ticketMatch = new BsonDocument
            {
                { "tickets.isDeleted", new BsonDocument("$ne", true) },
                { "tickets.festivalId", new BsonDocument("$in", idList) }
            };
            var owners = await GetTicketOwnersAsync(eventMatch, ticketMatch, "$tickets.festivalId");
            return await GetTicketIncomeAsync(owners);
        }

        private async Task<List<int>> GetEventIdsAsync(FilterDefinition<EventDocument> filter)
        {
            var cursor = Context.Session == null
                ? await Context.Events.DistinctAsync(document => document.Id, filter)
                : await Context.Events.DistinctAsync(Context.Session, document => document.Id, filter);
            return await cursor.ToListAsync();
        }

        private async Task<Dictionary<int, int>> GetTicketOwnersAsync(BsonDocument eventMatch, BsonDocument ticketMatch, string ownerExpression)
        {
            var stages = new[]
            {
                new BsonDocument("$match", eventMatch),
                new BsonDocument("$unwind", "$tickets"),
                new BsonDocument("$match", ticketMatch),
                new BsonDocument("$project", new BsonDocument
                {
                    { "_id", 0 },
                    { "ticketId", "$tickets.ticketId" },
                    { "ownerId", ownerExpression }
                })
            };
            var rows = await Context.AggregateAsync(Context.Events, PipelineDefinition<EventDocument, BsonDocument>.Create(stages));
            return rows.ToDictionary(row => row["ticketId"].ToInt32(), row => row["ownerId"].ToInt32());
        }

        private async Task<IReadOnlyDictionary<int, TicketIncome>> GetTicketIncomeAsync(Dictionary<int, int> ticketOwners)
        {
            if (ticketOwners.Count == 0)
            {
                return new Dictionary<int, TicketIncome>();
            }

            var filter = Filter.In(document => document.Ticket.TicketId, ticketOwners.Keys) &
                         Filter.Eq(document => document.IsDeleted, false) &
                         Filter.Eq(document => document.EventPassId, null);
            var pipeline = new EmptyPipelineDefinition<ReservationDocument>()
                .Match(filter)
                .Group(document => document.Ticket.TicketId, group => new { TicketId = group.Key, Count = group.Count(), Total = group.Sum(document => document.Payment.Amount) });
            var rows = await Context.AggregateAsync(Collection, pipeline);
            return rows.GroupBy(row => ticketOwners[row.TicketId])
                       .ToDictionary(group => group.Key, group => new TicketIncome(group.Sum(row => row.Count), group.Sum(row => row.Total)));
        }
    }
}
