using EventFlowAPI.DB.Entities;
using EventFlowAPI.Data.Mongo.Context;
using EventFlowAPI.Data.Mongo.Documents;
using SortDirection = EventFlowAPI.Logic.Enums.SortDirection;
using EventFlowAPI.Logic.Query;
using EventFlowAPI.Logic.Repositories.Interfaces;
using MongoDB.Driver;

namespace EventFlowAPI.Data.Mongo.Repositories
{
    internal sealed class MongoNewsRepository(MongoContext context) : MongoRootRepository<News, NewsDocument>(context), INewsRepository
    {
        private static readonly Dictionary<string, string> SortFields = new(StringComparer.OrdinalIgnoreCase)
        {
            [nameof(News.Id)] = "_id",
            [nameof(News.Title)] = "title",
            [nameof(News.NewsGuid)] = "guid",
            [nameof(News.PublicationDate)] = "publicationDate",
            [nameof(News.ShortDescription)] = "shortDescription",
            [nameof(News.LongDescription)] = "longDescription",
            [nameof(News.PhotoName)] = "photoName"
        };

        private static readonly Collation SortCollation = new("pl", strength: CollationStrength.Secondary);

        protected override IMongoCollection<NewsDocument> Collection => Context.News;

        protected override IReadOnlyDictionary<int, News> Tracked => Context.TrackedNews;

        protected override News Materialize(NewsDocument document)
        {
            return Context.Materialize(document);
        }

        public async Task<IReadOnlyList<News>> GetPageAsync(NewsQuery query)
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

        public async Task<bool> TitleExistsAsync(string title, int? excludedId = null)
        {
            return await AnyAsync(Filter.And(IdNot(excludedId), NameEquals("title", title)));
        }

        private static SortDefinition<NewsDocument> BuildSort(string? sortBy, SortDirection sortDirection)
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
