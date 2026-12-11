using EventFlowAPI.Data.Mongo.Context;
using EventFlowAPI.Data.Mongo.Documents;
using EventFlowAPI.DB.Entities;
using EventFlowAPI.Logic.Repositories.Interfaces;
using MongoDB.Driver;

namespace EventFlowAPI.Data.Mongo.Repositories
{
    internal sealed class MongoTicketRepository(MongoContext context) : MongoRepository<Ticket>(context), ITicketRepository
    {
        public override async Task<Ticket?> GetByIdAsync(int id)
        {
            return (await Context.FindTicketsAsync([id])).FirstOrDefault();
        }

        public override void Delete(Ticket entity)
        {
            entity.Event?.Tickets.Remove(entity);
            Context.Remove(entity);
        }

        public async Task<IReadOnlyList<Ticket>> GetByFestivalAsync(int festivalId)
        {
            var filter = Builders<EventDocument>.Filter.ElemMatch(document => document.Tickets, ticket => ticket.FestivalId == festivalId);
            var tickets = await LoadTicketsAsync(filter);
            return tickets.Where(ticket => ticket.FestivalId == festivalId).ToList();
        }

        public async Task<IReadOnlyList<Ticket>> GetEventTicketsAsync(int eventId)
        {
            var tickets = await LoadTicketsAsync(Builders<EventDocument>.Filter.Eq(document => document.Id, eventId));
            return tickets.Where(ticket => ticket.FestivalId == null && ticket.EventId == eventId).ToList();
        }

        public async Task<IReadOnlySet<int>> GetIdsWithReservationsAsync(IEnumerable<int> ticketIds)
        {
            var idList = ticketIds.Distinct().ToList();
            var filter = Builders<ReservationDocument>.Filter.In(document => document.Ticket.TicketId, idList);
            var cursor = Context.Session == null
                ? await Context.Reservations.DistinctAsync(document => document.Ticket.TicketId, filter)
                : await Context.Reservations.DistinctAsync(Context.Session, document => document.Ticket.TicketId, filter);
            return (await cursor.ToListAsync()).ToHashSet();
        }

        public async Task<IReadOnlyList<Ticket>> GetForEventsOrFestivalsAsync(IEnumerable<int> eventIds, IEnumerable<int> festivalIds)
        {
            var eventIdList = eventIds.Distinct().ToList();
            var festivalIdList = festivalIds.Select(id => (int?)id).Distinct().ToList();
            var filter = Builders<EventDocument>.Filter.Or(
                Builders<EventDocument>.Filter.In(document => document.Id, eventIdList),
                Builders<EventDocument>.Filter.ElemMatch(document => document.Tickets, Builders<TicketDocument>.Filter.In(ticket => ticket.FestivalId, festivalIdList)));
            var tickets = await LoadTicketsAsync(filter);
            return tickets.Where(ticket => (!ticket.IsDeleted && eventIdList.Contains(ticket.EventId)) || festivalIdList.Contains(ticket.FestivalId)).ToList();
        }

        private async Task<IReadOnlyList<Ticket>> LoadTicketsAsync(FilterDefinition<EventDocument> filter)
        {
            var documents = await Context.ReadAsync(Context.Events, filter);
            var events = await Context.LoadAsync(documents, Context.Materialize);
            return events
                .SelectMany(eventEntity => eventEntity.Tickets)
                .Where(ticket => !Context.IsDeleted(ticket))
                .OrderBy(ticket => ticket.Id)
                .ToList();
        }
    }
}
