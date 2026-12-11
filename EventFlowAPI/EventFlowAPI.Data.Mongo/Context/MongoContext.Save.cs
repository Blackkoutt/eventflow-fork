using EventFlowAPI.Data.Mongo.Documents;
using EventFlowAPI.DB.Entities;
using MongoDB.Bson;
using MongoDB.Driver;

namespace EventFlowAPI.Data.Mongo.Context
{
    internal sealed partial class MongoContext
    {
        public async Task SaveChangesAsync()
        {
            await EnsureDictionariesAsync();
            await DiscoverAsync();

            var writes = new List<PendingWrite>();
            CollectWrites(writes);
            if (writes.Count == 0)
            {
                return;
            }

            var followUps = new List<Func<IClientSessionHandle?, Task>>();
            foreach (var write in writes)
            {
                CollectFollowUps(write, followUps);
            }

            await ExecuteAsync(writes, followUps);
            AfterSave(writes);
        }

        private async Task DiscoverAsync()
        {
            var newTickets = new List<Ticket>();
            var newSeats = new List<Seat>();
            var visited = new HashSet<object>(ReferenceEqualityComparer.Instance);

            foreach (var entity in _added.ToList())
            {
                Visit(entity, visited, newTickets, newSeats);
            }

            foreach (var entity in AllTrackedRoots().ToList())
            {
                Visit(entity, visited, newTickets, newSeats);
            }

            foreach (var ticket in newTickets.Where(ticket => ticket.Event == null && !TrackedEvents.ContainsKey(ticket.EventId)))
            {
                RequireEvent(ticket.EventId);
            }

            foreach (var userId in _added.OfType<Reservation>().Select(entity => entity.UserId)
                .Concat(_added.OfType<EventPass>().Select(entity => entity.UserId))
                .Concat(_added.OfType<HallRent>().Select(entity => entity.UserId)))
            {
                RequireUser(userId);
            }

            foreach (var eventPassId in _added.OfType<Reservation>().Where(entity => entity.EventPassId != null).Select(entity => entity.EventPassId!.Value))
            {
                RequireEventPass(eventPassId);
            }

            foreach (var reservation in TrackedReservations.Values.Concat(_added.OfType<Reservation>()))
            {
                if (reservation.Ticket == null && !TrackedTickets.ContainsKey(reservation.TicketId))
                {
                    RequireTicket(reservation.TicketId);
                }
            }

            await ResolveAsync();

            foreach (var seat in newSeats.Where(seat => seat.Hall == null && !TrackedHalls.ContainsKey(seat.HallId)))
            {
                await FindHallAsync(seat.HallId);
            }

            foreach (var ticket in newTickets)
            {
                var owner = ticket.Event ?? TrackedEvents.GetValueOrDefault(ticket.EventId);
                if (owner == null)
                {
                    continue;
                }

                ticket.Event = owner;
                AddOnce(owner.Tickets, ticket);
            }

            foreach (var seat in newSeats)
            {
                var owner = seat.Hall ?? TrackedHalls.GetValueOrDefault(seat.HallId);
                if (owner == null)
                {
                    continue;
                }

                seat.Hall = owner;
                AddOnce(owner.Seats, seat);
            }

            await AssignIdsAsync(visited);
            FixForeignKeys();
            LinkAll();
        }

        private void Visit(object entity, HashSet<object> visited, List<Ticket> newTickets, List<Seat> newSeats)
        {
            if (!visited.Add(entity) || _deleted.Contains(entity))
            {
                return;
            }

            switch (entity)
            {
                case Event eventEntity:
                    if (eventEntity.Hall != null)
                    {
                        Visit(eventEntity.Hall, visited, newTickets, newSeats);
                    }

                    foreach (var ticket in eventEntity.Tickets)
                    {
                        ticket.Event = eventEntity;
                        Visit(ticket, visited, newTickets, newSeats);
                    }

                    break;
                case Festival festival:
                    foreach (var ticket in festival.Tickets)
                    {
                        ticket.Festival = festival;
                        Visit(ticket, visited, newTickets, newSeats);
                    }

                    foreach (var eventEntity in festival.Events)
                    {
                        Visit(eventEntity, visited, newTickets, newSeats);
                    }

                    foreach (var partner in festival.Partners)
                    {
                        Visit(partner, visited, newTickets, newSeats);
                    }

                    break;
                case Hall hall:
                    foreach (var seat in hall.Seats)
                    {
                        seat.Hall = hall;
                        Visit(seat, visited, newTickets, newSeats);
                    }

                    break;
                case HallRent hallRent:
                    if (hallRent.Hall != null)
                    {
                        Visit(hallRent.Hall, visited, newTickets, newSeats);
                    }

                    break;
                case Reservation reservation:
                    if (reservation.Ticket != null)
                    {
                        Visit(reservation.Ticket, visited, newTickets, newSeats);
                    }

                    break;
                case User user:
                    foreach (var reservation in user.Reservations)
                    {
                        Visit(reservation, visited, newTickets, newSeats);
                    }

                    foreach (var eventPass in user.EventPasses)
                    {
                        Visit(eventPass, visited, newTickets, newSeats);
                    }

                    foreach (var hallRent in user.HallRents)
                    {
                        Visit(hallRent, visited, newTickets, newSeats);
                    }

                    break;
                case Ticket ticket:
                    if (ticket.Id == 0 || !TrackedTickets.ContainsKey(ticket.Id))
                    {
                        newTickets.Add(ticket);
                    }

                    break;
                case Seat seat:
                    if (seat.Id == 0 || !TrackedSeats.ContainsKey(seat.Id))
                    {
                        newSeats.Add(seat);
                    }

                    break;
            }
        }

        private async Task AssignIdsAsync(HashSet<object> visited)
        {
            var candidates = visited.Concat(_added).Distinct(ReferenceEqualityComparer.Instance).Where(entity => !_deleted.Contains(entity)).ToList();
            await AssignAsync(candidates.OfType<TicketType>(), nameof(TicketType), (entity, id) => entity.Id = id, entity => entity.Id, TrackedTicketTypes);
            await AssignAsync(candidates.OfType<SeatType>(), nameof(SeatType), (entity, id) => entity.Id = id, entity => entity.Id, TrackedSeatTypes);
            await AssignAsync(candidates.OfType<EventPassType>(), nameof(EventPassType), (entity, id) => entity.Id = id, entity => entity.Id, TrackedEventPassTypes);
            await AssignAsync(candidates.OfType<EventCategory>(), nameof(EventCategory), (entity, id) => entity.Id = id, entity => entity.Id, TrackedEventCategories);
            await AssignAsync(candidates.OfType<AdditionalServices>(), nameof(AdditionalServices), (entity, id) => entity.Id = id, entity => entity.Id, TrackedAdditionalServices);
            await AssignAsync(candidates.OfType<Equipment>(), nameof(Equipment), (entity, id) => entity.Id = id, entity => entity.Id, TrackedEquipment);
            await AssignAsync(candidates.OfType<HallType>(), nameof(HallType), (entity, id) => entity.Id = id, entity => entity.Id, TrackedHallTypes);
            await AssignAsync(candidates.OfType<Hall>(), nameof(Hall), (entity, id) => entity.Id = id, entity => entity.Id, TrackedHalls);
            await AssignAsync(candidates.OfType<Seat>(), nameof(Seat), (entity, id) => entity.Id = id, entity => entity.Id, TrackedSeats);
            await AssignAsync(candidates.OfType<Event>(), nameof(Event), (entity, id) => entity.Id = id, entity => entity.Id, TrackedEvents);
            await AssignAsync(candidates.OfType<Ticket>(), nameof(Ticket), (entity, id) => entity.Id = id, entity => entity.Id, TrackedTickets);
            await AssignAsync(candidates.OfType<Festival>(), nameof(Festival), (entity, id) => entity.Id = id, entity => entity.Id, TrackedFestivals);
            await AssignAsync(candidates.OfType<Partner>(), nameof(Partner), (entity, id) => entity.Id = id, entity => entity.Id, TrackedPartners);
            await AssignAsync(candidates.OfType<EventPass>(), nameof(EventPass), (entity, id) => entity.Id = id, entity => entity.Id, TrackedEventPasses);
            await AssignAsync(candidates.OfType<Reservation>(), nameof(Reservation), (entity, id) => entity.Id = id, entity => entity.Id, TrackedReservations);
            await AssignAsync(candidates.OfType<HallRent>(), nameof(HallRent), (entity, id) => entity.Id = id, entity => entity.Id, TrackedHallRents);
            await AssignAsync(candidates.OfType<News>(), nameof(News), (entity, id) => entity.Id = id, entity => entity.Id, TrackedNews);
            await AssignAsync(candidates.OfType<FAQ>(), nameof(FAQ), (entity, id) => entity.Id = id, entity => entity.Id, TrackedFaqs);

            foreach (var user in candidates.OfType<User>())
            {
                TrackedUsers[user.Id] = user;
            }
        }

        private async Task AssignAsync<TEntity>(IEnumerable<TEntity> entities, string counter, Action<TEntity, int> setId, Func<TEntity, int> getId, Dictionary<int, TEntity> map) where TEntity : class
        {
            var list = entities.ToList();
            var withoutId = list.Where(entity => getId(entity) == 0).ToList();
            if (withoutId.Count > 0)
            {
                var first = await NextIdAsync(counter, withoutId.Count);
                for (var index = 0; index < withoutId.Count; index++)
                {
                    setId(withoutId[index], first + index);
                }
            }

            foreach (var entity in list)
            {
                map[getId(entity)] = entity;
            }
        }

        private void FixForeignKeys()
        {
            foreach (var hall in TrackedHalls.Values)
            {
                hall.Type = Reconcile(hall, nameof(Hall.HallTypeId), hall.Type, hall.HallTypeId, id => hall.HallTypeId = id, TrackedHallTypes)!;
                if (!hall.IsCopy && hall.DefaultId is null or 0)
                {
                    hall.DefaultId = hall.Id;
                }

                foreach (var seat in hall.Seats)
                {
                    seat.HallId = hall.Id;
                    seat.Hall = hall;
                    seat.SeatType = Reconcile(seat, nameof(Seat.SeatTypeId), seat.SeatType, seat.SeatTypeId, id => seat.SeatTypeId = id, TrackedSeatTypes)!;
                }
            }

            foreach (var eventEntity in TrackedEvents.Values)
            {
                eventEntity.Hall = Reconcile(eventEntity, nameof(Event.HallId), eventEntity.Hall, eventEntity.HallId, id => eventEntity.HallId = id, TrackedHalls)!;
                eventEntity.Category = Reconcile(eventEntity, nameof(Event.CategoryId), eventEntity.Category, eventEntity.CategoryId, id => eventEntity.CategoryId = id, TrackedEventCategories)!;
                foreach (var ticket in eventEntity.Tickets)
                {
                    ticket.EventId = eventEntity.Id;
                    ticket.Event = eventEntity;
                    if (ticket.Festival != null && ticket.Festival.Id != ticket.FestivalId)
                    {
                        if (KeyChanged(ticket, nameof(Ticket.FestivalId), ticket.FestivalId))
                        {
                            ticket.Festival = ticket.FestivalId is int festivalId ? TrackedFestivals.GetValueOrDefault(festivalId) : null;
                        }
                        else
                        {
                            ticket.FestivalId = ticket.Festival.Id;
                        }
                    }

                    ticket.TicketType = Reconcile(ticket, nameof(Ticket.TicketTypeId), ticket.TicketType, ticket.TicketTypeId, id => ticket.TicketTypeId = id, TrackedTicketTypes)!;
                }
            }

            foreach (var reservation in TrackedReservations.Values)
            {
                reservation.Ticket = Reconcile(reservation, nameof(Reservation.TicketId), reservation.Ticket, reservation.TicketId, id => reservation.TicketId = id, TrackedTickets)!;
                if (reservation.User != null && reservation.User.Id != reservation.UserId && !KeyChanged(reservation, nameof(Reservation.UserId), reservation.UserId))
                {
                    reservation.UserId = reservation.User.Id;
                }

                if (reservation.EventPass != null && reservation.EventPass.Id != reservation.EventPassId)
                {
                    if (KeyChanged(reservation, nameof(Reservation.EventPassId), reservation.EventPassId))
                    {
                        reservation.EventPass = reservation.EventPassId is int eventPassId ? TrackedEventPasses.GetValueOrDefault(eventPassId) : null;
                    }
                    else
                    {
                        reservation.EventPassId = reservation.EventPass.Id;
                    }
                }
            }

            foreach (var eventPass in TrackedEventPasses.Values)
            {
                eventPass.PassType = Reconcile(eventPass, nameof(EventPass.PassTypeId), eventPass.PassType, eventPass.PassTypeId, id => eventPass.PassTypeId = id, TrackedEventPassTypes)!;
                if (eventPass.User != null && eventPass.User.Id != eventPass.UserId && !KeyChanged(eventPass, nameof(EventPass.UserId), eventPass.UserId))
                {
                    eventPass.UserId = eventPass.User.Id;
                }
            }

            foreach (var hallRent in TrackedHallRents.Values)
            {
                hallRent.Hall = Reconcile(hallRent, nameof(HallRent.HallId), hallRent.Hall, hallRent.HallId, id => hallRent.HallId = id, TrackedHalls)!;
                if (hallRent.User != null && hallRent.User.Id != hallRent.UserId && !KeyChanged(hallRent, nameof(HallRent.UserId), hallRent.UserId))
                {
                    hallRent.UserId = hallRent.User.Id;
                }
            }
        }

        private TNavigation? Reconcile<TNavigation>(object entity, string key, TNavigation? navigation, int foreignKey, Action<int> setForeignKey, Dictionary<int, TNavigation> map) where TNavigation : class
        {
            if (navigation == null)
            {
                return map.GetValueOrDefault(foreignKey);
            }

            var navigationId = (int)navigation.GetType().GetProperty("Id")!.GetValue(navigation)!;
            if (navigationId == foreignKey)
            {
                return navigation;
            }

            if (KeyChanged(entity, key, foreignKey))
            {
                return map.GetValueOrDefault(foreignKey) ?? navigation;
            }

            setForeignKey(navigationId);
            return navigation;
        }

        private bool KeyChanged(object entity, string key, object? value)
        {
            return _originalKeys.TryGetValue((entity, key), out var original) && !Equals(original, value);
        }

        private void RememberKeys(object entity)
        {
            switch (entity)
            {
                case Hall hall:
                    _originalKeys[(hall, nameof(Hall.HallTypeId))] = hall.HallTypeId;
                    foreach (var seat in hall.Seats)
                    {
                        _originalKeys[(seat, nameof(Seat.SeatTypeId))] = seat.SeatTypeId;
                    }

                    break;
                case Event eventEntity:
                    _originalKeys[(eventEntity, nameof(Event.HallId))] = eventEntity.HallId;
                    _originalKeys[(eventEntity, nameof(Event.CategoryId))] = eventEntity.CategoryId;
                    if (eventEntity.Hall != null)
                    {
                        RememberKeys(eventEntity.Hall);
                    }

                    foreach (var ticket in eventEntity.Tickets)
                    {
                        _originalKeys[(ticket, nameof(Ticket.TicketTypeId))] = ticket.TicketTypeId;
                        _originalKeys[(ticket, nameof(Ticket.FestivalId))] = ticket.FestivalId;
                    }

                    break;
                case Reservation reservation:
                    _originalKeys[(reservation, nameof(Reservation.TicketId))] = reservation.TicketId;
                    _originalKeys[(reservation, nameof(Reservation.UserId))] = reservation.UserId;
                    _originalKeys[(reservation, nameof(Reservation.EventPassId))] = reservation.EventPassId;
                    break;
                case EventPass eventPass:
                    _originalKeys[(eventPass, nameof(EventPass.PassTypeId))] = eventPass.PassTypeId;
                    _originalKeys[(eventPass, nameof(EventPass.UserId))] = eventPass.UserId;
                    break;
                case HallRent hallRent:
                    _originalKeys[(hallRent, nameof(HallRent.HallId))] = hallRent.HallId;
                    _originalKeys[(hallRent, nameof(HallRent.UserId))] = hallRent.UserId;
                    if (hallRent.Hall != null)
                    {
                        RememberKeys(hallRent.Hall);
                    }

                    break;
            }
        }

        private IEnumerable<object> AllTrackedRoots()
        {
            return TrackedUsers.Values.Cast<object>()
                .Concat(TrackedTicketTypes.Values)
                .Concat(TrackedSeatTypes.Values)
                .Concat(TrackedEventPassTypes.Values)
                .Concat(TrackedEventCategories.Values)
                .Concat(TrackedAdditionalServices.Values)
                .Concat(TrackedEquipment.Values)
                .Concat(TrackedHallTypes.Values)
                .Concat(TrackedHalls.Values.Where(hall => !hall.IsCopy))
                .Concat(TrackedEvents.Values)
                .Concat(TrackedFestivals.Values)
                .Concat(TrackedPartners.Values)
                .Concat(TrackedReservations.Values)
                .Concat(TrackedEventPasses.Values)
                .Concat(TrackedHallRents.Values)
                .Concat(TrackedNews.Values)
                .Concat(TrackedFaqs.Values);
        }

        private void CollectWrites(List<PendingWrite> writes)
        {
            Collect(writes, Users, TrackedUsers.Values, ToDocument);
            Collect(writes, TicketTypes, TrackedTicketTypes.Values, ToDocument);
            Collect(writes, SeatTypes, TrackedSeatTypes.Values, ToDocument);
            Collect(writes, EventPassTypes, TrackedEventPassTypes.Values, ToDocument);
            Collect(writes, EventCategories, TrackedEventCategories.Values, ToDocument);
            Collect(writes, AdditionalServices, TrackedAdditionalServices.Values, ToDocument);
            Collect(writes, Equipment, TrackedEquipment.Values, ToDocument);
            Collect(writes, HallTypes, TrackedHallTypes.Values, ToDocument);
            Collect(writes, Halls, TrackedHalls.Values.Where(hall => !hall.IsCopy), ToDocument);
            Collect(writes, Events, TrackedEvents.Values, ToDocument);
            Collect(writes, Festivals, TrackedFestivals.Values, ToDocument);
            Collect(writes, Partners, TrackedPartners.Values, ToDocument);
            Collect(writes, EventPasses, TrackedEventPasses.Values, ToDocument);
            Collect(writes, Reservations, TrackedReservations.Values, ToDocument);
            Collect(writes, HallRents, TrackedHallRents.Values, ToDocument);
            Collect(writes, News, TrackedNews.Values, ToDocument);
            Collect(writes, Faq, TrackedFaqs.Values, ToDocument);
        }

        private void Collect<TEntity, TDocument>(List<PendingWrite> writes, IMongoCollection<TDocument> collection, IEnumerable<TEntity> entities, Func<TEntity, TDocument> toDocument) where TEntity : class
        {
            foreach (var entity in entities.ToList())
            {
                _snapshots.TryGetValue(entity, out var snapshot);
                if (_deleted.Contains(entity))
                {
                    if (snapshot != null)
                    {
                        var filter = new BsonDocument("_id", snapshot["_id"]);
                        writes.Add(new PendingWrite(entity, null, null, snapshot, session => session == null
                            ? collection.DeleteOneAsync(filter)
                            : collection.DeleteOneAsync(session, filter)));
                    }
                    else
                    {
                        writes.Add(new PendingWrite(entity, null, null, null, _ => Task.CompletedTask));
                    }

                    continue;
                }

                var document = toDocument(entity);
                var bson = document!.ToBsonDocument(typeof(TDocument));
                if (snapshot != null && snapshot.Equals(bson))
                {
                    continue;
                }

                var idFilter = new BsonDocument("_id", bson["_id"]);
                if (snapshot == null)
                {
                    var options = new ReplaceOptions { IsUpsert = true };
                    writes.Add(new PendingWrite(entity, document, bson, snapshot, session => session == null
                        ? collection.ReplaceOneAsync(idFilter, document, options)
                        : collection.ReplaceOneAsync(session, idFilter, document, options)));
                    continue;
                }

                var update = BuildUpdate(snapshot, bson);
                writes.Add(new PendingWrite(entity, document, bson, snapshot, session => UpdateAsync(collection, session, idFilter, update)));
            }
        }

        private static async Task UpdateAsync<TDocument>(IMongoCollection<TDocument> collection, IClientSessionHandle? session, BsonDocument filter, BsonDocument update)
        {
            var result = session == null
                ? await collection.UpdateOneAsync(filter, update)
                : await collection.UpdateOneAsync(session, filter, update);
            if (result.MatchedCount == 0)
            {
                throw new InvalidOperationException($"The document {filter["_id"]} in {collection.CollectionNamespace.CollectionName} was deleted by another operation.");
            }
        }

        private static BsonDocument BuildUpdate(BsonDocument previous, BsonDocument current)
        {
            var set = new BsonDocument();
            var unset = new BsonDocument();
            CollectChanges(previous, current, "", set, unset);
            var update = new BsonDocument();
            if (set.ElementCount > 0)
            {
                update["$set"] = set;
            }

            if (unset.ElementCount > 0)
            {
                update["$unset"] = unset;
            }

            return update;
        }

        private static void CollectChanges(BsonDocument previous, BsonDocument current, string prefix, BsonDocument set, BsonDocument unset)
        {
            foreach (var element in current)
            {
                var path = prefix + element.Name;
                if (!previous.TryGetValue(element.Name, out var old))
                {
                    set[path] = element.Value;
                }
                else if (old is BsonDocument oldDocument && element.Value is BsonDocument newDocument)
                {
                    CollectChanges(oldDocument, newDocument, path + ".", set, unset);
                }
                else if (!old.Equals(element.Value))
                {
                    set[path] = element.Value;
                }
            }

            foreach (var element in previous)
            {
                if (!current.Contains(element.Name))
                {
                    unset[prefix + element.Name] = "";
                }
            }
        }

        private async Task ExecuteAsync(List<PendingWrite> writes, List<Func<IClientSessionHandle?, Task>> followUps)
        {
            var operations = writes.OrderBy(write => write.Document == null ? 0 : write.Previous != null ? 1 : 2).Select(write => write.Execute).Concat(followUps).ToList();
            if (Session != null)
            {
                foreach (var operation in operations)
                {
                    await operation(Session);
                }

                return;
            }

            if (operations.Count == 1)
            {
                await operations[0](null);
                return;
            }

            using var session = await Database.Client.StartSessionAsync();
            session.StartTransaction();
            try
            {
                foreach (var operation in operations)
                {
                    await operation(session);
                }

                await session.CommitTransactionAsync();
            }
            catch
            {
                if (session.IsInTransaction)
                {
                    await session.AbortTransactionAsync();
                }

                throw;
            }
        }

        private void AfterSave(List<PendingWrite> writes)
        {
            foreach (var write in writes)
            {
                if (write.Document == null)
                {
                    ForgetDeleted(write.Entity);
                    continue;
                }

                _documents[write.Entity] = write.Document;
                _snapshots[write.Entity] = write.Bson!;
                RememberKeys(write.Entity);
                _added.Remove(write.Entity);
                if (write.Entity is Reservation reservation)
                {
                    _unlinkedReservations.Remove(reservation);
                }

                if (write.Entity is Festival festival)
                {
                    _unlinkedFestivals.Remove(festival);
                }
            }

            foreach (var entity in _added.ToList())
            {
                if (entity is Ticket or Seat || entity is Hall { IsCopy: false })
                {
                    _added.Remove(entity);
                }
            }

            foreach (var entity in _deleted.ToList())
            {
                if (entity is Ticket ticket)
                {
                    TrackedTickets.Remove(ticket.Id);
                    _deleted.Remove(entity);
                }
                else if (entity is Seat seat)
                {
                    TrackedSeats.Remove(seat.Id);
                    _deleted.Remove(entity);
                }
            }
        }

        private void ForgetDeleted(object entity)
        {
            Untrack(entity);
            switch (entity)
            {
                case User user:
                    TrackedUsers.Remove(user.Id);
                    break;
                case TicketType ticketType:
                    TrackedTicketTypes.Remove(ticketType.Id);
                    break;
                case SeatType seatType:
                    TrackedSeatTypes.Remove(seatType.Id);
                    break;
                case EventPassType eventPassType:
                    TrackedEventPassTypes.Remove(eventPassType.Id);
                    break;
                case EventCategory category:
                    TrackedEventCategories.Remove(category.Id);
                    break;
                case AdditionalServices service:
                    TrackedAdditionalServices.Remove(service.Id);
                    break;
                case Equipment equipment:
                    TrackedEquipment.Remove(equipment.Id);
                    break;
                case HallType hallType:
                    TrackedHallTypes.Remove(hallType.Id);
                    break;
                case Hall hall:
                    TrackedHalls.Remove(hall.Id);
                    break;
                case Event eventEntity:
                    TrackedEvents.Remove(eventEntity.Id);
                    break;
                case Festival festival:
                    TrackedFestivals.Remove(festival.Id);
                    break;
                case Partner partner:
                    TrackedPartners.Remove(partner.Id);
                    break;
                case Reservation reservation:
                    TrackedReservations.Remove(reservation.Id);
                    break;
                case EventPass eventPass:
                    TrackedEventPasses.Remove(eventPass.Id);
                    break;
                case HallRent hallRent:
                    TrackedHallRents.Remove(hallRent.Id);
                    break;
                case News news:
                    TrackedNews.Remove(news.Id);
                    break;
                case FAQ faq:
                    TrackedFaqs.Remove(faq.Id);
                    break;
            }
        }

        private sealed record PendingWrite(object Entity, object? Document, BsonDocument? Bson, BsonDocument? Previous, Func<IClientSessionHandle?, Task> Execute);
    }
}
