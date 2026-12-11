using EventFlowAPI.Data.Mongo.Context;
using EventFlowAPI.Data.Mongo.Documents;
using EventFlowAPI.Data.Seed;
using EventFlowAPI.DB.Entities;
using EventFlowAPI.DB.Entities.Enums;
using EventFlowAPI.Logic.UnitOfWork;
using MongoDB.Bson;
using MongoDB.Driver;

namespace EventFlowAPI.Data.Mongo
{
    internal sealed class MongoDatabaseInitializer(MongoContext context) : IDatabaseInitializer
    {
        public async Task InitializeAsync(CancellationToken cancellationToken = default)
        {
            await CreateCollectionsAsync(cancellationToken);
            await CreateIndexesAsync(cancellationToken);

            if (await context.Users.Find(Builders<UserDocument>.Filter.Empty).AnyAsync(cancellationToken))
            {
                return;
            }

            await SeedAsync();
        }

        private async Task CreateCollectionsAsync(CancellationToken cancellationToken)
        {
            var existing = await (await context.Database.ListCollectionNamesAsync(cancellationToken: cancellationToken)).ToListAsync(cancellationToken);
            foreach (var (name, validator) in Validators())
            {
                if (existing.Contains(name))
                {
                    if (validator != null)
                    {
                        await context.Database.RunCommandAsync<BsonDocument>(new BsonDocument
                        {
                            { "collMod", name },
                            { "validator", validator },
                            { "validationLevel", "strict" }
                        }, cancellationToken: cancellationToken);
                    }

                    continue;
                }

                var options = new CreateCollectionOptions<BsonDocument>();
                if (validator != null)
                {
                    options.Validator = new BsonDocumentFilterDefinition<BsonDocument>(validator);
                    options.ValidationLevel = DocumentValidationLevel.Strict;
                }

                await context.Database.CreateCollectionAsync(name, options, cancellationToken);
            }
        }

        private static IEnumerable<(string Name, BsonDocument? Validator)> Validators()
        {
            var roles = new BsonArray(Enum.GetNames<Roles>());
            var partnerKinds = new BsonArray(Enum.GetNames<PartnerKind>());
            var paymentTypes = new BsonArray(Enum.GetNames<PaymentType>());

            yield return (CollectionNames.Users, Schema(["_id", "email", "passwordHash", "role", "name", "surname", "address"], new BsonDocument
            {
                { "_id", new BsonDocument("bsonType", "binData") },
                { "email", new BsonDocument("bsonType", "string") },
                { "role", new BsonDocument("enum", roles) },
                { "address", new BsonDocument("bsonType", "object") }
            }));
            yield return (CollectionNames.TicketTypes, Schema(["_id", "name"], []));
            yield return (CollectionNames.SeatTypes, Schema(["_id", "name", "seatColor", "additionalPaymentPercentage"], []));
            yield return (CollectionNames.EventPassTypes, Schema(["_id", "name", "price", "validityPeriodInMonths"], []));
            yield return (CollectionNames.EventCategories, Schema(["_id", "name"], []));
            yield return (CollectionNames.AdditionalServices, Schema(["_id", "name", "price"], []));
            yield return (CollectionNames.Equipment, Schema(["_id", "name"], []));
            yield return (CollectionNames.HallTypes, Schema(["_id", "name", "equipment"], new BsonDocument("equipment", new BsonDocument("bsonType", "array"))));
            yield return (CollectionNames.Halls, Schema(["_id", "hallNr", "size", "type", "seats"], new BsonDocument("seats", new BsonDocument("bsonType", "array"))));
            yield return (CollectionNames.Events, Schema(["_id", "guid", "name", "startDate", "endDate", "category", "hall", "tickets"], new BsonDocument
            {
                { "startDate", new BsonDocument("bsonType", "date") },
                { "endDate", new BsonDocument("bsonType", "date") },
                { "hall", new BsonDocument { { "bsonType", "object" }, { "required", new BsonArray { "hallId", "defaultHallId", "seats" } } } },
                { "tickets", new BsonDocument("bsonType", "array") }
            }));
            yield return (CollectionNames.Festivals, Schema(["_id", "guid", "name", "startDate", "endDate", "events", "partners"], new BsonDocument
            {
                { "events", new BsonDocument("bsonType", "array") },
                { "partners", new BsonDocument { { "bsonType", "array" }, { "items", new BsonDocument("properties", new BsonDocument("kind", new BsonDocument("enum", partnerKinds))) } } }
            }));
            yield return (CollectionNames.Partners, Schema(["_id", "name", "kind"], new BsonDocument("kind", new BsonDocument("enum", partnerKinds))));
            yield return (CollectionNames.Reservations, Schema(["_id", "guid", "userId", "eventId", "ticket", "seats", "payment"], new BsonDocument
            {
                { "seats", new BsonDocument("bsonType", "array") },
                { "payment", PaymentSchema(paymentTypes) }
            }));
            yield return (CollectionNames.EventPasses, Schema(["_id", "guid", "userId", "passType", "startDate", "endDate", "payment"], new BsonDocument("payment", PaymentSchema(paymentTypes))));
            yield return (CollectionNames.HallRents, Schema(["_id", "guid", "userId", "startDate", "endDate", "hall", "services", "payment"], new BsonDocument
            {
                { "services", new BsonDocument("bsonType", "array") },
                { "payment", PaymentSchema(paymentTypes) }
            }));
            yield return (CollectionNames.News, Schema(["_id", "title", "publicationDate"], []));
            yield return (CollectionNames.Faq, Schema(["_id", "question", "answer"], []));
            yield return (CollectionNames.Counters, null);
        }

        private static BsonDocument PaymentSchema(BsonArray paymentTypes)
        {
            return new BsonDocument
            {
                { "bsonType", "object" },
                { "required", new BsonArray { "paymentType", "amount", "paidAt" } },
                { "properties", new BsonDocument
                    {
                        { "paymentType", new BsonDocument("enum", paymentTypes) },
                        { "amount", new BsonDocument("bsonType", "decimal") },
                        { "paidAt", new BsonDocument("bsonType", "date") }
                    }
                }
            };
        }

        private static BsonDocument Schema(string[] required, BsonDocument properties)
        {
            return new BsonDocument("$jsonSchema", new BsonDocument
            {
                { "bsonType", "object" },
                { "required", new BsonArray(required) },
                { "properties", properties }
            });
        }

        private async Task DropOutdatedSeatIndexAsync(CancellationToken cancellationToken)
        {
            var indexes = await (await context.Reservations.Indexes.ListAsync(cancellationToken)).ToListAsync(cancellationToken);
            var seatIndex = indexes.FirstOrDefault(index => index["name"] == "seatId_active_unique");
            if (seatIndex != null && (!seatIndex.TryGetValue("partialFilterExpression", out var filter) || !filter.AsBsonDocument.Contains("seats.0")))
            {
                await context.Reservations.Indexes.DropOneAsync("seatId_active_unique", cancellationToken);
            }
        }

        private async Task CreateIndexesAsync(CancellationToken cancellationToken)
        {
            await context.Users.Indexes.CreateOneAsync(new CreateIndexModel<UserDocument>(
                Builders<UserDocument>.IndexKeys.Ascending(document => document.Email),
                new CreateIndexOptions { Unique = true, Name = "email_unique" }), cancellationToken: cancellationToken);

            await DropOutdatedSeatIndexAsync(cancellationToken);
            await context.Reservations.Indexes.CreateManyAsync(
            [
                new CreateIndexModel<ReservationDocument>(Builders<ReservationDocument>.IndexKeys.Ascending(document => document.UserId), new CreateIndexOptions { Name = "userId" }),
                new CreateIndexModel<ReservationDocument>(Builders<ReservationDocument>.IndexKeys.Ascending(document => document.EventId), new CreateIndexOptions { Name = "eventId" }),
                new CreateIndexModel<ReservationDocument>(Builders<ReservationDocument>.IndexKeys.Ascending(document => document.FestivalId), new CreateIndexOptions { Name = "festivalId" }),
                new CreateIndexModel<ReservationDocument>(Builders<ReservationDocument>.IndexKeys.Ascending(document => document.EventPassId), new CreateIndexOptions { Name = "eventPassId" }),
                new CreateIndexModel<ReservationDocument>(Builders<ReservationDocument>.IndexKeys.Ascending(document => document.Ticket.TicketId), new CreateIndexOptions { Name = "ticketId" }),
                new CreateIndexModel<ReservationDocument>(Builders<ReservationDocument>.IndexKeys.Ascending(document => document.Payment.PaidAt), new CreateIndexOptions { Name = "paidAt" }),
                new CreateIndexModel<ReservationDocument>(
                    Builders<ReservationDocument>.IndexKeys.Ascending("seats.seatId"),
                    new CreateIndexOptions<ReservationDocument>
                    {
                        Name = "seatId_active_unique",
                        Unique = true,
                        PartialFilterExpression = Builders<ReservationDocument>.Filter.Eq(document => document.IsDeleted, false) &
                                                  Builders<ReservationDocument>.Filter.Exists("seats.0")
                    })
            ], cancellationToken);

            await context.EventPasses.Indexes.CreateManyAsync(
            [
                new CreateIndexModel<EventPassDocument>(Builders<EventPassDocument>.IndexKeys.Ascending(document => document.UserId), new CreateIndexOptions { Name = "userId" }),
                new CreateIndexModel<EventPassDocument>(Builders<EventPassDocument>.IndexKeys.Ascending(document => document.Payment.PaidAt), new CreateIndexOptions { Name = "paidAt" })
            ], cancellationToken);

            await context.HallRents.Indexes.CreateManyAsync(
            [
                new CreateIndexModel<HallRentDocument>(Builders<HallRentDocument>.IndexKeys.Ascending(document => document.UserId), new CreateIndexOptions { Name = "userId" }),
                new CreateIndexModel<HallRentDocument>(Builders<HallRentDocument>.IndexKeys.Ascending(document => document.Hall.HallId), new CreateIndexOptions { Name = "hallId" }),
                new CreateIndexModel<HallRentDocument>(
                    Builders<HallRentDocument>.IndexKeys.Ascending(document => document.Hall.DefaultHallId).Ascending(document => document.StartDate).Ascending(document => document.EndDate),
                    new CreateIndexOptions { Name = "collisions" })
            ], cancellationToken);

            await context.Events.Indexes.CreateManyAsync(
            [
                new CreateIndexModel<EventDocument>(Builders<EventDocument>.IndexKeys.Ascending(document => document.StartDate).Ascending(document => document.EndDate), new CreateIndexOptions { Name = "schedule" }),
                new CreateIndexModel<EventDocument>(
                    Builders<EventDocument>.IndexKeys.Ascending(document => document.Hall.DefaultHallId).Ascending(document => document.StartDate).Ascending(document => document.EndDate),
                    new CreateIndexOptions { Name = "collisions" }),
                new CreateIndexModel<EventDocument>(Builders<EventDocument>.IndexKeys.Ascending(document => document.Hall.HallId), new CreateIndexOptions { Name = "hallId" }),
                new CreateIndexModel<EventDocument>(Builders<EventDocument>.IndexKeys.Ascending("tickets.festivalId"), new CreateIndexOptions { Name = "ticketFestivalId" }),
                new CreateIndexModel<EventDocument>(Builders<EventDocument>.IndexKeys.Ascending("tickets.ticketId"), new CreateIndexOptions { Name = "ticketId" }),
                new CreateIndexModel<EventDocument>(Builders<EventDocument>.IndexKeys.Ascending("hall.seats.seatId"), new CreateIndexOptions { Name = "seatId" })
            ], cancellationToken);

            await context.Halls.Indexes.CreateOneAsync(new CreateIndexModel<HallDocument>(
                Builders<HallDocument>.IndexKeys.Ascending("seats.seatId"), new CreateIndexOptions { Name = "seatId" }), cancellationToken: cancellationToken);

            await context.Festivals.Indexes.CreateManyAsync(
            [
                new CreateIndexModel<FestivalDocument>(Builders<FestivalDocument>.IndexKeys.Ascending("events.eventId"), new CreateIndexOptions { Name = "eventId" }),
                new CreateIndexModel<FestivalDocument>(Builders<FestivalDocument>.IndexKeys.Ascending("partners.partnerId"), new CreateIndexOptions { Name = "partnerId" })
            ], cancellationToken);
        }

        private async Task SeedAsync()
        {
            var seed = new SeedData();
            var halls = seed.Halls.ToDictionary(hall => hall.Id);
            var seats = seed.Seats.ToDictionary(seat => seat.Id);
            var tickets = seed.Tickets.ToDictionary(ticket => ticket.Id);
            var events = seed.Events.ToDictionary(eventEntity => eventEntity.Id);
            var partners = seed.Partners.ToDictionary(partner => partner.Id);
            var equipment = seed.Equipment.ToDictionary(item => item.Id);
            var services = seed.AdditionalServices.ToDictionary(service => service.Id);

            foreach (var hallType in seed.HallTypes)
            {
                hallType.Equipments = seed.HallTypeEquipment.Where(link => link.HallTypeId == hallType.Id).Select(link => equipment[link.EquipmentId]).ToList();
            }

            foreach (var hall in seed.Halls)
            {
                hall.Seats = seed.Seats.Where(seat => seat.HallId == hall.Id).OrderBy(seat => seat.Id).ToList();
            }

            foreach (var eventEntity in seed.Events)
            {
                eventEntity.Hall = halls[eventEntity.HallId];
                eventEntity.Tickets = seed.Tickets.Where(ticket => ticket.EventId == eventEntity.Id).OrderBy(ticket => ticket.Id).ToList();
            }

            foreach (var festival in seed.Festivals)
            {
                festival.Events = seed.FestivalEvents.Where(link => link.FestivalId == festival.Id).Select(link => events[link.EventId]).ToList();
                festival.Partners = seed.FestivalPartners.Where(link => link.FestivalId == festival.Id).Select(link => partners[link.PartnerId]).ToList();
            }

            foreach (var hallRent in seed.HallRents)
            {
                hallRent.Hall = halls[hallRent.HallId];
                hallRent.AdditionalServices = seed.HallRentAdditionalServices.Where(link => link.HallRentId == hallRent.Id).Select(link => services[link.AdditionalServicesId]).ToList();
            }

            foreach (var reservation in seed.Reservations)
            {
                reservation.Ticket = tickets[reservation.TicketId];
                reservation.Seats = seed.ReservationSeats.Where(link => link.ReservationId == reservation.Id).Select(link => seats[link.SeatId]).ToList();
            }

            var roots = new List<object>();
            roots.AddRange(seed.Users);
            roots.AddRange(seed.FAQs);
            roots.AddRange(seed.News);
            roots.AddRange(seed.Partners);
            roots.AddRange(seed.AdditionalServices);
            roots.AddRange(seed.Equipment);
            roots.AddRange(seed.EventCategories);
            roots.AddRange(seed.EventPassTypes);
            roots.AddRange(seed.HallTypes);
            roots.AddRange(seed.SeatTypes);
            roots.AddRange(seed.TicketTypes);
            roots.AddRange(seed.Festivals);
            roots.AddRange(seed.Halls);
            roots.AddRange(seed.Events);
            roots.AddRange(seed.EventPasses);
            roots.AddRange(seed.HallRents);
            roots.AddRange(seed.Reservations);
            foreach (var root in roots)
            {
                context.Add(root);
            }

            await context.SaveChangesAsync();

            await SetCounterAsync(nameof(TicketType), seed.TicketTypes.Max(entity => entity.Id));
            await SetCounterAsync(nameof(SeatType), seed.SeatTypes.Max(entity => entity.Id));
            await SetCounterAsync(nameof(EventPassType), seed.EventPassTypes.Max(entity => entity.Id));
            await SetCounterAsync(nameof(EventCategory), seed.EventCategories.Max(entity => entity.Id));
            await SetCounterAsync(nameof(AdditionalServices), seed.AdditionalServices.Max(entity => entity.Id));
            await SetCounterAsync(nameof(Equipment), seed.Equipment.Max(entity => entity.Id));
            await SetCounterAsync(nameof(HallType), seed.HallTypes.Max(entity => entity.Id));
            await SetCounterAsync(nameof(Hall), seed.Halls.Max(entity => entity.Id));
            await SetCounterAsync(nameof(Seat), seed.Seats.Max(entity => entity.Id));
            await SetCounterAsync(nameof(Event), seed.Events.Max(entity => entity.Id));
            await SetCounterAsync(nameof(Ticket), seed.Tickets.Max(entity => entity.Id));
            await SetCounterAsync(nameof(Festival), seed.Festivals.Max(entity => entity.Id));
            await SetCounterAsync(nameof(Partner), seed.Partners.Max(entity => entity.Id));
            await SetCounterAsync(nameof(EventPass), seed.EventPasses.Max(entity => entity.Id));
            await SetCounterAsync(nameof(Reservation), seed.Reservations.Max(entity => entity.Id));
            await SetCounterAsync(nameof(HallRent), seed.HallRents.Max(entity => entity.Id));
            await SetCounterAsync(nameof(News), seed.News.Max(entity => entity.Id));
            await SetCounterAsync(nameof(FAQ), seed.FAQs.Max(entity => entity.Id));
        }

        private Task SetCounterAsync(string name, int value)
        {
            return context.Counters.ReplaceOneAsync(
                document => document.Id == name,
                new CounterDocument { Id = name, Seq = value },
                new ReplaceOptions { IsUpsert = true });
        }
    }
}
