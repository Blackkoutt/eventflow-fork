using EventFlowAPI.DB.Entities;
using EventFlowAPI.Data.Mongo.Context;
using EventFlowAPI.Data.Mongo.Documents;
using EventFlowAPI.Logic.Enums;
using EventFlowAPI.Logic.Query;
using EventFlowAPI.Logic.Repositories.Interfaces;
using MongoDB.Driver;

namespace EventFlowAPI.Data.Mongo.Repositories
{
    internal sealed class MongoFestivalRepository(MongoContext context) : MongoRootRepository<Festival, FestivalDocument>(context), IFestivalRepository
    {
        protected override IMongoCollection<FestivalDocument> Collection => Context.Festivals;

        protected override IReadOnlyDictionary<int, Festival> Tracked => Context.TrackedFestivals;

        private static SortDefinition<FestivalDocument> ById => Sort.Ascending(document => document.Id);

        protected override Festival Materialize(FestivalDocument document)
        {
            return Context.Materialize(document);
        }

        public override async Task<Festival?> GetByIdAsync(int id)
        {
            var festival = await base.GetByIdAsync(id);
            if (festival != null)
            {
                await LoadDetailsAsync([festival]);
            }

            return festival;
        }

        public async Task<IReadOnlyList<Festival>> GetPageAsync(FestivalQuery query)
        {
            var festivals = await FindAsync(PageFilter(query), ById);
            await LoadDetailsAsync(festivals);
            return festivals.AsQueryable().ByQuery(query).GetPage(query.PageNumber, query.PageSize).ToList();
        }

        public async Task<IReadOnlyList<Festival>> GetActiveWithAnyEventAsync(IEnumerable<int> eventIds)
        {
            var idList = eventIds.Distinct().ToList();
            var filter = Filter.Eq(document => document.IsDeleted, false) &
                         Filter.Gt(document => document.EndDate, DateTime.Now) &
                         Filter.In("events.eventId", idList);
            var festivals = await FindAsync(filter, ById);
            return await LoadDetailsAsync(festivals);
        }

        public async Task<bool> ActiveNameExistsAsync(string name, int? excludedId = null)
        {
            var filter = IdNot(excludedId) &
                         Filter.Eq(document => document.IsDeleted, false) &
                         Filter.Gte(document => document.EndDate, DateTime.Now) &
                         NameEquals("name", name);
            return await AnyAsync(filter);
        }

        public async Task<IReadOnlyList<Festival>> GetTakingPlaceInPeriodAsync(DateTime startDate, DateTime endDate)
        {
            var filter = Filter.Gt(document => document.EndDate, startDate) &
                         Filter.Lt(document => document.StartDate, endDate) &
                         Filter.Eq(document => document.IsDeleted, false);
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

        private static FilterDefinition<FestivalDocument> PageFilter(FestivalQuery query)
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

            if (query.ToDate != null)
            {
                filter &= Filter.Lte(document => document.StartDate, query.ToDate.Value);
            }

            return filter;
        }

        private async Task<IReadOnlyList<Festival>> LoadDetailsAsync(IReadOnlyList<Festival> festivals)
        {
            if (festivals.Count == 0)
            {
                return festivals;
            }

            var ids = festivals.Select(festival => (int?)festival.Id).Distinct().ToList();
            var filter = Builders<EventDocument>.Filter.ElemMatch(document => document.Tickets, Builders<TicketDocument>.Filter.In(ticket => ticket.FestivalId, ids));
            var documents = await Context.ReadAsync(Context.Events, filter);
            await Context.LoadAsync(documents, Context.Materialize);

            foreach (var festival in festivals)
            {
                var ordered = festival.Events.OrderBy(eventEntity => eventEntity.Id).ToList();
                if (!ordered.SequenceEqual(festival.Events))
                {
                    festival.Events = ordered;
                }
            }

            return festivals;
        }
    }
}
