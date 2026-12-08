using EventFlowAPI.DB.Entities;

namespace EventFlowAPI.Data.Seed.Seeds
{
    public static class HallRent_AdditionalServicesSeed
    {
        public static IReadOnlyList<HallRent_AdditionalServices> Create()
        {
            return [
                new HallRent_AdditionalServices
                {
                    HallRentId = 2,
                    AdditionalServicesId = 1
                },
                new HallRent_AdditionalServices
                {
                    HallRentId = 2,
                    AdditionalServicesId = 2
                }, new HallRent_AdditionalServices
                {
                    HallRentId = 2,
                    AdditionalServicesId = 3
                },
                new HallRent_AdditionalServices
                {
                    HallRentId = 3,
                    AdditionalServicesId = 2
                },
                new HallRent_AdditionalServices
                {
                    HallRentId = 4,
                    AdditionalServicesId = 4
                },
                new HallRent_AdditionalServices
                {
                    HallRentId = 4,
                    AdditionalServicesId = 5
                }
            ];
        }
    }
}
