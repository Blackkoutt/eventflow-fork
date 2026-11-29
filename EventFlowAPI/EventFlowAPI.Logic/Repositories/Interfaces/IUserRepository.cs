using EventFlowAPI.DB.Entities;
using EventFlowAPI.Logic.Query.Abstract;
using EventFlowAPI.Logic.Repositories.Interfaces.BaseInterfaces;

namespace EventFlowAPI.Logic.Repositories.Interfaces
{
    /// <summary>Users have text ids (GUIDs), so this repository does not use IEntityRepository.</summary>
    public interface IUserRepository : IRepository
    {
        Task<User?> FindByEmailAsync(string email);
        /// <summary>User with their reservations, event passes and hall rents.</summary>
        Task<User?> GetByIdAsync(string id);
        Task<IReadOnlyList<User>> GetPageAsync(QueryObject query);
        Task AddAsync(User user);
        void Update(User user);

        // Statistics
        Task<int> CountAsync();
        Task<int> CountRegisteredInPeriodAsync(DateTime startDate, DateTime endDate);
        /// <summary>Average age of all users in years, or null when there are no users.</summary>
        Task<double?> GetAverageAgeAsync();
    }
}
