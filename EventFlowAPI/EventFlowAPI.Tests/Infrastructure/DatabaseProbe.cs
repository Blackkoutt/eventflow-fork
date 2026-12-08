namespace EventFlowAPI.Tests.Infrastructure
{
    public class DatabaseProbe
    {
        private readonly ApiFactory _factory;

        public DatabaseProbe(ApiFactory factory)
        {
            _factory = factory;
        }

        public Task<Dictionary<string, int>> CountRowsAsync()
        {
            return _factory.Database.CountRowsAsync(_factory.Services);
        }

        public async Task<List<string>> ChangesDuringAsync(Func<Task> action)
        {
            var before = await CountRowsAsync();
            await action();
            var after = await CountRowsAsync();
            var changes = new List<string>();
            foreach (var table in after.Keys.OrderBy(name => name, StringComparer.Ordinal))
            {
                var difference = after[table] - before.GetValueOrDefault(table);
                if (difference != 0)
                {
                    changes.Add($"{table} {difference:+0;-0}");
                }
            }

            return changes;
        }
    }
}
