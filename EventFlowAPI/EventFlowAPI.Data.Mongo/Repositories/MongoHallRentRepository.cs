using EventFlowAPI.DB.Entities;
using EventFlowAPI.Data.Mongo.Context;
using EventFlowAPI.Data.Mongo.Documents;
using EventFlowAPI.Logic.Query;
using EventFlowAPI.Logic.Repositories.Interfaces.BaseInterfaces;
using EventFlowAPI.Logic.Repositories.Interfaces;
using MongoDB.Bson;
using MongoDB.Driver;

namespace EventFlowAPI.Data.Mongo.Repositories
{
    internal sealed class MongoHallRentRepository(MongoContext context) : MongoRootRepository<HallRent, HallRentDocument>(context), IHallRentRepository
    {
        protected override IMongoCollection<HallRentDocument> Collection => Context.HallRents;

        protected override IReadOnlyDictionary<int, HallRent> Tracked => Context.TrackedHallRents;

        private static SortDefinition<HallRentDocument> ById => Sort.Ascending(document => document.Id);

        private static FilterDefinition<HallRentDocument> NotDeleted => Filter.Eq(document => document.IsDeleted, false);

        protected override HallRent Materialize(HallRentDocument document)
        {
            return Context.Materialize(document);
        }

        public async Task<IReadOnlyList<HallRent>> GetPageAsync(HallRentQuery query)
        {
            var hallRents = await FindAsync(Filter.Empty, ById);
            return hallRents.AsQueryable()
                            .ByQuery(query)
                            .GetPage(query.PageNumber, query.PageSize)
                            .ToList();
        }

        public async Task<IReadOnlyList<HallRent>> GetUserPageAsync(HallRentQuery query, string userId)
        {
            var hallRents = await FindAsync(Filter.Eq(document => document.UserId, UserIds.ToDocumentId(userId)), ById);
            return hallRents.AsQueryable()
                            .ByStatus(query.Status)
                            .SortBy(query.SortBy, query.SortDirection)
                            .GetPage(query.PageNumber, query.PageSize)
                            .ToList();
        }

        public async Task<int> CountActiveForUserStartingThisMonthAsync(string userId)
        {
            var now = DateTime.Now;
            var startsThisMonth = new BsonDocument("$expr", new BsonDocument("$eq", new BsonArray { new BsonDocument("$month", "$startDate"), now.Month }));
            var filter = Filter.Eq(document => document.UserId, UserIds.ToDocumentId(userId)) &
                         NotDeleted &
                         Filter.Gt(document => document.EndDate, now) &
                         new BsonDocumentFilterDefinition<HallRentDocument>(startsThisMonth);
            return await CountAsync(filter);
        }

        public async Task<IReadOnlyList<HallRent>> GetActiveForDefaultHallAsync(int? defaultHallId)
        {
            if (defaultHallId == null)
            {
                return [];
            }

            var filter = NotDeleted &
                         Filter.Gt(document => document.EndDate, DateTime.Now) &
                         Filter.Eq(document => document.Hall.DefaultHallId, defaultHallId.Value);
            return await FindAsync(filter, ById);
        }

        public async Task<IReadOnlyList<HallRent>> GetStartingAfterInHallsAsync(IEnumerable<int> hallIds, DateTime after)
        {
            var idList = hallIds.Distinct().ToList();
            var filter = NotDeleted &
                         Filter.Gt(document => document.StartDate, after) &
                         Filter.In(document => document.Hall.HallId, idList);
            return await FindAsync(filter, ById);
        }

        public async Task<bool> HasCollisionAsync(int defaultHallId, DateTime startDate, DateTime endDate, int? excludedHallRentId = null)
        {
            var filter = IdNot(excludedHallRentId) &
                         NotDeleted &
                         Filter.Gte(document => document.EndDate, DateTime.Now) &
                         Filter.Eq(document => document.Hall.DefaultHallId, defaultHallId) &
                         Overlaps(startDate, endDate);
            return await AnyAsync(filter);
        }

        public async Task<PaymentSummary> GetPaymentSummaryAsync(DateTime startDate, DateTime endDate)
        {
            var filter = Filter.Gte(document => document.Payment.PaidAt, startDate) &
                         Filter.Lte(document => document.Payment.PaidAt, endDate) &
                         NotDeleted;
            var pipeline = new EmptyPipelineDefinition<HallRentDocument>()
                .Match(filter)
                .Group(document => document.Payment.PaymentType, group => new { Type = group.Key, Count = group.Count(), Total = group.Sum(document => document.Payment.Amount) });
            var groups = await Context.AggregateAsync(Collection, pipeline);
            return new PaymentSummary(groups.Sum(group => group.Total), groups.Sum(group => group.Count), groups.ToDictionary(group => group.Type, group => group.Count));
        }

        public async Task<IReadOnlyList<HallRent>> GetTakingPlaceInPeriodAsync(DateTime startDate, DateTime endDate)
        {
            return await FindAsync(NotDeleted & Overlaps(startDate, endDate), ById);
        }

        public async Task<int> CountCancelledInPeriodAsync(DateTime startDate, DateTime endDate)
        {
            var filter = Filter.Gte(document => document.DeleteDate, startDate) &
                         Filter.Lte(document => document.DeleteDate, endDate) &
                         Filter.Eq(document => document.IsDeleted, true);
            return await CountAsync(filter);
        }

        private static FilterDefinition<HallRentDocument> Overlaps(DateTime startDate, DateTime endDate)
        {
            return Filter.Gt(document => document.EndDate, startDate) & Filter.Lt(document => document.StartDate, endDate);
        }
    }
}
