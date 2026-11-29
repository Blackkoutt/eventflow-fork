using EventFlowAPI.DB.Entities;
using EventFlowAPI.Logic.Query;
using EventFlowAPI.Logic.Repositories.Interfaces.BaseInterfaces;

namespace EventFlowAPI.Logic.Repositories.Interfaces
{
    public interface ISeatTypeRepository : IEntityRepository<SeatType>
    {
        Task<IReadOnlyList<SeatType>> GetPageAsync(SeatTypeQuery query);
        Task<IReadOnlyList<SeatType>> GetAllAsync();
        Task<IReadOnlyList<SeatType>> GetByIdsAsync(IEnumerable<int> ids);
        Task<bool> ActiveNameOrColorExistsAsync(string name, string seatColor, int? excludedId = null);
        Task<bool> IsUsedAsync(int id);
    }
}
