using EventFlowAPI.Data.Mongo.Documents;
using EventFlowAPI.DB.Entities;
using MongoDB.Bson;
using MongoDB.Driver;

namespace EventFlowAPI.Data.Mongo.Context
{
    internal sealed partial class MongoContext
    {
        private void CollectFollowUps(PendingWrite write, List<Func<IClientSessionHandle?, Task>> followUps)
        {
            if (write.Document == null)
            {
                CollectCascades(write, followUps);
                return;
            }

            if (write.Previous == null || write.Bson == null)
            {
                return;
            }

            switch (write.Entity)
            {
                case Event eventEntity when Changed(write, "name", "startDate", "endDate") || ChangedPath(write, "hall", "hallNr"):
                    var hallNr = write.Bson["hall"]["hallNr"];
                    followUps.Add(session => UpdateManyAsync(Festivals, session,
                        new BsonDocument("events.eventId", eventEntity.Id),
                        new BsonDocument("$set", new BsonDocument
                        {
                            { "events.$[e].name", write.Bson["name"] },
                            { "events.$[e].startDate", write.Bson["startDate"] },
                            { "events.$[e].endDate", write.Bson["endDate"] }
                        }),
                        new BsonDocument("e.eventId", eventEntity.Id)));
                    followUps.Add(session => UpdateManyAsync(Reservations, session,
                        new BsonDocument("eventId", eventEntity.Id),
                        new BsonDocument("$set", new BsonDocument
                        {
                            { "event.name", write.Bson["name"] },
                            { "event.startDate", write.Bson["startDate"] },
                            { "event.endDate", write.Bson["endDate"] },
                            { "event.hallNr", hallNr }
                        })));
                    break;
                case Partner partner when Changed(write, "name", "kind", "photoName"):
                    followUps.Add(session => UpdateManyAsync(Festivals, session,
                        new BsonDocument("partners.partnerId", partner.Id),
                        new BsonDocument("$set", new BsonDocument
                        {
                            { "partners.$[p].name", write.Bson["name"] },
                            { "partners.$[p].kind", write.Bson["kind"] },
                            { "partners.$[p].photoName", write.Bson["photoName"] }
                        }),
                        new BsonDocument("p.partnerId", partner.Id)));
                    break;
                case EventCategory category when Changed(write, "name", "icon", "color"):
                    followUps.Add(session => UpdateManyAsync(Events, session,
                        new BsonDocument("category.categoryId", category.Id),
                        new BsonDocument("$set", new BsonDocument
                        {
                            { "category.name", write.Bson["name"] },
                            { "category.icon", write.Bson["icon"] },
                            { "category.color", write.Bson["color"] }
                        })));
                    break;
                case HallType hallType when Changed(write, "name"):
                    followUps.Add(session => UpdateManyAsync(Halls, session,
                        new BsonDocument("type.typeId", hallType.Id),
                        new BsonDocument("$set", new BsonDocument("type.name", write.Bson["name"]))));
                    followUps.Add(session => UpdateManyAsync(Events, session,
                        new BsonDocument("hall.type.typeId", hallType.Id),
                        new BsonDocument("$set", new BsonDocument("hall.type.name", write.Bson["name"]))));
                    followUps.Add(session => UpdateManyAsync(HallRents, session,
                        new BsonDocument("hall.type.typeId", hallType.Id),
                        new BsonDocument("$set", new BsonDocument("hall.type.name", write.Bson["name"]))));
                    break;
                case Equipment equipment when Changed(write, "name", "description"):
                    followUps.Add(session => UpdateManyAsync(HallTypes, session,
                        new BsonDocument("equipment.equipmentId", equipment.Id),
                        new BsonDocument("$set", new BsonDocument
                        {
                            { "equipment.$[e].name", write.Bson["name"] },
                            { "equipment.$[e].description", write.Bson["description"] }
                        }),
                        new BsonDocument("e.equipmentId", equipment.Id)));
                    break;
                case SeatType seatType when Changed(write, "name", "seatColor", "additionalPaymentPercentage"):
                    var seatTypeReference = new BsonDocument
                    {
                        { "typeId", seatType.Id },
                        { "name", write.Bson["name"] },
                        { "color", write.Bson["seatColor"] },
                        { "additionalPaymentPercentage", write.Bson["additionalPaymentPercentage"] }
                    };
                    followUps.Add(session => UpdateManyAsync(Halls, session,
                        new BsonDocument("seats.seatType.typeId", seatType.Id),
                        new BsonDocument("$set", new BsonDocument("seats.$[s].seatType", seatTypeReference)),
                        new BsonDocument("s.seatType.typeId", seatType.Id)));
                    followUps.Add(session => UpdateManyAsync(Events, session,
                        new BsonDocument("hall.seats.seatType.typeId", seatType.Id),
                        new BsonDocument("$set", new BsonDocument("hall.seats.$[s].seatType", seatTypeReference)),
                        new BsonDocument("s.seatType.typeId", seatType.Id)));
                    followUps.Add(session => UpdateManyAsync(HallRents, session,
                        new BsonDocument("hall.seats.seatType.typeId", seatType.Id),
                        new BsonDocument("$set", new BsonDocument("hall.seats.$[s].seatType", seatTypeReference)),
                        new BsonDocument("s.seatType.typeId", seatType.Id)));
                    break;
                case TicketType ticketType when Changed(write, "name"):
                    followUps.Add(session => UpdateManyAsync(Events, session,
                        new BsonDocument("tickets.typeId", ticketType.Id),
                        new BsonDocument("$set", new BsonDocument("tickets.$[t].typeName", write.Bson["name"])),
                        new BsonDocument("t.typeId", ticketType.Id)));
                    break;
            }
        }

        private void CollectCascades(PendingWrite write, List<Func<IClientSessionHandle?, Task>> followUps)
        {
            if (write.Previous == null)
            {
                return;
            }

            switch (write.Entity)
            {
                case Event eventEntity:
                    followUps.Add(session => UpdateManyAsync(Festivals, session,
                        new BsonDocument("events.eventId", eventEntity.Id),
                        new BsonDocument("$pull", new BsonDocument("events", new BsonDocument("eventId", eventEntity.Id)))));
                    break;
                case Partner partner:
                    followUps.Add(session => UpdateManyAsync(Festivals, session,
                        new BsonDocument("partners.partnerId", partner.Id),
                        new BsonDocument("$pull", new BsonDocument("partners", new BsonDocument("partnerId", partner.Id)))));
                    break;
                case Equipment equipment:
                    followUps.Add(session => UpdateManyAsync(HallTypes, session,
                        new BsonDocument("equipment.equipmentId", equipment.Id),
                        new BsonDocument("$pull", new BsonDocument("equipment", new BsonDocument("equipmentId", equipment.Id)))));
                    break;
                case AdditionalServices service:
                    followUps.Add(session => UpdateManyAsync(HallRents, session,
                        new BsonDocument("services.serviceId", service.Id),
                        new BsonDocument("$pull", new BsonDocument("services", new BsonDocument("serviceId", service.Id)))));
                    break;
                case User user:
                    var userId = new BsonDocument("userId", new BsonBinaryData(UserIds.ToDocumentId(user.Id), GuidRepresentation.Standard));
                    followUps.Add(session => DeleteManyAsync(Reservations, session, userId));
                    followUps.Add(session => DeleteManyAsync(EventPasses, session, userId));
                    followUps.Add(session => DeleteManyAsync(HallRents, session, userId));
                    break;
            }
        }

        private static bool Changed(PendingWrite write, params string[] fields)
        {
            return fields.Any(field => !Equals(write.Previous!.GetValue(field, BsonNull.Value), write.Bson!.GetValue(field, BsonNull.Value)));
        }

        private static bool ChangedPath(PendingWrite write, string parent, string field)
        {
            var previous = write.Previous!.GetValue(parent, new BsonDocument()).AsBsonDocument.GetValue(field, BsonNull.Value);
            var current = write.Bson!.GetValue(parent, new BsonDocument()).AsBsonDocument.GetValue(field, BsonNull.Value);
            return !Equals(previous, current);
        }

        private static Task UpdateManyAsync<TDocument>(IMongoCollection<TDocument> collection, IClientSessionHandle? session, BsonDocument filter, BsonDocument update, BsonDocument? arrayFilter = null)
        {
            var options = new UpdateOptions();
            if (arrayFilter != null)
            {
                options.ArrayFilters = [new BsonDocumentArrayFilterDefinition<BsonDocument>(arrayFilter)];
            }

            return session == null
                ? collection.UpdateManyAsync(filter, update, options)
                : collection.UpdateManyAsync(session, filter, update, options);
        }

        private static Task DeleteManyAsync<TDocument>(IMongoCollection<TDocument> collection, IClientSessionHandle? session, BsonDocument filter)
        {
            return session == null
                ? collection.DeleteManyAsync(filter)
                : collection.DeleteManyAsync(session, filter);
        }

        public async Task<Hall?> FindHallAsync(int hallId)
        {
            await EnsureDictionariesAsync();
            if (TrackedHalls.TryGetValue(hallId, out var tracked))
            {
                return _deleted.Contains(tracked) ? null : tracked;
            }

            var hall = (await ReadAsync(Halls, Builders<HallDocument>.Filter.Eq(document => document.Id, hallId), limit: 1)).FirstOrDefault();
            if (hall != null)
            {
                var entity = Materialize(hall);
                await ResolveAsync();
                return entity;
            }

            var owner = (await ReadAsync(Events, Builders<EventDocument>.Filter.Eq(document => document.Hall.HallId, hallId), limit: 1)).FirstOrDefault();
            if (owner != null)
            {
                Materialize(owner);
                await ResolveAsync();
                return TrackedHalls.GetValueOrDefault(hallId);
            }

            var rent = (await ReadAsync(HallRents, Builders<HallRentDocument>.Filter.Eq(document => document.Hall.HallId, hallId), limit: 1)).FirstOrDefault();
            if (rent != null)
            {
                Materialize(rent);
                await ResolveAsync();
                return TrackedHalls.GetValueOrDefault(hallId);
            }

            return null;
        }

        public async Task<IReadOnlyList<Seat>> FindSeatsAsync(IEnumerable<int> seatIds)
        {
            await EnsureDictionariesAsync();
            var ids = seatIds.Distinct().ToList();
            var missing = ids.Where(id => !TrackedSeats.ContainsKey(id)).ToList();
            if (missing.Count > 0)
            {
                foreach (var document in await ReadAsync(Halls, Builders<HallDocument>.Filter.ElemMatch(document => document.Seats, seat => missing.Contains(seat.SeatId))))
                {
                    Materialize(document);
                }

                foreach (var document in await ReadAsync(Events, Builders<EventDocument>.Filter.ElemMatch(document => document.Hall.Seats, seat => missing.Contains(seat.SeatId))))
                {
                    Materialize(document);
                }

                foreach (var document in await ReadAsync(HallRents, Builders<HallRentDocument>.Filter.ElemMatch(document => document.Hall.Seats, seat => missing.Contains(seat.SeatId))))
                {
                    Materialize(document);
                }

                await ResolveAsync();
            }

            return ids.Where(TrackedSeats.ContainsKey).Select(id => TrackedSeats[id]).Where(seat => !_deleted.Contains(seat)).ToList();
        }

        public async Task<IReadOnlyList<Ticket>> FindTicketsAsync(IEnumerable<int> ticketIds)
        {
            var ids = ticketIds.Distinct().ToList();
            foreach (var id in ids)
            {
                RequireTicket(id);
            }

            await ResolveAsync();
            return ids.Where(TrackedTickets.ContainsKey).Select(id => TrackedTickets[id]).Where(ticket => !_deleted.Contains(ticket)).ToList();
        }
    }
}
