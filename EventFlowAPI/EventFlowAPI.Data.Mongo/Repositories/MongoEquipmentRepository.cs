using EventFlowAPI.DB.Entities;
using EventFlowAPI.Data.Mongo.Context;
using EventFlowAPI.Data.Mongo.Documents;
using EventFlowAPI.Logic.Query;
using EventFlowAPI.Logic.Repositories.Interfaces;
using MongoDB.Driver;

namespace EventFlowAPI.Data.Mongo.Repositories
{
    internal sealed class MongoEquipmentRepository(MongoContext context) : MongoRootRepository<Equipment, EquipmentDocument>(context), IEquipmentRepository
    {
        protected override IMongoCollection<EquipmentDocument> Collection => Context.Equipment;

        protected override IReadOnlyDictionary<int, Equipment> Tracked => Context.TrackedEquipment;

        private static SortDefinition<EquipmentDocument> ById => Sort.Ascending(document => document.Id);

        protected override Equipment Materialize(EquipmentDocument document)
        {
            return Context.Materialize(document);
        }

        public async Task<IReadOnlyList<Equipment>> GetPageAsync(EquipmentQuery query)
        {
            var equipment = await FindAsync(Filter.Empty, ById);
            return equipment.AsQueryable()
                            .ByName(query)
                            .SortBy(query.SortBy, query.SortDirection)
                            .GetPage(query.PageNumber, query.PageSize)
                            .ToList();
        }

        public async Task<IReadOnlyList<Equipment>> GetByIdsAsync(IEnumerable<int> ids)
        {
            var idList = ids.Distinct().ToList();
            return await FindAsync(Filter.In(document => document.Id, idList), ById);
        }

        public async Task<bool> NameExistsAsync(string name, int? excludedId = null)
        {
            return await AnyAsync(IdNot(excludedId) & NameEquals("name", name));
        }
    }
}
