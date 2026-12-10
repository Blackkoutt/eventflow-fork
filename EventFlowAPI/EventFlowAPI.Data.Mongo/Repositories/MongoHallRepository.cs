using EventFlowAPI.DB.Entities;
using EventFlowAPI.Data.Mongo.Context;
using EventFlowAPI.Data.Mongo.Documents;
using EventFlowAPI.Logic.Query;
using EventFlowAPI.Logic.Repositories.Interfaces;
using MongoDB.Driver;

namespace EventFlowAPI.Data.Mongo.Repositories
{
    internal sealed class MongoHallRepository(MongoContext context) : MongoRepository<Hall>(context), IHallRepository
    {
        public override async Task<Hall?> GetByIdAsync(int id)
        {
            return await Context.FindHallAsync(id);
        }

        public override void Delete(Hall entity)
        {
            if (!entity.IsCopy)
            {
                base.Delete(entity);
                return;
            }

            foreach (var eventEntity in Context.TrackedEvents.Values.Where(eventEntity => ReferenceEquals(eventEntity.Hall, entity) && eventEntity.HallId != entity.Id))
            {
                eventEntity.Hall = Context.TrackedHalls.GetValueOrDefault(eventEntity.HallId)!;
            }

            foreach (var hallRent in Context.TrackedHallRents.Values.Where(hallRent => ReferenceEquals(hallRent.Hall, entity) && hallRent.HallId != entity.Id))
            {
                hallRent.Hall = Context.TrackedHalls.GetValueOrDefault(hallRent.HallId)!;
            }

            foreach (var seat in entity.Seats)
            {
                Context.Remove(seat);
            }

            Context.Remove(entity);
        }

        public async Task<IReadOnlyList<Hall>> GetPageAsync(HallQuery query)
        {
            var documents = await Context.ReadAsync(Context.Halls, Builders<HallDocument>.Filter.Eq(document => document.IsVisible, true), Builders<HallDocument>.Sort.Ascending(document => document.Id));
            var halls = (await Context.LoadAsync(documents, Context.Materialize)).Where(hall => !Context.IsDeleted(hall)).ToList();
            if (query.RentFromDate != null && query.RentToDate != null && halls.Count > 0)
            {
                var ids = halls.Select(hall => hall.Id).ToList();
                var events = await Context.ReadAsync(Context.Events, Builders<EventDocument>.Filter.In(document => document.Hall.HallId, ids));
                await Context.LoadAsync(events, Context.Materialize);
                var hallRents = await Context.ReadAsync(Context.HallRents, Builders<HallRentDocument>.Filter.In(document => document.Hall.HallId, ids));
                await Context.LoadAsync(hallRents, Context.Materialize);
            }

            return halls.AsQueryable().ByQuery(query).GetPage(query.PageNumber, query.PageSize).ToList();
        }

        public async Task<bool> VisibleHallNrExistsAsync(int hallNr, int? excludedId = null)
        {
            var filter = Builders<HallDocument>.Filter.Eq(document => document.IsVisible, true) &
                         Builders<HallDocument>.Filter.Eq(document => document.HallNr, hallNr);
            if (excludedId != null)
            {
                filter &= Builders<HallDocument>.Filter.Ne(document => document.Id, excludedId.Value);
            }

            return await Context.AnyAsync(Context.Halls, filter);
        }

        public async Task<int?> GetDefaultIdAsync(int hallId)
        {
            if (Context.TrackedHalls.TryGetValue(hallId, out var tracked))
            {
                return Context.IsDeleted(tracked) ? null : tracked.DefaultId;
            }

            if (await Context.AnyAsync(Context.Halls, Builders<HallDocument>.Filter.Eq(document => document.Id, hallId)))
            {
                return hallId;
            }

            var owner = (await Context.ReadAsync(Context.Events, Builders<EventDocument>.Filter.Eq(document => document.Hall.HallId, hallId), limit: 1)).FirstOrDefault();
            if (owner != null)
            {
                return owner.Hall.DefaultHallId;
            }

            var rent = (await Context.ReadAsync(Context.HallRents, Builders<HallRentDocument>.Filter.Eq(document => document.Hall.HallId, hallId), limit: 1)).FirstOrDefault();
            return rent?.Hall.DefaultHallId;
        }

        public async Task<IReadOnlyList<Hall>> GetCopiesAsync(int defaultHallId, int excludedId)
        {
            await Context.FindHallAsync(defaultHallId);
            var events = await Context.ReadAsync(Context.Events, Builders<EventDocument>.Filter.Eq(document => document.Hall.DefaultHallId, defaultHallId));
            await Context.LoadAsync(events, Context.Materialize);
            var hallRents = await Context.ReadAsync(Context.HallRents, Builders<HallRentDocument>.Filter.Eq(document => document.Hall.DefaultHallId, defaultHallId));
            await Context.LoadAsync(hallRents, Context.Materialize);
            return Context.TrackedHalls.Values
                .Where(hall => hall.Id != excludedId && hall.DefaultId == defaultHallId && !Context.IsDeleted(hall))
                .OrderBy(hall => hall.Id)
                .ToList();
        }

        public Task<Hall> AddCopyAsync(Hall source)
        {
            Context.Detach(source);
            source.Id = 0;
            source.Seats = source.Seats.Select(seat => new Seat
            {
                SeatNr = seat.SeatNr,
                Row = seat.Row,
                GridRow = seat.GridRow,
                Column = seat.Column,
                GridColumn = seat.GridColumn,
                SeatTypeId = seat.SeatTypeId,
            }).ToList();
            source.Events = [];
            source.Rents = [];
            source.IsCopy = true;
            source.IsVisible = false;

            Context.Add(source);
            return Task.FromResult(source);
        }

        public void DeleteSeats(Hall hall)
        {
            foreach (var seat in hall.Seats.ToList())
            {
                hall.Seats.Remove(seat);
                Context.Remove(seat);
            }
        }
    }
}
