using EventFlowAPI.DB.Entities;
using EventFlowAPI.Data.Mongo.Context;
using EventFlowAPI.Data.Mongo.Documents;
using EventFlowAPI.Logic.Query;
using EventFlowAPI.Logic.Repositories.Interfaces;
using MongoDB.Driver;

namespace EventFlowAPI.Data.Mongo.Repositories
{
    internal sealed class MongoEventCategoryRepository(MongoContext context) : MongoRootRepository<EventCategory, EventCategoryDocument>(context), IEventCategoryRepository
    {
        protected override IMongoCollection<EventCategoryDocument> Collection => Context.EventCategories;

        protected override IReadOnlyDictionary<int, EventCategory> Tracked => Context.TrackedEventCategories;

        protected override EventCategory Materialize(EventCategoryDocument document)
        {
            return Context.Materialize(document);
        }

        public async Task<IReadOnlyList<EventCategory>> GetPageAsync(EventCategoryQuery query)
        {
            var categories = await GetTrackedAsync();
            return categories.AsQueryable()
                             .Where(ec => !ec.IsDeleted)
                             .ByName(query)
                             .SortBy(query.SortBy, query.SortDirection)
                             .GetPage(query.PageNumber, query.PageSize)
                             .ToList();
        }

        public async Task<bool> ActiveNameExistsAsync(string name, int? excludedId = null)
        {
            return await AnyAsync(Filter.And(IdNot(excludedId), Filter.Eq(document => document.IsDeleted, false), NameEquals("name", name)));
        }

        public async Task<bool> IsUsedAsync(int id)
        {
            var filter = Builders<EventDocument>.Filter.Eq(document => document.Category.CategoryId, id);
            return await Context.AnyAsync(Context.Events, filter);
        }

        private async Task<List<EventCategory>> GetTrackedAsync()
        {
            await Context.EnsureDictionariesAsync();
            return Tracked.Values.Where(entity => !Context.IsDeleted(entity)).OrderBy(entity => entity.Id).ToList();
        }
    }
}
