using EventFlowAPI.DB.Entities;
using EventFlowAPI.Data.Mongo.Context;
using EventFlowAPI.Data.Mongo.Documents;
using EventFlowAPI.Logic.Query;
using EventFlowAPI.Logic.Repositories.Interfaces;
using MongoDB.Driver;

namespace EventFlowAPI.Data.Mongo.Repositories
{
    internal sealed class MongoSeatTypeRepository(MongoContext context) : MongoRootRepository<SeatType, SeatTypeDocument>(context), ISeatTypeRepository
    {
        protected override IMongoCollection<SeatTypeDocument> Collection => Context.SeatTypes;

        protected override IReadOnlyDictionary<int, SeatType> Tracked => Context.TrackedSeatTypes;

        protected override SeatType Materialize(SeatTypeDocument document)
        {
            return Context.Materialize(document);
        }

        public async Task<IReadOnlyList<SeatType>> GetPageAsync(SeatTypeQuery query)
        {
            var seatTypes = await GetTrackedAsync();
            return seatTypes.AsQueryable()
                            .Where(st => !st.IsDeleted)
                            .ByName(query)
                            .SortBy(query.SortBy, query.SortDirection)
                            .GetPage(query.PageNumber, query.PageSize)
                            .ToList();
        }

        public async Task<IReadOnlyList<SeatType>> GetAllAsync()
        {
            return await GetTrackedAsync();
        }

        public async Task<IReadOnlyList<SeatType>> GetByIdsAsync(IEnumerable<int> ids)
        {
            var idList = ids.Distinct().ToList();
            var seatTypes = await GetTrackedAsync();
            return seatTypes.Where(st => idList.Contains(st.Id)).ToList();
        }

        public async Task<bool> ActiveNameOrColorExistsAsync(string name, string seatColor, int? excludedId = null)
        {
            var nameOrColor = Filter.Or(
                NameEquals("name", name),
                Filter.Eq(document => document.SeatColor, seatColor));
            return await AnyAsync(Filter.And(IdNot(excludedId), Filter.Eq(document => document.IsDeleted, false), nameOrColor));
        }

        public async Task<bool> IsUsedAsync(int id)
        {
            var seatFilter = Builders<SeatDocument>.Filter.Eq(seat => seat.SeatType.TypeId, id);
            if (await Context.AnyAsync(Context.Halls, Builders<HallDocument>.Filter.ElemMatch(document => document.Seats, seatFilter)))
            {
                return true;
            }

            if (await Context.AnyAsync(Context.Events, Builders<EventDocument>.Filter.ElemMatch(document => document.Hall.Seats, seatFilter)))
            {
                return true;
            }

            return await Context.AnyAsync(Context.HallRents, Builders<HallRentDocument>.Filter.ElemMatch(document => document.Hall.Seats, seatFilter));
        }

        private async Task<List<SeatType>> GetTrackedAsync()
        {
            await Context.EnsureDictionariesAsync();
            return Tracked.Values.Where(entity => !Context.IsDeleted(entity)).OrderBy(entity => entity.Id).ToList();
        }
    }
}
