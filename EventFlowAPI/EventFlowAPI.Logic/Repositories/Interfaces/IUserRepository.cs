using EventFlowAPI.DB.Entities;
using EventFlowAPI.Logic.Query.Abstract;
using EventFlowAPI.Logic.Repositories.Interfaces.BaseInterfaces;

namespace EventFlowAPI.Logic.Repositories.Interfaces
{
    public interface IUserRepository : IRepository
    {
        Task<User?> FindByEmailAsync(string email);
        Task<User?> GetByIdAsync(string id);
        Task<IReadOnlyList<User>> GetPageAsync(QueryObject query);
        Task AddAsync(User user);
        void Update(User user);

        Task<int> CountAsync();
        Task<int> CountRegisteredInPeriodAsync(DateTime startDate, DateTime endDate);
        Task<double?> GetAverageAgeAsync();
    }
}
