using EventFlowAPI.DB.Entities;

namespace EventFlowAPI.Data.Seed.Seeds
{
    public static class EventCategorySeed
    {
        public static IReadOnlyList<EventCategory> Create()
        {
            return [
                new EventCategory
                {
                    Id = 1,
                    Name = "Koncert",
                    Icon = "fa-solid fa-music",
                    Color = "#82CAFC"
                },
                new EventCategory
                {
                    Id = 2,
                    Name = "Film",
                    Icon = "fa-solid fa-film",
                    Color = "#6BD49B"
                },
                new EventCategory
                {
                    Id = 3,
                    Name = "Spektakl",
                    Icon = "fa-solid fa-masks-theater",
                    Color = "#C33EB1"
                },
                new EventCategory
                {
                    Id = 4,
                    Name = "Wystawa",
                    Icon = "fa-solid fa-landmark",
                    Color = "#FC5353"
                }
            ];
        }
    }
}
