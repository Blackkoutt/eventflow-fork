using EventFlowAPI.Logic.UnitOfWork;
using Microsoft.EntityFrameworkCore.Storage;

namespace EventFlowAPI.Data.SqlServer
{
    internal sealed class SqlServerTransaction(IDbContextTransaction transaction) : IUnitOfWorkTransaction
    {
        public Task CommitAsync(CancellationToken cancellationToken = default)
        {
            return transaction.CommitAsync(cancellationToken);
        }

        public Task RollbackAsync(CancellationToken cancellationToken = default)
        {
            return transaction.RollbackAsync(cancellationToken);
        }

        public ValueTask DisposeAsync()
        {
            return transaction.DisposeAsync();
        }
    }
}
