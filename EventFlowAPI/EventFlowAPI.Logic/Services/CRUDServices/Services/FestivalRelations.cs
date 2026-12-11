using EventFlowAPI.Logic.DTO.RequestDto;

namespace EventFlowAPI.Logic.Services.CRUDServices.Services
{
    internal sealed record FestivalRelations(
        List<int> EventIds,
        List<int> MediaPatronIds,
        List<int> OrganizerIds,
        List<int> SponsorIds,
        ICollection<Event_FestivalTicketRequestDto> FestivalTickets);
}
