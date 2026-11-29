using EventFlowAPI.Data.SqlServer.Context;
using EventFlowAPI.DB.Entities;
using EventFlowAPI.Data.SqlServer.Queries;
using EventFlowAPI.Logic.Query.Abstract;
using EventFlowAPI.Logic.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace EventFlowAPI.Data.SqlServer.Repositories
{
    public sealed class UserRepository(APIContext context) : IUserRepository
    {
        public Task<User?> FindByEmailAsync(string email)
        {
            var lowerCaseEmail = email.ToLower();
            return context.Users.FirstOrDefaultAsync(u => u.Email.ToLower() == lowerCaseEmail);
        }

        public Task<User?> GetByIdAsync(string id)
        {
            return context.Users
                          .Include(u => u.Reservations)
                          .Include(u => u.EventPasses)
                          .Include(u => u.HallRents)
                          .FirstOrDefaultAsync(u => u.Id == id);
        }

        public async Task<IReadOnlyList<User>> GetPageAsync(QueryObject query)
        {
            return await context.Users.SortBy(query.SortBy, query.SortDirection)
                                      .GetPage(query.PageNumber, query.PageSize)
                                      .ToListAsync();
        }

        public async Task AddAsync(User user)
        {
            await context.Users.AddAsync(user);
        }

        public void Update(User user)
        {
            context.Users.Update(user);
        }

        public Task<int> CountAsync()
        {
            return context.Users.CountAsync();
        }

        public Task<int> CountRegisteredInPeriodAsync(DateTime startDate, DateTime endDate)
        {
            return context.Users.CountAsync(u => u.RegisteredDate >= startDate && u.RegisteredDate <= endDate);
        }

        public async Task<double?> GetAverageAgeAsync()
        {
            var now = DateTime.Now;
            var averageDays = await context.Users.AverageAsync(u => (double?)EF.Functions.DateDiffDay(u.DateOfBirth, now));
            return averageDays / 365;
        }
    }
}
