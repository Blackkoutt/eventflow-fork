namespace EventFlowAPI.Logic.UnitOfWork
{
    public interface IDatabaseInitializer
    {
        Task InitializeAsync(CancellationToken cancellationToken = default);
    }
}
