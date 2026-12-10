using EventFlowAPI.Data.Mongo.Context;
using EventFlowAPI.DB.Entities;
using EventFlowAPI.Logic.Repositories.Interfaces;

namespace EventFlowAPI.Data.Mongo.Repositories
{
    internal sealed class MongoSeatRepository(MongoContext context) : ISeatRepository
    {
        public async Task<IReadOnlyList<Seat>> GetByIdsAsync(IEnumerable<int> ids)
        {
            var seats = await context.FindSeatsAsync(ids);
            return seats.OrderBy(seat => seat.Id).ToList();
        }

        public async Task<bool> ExistsAsync(int id)
        {
            return (await context.FindSeatsAsync([id])).Count > 0;
        }
    }
}
