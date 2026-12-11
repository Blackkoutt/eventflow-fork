using EventFlowAPI.DB.Entities;
using EventFlowAPI.Data.Mongo.Context;
using EventFlowAPI.Data.Mongo.Documents;
using EventFlowAPI.Logic.Enums;
using EventFlowAPI.Logic.Query;
using EventFlowAPI.Logic.Repositories.Interfaces;
using MongoDB.Driver;

namespace EventFlowAPI.Data.Mongo.Repositories
{
    internal sealed class MongoEventRepository(MongoContext context) : MongoRootRepository<Event, EventDocument>(context), IEventRepository
    {
        protected override IMongoCollection<EventDocument> Collection => Context.Events;

        protected override IReadOnlyDictionary<int, Event> Tracked => Context.TrackedEvents;

        private static SortDefinition<EventDocument> ById => Sort.Ascending(document => document.Id);

        protected override Event Materialize(EventDocument document)
        {
            return Context.Materialize(document);
        }

        public override async Task<Event?> GetByIdAsync(int id)
        {
            var entity = await base.GetByIdAsync(id);
            if (entity != null)
            {
                await LoadFestivalsAsync([entity]);
            }

            return entity;
        }

        public async Task<IReadOnlyList<Event>> GetPageAsync(EventQuery query)
        {
            var events = await FindAsync(PageFilter(query), ById);
            await LoadFestivalsAsync(events);
            return events.AsQueryable().ByQuery(query).GetPage(query.PageNumber, query.PageSize).ToList();
        }

        public async Task<IReadOnlyList<Event>> GetByIdsAsync(IEnumerable<int> ids)
        {
            var idList = ids.Distinct().ToList();
            var events = await FindAsync(Filter.In(document => document.Id, idList), ById);
            return await LoadFestivalsAsync(events);
        }

        public async Task<IReadOnlyList<Event>> GetActiveByIdsAsync(IEnumerable<int> ids)
        {
            var idList = ids.Distinct().ToList();
            var filter = Active() & Filter.In(document => document.Id, idList);
            var events = await FindAsync(filter, Sort.Ascending(document => document.StartDate).Ascending(document => document.Id));
            return await LoadFestivalsAsync(events);
        }

        public async Task<IReadOnlyList<Event>> GetActiveInHallsAsync(IEnumerable<int> hallIds)
        {
            var idList = hallIds.Distinct().ToList();
            var filter = Active() & Filter.In(document => document.Hall.HallId, idList);
            var events = await FindAsync(filter, ById);
            return await LoadFestivalsAsync(events);
        }

        public async Task<bool> ActiveNameExistsAsync(string name, int? excludedId = null)
        {
            var filter = IdNot(excludedId) &
                         Filter.Eq(document => document.IsDeleted, false) &
                         Filter.Gte(document => document.EndDate, DateTime.Now) &
                         NameEquals("name", name);
            return await AnyAsync(filter);
        }

        public async Task<bool> HasCollisionAsync(int defaultHallId, DateTime startDate, DateTime endDate, int? excludedEventId = null)
        {
            var filter = IdNot(excludedEventId) &
                         Filter.Eq(document => document.IsDeleted, false) &
                         Filter.Gte(document => document.EndDate, DateTime.Now) &
                         Filter.Eq(document => document.Hall.DefaultHallId, defaultHallId) &
                         Overlaps(startDate, endDate);
            return await AnyAsync(filter);
        }

        public async Task<IReadOnlyList<Event>> GetTakingPlaceInPeriodAsync(DateTime startDate, DateTime endDate)
        {
            var filter = Filter.Eq(document => document.IsDeleted, false) & Overlaps(startDate, endDate);
            return await FindAsync(filter, ById);
        }

        public async Task<int> CountAddedInPeriodAsync(DateTime startDate, DateTime endDate)
        {
            var filter = Filter.Gte(document => document.AddDate, startDate) &
                         Filter.Lte(document => document.AddDate, endDate) &
                         Filter.Eq(document => document.IsDeleted, false);
            return await CountAsync(filter);
        }

        public async Task<int> CountCancelledInPeriodAsync(DateTime startDate, DateTime endDate)
        {
            var filter = Filter.Gte(document => document.DeleteDate, startDate) &
                         Filter.Lte(document => document.DeleteDate, endDate) &
                         Filter.Eq(document => document.IsDeleted, true);
            return await CountAsync(filter);
        }

        private static FilterDefinition<EventDocument> Active()
        {
            return Filter.Eq(document => document.IsDeleted, false) & Filter.Gt(document => document.EndDate, DateTime.Now);
        }

        private static FilterDefinition<EventDocument> Overlaps(DateTime startDate, DateTime endDate)
        {
            return Filter.Gt(document => document.EndDate, startDate) & Filter.Lt(document => document.StartDate, endDate);
        }

        private static FilterDefinition<EventDocument> PageFilter(EventQuery query)
        {
            var filter = Filter.Empty;
            if (query.Status == Status.Canceled)
            {
                filter &= Filter.Eq(document => document.IsDeleted, true);
            }

            if (query.Status is Status.Active or Status.Expired)
            {
                filter &= Filter.Eq(document => document.IsDeleted, false);
            }

            if (query.CategoryId != null)
            {
                filter &= Filter.Eq(document => document.Category.CategoryId, query.CategoryId.Value);
            }

            if (query.ToDate != null)
            {
                filter &= Filter.Lte(document => document.StartDate, query.ToDate.Value);
            }

            return filter;
        }

        private async Task<IReadOnlyList<Event>> LoadFestivalsAsync(IReadOnlyList<Event> events)
        {
            if (events.Count == 0)
            {
                return events;
            }

            var ids = events.Select(eventEntity => eventEntity.Id).Distinct().ToList();
            var documents = await Context.ReadAsync(Context.Festivals, Builders<FestivalDocument>.Filter.In("events.eventId", ids));
            await Context.LoadAsync(documents, Context.Materialize);
            return events;
        }
    }
}
