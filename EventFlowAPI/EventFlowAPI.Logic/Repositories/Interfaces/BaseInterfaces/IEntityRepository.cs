namespace EventFlowAPI.Logic.Repositories.Interfaces.BaseInterfaces
{
    public interface IEntityRepository<T> : IRepository where T : class
    {
        Task<T?> GetByIdAsync(int id);
        Task AddAsync(T entity);
        void Update(T entity);
        void Delete(T entity);
    }
}
