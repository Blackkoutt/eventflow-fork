using EventFlowAPI.DB.Entities;
using EventFlowAPI.Logic.Query;
using EventFlowAPI.Logic.Repositories.Interfaces.BaseInterfaces;

namespace EventFlowAPI.Logic.Repositories.Interfaces
{
    public interface IEventPassTypeRepository : IEntityRepository<EventPassType>
    {
        Task<IReadOnlyList<EventPassType>> GetPageAsync(EventPassTypeQuery query);
        Task<IReadOnlyList<EventPassType>> GetAllAsync();
        Task<bool> ActiveNameExistsAsync(string name, int? excludedId = null);
        Task<bool> IsUsedAsync(int id);
    }
}
