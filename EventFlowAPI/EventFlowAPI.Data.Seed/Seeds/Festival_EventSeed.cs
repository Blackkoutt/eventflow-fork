using EventFlowAPI.DB.Entities;

namespace EventFlowAPI.Data.Seed.Seeds
{
    public static class Festival_EventSeed
    {
        public static IReadOnlyList<Festival_Event> Create()
        {
            return [
                new Festival_Event
                {
                    FestivalId = 1,
                    EventId = 1
                },
                new Festival_Event
                {
                    FestivalId = 1,
                    EventId = 5
                },
                new Festival_Event
                {
                    FestivalId = 2,
                    EventId = 2
                },
                new Festival_Event
                {
                    FestivalId = 2,
                    EventId = 6
                },
                new Festival_Event
                {
                    FestivalId = 3,
                    EventId = 4
                },
                new Festival_Event
                {
                    FestivalId = 3,
                    EventId = 7
                }
            ];
        }
    }
}
