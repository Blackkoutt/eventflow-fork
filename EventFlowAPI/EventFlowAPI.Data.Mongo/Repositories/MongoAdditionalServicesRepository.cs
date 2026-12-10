using EventFlowAPI.DB.Entities;
using EventFlowAPI.Data.Mongo.Context;
using EventFlowAPI.Data.Mongo.Documents;
using EventFlowAPI.Logic.Query;
using EventFlowAPI.Logic.Repositories.Interfaces;
using MongoDB.Driver;

namespace EventFlowAPI.Data.Mongo.Repositories
{
    internal sealed class MongoAdditionalServicesRepository(MongoContext context) : MongoRootRepository<AdditionalServices, AdditionalServicesDocument>(context), IAdditionalServicesRepository
    {
        protected override IMongoCollection<AdditionalServicesDocument> Collection => Context.AdditionalServices;

        protected override IReadOnlyDictionary<int, AdditionalServices> Tracked => Context.TrackedAdditionalServices;

        protected override AdditionalServices Materialize(AdditionalServicesDocument document)
        {
            return Context.Materialize(document);
        }

        public async Task<IReadOnlyList<AdditionalServices>> GetPageAsync(AdditionalServicesQuery query)
        {
            var services = await GetTrackedAsync();
            return services.AsQueryable()
                           .Where(s => !s.IsDeleted)
                           .ByName(query)
                           .ByPrice(query)
                           .SortBy(query.SortBy, query.SortDirection)
                           .GetPage(query.PageNumber, query.PageSize)
                           .ToList();
        }

        public async Task<IReadOnlyList<AdditionalServices>> GetAllAsync()
        {
            return await GetTrackedAsync();
        }

        public async Task<IReadOnlyList<AdditionalServices>> GetActiveByIdsAsync(IEnumerable<int> ids)
        {
            var idList = ids.Distinct().ToList();
            var services = await GetTrackedAsync();
            return services.Where(s => !s.IsDeleted && idList.Contains(s.Id)).ToList();
        }

        public async Task<bool> ActiveNameExistsAsync(string name, int? excludedId = null)
        {
            return await AnyAsync(Filter.And(IdNot(excludedId), Filter.Eq(document => document.IsDeleted, false), NameEquals("name", name)));
        }

        public async Task<bool> IsUsedAsync(int id)
        {
            var filter = Builders<HallRentDocument>.Filter.ElemMatch(document => document.Services, service => service.ServiceId == id);
            return await Context.AnyAsync(Context.HallRents, filter);
        }

        private async Task<List<AdditionalServices>> GetTrackedAsync()
        {
            await Context.EnsureDictionariesAsync();
            return Tracked.Values.Where(entity => !Context.IsDeleted(entity)).OrderBy(entity => entity.Id).ToList();
        }
    }
}
