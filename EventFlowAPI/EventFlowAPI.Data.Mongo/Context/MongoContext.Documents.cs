using EventFlowAPI.Data.Mongo.Documents;
using EventFlowAPI.DB.Entities;

namespace EventFlowAPI.Data.Mongo.Context
{
    internal sealed partial class MongoContext
    {
        private TDocument? Previous<TDocument>(object entity) where TDocument : class
        {
            return _documents.TryGetValue(entity, out var document) ? document as TDocument : null;
        }

        private UserDocument ToDocument(User user)
        {
            return new UserDocument
            {
                Id = UserIds.ToDocumentId(user.Id),
                Name = user.Name,
                Surname = user.Surname,
                Email = user.Email,
                PasswordHash = user.PasswordHash,
                Role = user.Role,
                RegisteredDate = user.RegisteredDate,
                DateOfBirth = user.DateOfBirth,
                PhotoName = user.PhotoName,
                Address = new AddressDocument
                {
                    Street = user.Street,
                    HouseNumber = user.HouseNumber,
                    FlatNumber = user.FlatNumber,
                    ZipCode = user.ZipCode,
                    City = user.City,
                    PhoneNumber = user.PhoneNumber
                }
            };
        }

        private static TicketTypeDocument ToDocument(TicketType entity)
        {
            return new TicketTypeDocument { Id = entity.Id, Name = entity.Name, IsDeleted = entity.IsDeleted, DeleteDate = entity.DeleteDate };
        }

        private static SeatTypeDocument ToDocument(SeatType entity)
        {
            return new SeatTypeDocument
            {
                Id = entity.Id,
                Name = entity.Name,
                Description = entity.Description,
                AdditionalPaymentPercentage = entity.AddtionalPaymentPercentage,
                SeatColor = entity.SeatColor,
                IsDeleted = entity.IsDeleted,
                DeleteDate = entity.DeleteDate
            };
        }

        private static EventPassTypeDocument ToDocument(EventPassType entity)
        {
            return new EventPassTypeDocument
            {
                Id = entity.Id,
                Name = entity.Name,
                ValidityPeriodInMonths = entity.ValidityPeriodInMonths,
                Price = entity.Price,
                RenewalDiscountPercentage = entity.RenewalDiscountPercentage,
                IsDeleted = entity.IsDeleted,
                DeleteDate = entity.DeleteDate
            };
        }

        private static EventCategoryDocument ToDocument(EventCategory entity)
        {
            return new EventCategoryDocument
            {
                Id = entity.Id,
                Name = entity.Name,
                Icon = entity.Icon,
                Color = entity.Color,
                IsDeleted = entity.IsDeleted,
                DeleteDate = entity.DeleteDate
            };
        }

        private static AdditionalServicesDocument ToDocument(AdditionalServices entity)
        {
            return new AdditionalServicesDocument
            {
                Id = entity.Id,
                Name = entity.Name,
                Description = entity.Description,
                Price = entity.Price,
                IsDeleted = entity.IsDeleted,
                DeleteDate = entity.DeleteDate
            };
        }

        private static EquipmentDocument ToDocument(Equipment entity)
        {
            return new EquipmentDocument { Id = entity.Id, Name = entity.Name, Description = entity.Description };
        }

        private static HallTypeDocument ToDocument(HallType entity)
        {
            return new HallTypeDocument
            {
                Id = entity.Id,
                Guid = entity.HallTypeGuid,
                Name = entity.Name,
                Description = entity.Description,
                PhotoName = entity.PhotoName,
                Equipment = entity.Equipments
                    .Select(equipment => new EquipmentReferenceDocument { EquipmentId = equipment.Id, Name = equipment.Name, Description = equipment.Description })
                    .ToList(),
                IsDeleted = entity.IsDeleted,
                DeleteDate = entity.DeleteDate
            };
        }

        private HallDocument ToDocument(Hall hall)
        {
            return new HallDocument
            {
                Id = hall.Id,
                HallNr = hall.HallNr,
                Floor = hall.Floor,
                RentalPricePerHour = hall.RentalPricePerHour,
                IsVisible = hall.IsVisible,
                HallViewFileName = hall.HallViewFileName,
                MaxNumberOfSeats = hall.MaxNumberOfSeats,
                NumberOfSeats = hall.NumberOfSeats,
                MaxSeatsRows = hall.MaxNumberOfSeatsRows,
                MaxSeatsColumns = hall.MaxNumberOfSeatsColumns,
                Size = ToSizeDocument(hall),
                Type = ToHallTypeReference(hall),
                Seats = hall.Seats.Where(seat => !_deleted.Contains(seat)).Select(ToSeatDocument).ToList()
            };
        }

        private HallCopyDocument ToCopyDocument(Hall hall)
        {
            return new HallCopyDocument
            {
                HallId = hall.Id,
                DefaultHallId = hall.DefaultId,
                HallNr = hall.HallNr,
                Floor = hall.Floor,
                RentalPricePerHour = hall.RentalPricePerHour,
                HallViewFileName = hall.HallViewFileName,
                MaxNumberOfSeats = hall.MaxNumberOfSeats,
                NumberOfSeats = hall.NumberOfSeats,
                MaxSeatsRows = hall.MaxNumberOfSeatsRows,
                MaxSeatsColumns = hall.MaxNumberOfSeatsColumns,
                Size = ToSizeDocument(hall),
                Type = ToHallTypeReference(hall),
                Seats = hall.Seats.Where(seat => !_deleted.Contains(seat)).Select(ToSeatDocument).ToList()
            };
        }

        private static HallSizeDocument ToSizeDocument(Hall hall)
        {
            return new HallSizeDocument
            {
                TotalLength = hall.TotalLength,
                TotalWidth = hall.TotalWidth,
                StageLength = (decimal?)hall.StageLength,
                StageWidth = (decimal?)hall.StageWidth
            };
        }

        private HallTypeReferenceDocument ToHallTypeReference(Hall hall)
        {
            var hallType = hall.Type ?? TrackedHallTypes.GetValueOrDefault(hall.HallTypeId);
            return new HallTypeReferenceDocument { TypeId = hall.HallTypeId, Name = hallType?.Name ?? string.Empty };
        }

        private SeatDocument ToSeatDocument(Seat seat)
        {
            var seatType = seat.SeatType ?? TrackedSeatTypes.GetValueOrDefault(seat.SeatTypeId);
            return new SeatDocument
            {
                SeatId = seat.Id,
                SeatNr = seat.SeatNr,
                Row = seat.Row,
                Column = seat.Column,
                GridRow = seat.GridRow,
                GridColumn = seat.GridColumn,
                SeatType = new SeatTypeReferenceDocument
                {
                    TypeId = seat.SeatTypeId,
                    Name = seatType?.Name ?? string.Empty,
                    Color = seatType?.SeatColor ?? string.Empty,
                    AdditionalPaymentPercentage = seatType?.AddtionalPaymentPercentage ?? 0m
                }
            };
        }

        private EventDocument ToDocument(Event entity)
        {
            var category = entity.Category ?? TrackedEventCategories.GetValueOrDefault(entity.CategoryId);
            var hall = entity.Hall ?? TrackedHalls[entity.HallId];
            return new EventDocument
            {
                Id = entity.Id,
                Guid = entity.EventGuid,
                Name = entity.Name,
                ShortDescription = entity.ShortDescription,
                LongDescription = entity.LongDescription,
                AddDate = entity.AddDate,
                StartDate = entity.StartDate,
                EndDate = entity.EndDate,
                PhotoName = entity.PhotoName,
                IsDeleted = entity.IsDeleted,
                DeleteDate = entity.DeleteDate,
                Category = new CategoryReferenceDocument
                {
                    CategoryId = entity.CategoryId,
                    Name = category?.Name ?? string.Empty,
                    Icon = category?.Icon ?? string.Empty,
                    Color = category?.Color ?? string.Empty
                },
                Hall = ToCopyDocument(hall),
                Tickets = entity.Tickets.Where(ticket => !_deleted.Contains(ticket)).Select(ToTicketDocument).ToList()
            };
        }

        private TicketDocument ToTicketDocument(Ticket ticket)
        {
            var ticketType = ticket.TicketType ?? TrackedTicketTypes.GetValueOrDefault(ticket.TicketTypeId);
            return new TicketDocument
            {
                TicketId = ticket.Id,
                TypeId = ticket.TicketTypeId,
                TypeName = ticketType?.Name ?? string.Empty,
                Price = ticket.Price,
                FestivalId = ticket.FestivalId,
                IsDeleted = ticket.IsDeleted,
                DeleteDate = ticket.DeleteDate
            };
        }

        private FestivalDocument ToDocument(Festival entity)
        {
            var previous = Previous<FestivalDocument>(entity);
            var unlinked = _unlinkedFestivals.ContainsKey(entity);
            return new FestivalDocument
            {
                Id = entity.Id,
                Guid = entity.FestivalGuid,
                Name = entity.Name,
                ShortDescription = entity.ShortDescription,
                LongDescription = entity.LongDescription,
                AddDate = entity.AddDate,
                StartDate = entity.StartDate,
                EndDate = entity.EndDate,
                PhotoName = entity.PhotoName,
                IsDeleted = entity.IsDeleted,
                DeleteDate = entity.DeleteDate,
                Events = unlinked && previous != null
                    ? previous.Events
                    : entity.Events.Where(eventEntity => !_deleted.Contains(eventEntity)).Select(eventEntity => new FestivalEventReferenceDocument
                    {
                        EventId = eventEntity.Id,
                        Name = eventEntity.Name,
                        StartDate = eventEntity.StartDate,
                        EndDate = eventEntity.EndDate
                    }).ToList(),
                Partners = unlinked && previous != null
                    ? previous.Partners
                    : entity.Partners.Where(partner => !_deleted.Contains(partner)).Select(partner => new FestivalPartnerReferenceDocument
                    {
                        PartnerId = partner.Id,
                        Name = partner.Name,
                        Kind = partner.Kind,
                        PhotoName = partner.PhotoName
                    }).ToList()
            };
        }

        private static PartnerDocument ToDocument(Partner entity)
        {
            return new PartnerDocument
            {
                Id = entity.Id,
                Guid = entity.PartnerGuid,
                Name = entity.Name,
                Kind = entity.Kind,
                PhotoName = entity.PhotoName,
                IsDeleted = entity.IsDeleted,
                DeleteDate = entity.DeleteDate
            };
        }

        private ReservationDocument ToDocument(Reservation entity)
        {
            var previous = Previous<ReservationDocument>(entity);
            var ticket = entity.Ticket ?? TrackedTickets[entity.TicketId];
            var eventEntity = ticket.Event ?? TrackedEvents[ticket.EventId];
            var ticketType = ticket.TicketType ?? TrackedTicketTypes.GetValueOrDefault(ticket.TicketTypeId);
            var previousSeats = previous?.Seats.ToDictionary(seat => seat.SeatId) ?? [];
            var unlinked = _unlinkedReservations.ContainsKey(entity);

            return new ReservationDocument
            {
                Id = entity.Id,
                Guid = entity.ReservationGuid,
                UserId = UserIds.ToDocumentId(entity.UserId),
                EventId = ticket.EventId,
                FestivalId = ticket.FestivalId,
                EventPassId = entity.EventPassId,
                StartDate = entity.StartDate,
                EndDate = entity.EndDate,
                TicketImagesFolder = entity.TicketImagesFolder,
                TicketPDFFileName = entity.TicketPDFFileName,
                Event = new ReservationEventDocument
                {
                    Name = eventEntity.Name,
                    StartDate = eventEntity.StartDate,
                    EndDate = eventEntity.EndDate,
                    HallNr = (eventEntity.Hall ?? TrackedHalls.GetValueOrDefault(eventEntity.HallId))?.HallNr ?? 0
                },
                Ticket = previous != null && previous.Ticket.TicketId == ticket.Id
                    ? previous.Ticket
                    : new ReservationTicketDocument { TicketId = ticket.Id, TypeId = ticket.TicketTypeId, TypeName = ticketType?.Name ?? string.Empty, Price = ticket.Price },
                Seats = unlinked && previous != null
                    ? previous.Seats
                    : entity.Seats.Select(seat => previousSeats.TryGetValue(seat.Id, out var snapshot) ? snapshot : ToSeatDocument(seat)).ToList(),
                Payment = new ReservationPaymentDocument
                {
                    PaymentType = entity.PaymentType,
                    Amount = entity.PaymentAmount,
                    Discount = entity.TotalDiscount,
                    AdditionalAmount = entity.TotalAdditionalPaymentAmount,
                    AdditionalPercentage = entity.TotalAddtionalPaymentPercentage,
                    PaidAt = entity.ReservationDate
                },
                IsDeleted = entity.IsDeleted,
                DeleteDate = entity.DeleteDate
            };
        }

        private EventPassDocument ToDocument(EventPass entity)
        {
            var previous = Previous<EventPassDocument>(entity);
            var passType = entity.PassType ?? TrackedEventPassTypes.GetValueOrDefault(entity.PassTypeId);
            return new EventPassDocument
            {
                Id = entity.Id,
                Guid = entity.EventPassGuid,
                UserId = UserIds.ToDocumentId(entity.UserId),
                PassType = previous != null && previous.PassType.TypeId == entity.PassTypeId
                    ? previous.PassType
                    : new PassTypeSnapshotDocument
                    {
                        TypeId = entity.PassTypeId,
                        Name = passType?.Name ?? string.Empty,
                        ValidityPeriodInMonths = passType?.ValidityPeriodInMonths ?? 0,
                        Price = passType?.Price ?? 0m,
                        RenewalDiscountPercentage = passType?.RenewalDiscountPercentage ?? 0m
                    },
                StartDate = entity.StartDate,
                RenewalDate = entity.RenewalDate,
                EndDate = entity.EndDate,
                EventPassJPGName = entity.EventPassJPGName,
                EventPassPDFName = entity.EventPassPDFName,
                Payment = new EventPassPaymentDocument
                {
                    PaymentType = entity.PaymentType,
                    Amount = entity.PaymentAmount,
                    Discount = entity.TotalDiscount,
                    DiscountPercentage = entity.TotalDiscountPercentage,
                    PaidAt = entity.PaymentDate
                },
                IsDeleted = entity.IsDeleted,
                DeleteDate = entity.DeleteDate
            };
        }

        private HallRentDocument ToDocument(HallRent entity)
        {
            var previous = Previous<HallRentDocument>(entity);
            var previousServices = previous?.Services.ToDictionary(service => service.ServiceId) ?? [];
            var hall = entity.Hall ?? TrackedHalls[entity.HallId];
            return new HallRentDocument
            {
                Id = entity.Id,
                Guid = entity.HallRentGuid,
                UserId = UserIds.ToDocumentId(entity.UserId),
                StartDate = entity.StartDate,
                EndDate = entity.EndDate,
                HallRentPDFName = entity.HallRentPDFName,
                Hall = ToCopyDocument(hall),
                Services = entity.AdditionalServices
                    .Select(service => previousServices.TryGetValue(service.Id, out var snapshot)
                        ? snapshot
                        : new HallRentServiceDocument { ServiceId = service.Id, Name = service.Name, Price = service.Price })
                    .ToList(),
                Payment = new HallRentPaymentDocument { PaymentType = entity.PaymentType, Amount = entity.PaymentAmount, PaidAt = entity.RentDate },
                IsDeleted = entity.IsDeleted,
                DeleteDate = entity.DeleteDate
            };
        }

        private static NewsDocument ToDocument(News entity)
        {
            return new NewsDocument
            {
                Id = entity.Id,
                Guid = entity.NewsGuid,
                Title = entity.Title,
                PublicationDate = entity.PublicationDate,
                ShortDescription = entity.ShortDescription,
                LongDescription = entity.LongDescription,
                PhotoName = entity.PhotoName
            };
        }

        private static FaqDocument ToDocument(FAQ entity)
        {
            return new FaqDocument { Id = entity.Id, Question = entity.Question, Answer = entity.Answer };
        }
    }
}
