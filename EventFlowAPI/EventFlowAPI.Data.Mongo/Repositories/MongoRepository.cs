using EventFlowAPI.Data.Mongo.Context;
using EventFlowAPI.Logic.Repositories.Interfaces.BaseInterfaces;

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
}
