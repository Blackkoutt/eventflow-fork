using EventFlowAPI.DB.Entities;

namespace EventFlowAPI.Data.Mongo.Context
{
    internal sealed partial class MongoContext
    {
        private void LinkAll()
        {
            LinkReferences();
            LinkFestivals();
            LinkReservations();

            foreach (var ticket in TrackedTickets.Values)
            {
                if (ticket.Festival == null && ticket.FestivalId is int festivalId && TrackedFestivals.TryGetValue(festivalId, out var festival))
                {
                    ticket.Festival = festival;
                }

                if (ticket.Festival != null)
                {
                    AddOnce(ticket.Festival.Tickets, ticket);
                }

                if (ticket.TicketType != null)
                {
                    AddOnce(ticket.TicketType.Tickets, ticket);
                }
            }

            foreach (var eventPass in TrackedEventPasses.Values)
            {
                if (eventPass.User == null && TrackedUsers.TryGetValue(eventPass.UserId, out var user))
                {
                    eventPass.User = user;
                }

                if (eventPass.User != null)
                {
                    AddOnce(eventPass.User.EventPasses, eventPass);
                }

                if (eventPass.PassType != null)
                {
                    AddOnce(eventPass.PassType.EventPasses, eventPass);
                }
            }

            foreach (var hallRent in TrackedHallRents.Values)
            {
                if (hallRent.User == null && TrackedUsers.TryGetValue(hallRent.UserId, out var user))
                {
                    hallRent.User = user;
                }

                if (hallRent.User != null)
                {
                    AddOnce(hallRent.User.HallRents, hallRent);
                }

                if (hallRent.Hall != null)
                {
                    AddOnce(hallRent.Hall.Rents, hallRent);
                }

                foreach (var service in hallRent.AdditionalServices)
                {
                    AddOnce(service.Rents, hallRent);
                }
            }

            foreach (var eventEntity in TrackedEvents.Values)
            {
                if (eventEntity.Hall != null)
                {
                    AddOnce(eventEntity.Hall.Events, eventEntity);
                }

                if (eventEntity.Category != null)
                {
                    AddOnce(eventEntity.Category.Events, eventEntity);
                }
            }

            foreach (var hall in TrackedHalls.Values)
            {
                if (hall.Type != null)
                {
                    AddOnce(hall.Type.Halls, hall);
                }

                foreach (var seat in hall.Seats)
                {
                    if (seat.SeatType != null)
                    {
                        AddOnce(seat.SeatType.Seats, seat);
                    }
                }
            }

            foreach (var hallType in TrackedHallTypes.Values)
            {
                foreach (var equipment in hallType.Equipments)
                {
                    AddOnce(equipment.HallTypes, hallType);
                }
            }
        }

        private void LinkNew(object entity)
        {
            switch (entity)
            {
                case EventPass eventPass:
                    eventPass.User ??= TrackedUsers.GetValueOrDefault(eventPass.UserId)!;
                    eventPass.PassType ??= TrackedEventPassTypes.GetValueOrDefault(eventPass.PassTypeId)!;
                    break;
                case Reservation reservation:
                    reservation.User ??= TrackedUsers.GetValueOrDefault(reservation.UserId)!;
                    reservation.Ticket ??= TrackedTickets.GetValueOrDefault(reservation.TicketId)!;
                    if (reservation.EventPassId is int eventPassId)
                    {
                        reservation.EventPass ??= TrackedEventPasses.GetValueOrDefault(eventPassId);
                    }

                    break;
                case HallRent hallRent:
                    hallRent.User ??= TrackedUsers.GetValueOrDefault(hallRent.UserId)!;
                    hallRent.Hall ??= TrackedHalls.GetValueOrDefault(hallRent.HallId)!;
                    break;
                case Event eventEntity:
                    eventEntity.Category ??= TrackedEventCategories.GetValueOrDefault(eventEntity.CategoryId)!;
                    eventEntity.Hall ??= TrackedHalls.GetValueOrDefault(eventEntity.HallId)!;
                    break;
                case Ticket ticket:
                    ticket.TicketType ??= TrackedTicketTypes.GetValueOrDefault(ticket.TicketTypeId)!;
                    ticket.Event ??= TrackedEvents.GetValueOrDefault(ticket.EventId)!;
                    break;
                case Seat seat:
                    seat.SeatType ??= TrackedSeatTypes.GetValueOrDefault(seat.SeatTypeId)!;
                    seat.Hall ??= TrackedHalls.GetValueOrDefault(seat.HallId)!;
                    break;
                case Hall hall:
                    hall.Type ??= TrackedHallTypes.GetValueOrDefault(hall.HallTypeId)!;
                    break;
            }
        }

        private void LinkReferences()
        {
            foreach (var eventEntity in TrackedEvents.Values)
            {
                if (eventEntity.Category == null && TrackedEventCategories.TryGetValue(eventEntity.CategoryId, out var category))
                {
                    eventEntity.Category = category;
                }

                if (eventEntity.Hall == null && TrackedHalls.TryGetValue(eventEntity.HallId, out var hall))
                {
                    eventEntity.Hall = hall;
                }
            }

            foreach (var ticket in TrackedTickets.Values)
            {
                if (ticket.TicketType == null && TrackedTicketTypes.TryGetValue(ticket.TicketTypeId, out var ticketType))
                {
                    ticket.TicketType = ticketType;
                }

                if (ticket.Event == null && TrackedEvents.TryGetValue(ticket.EventId, out var owner))
                {
                    ticket.Event = owner;
                }
            }

            foreach (var hall in TrackedHalls.Values)
            {
                if (hall.Type == null && TrackedHallTypes.TryGetValue(hall.HallTypeId, out var hallType))
                {
                    hall.Type = hallType;
                }

                foreach (var seat in hall.Seats)
                {
                    if (seat.SeatType == null && TrackedSeatTypes.TryGetValue(seat.SeatTypeId, out var seatType))
                    {
                        seat.SeatType = seatType;
                    }
                }
            }

            foreach (var eventPass in TrackedEventPasses.Values)
            {
                if (eventPass.PassType == null && TrackedEventPassTypes.TryGetValue(eventPass.PassTypeId, out var passType))
                {
                    eventPass.PassType = passType;
                }
            }

            foreach (var reservation in TrackedReservations.Values)
            {
                if (reservation.Ticket == null && TrackedTickets.TryGetValue(reservation.TicketId, out var ticket))
                {
                    reservation.Ticket = ticket;
                }
            }

            foreach (var hallRent in TrackedHallRents.Values)
            {
                if (hallRent.Hall == null && TrackedHalls.TryGetValue(hallRent.HallId, out var hall))
                {
                    hallRent.Hall = hall;
                }
            }
        }

        private void LinkFestivals()
        {
            foreach (var (festival, document) in _unlinkedFestivals.ToList())
            {
                var eventIds = document.Events.Select(reference => reference.EventId).ToList();
                var partnerIds = document.Partners.Select(reference => reference.PartnerId).ToList();
                if (eventIds.Any(id => !TrackedEvents.ContainsKey(id)) || partnerIds.Any(id => !TrackedPartners.ContainsKey(id)))
                {
                    continue;
                }

                festival.Events = eventIds.Select(id => TrackedEvents[id]).ToList();
                festival.Partners = partnerIds.Select(id => TrackedPartners[id]).ToList();
                _unlinkedFestivals.Remove(festival);
            }

            foreach (var festival in TrackedFestivals.Values)
            {
                foreach (var eventEntity in festival.Events)
                {
                    AddOnce(eventEntity.Festivals, festival);
                }

                foreach (var partner in festival.Partners)
                {
                    AddOnce(partner.Festivals, festival);
                }
            }
        }

        private void LinkReservations()
        {
            foreach (var (reservation, document) in _unlinkedReservations.ToList())
            {
                if (!TrackedTickets.TryGetValue(document.Ticket.TicketId, out var ticket))
                {
                    continue;
                }

                reservation.Ticket ??= ticket;
                reservation.Seats = document.Seats
                    .Where(seat => TrackedSeats.ContainsKey(seat.SeatId))
                    .Select(seat => TrackedSeats[seat.SeatId])
                    .ToList();
                _unlinkedReservations.Remove(reservation);
            }

            foreach (var reservation in TrackedReservations.Values)
            {
                if (reservation.User == null && TrackedUsers.TryGetValue(reservation.UserId, out var user))
                {
                    reservation.User = user;
                }

                if (reservation.EventPass == null && reservation.EventPassId is int eventPassId && TrackedEventPasses.TryGetValue(eventPassId, out var eventPass))
                {
                    reservation.EventPass = eventPass;
                }

                if (reservation.User != null)
                {
                    AddOnce(reservation.User.Reservations, reservation);
                }

                if (reservation.EventPass != null)
                {
                    AddOnce(reservation.EventPass.Reservations, reservation);
                }

                if (reservation.Ticket != null)
                {
                    AddOnce(reservation.Ticket.Reservations, reservation);
                }

                foreach (var seat in reservation.Seats)
                {
                    AddOnce(seat.Reservations, reservation);
                }
            }
        }

        private static void AddOnce<T>(ICollection<T> collection, T item) where T : class
        {
            foreach (var existing in collection)
            {
                if (ReferenceEquals(existing, item))
                {
                    return;
                }
            }

            collection.Add(item);
        }
    }
}
