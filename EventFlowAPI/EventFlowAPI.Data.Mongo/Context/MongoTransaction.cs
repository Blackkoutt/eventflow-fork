using EventFlowAPI.Logic.UnitOfWork;
using MongoDB.Driver;

namespace EventFlowAPI.Data.Mongo.Context
{
    internal sealed class MongoTransaction(MongoContext context, IClientSessionHandle session) : IUnitOfWorkTransaction
    {
        private bool _completed;

        public async Task CommitAsync(CancellationToken cancellationToken = default)
        {
            await session.CommitTransactionAsync(cancellationToken);
            _completed = true;
            context.EndTransaction(session);
        }

        public async Task RollbackAsync(CancellationToken cancellationToken = default)
        {
            if (session.IsInTransaction)
            {
                await session.AbortTransactionAsync(cancellationToken);
            }

            _completed = true;
            context.EndTransaction(session);
        }

        public async ValueTask DisposeAsync()
        {
            if (!_completed && session.IsInTransaction)
            {
                await session.AbortTransactionAsync();
            }

            context.EndTransaction(session);
            session.Dispose();
        }
    }
}
