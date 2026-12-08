using EventFlowAPI.DB.Entities;

namespace EventFlowAPI.Data.Seed.Seeds
{
    public static class TicketTypeSeed
    {
        public static IReadOnlyList<TicketType> Create()
        {
            return [
                new TicketType
                {
                    Id = 1,
                    Name = "Bilet normalny",

                },
                new TicketType
                {
                    Id = 2,
                    Name = "Bilet ulgowy",
                },
                new TicketType
                {
                    Id = 3,
                    Name = "Bilet rodzinny",
                }
            ];
        }
    }
}
