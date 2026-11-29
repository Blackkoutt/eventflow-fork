using EventFlowAPI.DB.Entities;
using EventFlowAPI.Logic.Repositories.Interfaces.BaseInterfaces;

namespace EventFlowAPI.Logic.Repositories.Interfaces
{
    public interface ITicketRepository : IEntityRepository<Ticket>
    {
        Task<IReadOnlyList<Ticket>> GetByFestivalAsync(int festivalId);
        Task<IReadOnlyList<Ticket>> GetEventTicketsAsync(int eventId);
        Task<IReadOnlyList<Ticket>> GetForEventsOrFestivalsAsync(IEnumerable<int> eventIds, IEnumerable<int> festivalIds);
        Task<IReadOnlySet<int>> GetIdsWithReservationsAsync(IEnumerable<int> ticketIds);
    }
}
