using EventFlowAPI.Data.Mongo.Context;
using EventFlowAPI.Logic.Repositories.Interfaces.BaseInterfaces;
using MongoDB.Driver;

namespace EventFlowAPI.Data.Mongo.Repositories
{
    internal abstract class MongoRepository<TEntity>(MongoContext context) : IEntityRepository<TEntity> where TEntity : class
    {
        protected MongoContext Context { get; } = context;

        public abstract Task<TEntity?> GetByIdAsync(int id);

        public virtual Task AddAsync(TEntity entity)
        {
            Context.Add(entity);
            return Task.CompletedTask;
        }

        public virtual void Update(TEntity entity)
        {
            Context.Update(entity);
        }

        public virtual void Delete(TEntity entity)
        {
            Context.Remove(entity);
        }
    }

    internal abstract class MongoRootRepository<TEntity, TDocument>(MongoContext context) : MongoRepository<TEntity>(context) where TEntity : class
    {
        protected abstract IMongoCollection<TDocument> Collection { get; }

        protected abstract IReadOnlyDictionary<int, TEntity> Tracked { get; }

        protected abstract TEntity Materialize(TDocument document);

        protected static FilterDefinitionBuilder<TDocument> Filter => Builders<TDocument>.Filter;

        protected static SortDefinitionBuilder<TDocument> Sort => Builders<TDocument>.Sort;

        public override async Task<TEntity?> GetByIdAsync(int id)
        {
            if (Tracked.TryGetValue(id, out var tracked))
            {
                return Context.IsDeleted(tracked) ? null : tracked;
            }

            var documents = await Context.ReadAsync(Collection, Filter.Eq("_id", id), limit: 1);
            return (await Context.LoadAsync(documents, Materialize)).FirstOrDefault();
        }

        protected async Task<IReadOnlyList<TEntity>> FindAsync(FilterDefinition<TDocument> filter, SortDefinition<TDocument>? sort = null, int? skip = null, int? limit = null)
        {
            var documents = await Context.ReadAsync(Collection, filter, sort, skip, limit);
            var entities = await Context.LoadAsync(documents, Materialize);
            return entities.Where(entity => !Context.IsDeleted(entity)).ToList();
        }

        protected async Task<bool> AnyAsync(FilterDefinition<TDocument> filter)
        {
            return await Context.AnyAsync(Collection, filter);
        }

        protected async Task<int> CountAsync(FilterDefinition<TDocument> filter)
        {
            return (int)await Context.CountAsync(Collection, filter);
        }

        protected static FilterDefinition<TDocument> NameEquals(string field, string value)
        {
            return Builders<TDocument>.Filter.Regex(field, new MongoDB.Bson.BsonRegularExpression($"^{System.Text.RegularExpressions.Regex.Escape(value)}$", "i"));
        }

        protected static FilterDefinition<TDocument> IdNot(int? excludedId)
        {
            return excludedId == null ? Builders<TDocument>.Filter.Empty : Builders<TDocument>.Filter.Ne("_id", excludedId.Value);
        }
    }
}
