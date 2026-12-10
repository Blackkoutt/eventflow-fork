using EventFlowAPI.DB.Entities;
using EventFlowAPI.Data.Mongo.Context;
using EventFlowAPI.Data.Mongo.Documents;
using EventFlowAPI.Logic.Query;
using EventFlowAPI.Logic.Repositories.Interfaces;
using MongoDB.Driver;

namespace EventFlowAPI.Data.Mongo.Repositories
{
    internal sealed class MongoHallTypeRepository(MongoContext context) : MongoRootRepository<HallType, HallTypeDocument>(context), IHallTypeRepository
    {
        protected override IMongoCollection<HallTypeDocument> Collection => Context.HallTypes;

        protected override IReadOnlyDictionary<int, HallType> Tracked => Context.TrackedHallTypes;

        protected override HallType Materialize(HallTypeDocument document)
        {
            return Context.Materialize(document);
        }

        public async Task<IReadOnlyList<HallType>> GetPageAsync(HallTypeQuery query)
        {
            var hallTypes = await FindAsync(Filter.Eq(document => document.IsDeleted, false), Sort.Ascending(document => document.Id));
            return hallTypes.AsQueryable()
                            .ByName(query)
                            .SortBy(query.SortBy, query.SortDirection)
                            .GetPage(query.PageNumber, query.PageSize)
                            .ToList();
        }

        public async Task<bool> ActiveNameExistsAsync(string name, int? excludedId = null)
        {
            var filter = IdNot(excludedId) & Filter.Eq(document => document.IsDeleted, false) & NameEquals("name", name);
            return await AnyAsync(filter);
        }

        public async Task<bool> IsUsedAsync(int id)
        {
            return await Context.AnyAsync(Context.Halls, Builders<HallDocument>.Filter.Eq(document => document.Type.TypeId, id)) ||
                   await Context.AnyAsync(Context.Events, Builders<EventDocument>.Filter.Eq(document => document.Hall.Type.TypeId, id)) ||
                   await Context.AnyAsync(Context.HallRents, Builders<HallRentDocument>.Filter.Eq(document => document.Hall.Type.TypeId, id));
        }
    }
}
