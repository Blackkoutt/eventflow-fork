using EventFlowAPI.DB.Entities;
using EventFlowAPI.Logic.Query;
using EventFlowAPI.Logic.Repositories.Interfaces.BaseInterfaces;

namespace EventFlowAPI.Logic.Repositories.Interfaces
{
    public interface IHallRepository : IEntityRepository<Hall>
    {
        Task<IReadOnlyList<Hall>> GetPageAsync(HallQuery query);
        Task<bool> VisibleHallNrExistsAsync(int hallNr, int? excludedId = null);
        Task<int?> GetDefaultIdAsync(int hallId);
        Task<IReadOnlyList<Hall>> GetCopiesAsync(int defaultHallId, int excludedId);
        Task<Hall> AddCopyAsync(Hall source);
        void DeleteSeats(Hall hall);
    }
}
