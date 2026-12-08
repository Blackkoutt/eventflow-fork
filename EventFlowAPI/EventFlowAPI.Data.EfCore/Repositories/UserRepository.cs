using EventFlowAPI.DB.Entities;
using EventFlowAPI.Data.EfCore.Queries;
using EventFlowAPI.Logic.Query.Abstract;
using EventFlowAPI.Logic.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace EventFlowAPI.Data.EfCore.Repositories
{
    public sealed class UserRepository(DbContext context) : IUserRepository
    {
        public Task<User?> FindByEmailAsync(string email)
        {
            var lowerCaseEmail = email.ToLower();
            return context.Set<User>().FirstOrDefaultAsync(u => u.Email.ToLower() == lowerCaseEmail);
        }

        public Task<User?> GetByIdAsync(string id)
        {
            return context.Set<User>()
                          .Include(u => u.Reservations)
                          .Include(u => u.EventPasses)
                          .Include(u => u.HallRents)
                          .FirstOrDefaultAsync(u => u.Id == id);
        }

        public async Task<IReadOnlyList<User>> GetPageAsync(QueryObject query)
        {
            return await context.Set<User>().SortBy(query.SortBy, query.SortDirection)
                                      .GetPage(query.PageNumber, query.PageSize)
                                      .ToListAsync();
        }

        public async Task AddAsync(User user)
        {
            await context.Set<User>().AddAsync(user);
        }

        public void Update(User user)
        {
            context.Set<User>().Update(user);
        }

        public Task<int> CountAsync()
        {
            return context.Set<User>().CountAsync();
        }

        public Task<int> CountRegisteredInPeriodAsync(DateTime startDate, DateTime endDate)
        {
            return context.Set<User>().CountAsync(u => u.RegisteredDate >= startDate && u.RegisteredDate <= endDate);
        }

        public async Task<double?> GetAverageAgeAsync()
        {
            var today = DateTime.Now.Date;
            var birthDates = await context.Set<User>().Select(u => u.DateOfBirth).ToListAsync();
            if (birthDates.Count == 0)
            {
                return null;
            }

            return birthDates.Average(date => (today - date.Date).TotalDays) / 365;
        }
    }
}
