using Microsoft.Extensions.DependencyInjection;
using MongoDB.Bson;
using MongoDB.Driver;

namespace EventFlowAPI.Tests.Infrastructure
{
    public sealed class MongoTestDatabase : TestDatabase
    {
        public const string ProviderName = "MongoDb";

        private readonly string _name = $"eventflowtests_{Guid.NewGuid():N}"[..30];
        private string _serverConnectionString = "";

        public override string Provider => ProviderName;

        public override string ConnectionStringName => "MongoEventFlowDB";

        public override string ConnectionString => WithDatabase(_serverConnectionString, _name);

        public override async Task CreateAsync()
        {
            _serverConnectionString = await TestMongoServer.GetConnectionStringAsync();
        }

        public override async Task DropAsync()
        {
            var client = new MongoClient(_serverConnectionString);
            await client.DropDatabaseAsync(_name);
        }

        public override async Task ShiftSeedDatesAsync(IServiceProvider services, int days)
        {
            var database = services.GetRequiredService<IMongoDatabase>();
            await ShiftAsync(database, "events", days, ["startDate", "endDate"]);
            await ShiftAsync(database, "festivals", days, ["startDate", "endDate"], ("events", ["startDate", "endDate"]));
            await ShiftAsync(database, "eventPasses", days, ["startDate", "endDate"]);
            await ShiftAsync(database, "hallRents", days, ["startDate", "endDate", "payment.paidAt"]);
            await ShiftAsync(database, "reservations", days, ["payment.paidAt", "startDate", "endDate", "event.startDate", "event.endDate"]);
            await ShiftAsync(database, "news", days, ["publicationDate"]);
            await ShiftAsync(database, "users", days, ["registeredDate", "dateOfBirth"]);
        }

        public override async Task<Dictionary<string, int>> CountRowsAsync(IServiceProvider services)
        {
            var database = services.GetRequiredService<IMongoDatabase>();
            var result = new Dictionary<string, int>
            {
                ["User"] = await CountAsync(database, "users"),
                ["FAQ"] = await CountAsync(database, "faq"),
                ["News"] = await CountAsync(database, "news"),
                ["Partner"] = await CountAsync(database, "partners"),
                ["AdditionalServices"] = await CountAsync(database, "additionalServices"),
                ["Equipment"] = await CountAsync(database, "equipment"),
                ["EventCategory"] = await CountAsync(database, "eventCategories"),
                ["EventPassType"] = await CountAsync(database, "eventPassTypes"),
                ["HallType"] = await CountAsync(database, "hallTypes"),
                ["SeatType"] = await CountAsync(database, "seatTypes"),
                ["TicketType"] = await CountAsync(database, "ticketTypes"),
                ["Festival"] = await CountAsync(database, "festivals"),
                ["Event"] = await CountAsync(database, "events"),
                ["EventPass"] = await CountAsync(database, "eventPasses"),
                ["HallRent"] = await CountAsync(database, "hallRents"),
                ["Reservation"] = await CountAsync(database, "reservations"),
                ["Hall"] = await CountAsync(database, "halls") + await CountAsync(database, "events") + await CountAsync(database, "hallRents"),
                ["Seat"] = await SumSizesAsync(database, "halls", "seats") + await SumSizesAsync(database, "events", "hall.seats") + await SumSizesAsync(database, "hallRents", "hall.seats"),
                ["Ticket"] = await SumSizesAsync(database, "events", "tickets"),
                ["HallType_Equipment"] = await SumSizesAsync(database, "hallTypes", "equipment"),
                ["Festival_Event"] = await SumSizesAsync(database, "festivals", "events"),
                ["Festival_Partner"] = await SumSizesAsync(database, "festivals", "partners"),
                ["HallRent_AdditionalServices"] = await SumSizesAsync(database, "hallRents", "services"),
                ["Reservation_Seat"] = await SumSizesAsync(database, "reservations", "seats")
            };
            return result;
        }

        private static string WithDatabase(string connectionString, string database)
        {
            var queryStart = connectionString.IndexOf('?');
            var address = queryStart < 0 ? connectionString : connectionString[..queryStart];
            var query = queryStart < 0 ? "" : connectionString[(queryStart + 1)..];
            var separator = string.IsNullOrEmpty(query) ? "" : "&";
            return $"{address.TrimEnd('/')}/{database}?{query}{separator}authSource=admin";
        }

        private static async Task<int> CountAsync(IMongoDatabase database, string collection)
        {
            return (int)await database.GetCollection<BsonDocument>(collection).CountDocumentsAsync(FilterDefinition<BsonDocument>.Empty);
        }

        private static async Task<int> SumSizesAsync(IMongoDatabase database, string collection, string path)
        {
            var pipeline = new[]
            {
                new BsonDocument("$group", new BsonDocument
                {
                    { "_id", BsonNull.Value },
                    { "total", new BsonDocument("$sum", new BsonDocument("$size", new BsonDocument("$ifNull", new BsonArray { "$" + path, new BsonArray() }))) }
                })
            };
            var result = await database.GetCollection<BsonDocument>(collection).Aggregate<BsonDocument>(pipeline).FirstOrDefaultAsync();
            return result == null ? 0 : result["total"].ToInt32();
        }

        private static Task ShiftAsync(IMongoDatabase database, string collection, int days, string[] fields, (string Array, string[] Fields)? nested = null)
        {
            var set = new BsonDocument();
            foreach (var field in fields)
            {
                set[field] = AddDays("$" + field, days);
            }

            if (nested is { } array)
            {
                var item = new BsonDocument();
                foreach (var field in array.Fields)
                {
                    item[field] = AddDays("$$item." + field, days);
                }

                set[array.Array] = new BsonDocument("$map", new BsonDocument
                {
                    { "input", "$" + array.Array },
                    { "as", "item" },
                    { "in", new BsonDocument("$mergeObjects", new BsonArray { "$$item", item }) }
                });
            }

            var update = new PipelineUpdateDefinition<BsonDocument>(new[] { new BsonDocument("$set", set) });
            return database.GetCollection<BsonDocument>(collection).UpdateManyAsync(FilterDefinition<BsonDocument>.Empty, update);
        }

        private static BsonDocument AddDays(string expression, int days)
        {
            return new BsonDocument("$cond", new BsonArray
            {
                new BsonDocument("$eq", new BsonArray { new BsonDocument("$type", expression), "date" }),
                new BsonDocument("$dateAdd", new BsonDocument { { "startDate", expression }, { "unit", "day" }, { "amount", days } }),
                expression
            });
        }
    }
}
