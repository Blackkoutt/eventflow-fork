using EventFlowAPI.DB.Entities;
using EventFlowAPI.Logic.Query;
using EventFlowAPI.Logic.Repositories.Interfaces.BaseInterfaces;

namespace EventFlowAPI.Logic.Repositories.Interfaces
{
    public interface IAdditionalServicesRepository : IEntityRepository<AdditionalServices>
    {
        Task<IReadOnlyList<AdditionalServices>> GetPageAsync(AdditionalServicesQuery query);
        Task<IReadOnlyList<AdditionalServices>> GetAllAsync();
        Task<IReadOnlyList<AdditionalServices>> GetActiveByIdsAsync(IEnumerable<int> ids);
        Task<bool> ActiveNameExistsAsync(string name, int? excludedId = null);
        Task<bool> IsUsedAsync(int id);
    }
}
