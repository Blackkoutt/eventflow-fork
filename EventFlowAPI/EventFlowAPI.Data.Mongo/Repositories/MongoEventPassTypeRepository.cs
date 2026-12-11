using EventFlowAPI.DB.Entities;
using EventFlowAPI.Data.Mongo.Context;
using EventFlowAPI.Data.Mongo.Documents;
using EventFlowAPI.Logic.Query;
using EventFlowAPI.Logic.Repositories.Interfaces;
using MongoDB.Driver;

namespace EventFlowAPI.Data.Mongo.Repositories
{
    internal sealed class MongoEventPassTypeRepository(MongoContext context) : MongoRootRepository<EventPassType, EventPassTypeDocument>(context), IEventPassTypeRepository
    {
        protected override IMongoCollection<EventPassTypeDocument> Collection => Context.EventPassTypes;

        protected override IReadOnlyDictionary<int, EventPassType> Tracked => Context.TrackedEventPassTypes;

        protected override EventPassType Materialize(EventPassTypeDocument document)
        {
            return Context.Materialize(document);
        }

        public async Task<IReadOnlyList<EventPassType>> GetPageAsync(EventPassTypeQuery query)
        {
            var passTypes = await GetTrackedAsync();
            return passTypes.AsQueryable()
                            .Where(ept => !ept.IsDeleted)
                            .ByName(query)
                            .ByPrice(query)
                            .SortBy(query.SortBy, query.SortDirection)
                            .GetPage(query.PageNumber, query.PageSize)
                            .ToList();
        }

        public async Task<IReadOnlyList<EventPassType>> GetAllAsync()
        {
            return await GetTrackedAsync();
        }

        public async Task<bool> ActiveNameExistsAsync(string name, int? excludedId = null)
        {
            return await AnyAsync(Filter.And(IdNot(excludedId), Filter.Eq(document => document.IsDeleted, false), NameEquals("name", name)));
        }

        public async Task<bool> IsUsedAsync(int id)
        {
            var filter = Builders<EventPassDocument>.Filter.Eq(document => document.PassType.TypeId, id);
            return await Context.AnyAsync(Context.EventPasses, filter);
        }

        private async Task<List<EventPassType>> GetTrackedAsync()
        {
            await Context.EnsureDictionariesAsync();
            return Tracked.Values.Where(entity => !Context.IsDeleted(entity)).OrderBy(entity => entity.Id).ToList();
        }
    }
}
