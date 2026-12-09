using EventFlowAPI.Tests.Infrastructure;

namespace EventFlowAPI.Tests.Queries
{
    [Collection(ReadOnlyApiCollection.Name)]
    public class DateParameterTests
    {
        private readonly ApiFactory _factory;

        public DateParameterTests(ApiFactory factory)
        {
            _factory = factory;
        }

        [Theory]
        [InlineData("/api/Events?status=Active&fromDate={0}")]
        [InlineData("/api/Festivals?status=Active&fromDate={0}")]
        public async Task Utc_date_filter_returns_the_same_items_as_the_same_clock_time_without_zone(string pathFormat)
        {
            var clockTime = DateTime.Today.AddHours(10);
            var client = _factory.CreateAnonymousClient();

            var withUtcZone = await client.GetJsonAsync(string.Format(pathFormat, $"{clockTime:yyyy-MM-ddTHH:mm:ss}Z"));
            var withoutZone = await client.GetJsonAsync(string.Format(pathFormat, $"{clockTime:yyyy-MM-ddTHH:mm:ss}"));

            var utcIds = withUtcZone.EnumerateArray().Select(item => item.GetProperty("id").GetId()).ToList();
            var localIds = withoutZone.EnumerateArray().Select(item => item.GetProperty("id").GetId()).ToList();
            utcIds.ShouldBe(localIds);
            localIds.ShouldNotBeEmpty();
        }
    }
}
