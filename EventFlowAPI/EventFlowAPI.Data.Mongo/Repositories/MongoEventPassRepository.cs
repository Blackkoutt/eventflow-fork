using EventFlowAPI.DB.Entities;
using EventFlowAPI.Data.Mongo.Context;
using EventFlowAPI.Data.Mongo.Documents;
using EventFlowAPI.Logic.Query;
using EventFlowAPI.Logic.Repositories.Interfaces.BaseInterfaces;
using EventFlowAPI.Logic.Repositories.Interfaces;
using MongoDB.Driver;

namespace EventFlowAPI.Data.Mongo.Repositories
{
    internal sealed class MongoEventPassRepository(MongoContext context) : MongoRootRepository<EventPass, EventPassDocument>(context), IEventPassRepository
    {
        protected override IMongoCollection<EventPassDocument> Collection => Context.EventPasses;

        protected override IReadOnlyDictionary<int, EventPass> Tracked => Context.TrackedEventPasses;

        private static SortDefinition<EventPassDocument> ById => Sort.Ascending(document => document.Id);

        protected override EventPass Materialize(EventPassDocument document)
        {
            return Context.Materialize(document);
        }

        public async Task<IReadOnlyList<EventPass>> GetPageAsync(EventPassQuery query, string? userId = null)
        {
            var filter = userId == null ? Filter.Empty : Filter.Eq(document => document.UserId, UserIds.ToDocumentId(userId));
            var passes = await FindAsync(filter, ById);
            return passes.AsQueryable()
                         .ByQuery(query)
                         .GetPage(query.PageNumber, query.PageSize)
                         .ToList();
        }

        public async Task<EventPass?> GetActiveForUserAsync(string userId)
        {
            var filter = Filter.Eq(document => document.UserId, UserIds.ToDocumentId(userId)) &
                         Filter.Eq(document => document.IsDeleted, false) &
                         Filter.Gt(document => document.EndDate, DateTime.Now);
            return (await FindAsync(filter, ById)).FirstOrDefault();
        }

        public async Task<PaymentSummary> GetPaymentSummaryAsync(DateTime startDate, DateTime endDate)
        {
            var filter = Filter.Eq(document => document.IsDeleted, false) &
                         Filter.Or(
                             Filter.Gte(document => document.StartDate, startDate) & Filter.Lte(document => document.StartDate, endDate),
                             Filter.Gte(document => document.RenewalDate, startDate) & Filter.Lte(document => document.RenewalDate, endDate));
            var pipeline = new EmptyPipelineDefinition<EventPassDocument>()
                .Match(filter)
                .Group(document => document.Payment.PaymentType, group => new { Type = group.Key, Count = group.Count(), Total = group.Sum(document => document.Payment.Amount) });
            var groups = await Context.AggregateAsync(Collection, pipeline);
            return new PaymentSummary(groups.Sum(group => group.Total), groups.Sum(group => group.Count), groups.ToDictionary(group => group.Type, group => group.Count));
        }

        public async Task<IReadOnlyList<EventPass>> GetBoughtInPeriodAsync(DateTime startDate, DateTime endDate)
        {
            var filter = Filter.Gte(document => document.StartDate, startDate) &
                         Filter.Lte(document => document.StartDate, endDate) &
                         Filter.Eq(document => document.IsDeleted, false) &
                         Filter.Or(
                             Filter.Eq(document => document.RenewalDate, null),
                             Filter.Eq(document => document.RenewalDate, DateTime.MinValue));
            return await FindAsync(filter, ById);
        }

        public async Task<IReadOnlyList<EventPass>> GetRenewedInPeriodAsync(DateTime startDate, DateTime endDate)
        {
            var filter = Filter.Gte(document => document.RenewalDate, startDate) &
                         Filter.Lte(document => document.RenewalDate, endDate) &
                         Filter.Eq(document => document.IsDeleted, false);
            return await FindAsync(filter, ById);
        }

        public async Task<int> CountCancelledInPeriodAsync(DateTime startDate, DateTime endDate)
        {
            var filter = Filter.Gte(document => document.DeleteDate, startDate) &
                         Filter.Lte(document => document.DeleteDate, endDate) &
                         Filter.Eq(document => document.IsDeleted, true);
            return await CountAsync(filter);
        }
    }
}
