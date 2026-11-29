using EventFlowAPI.DB.Entities;
using EventFlowAPI.Logic.Query;
using EventFlowAPI.Logic.Repositories.Interfaces.BaseInterfaces;

namespace EventFlowAPI.Logic.Repositories.Interfaces
{
    public interface IHallTypeRepository : IEntityRepository<HallType>
    {
        Task<IReadOnlyList<HallType>> GetPageAsync(HallTypeQuery query);
        Task<bool> ActiveNameExistsAsync(string name, int? excludedId = null);
        Task<bool> IsUsedAsync(int id);
    }
}
