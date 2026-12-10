using EventFlowAPI.DB.Entities;
using EventFlowAPI.Data.Mongo.Context;
using EventFlowAPI.Data.Mongo.Documents;
using EventFlowAPI.Logic.Query;
using EventFlowAPI.Logic.Repositories.Interfaces;
using MongoDB.Driver;

namespace EventFlowAPI.Data.Mongo.Repositories
{
    internal sealed class MongoTicketTypeRepository(MongoContext context) : MongoRootRepository<TicketType, TicketTypeDocument>(context), ITicketTypeRepository
    {
        protected override IMongoCollection<TicketTypeDocument> Collection => Context.TicketTypes;

        protected override IReadOnlyDictionary<int, TicketType> Tracked => Context.TrackedTicketTypes;

        protected override TicketType Materialize(TicketTypeDocument document)
        {
            return Context.Materialize(document);
        }

        public async Task<IReadOnlyList<TicketType>> GetPageAsync(TicketTypeQuery query)
        {
            var ticketTypes = await GetTrackedAsync();
            return ticketTypes.AsQueryable()
                              .Where(tt => !tt.IsDeleted)
                              .ByName(query)
                              .SortBy(query.SortBy, query.SortDirection)
                              .GetPage(query.PageNumber, query.PageSize)
                              .ToList();
        }

        public async Task<IReadOnlyList<TicketType>> GetActiveAsync()
        {
            var ticketTypes = await GetTrackedAsync();
            return ticketTypes.Where(tt => !tt.IsDeleted).ToList();
        }

        public async Task<bool> ActiveNameExistsAsync(string name, int? excludedId = null)
        {
            return await AnyAsync(Filter.And(IdNot(excludedId), Filter.Eq(document => document.IsDeleted, false), NameEquals("name", name)));
        }

        public async Task<bool> IsUsedAsync(int id)
        {
            var filter = Builders<EventDocument>.Filter.ElemMatch(document => document.Tickets, ticket => ticket.TypeId == id);
            return await Context.AnyAsync(Context.Events, filter);
        }

        private async Task<List<TicketType>> GetTrackedAsync()
        {
            await Context.EnsureDictionariesAsync();
            return Tracked.Values.Where(entity => !Context.IsDeleted(entity)).OrderBy(entity => entity.Id).ToList();
        }
    }
}
