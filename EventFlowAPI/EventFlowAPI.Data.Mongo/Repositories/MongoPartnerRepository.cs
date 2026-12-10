using EventFlowAPI.DB.Entities.Enums;
using EventFlowAPI.DB.Entities;
using EventFlowAPI.Data.Mongo.Context;
using EventFlowAPI.Data.Mongo.Documents;
using EventFlowAPI.Logic.Query;
using EventFlowAPI.Logic.Repositories.Interfaces;
using MongoDB.Bson;
using MongoDB.Driver;

namespace EventFlowAPI.Data.Mongo.Repositories
{
    internal sealed class MongoPartnerRepository(MongoContext context) : MongoRootRepository<Partner, PartnerDocument>(context), IPartnerRepository
    {
        protected override IMongoCollection<PartnerDocument> Collection => Context.Partners;

        protected override IReadOnlyDictionary<int, Partner> Tracked => Context.TrackedPartners;

        private static SortDefinition<PartnerDocument> ById => Sort.Ascending(document => document.Id);

        protected override Partner Materialize(PartnerDocument document)
        {
            return Context.Materialize(document);
        }

        public async Task<IReadOnlyList<Partner>> GetPageAsync(PartnerQuery query)
        {
            var filter = Filter.Eq(document => document.IsDeleted, false);
            if (query.Kind != null)
            {
                filter &= Filter.Eq(document => document.Kind, query.Kind.Value);
            }

            var partners = await FindAsync(filter, ById);
            return partners.AsQueryable()
                           .ByName(query)
                           .SortBy(query.SortBy, query.SortDirection)
                           .GetPage(query.PageNumber, query.PageSize)
                           .ToList();
        }

        public async Task<IReadOnlyList<Partner>> GetByKindAsync(PartnerKind kind)
        {
            return await FindAsync(Filter.Eq(document => document.Kind, kind), ById);
        }

        public async Task<IReadOnlyList<Partner>> GetActiveByIdsAsync(PartnerKind kind, IEnumerable<int> ids)
        {
            var idList = ids.Distinct().ToList();
            var filter = Filter.Eq(document => document.IsDeleted, false) &
                         Filter.Eq(document => document.Kind, kind) &
                         Filter.In(document => document.Id, idList);
            return await FindAsync(filter, ById);
        }

        public async Task<bool> ActiveNameExistsAsync(PartnerKind? kind, string name, int? excludedId = null)
        {
            if (kind == null)
            {
                return false;
            }

            var filter = IdNot(excludedId) &
                         Filter.Eq(document => document.Kind, kind.Value) &
                         Filter.Eq(document => document.IsDeleted, false) &
                         NameEquals("name", name);
            return await AnyAsync(filter);
        }

        public async Task<bool> IsUsedAsync(int id)
        {
            return await Context.AnyAsync(Context.Festivals, Builders<FestivalDocument>.Filter.Eq("partners.partnerId", id));
        }

        public async Task<IReadOnlyList<(string Name, int FestivalCount)>> CountFestivalsAsync(PartnerKind kind, IEnumerable<int> festivalIds)
        {
            var idList = festivalIds.Distinct().ToList();
            var stages = new[]
            {
                new BsonDocument("$match", new BsonDocument("_id", new BsonDocument("$in", new BsonArray(idList)))),
                new BsonDocument("$unwind", "$partners"),
                new BsonDocument("$group", new BsonDocument { { "_id", "$partners.partnerId" }, { "count", new BsonDocument("$sum", 1) } })
            };
            var pipeline = PipelineDefinition<FestivalDocument, BsonDocument>.Create(stages);
            var counts = (await Context.AggregateAsync(Context.Festivals, pipeline))
                .ToDictionary(result => result["_id"].ToInt32(), result => result["count"].ToInt32());
            if (counts.Count == 0)
            {
                return [];
            }

            var filter = Filter.Eq(document => document.Kind, kind) & Filter.In(document => document.Id, counts.Keys);
            var partners = await Context.ReadAsync(Collection, filter, ById);
            return partners.Select(partner => (partner.Name, counts[partner.Id])).ToList();
        }
    }
}
