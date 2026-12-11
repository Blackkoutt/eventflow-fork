using EventFlowAPI.DB.Entities;
using EventFlowAPI.Data.Mongo.Context;
using EventFlowAPI.Data.Mongo.Documents;
using SortDirection = EventFlowAPI.Logic.Enums.SortDirection;
using EventFlowAPI.Logic.Query;
using EventFlowAPI.Logic.Repositories.Interfaces;
using MongoDB.Driver;

namespace EventFlowAPI.Data.Mongo.Repositories
{
    internal sealed class MongoFAQRepository(MongoContext context) : MongoRootRepository<FAQ, FaqDocument>(context), IFAQRepository
    {
        private static readonly Dictionary<string, string> SortFields = new(StringComparer.OrdinalIgnoreCase)
        {
            [nameof(FAQ.Id)] = "_id",
            [nameof(FAQ.Question)] = "question",
            [nameof(FAQ.Answer)] = "answer"
        };

        private static readonly Collation SortCollation = new("pl", strength: CollationStrength.Secondary);

        protected override IMongoCollection<FaqDocument> Collection => Context.Faq;

        protected override IReadOnlyDictionary<int, FAQ> Tracked => Context.TrackedFaqs;

        protected override FAQ Materialize(FaqDocument document)
        {
            return Context.Materialize(document);
        }

        public async Task<IReadOnlyList<FAQ>> GetPageAsync(FAQQuery query)
        {
            var options = new FindOptions { Collation = SortCollation };
            var find = Context.Session == null
                ? Collection.Find(Filter.Empty, options)
                : Collection.Find(Context.Session, Filter.Empty, options);
            find = find.Sort(BuildSort(query.SortBy, query.SortDirection));
            if (query.PageNumber != null && query.PageSize != null)
            {
                var skip = (query.PageNumber.Value - 1) * query.PageSize.Value;
                ArgumentOutOfRangeException.ThrowIfNegative(skip, nameof(query.PageNumber));
                if (query.PageSize.Value <= 0)
                {
                    return [];
                }

                find = find.Skip(skip).Limit(query.PageSize.Value);
            }

            var documents = await find.ToListAsync();
            var entities = await Context.LoadAsync(documents, Materialize);
            return entities.Where(entity => !Context.IsDeleted(entity)).ToList();
        }

        public async Task<bool> QuestionExistsAsync(string question, int? excludedId = null)
        {
            return await AnyAsync(Filter.And(IdNot(excludedId), NameEquals("question", question)));
        }

        private static SortDefinition<FaqDocument> BuildSort(string? sortBy, SortDirection sortDirection)
        {
            if (string.IsNullOrEmpty(sortBy) || !SortFields.TryGetValue(sortBy, out var field))
            {
                return Sort.Ascending("_id");
            }

            var primary = sortDirection == SortDirection.DESC ? Sort.Descending(field) : Sort.Ascending(field);
            return field == "_id" ? primary : Sort.Combine(primary, Sort.Ascending("_id"));
        }
    }
}
