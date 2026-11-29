using EventFlowAPI.DB.Entities;
using EventFlowAPI.DB.Entities.Enums;
using EventFlowAPI.Logic.Query;
using EventFlowAPI.Logic.Repositories.Interfaces.BaseInterfaces;

namespace EventFlowAPI.Logic.Repositories.Interfaces
{
    public interface IPartnerRepository : IEntityRepository<Partner>
    {
        Task<IReadOnlyList<Partner>> GetPageAsync(PartnerQuery query);
        Task<IReadOnlyList<Partner>> GetByKindAsync(PartnerKind kind);
        Task<IReadOnlyList<Partner>> GetActiveByIdsAsync(PartnerKind kind, IEnumerable<int> ids);
        Task<bool> ActiveNameExistsAsync(PartnerKind? kind, string name, int? excludedId = null);
        Task<bool> IsUsedAsync(int id);
        Task<IReadOnlyList<(string Name, int FestivalCount)>> CountFestivalsAsync(PartnerKind kind, IEnumerable<int> festivalIds);
    }
}
