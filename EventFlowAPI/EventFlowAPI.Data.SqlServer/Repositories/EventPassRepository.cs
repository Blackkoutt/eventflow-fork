using EventFlowAPI.Data.SqlServer.Context;
using EventFlowAPI.Data.SqlServer.Repositories.BaseRepositories;
using EventFlowAPI.DB.Entities;
using EventFlowAPI.Data.SqlServer.Queries;
using EventFlowAPI.Logic.Query;
using EventFlowAPI.Logic.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace EventFlowAPI.Data.SqlServer.Repositories
{
    public sealed class EventPassRepository(APIContext context) : EntityRepository<EventPass>(context), IEventPassRepository
    {
        private IQueryable<EventPass> WithDetails => _context.EventPass
                                                        .Include(ep => ep.User)
                                                        .Include(ep => ep.PassType)
                                                        .AsSplitQuery();
        public override Task<EventPass?> GetByIdAsync(int id)
        {
            return WithDetails.FirstOrDefaultAsync(ep => ep.Id == id);
        }

        public async Task<IReadOnlyList<EventPass>> GetPageAsync(EventPassQuery query, string? userId = null)
        {
            var passes = WithDetails.ByQuery(query);
            if (userId != null)
            {
                passes = passes.Where(ep => ep.UserId == userId);
            }
            return await passes.GetPage(query.PageNumber, query.PageSize).ToListAsync();
        }

        public Task<EventPass?> GetActiveForUserAsync(string userId)
        {
            return WithDetails.FirstOrDefaultAsync(ep => ep.UserId == userId && !ep.IsDeleted && ep.EndDate > DateTime.Now);
        }

        public async Task<PaymentSummary> GetPaymentSummaryAsync(DateTime startDate, DateTime endDate)
        {
            var groups = await Table.Where(ep => !ep.IsDeleted &&
                                                 ((ep.StartDate >= startDate && ep.StartDate <= endDate) ||
                                                  (ep.RenewalDate >= startDate && ep.RenewalDate <= endDate)))
                                    .GroupBy(ep => ep.PaymentType)
                                    .Select(g => new { Type = g.Key, Count = g.Count(), Total = g.Sum(ep => ep.PaymentAmount) })
                                    .ToListAsync();
            return new PaymentSummary(groups.Sum(g => g.Total), groups.Sum(g => g.Count), groups.ToDictionary(g => g.Type, g => g.Count));
        }

        public Task<IReadOnlyList<EventPass>> GetBoughtInPeriodAsync(DateTime startDate, DateTime endDate)
        {
            return ToListAsync(Table.Include(ep => ep.PassType)
                                    .Where(ep => ep.StartDate >= startDate && ep.StartDate <= endDate && !ep.IsDeleted &&
                                                 (ep.RenewalDate == null || ep.RenewalDate == DateTime.MinValue)));
        }

        public Task<IReadOnlyList<EventPass>> GetRenewedInPeriodAsync(DateTime startDate, DateTime endDate)
        {
            return ToListAsync(Table.Include(ep => ep.PassType)
                                    .Where(ep => ep.RenewalDate >= startDate && ep.RenewalDate <= endDate && !ep.IsDeleted));
        }

        public Task<int> CountCancelledInPeriodAsync(DateTime startDate, DateTime endDate)
        {
            return Table.CountAsync(ep => ep.DeleteDate >= startDate && ep.DeleteDate <= endDate && ep.IsDeleted);
        }
    }
}
