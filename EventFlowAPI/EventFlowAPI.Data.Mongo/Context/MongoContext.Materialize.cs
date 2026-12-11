using EventFlowAPI.Data.Mongo.Documents;
using EventFlowAPI.DB.Entities;
using MongoDB.Bson;
using MongoDB.Driver;

namespace EventFlowAPI.Data.Mongo.Context
{
    internal sealed partial class MongoContext
    {
        private readonly HashSet<string> _pendingUsers = [];
        private readonly HashSet<int> _pendingEvents = [];
        private readonly HashSet<int> _pendingTicketEvents = [];
        private readonly HashSet<int> _pendingFestivals = [];
        private readonly HashSet<int> _pendingPartners = [];
        private readonly HashSet<int> _pendingEventPasses = [];
        private readonly Dictionary<Reservation, ReservationDocument> _unlinkedReservations = new(ReferenceEqualityComparer.Instance);
        private readonly Dictionary<Festival, FestivalDocument> _unlinkedFestivals = new(ReferenceEqualityComparer.Instance);

        public async Task EnsureDictionariesAsync()
        {
            if (_dictionariesLoaded)
            {
                return;
            }

            _dictionariesLoaded = true;
            foreach (var document in await ReadAllAsync(Equipment))
            {
                Materialize(document);
            }

            foreach (var document in await ReadAllAsync(TicketTypes))
            {
                Materialize(document);
            }

            foreach (var document in await ReadAllAsync(SeatTypes))
            {
                Materialize(document);
            }

            foreach (var document in await ReadAllAsync(EventPassTypes))
            {
                Materialize(document);
            }

            foreach (var document in await ReadAllAsync(EventCategories))
            {
                Materialize(document);
            }

            foreach (var document in await ReadAllAsync(AdditionalServices))
            {
                Materialize(document);
            }

            foreach (var document in await ReadAllAsync(HallTypes))
            {
                Materialize(document);
            }
        }

        public async Task<List<TDocument>> ReadAsync<TDocument>(IMongoCollection<TDocument> collection, FilterDefinition<TDocument> filter, SortDefinition<TDocument>? sort = null, int? skip = null, int? limit = null)
        {
            var find = Session == null ? collection.Find(filter) : collection.Find(Session, filter);
            if (sort != null)
            {
                find = find.Sort(sort);
            }

            if (skip != null)
            {
                find = find.Skip(skip);
            }

            if (limit != null)
            {
                find = find.Limit(limit);
            }

            return await find.ToListAsync();
        }

        public async Task<long> CountAsync<TDocument>(IMongoCollection<TDocument> collection, FilterDefinition<TDocument> filter)
        {
            return Session == null
                ? await collection.CountDocumentsAsync(filter)
                : await collection.CountDocumentsAsync(Session, filter);
        }

        public async Task<bool> AnyAsync<TDocument>(IMongoCollection<TDocument> collection, FilterDefinition<TDocument> filter)
        {
            var find = Session == null ? collection.Find(filter) : collection.Find(Session, filter);
            return await find.Limit(1).AnyAsync();
        }

        public async Task<List<TResult>> AggregateAsync<TDocument, TResult>(IMongoCollection<TDocument> collection, PipelineDefinition<TDocument, TResult> pipeline)
        {
            var cursor = Session == null
                ? await collection.AggregateAsync(pipeline)
                : await collection.AggregateAsync(Session, pipeline);
            return await cursor.ToListAsync();
        }

        private Task<List<TDocument>> ReadAllAsync<TDocument>(IMongoCollection<TDocument> collection)
        {
            return ReadAsync(collection, Builders<TDocument>.Filter.Empty);
        }

        public async Task<List<TEntity>> LoadAsync<TDocument, TEntity>(IEnumerable<TDocument> documents, Func<TDocument, TEntity> materialize)
        {
            await EnsureDictionariesAsync();
            var entities = documents.Select(materialize).ToList();
            await ResolveAsync();
            return entities;
        }

        public async Task ResolveAsync()
        {
            await EnsureDictionariesAsync();
            while (true)
            {
                var users = _pendingUsers.Where(id => !TrackedUsers.ContainsKey(id)).Select(UserIds.ToDocumentId).ToList();
                var events = _pendingEvents.Where(id => !TrackedEvents.ContainsKey(id)).ToList();
                var ticketEvents = _pendingTicketEvents.Where(id => !TrackedTickets.ContainsKey(id)).ToList();
                var festivals = _pendingFestivals.Where(id => !TrackedFestivals.ContainsKey(id)).ToList();
                var partners = _pendingPartners.Where(id => !TrackedPartners.ContainsKey(id)).ToList();
                var eventPasses = _pendingEventPasses.Where(id => !TrackedEventPasses.ContainsKey(id)).ToList();
                _pendingUsers.Clear();
                _pendingEvents.Clear();
                _pendingTicketEvents.Clear();
                _pendingFestivals.Clear();
                _pendingPartners.Clear();
                _pendingEventPasses.Clear();

                if (users.Count == 0 && events.Count == 0 && ticketEvents.Count == 0 && festivals.Count == 0 && partners.Count == 0 && eventPasses.Count == 0)
                {
                    break;
                }

                if (users.Count > 0)
                {
                    foreach (var document in await ReadAsync(Users, Builders<UserDocument>.Filter.In(document => document.Id, users)))
                    {
                        Materialize(document);
                    }
                }

                if (events.Count > 0 || ticketEvents.Count > 0)
                {
                    var filter = Builders<EventDocument>.Filter.Or(
                        Builders<EventDocument>.Filter.In(document => document.Id, events),
                        Builders<EventDocument>.Filter.ElemMatch(document => document.Tickets, Builders<TicketDocument>.Filter.In(ticket => ticket.TicketId, ticketEvents)));
                    foreach (var document in await ReadAsync(Events, filter))
                    {
                        Materialize(document);
                    }
                }

                if (festivals.Count > 0)
                {
                    foreach (var document in await ReadAsync(Festivals, Builders<FestivalDocument>.Filter.In(document => document.Id, festivals)))
                    {
                        Materialize(document);
                    }
                }

                if (partners.Count > 0)
                {
                    foreach (var document in await ReadAsync(Partners, Builders<PartnerDocument>.Filter.In(document => document.Id, partners)))
                    {
                        Materialize(document);
                    }
                }

                if (eventPasses.Count > 0)
                {
                    foreach (var document in await ReadAsync(EventPasses, Builders<EventPassDocument>.Filter.In(document => document.Id, eventPasses)))
                    {
                        Materialize(document);
                    }
                }
            }

            LinkAll();
        }

        public void RequireUser(string userId)
        {
            if (!string.IsNullOrEmpty(userId) && !TrackedUsers.ContainsKey(userId))
            {
                _pendingUsers.Add(userId);
            }
        }

        public void RequireEvent(int eventId)
        {
            if (!TrackedEvents.ContainsKey(eventId))
            {
                _pendingEvents.Add(eventId);
            }
        }

        public void RequireTicket(int ticketId)
        {
            if (!TrackedTickets.ContainsKey(ticketId))
            {
                _pendingTicketEvents.Add(ticketId);
            }
        }

        public void RequireFestival(int festivalId)
        {
            if (!TrackedFestivals.ContainsKey(festivalId))
            {
                _pendingFestivals.Add(festivalId);
            }
        }

        public void RequirePartner(int partnerId)
        {
            if (!TrackedPartners.ContainsKey(partnerId))
            {
                _pendingPartners.Add(partnerId);
            }
        }

        public void RequireEventPass(int eventPassId)
        {
            if (!TrackedEventPasses.ContainsKey(eventPassId))
            {
                _pendingEventPasses.Add(eventPassId);
            }
        }

        private void Track(object entity, object document)
        {
            _documents[entity] = document;
            _snapshots[entity] = document.ToBsonDocument(document.GetType());
            RememberKeys(entity);
        }

        public User Materialize(UserDocument document)
        {
            var id = UserIds.ToEntityId(document.Id);
            if (TrackedUsers.TryGetValue(id, out var tracked))
            {
                return tracked;
            }

            var user = new User
            {
                Id = id,
                Name = document.Name,
                Surname = document.Surname,
                Email = document.Email,
                PasswordHash = document.PasswordHash,
                Role = document.Role,
                RegisteredDate = document.RegisteredDate,
                DateOfBirth = document.DateOfBirth,
                PhotoName = document.PhotoName,
                Street = document.Address.Street,
                HouseNumber = document.Address.HouseNumber,
                FlatNumber = document.Address.FlatNumber,
                ZipCode = document.Address.ZipCode,
                City = document.Address.City,
                PhoneNumber = document.Address.PhoneNumber
            };
            TrackedUsers[id] = user;
            Track(user, document);
            return user;
        }

        public TicketType Materialize(TicketTypeDocument document)
        {
            if (TrackedTicketTypes.TryGetValue(document.Id, out var tracked))
            {
                return tracked;
            }

            var entity = new TicketType { Id = document.Id, Name = document.Name, IsDeleted = document.IsDeleted, DeleteDate = document.DeleteDate };
            TrackedTicketTypes[entity.Id] = entity;
            Track(entity, document);
            return entity;
        }

        public SeatType Materialize(SeatTypeDocument document)
        {
            if (TrackedSeatTypes.TryGetValue(document.Id, out var tracked))
            {
                return tracked;
            }

            var entity = new SeatType
            {
                Id = document.Id,
                Name = document.Name,
                Description = document.Description,
                AddtionalPaymentPercentage = document.AdditionalPaymentPercentage,
                SeatColor = document.SeatColor,
                IsDeleted = document.IsDeleted,
                DeleteDate = document.DeleteDate
            };
            TrackedSeatTypes[entity.Id] = entity;
            Track(entity, document);
            return entity;
        }

        public EventPassType Materialize(EventPassTypeDocument document)
        {
            if (TrackedEventPassTypes.TryGetValue(document.Id, out var tracked))
            {
                return tracked;
            }

            var entity = new EventPassType
            {
                Id = document.Id,
                Name = document.Name,
                ValidityPeriodInMonths = document.ValidityPeriodInMonths,
                Price = document.Price,
                RenewalDiscountPercentage = document.RenewalDiscountPercentage,
                IsDeleted = document.IsDeleted,
                DeleteDate = document.DeleteDate
            };
            TrackedEventPassTypes[entity.Id] = entity;
            Track(entity, document);
            return entity;
        }

        public EventCategory Materialize(EventCategoryDocument document)
        {
            if (TrackedEventCategories.TryGetValue(document.Id, out var tracked))
            {
                return tracked;
            }

            var entity = new EventCategory
            {
                Id = document.Id,
                Name = document.Name,
                Icon = document.Icon,
                Color = document.Color,
                IsDeleted = document.IsDeleted,
                DeleteDate = document.DeleteDate
            };
            TrackedEventCategories[entity.Id] = entity;
            Track(entity, document);
            return entity;
        }

        public AdditionalServices Materialize(AdditionalServicesDocument document)
        {
            if (TrackedAdditionalServices.TryGetValue(document.Id, out var tracked))
            {
                return tracked;
            }

            var entity = new AdditionalServices
            {
                Id = document.Id,
                Name = document.Name,
                Description = document.Description,
                Price = document.Price,
                IsDeleted = document.IsDeleted,
                DeleteDate = document.DeleteDate
            };
            TrackedAdditionalServices[entity.Id] = entity;
            Track(entity, document);
            return entity;
        }

        public Equipment Materialize(EquipmentDocument document)
        {
            if (TrackedEquipment.TryGetValue(document.Id, out var tracked))
            {
                return tracked;
            }

            var entity = new Equipment { Id = document.Id, Name = document.Name, Description = document.Description };
            TrackedEquipment[entity.Id] = entity;
            Track(entity, document);
            return entity;
        }

        public HallType Materialize(HallTypeDocument document)
        {
            if (TrackedHallTypes.TryGetValue(document.Id, out var tracked))
            {
                return tracked;
            }

            var entity = new HallType
            {
                Id = document.Id,
                HallTypeGuid = document.Guid,
                Name = document.Name,
                Description = document.Description,
                PhotoName = document.PhotoName,
                IsDeleted = document.IsDeleted,
                DeleteDate = document.DeleteDate,
                Equipments = document.Equipment
                    .Where(equipment => TrackedEquipment.ContainsKey(equipment.EquipmentId))
                    .Select(equipment => TrackedEquipment[equipment.EquipmentId])
                    .ToList()
            };
            TrackedHallTypes[entity.Id] = entity;
            Track(entity, document);
            return entity;
        }

        public Hall Materialize(HallDocument document)
        {
            if (TrackedHalls.TryGetValue(document.Id, out var tracked))
            {
                return tracked;
            }

            var hall = new Hall
            {
                Id = document.Id,
                DefaultId = document.Id,
                HallNr = document.HallNr,
                Floor = document.Floor,
                RentalPricePerHour = document.RentalPricePerHour,
                IsCopy = false,
                IsVisible = document.IsVisible,
                HallViewFileName = document.HallViewFileName,
                MaxNumberOfSeats = document.MaxNumberOfSeats,
                NumberOfSeats = document.NumberOfSeats,
                MaxNumberOfSeatsRows = document.MaxSeatsRows,
                MaxNumberOfSeatsColumns = document.MaxSeatsColumns,
                TotalLength = document.Size.TotalLength,
                TotalWidth = document.Size.TotalWidth,
                StageLength = (float?)document.Size.StageLength,
                StageWidth = (float?)document.Size.StageWidth,
                HallTypeId = document.Type.TypeId
            };
            AttachHallDetails(hall, document.Seats);
            Track(hall, document);
            return hall;
        }

        private Hall MaterializeCopy(HallCopyDocument document)
        {
            if (TrackedHalls.TryGetValue(document.HallId, out var tracked))
            {
                return tracked;
            }

            var hall = new Hall
            {
                Id = document.HallId,
                DefaultId = document.DefaultHallId,
                HallNr = document.HallNr,
                Floor = document.Floor,
                RentalPricePerHour = document.RentalPricePerHour,
                IsCopy = true,
                IsVisible = false,
                HallViewFileName = document.HallViewFileName,
                MaxNumberOfSeats = document.MaxNumberOfSeats,
                NumberOfSeats = document.NumberOfSeats,
                MaxNumberOfSeatsRows = document.MaxSeatsRows,
                MaxNumberOfSeatsColumns = document.MaxSeatsColumns,
                TotalLength = document.Size.TotalLength,
                TotalWidth = document.Size.TotalWidth,
                StageLength = (float?)document.Size.StageLength,
                StageWidth = (float?)document.Size.StageWidth,
                HallTypeId = document.Type.TypeId
            };
            AttachHallDetails(hall, document.Seats);
            return hall;
        }

        private void AttachHallDetails(Hall hall, List<SeatDocument> seats)
        {
            TrackedHalls[hall.Id] = hall;
            if (TrackedHallTypes.TryGetValue(hall.HallTypeId, out var hallType))
            {
                hall.Type = hallType;
            }

            hall.Seats = seats.Select(seatDocument => MaterializeSeat(seatDocument, hall)).ToList();
        }

        private Seat MaterializeSeat(SeatDocument document, Hall hall)
        {
            if (TrackedSeats.TryGetValue(document.SeatId, out var tracked))
            {
                return tracked;
            }

            var seat = new Seat
            {
                Id = document.SeatId,
                SeatNr = document.SeatNr,
                Row = document.Row,
                Column = document.Column,
                GridRow = document.GridRow,
                GridColumn = document.GridColumn,
                SeatTypeId = document.SeatType.TypeId,
                HallId = hall.Id,
                Hall = hall
            };
            if (TrackedSeatTypes.TryGetValue(seat.SeatTypeId, out var seatType))
            {
                seat.SeatType = seatType;
            }

            TrackedSeats[seat.Id] = seat;
            return seat;
        }

        public Event Materialize(EventDocument document)
        {
            if (TrackedEvents.TryGetValue(document.Id, out var tracked))
            {
                return tracked;
            }

            var entity = new Event
            {
                Id = document.Id,
                EventGuid = document.Guid,
                Name = document.Name,
                ShortDescription = document.ShortDescription,
                LongDescription = document.LongDescription,
                AddDate = document.AddDate,
                StartDate = document.StartDate,
                EndDate = document.EndDate,
                PhotoName = document.PhotoName,
                IsDeleted = document.IsDeleted,
                DeleteDate = document.DeleteDate,
                CategoryId = document.Category.CategoryId,
                HallId = document.Hall.HallId
            };
            TrackedEvents[entity.Id] = entity;
            if (TrackedEventCategories.TryGetValue(entity.CategoryId, out var category))
            {
                entity.Category = category;
            }

            entity.Hall = MaterializeCopy(document.Hall);
            entity.Tickets = document.Tickets.Select(ticket => MaterializeTicket(ticket, entity)).ToList();
            Track(entity, document);
            return entity;
        }

        private Ticket MaterializeTicket(TicketDocument document, Event owner)
        {
            if (TrackedTickets.TryGetValue(document.TicketId, out var tracked))
            {
                return tracked;
            }

            var ticket = new Ticket
            {
                Id = document.TicketId,
                Price = document.Price,
                IsDeleted = document.IsDeleted,
                DeleteDate = document.DeleteDate,
                TicketTypeId = document.TypeId,
                EventId = owner.Id,
                Event = owner,
                FestivalId = document.FestivalId
            };
            if (TrackedTicketTypes.TryGetValue(ticket.TicketTypeId, out var ticketType))
            {
                ticket.TicketType = ticketType;
            }

            if (ticket.FestivalId is int festivalId)
            {
                RequireFestival(festivalId);
            }

            TrackedTickets[ticket.Id] = ticket;
            return ticket;
        }

        public Festival Materialize(FestivalDocument document)
        {
            if (TrackedFestivals.TryGetValue(document.Id, out var tracked))
            {
                return tracked;
            }

            var entity = new Festival
            {
                Id = document.Id,
                FestivalGuid = document.Guid,
                Name = document.Name,
                ShortDescription = document.ShortDescription,
                LongDescription = document.LongDescription,
                AddDate = document.AddDate,
                StartDate = document.StartDate,
                EndDate = document.EndDate,
                PhotoName = document.PhotoName,
                IsDeleted = document.IsDeleted,
                DeleteDate = document.DeleteDate
            };
            TrackedFestivals[entity.Id] = entity;
            foreach (var reference in document.Events)
            {
                RequireEvent(reference.EventId);
            }

            foreach (var reference in document.Partners)
            {
                RequirePartner(reference.PartnerId);
            }

            _unlinkedFestivals[entity] = document;
            Track(entity, document);
            return entity;
        }

        public Partner Materialize(PartnerDocument document)
        {
            if (TrackedPartners.TryGetValue(document.Id, out var tracked))
            {
                return tracked;
            }

            var entity = new Partner
            {
                Id = document.Id,
                PartnerGuid = document.Guid,
                Name = document.Name,
                Kind = document.Kind,
                PhotoName = document.PhotoName,
                IsDeleted = document.IsDeleted,
                DeleteDate = document.DeleteDate
            };
            TrackedPartners[entity.Id] = entity;
            Track(entity, document);
            return entity;
        }

        public Reservation Materialize(ReservationDocument document)
        {
            if (TrackedReservations.TryGetValue(document.Id, out var tracked))
            {
                return tracked;
            }

            var entity = new Reservation
            {
                Id = document.Id,
                ReservationGuid = document.Guid,
                UserId = UserIds.ToEntityId(document.UserId),
                TicketId = document.Ticket.TicketId,
                EventPassId = document.EventPassId,
                StartDate = document.StartDate,
                EndDate = document.EndDate,
                TicketImagesFolder = document.TicketImagesFolder,
                TicketPDFFileName = document.TicketPDFFileName,
                PaymentType = document.Payment.PaymentType,
                PaymentAmount = document.Payment.Amount,
                TotalDiscount = document.Payment.Discount,
                TotalAdditionalPaymentAmount = document.Payment.AdditionalAmount,
                TotalAddtionalPaymentPercentage = document.Payment.AdditionalPercentage,
                ReservationDate = document.Payment.PaidAt,
                IsDeleted = document.IsDeleted,
                DeleteDate = document.DeleteDate
            };
            TrackedReservations[entity.Id] = entity;
            RequireUser(entity.UserId);
            RequireEvent(document.EventId);
            RequireTicket(entity.TicketId);
            if (entity.EventPassId is int eventPassId)
            {
                RequireEventPass(eventPassId);
            }

            _unlinkedReservations[entity] = document;
            Track(entity, document);
            return entity;
        }

        public EventPass Materialize(EventPassDocument document)
        {
            if (TrackedEventPasses.TryGetValue(document.Id, out var tracked))
            {
                return tracked;
            }

            var entity = new EventPass
            {
                Id = document.Id,
                EventPassGuid = document.Guid,
                UserId = UserIds.ToEntityId(document.UserId),
                PassTypeId = document.PassType.TypeId,
                StartDate = document.StartDate,
                RenewalDate = document.RenewalDate,
                EndDate = document.EndDate,
                EventPassJPGName = document.EventPassJPGName,
                EventPassPDFName = document.EventPassPDFName,
                PaymentType = document.Payment.PaymentType,
                PaymentAmount = document.Payment.Amount,
                TotalDiscount = document.Payment.Discount,
                TotalDiscountPercentage = document.Payment.DiscountPercentage,
                PaymentDate = document.Payment.PaidAt,
                IsDeleted = document.IsDeleted,
                DeleteDate = document.DeleteDate
            };
            TrackedEventPasses[entity.Id] = entity;
            if (TrackedEventPassTypes.TryGetValue(entity.PassTypeId, out var passType))
            {
                entity.PassType = passType;
            }

            RequireUser(entity.UserId);
            Track(entity, document);
            return entity;
        }

        public HallRent Materialize(HallRentDocument document)
        {
            if (TrackedHallRents.TryGetValue(document.Id, out var tracked))
            {
                return tracked;
            }

            var entity = new HallRent
            {
                Id = document.Id,
                HallRentGuid = document.Guid,
                UserId = UserIds.ToEntityId(document.UserId),
                StartDate = document.StartDate,
                EndDate = document.EndDate,
                HallRentPDFName = document.HallRentPDFName,
                PaymentType = document.Payment.PaymentType,
                PaymentAmount = document.Payment.Amount,
                RentDate = document.Payment.PaidAt,
                IsDeleted = document.IsDeleted,
                DeleteDate = document.DeleteDate,
                HallId = document.Hall.HallId
            };
            TrackedHallRents[entity.Id] = entity;
            entity.Hall = MaterializeCopy(document.Hall);
            entity.AdditionalServices = document.Services
                .Where(service => TrackedAdditionalServices.ContainsKey(service.ServiceId))
                .Select(service => TrackedAdditionalServices[service.ServiceId])
                .ToList();
            RequireUser(entity.UserId);
            Track(entity, document);
            return entity;
        }

        public News Materialize(NewsDocument document)
        {
            if (TrackedNews.TryGetValue(document.Id, out var tracked))
            {
                return tracked;
            }

            var entity = new News
            {
                Id = document.Id,
                NewsGuid = document.Guid,
                Title = document.Title,
                PublicationDate = document.PublicationDate,
                ShortDescription = document.ShortDescription,
                LongDescription = document.LongDescription,
                PhotoName = document.PhotoName
            };
            TrackedNews[entity.Id] = entity;
            Track(entity, document);
            return entity;
        }

        public FAQ Materialize(FaqDocument document)
        {
            if (TrackedFaqs.TryGetValue(document.Id, out var tracked))
            {
                return tracked;
            }

            var entity = new FAQ { Id = document.Id, Question = document.Question, Answer = document.Answer };
            TrackedFaqs[entity.Id] = entity;
            Track(entity, document);
            return entity;
        }
    }
}
