using EventFlowAPI.Data.SqlServer.Context;
using EventFlowAPI.Data.SqlServer.Repositories.BaseRepositories;
using EventFlowAPI.DB.Entities;
using EventFlowAPI.Data.SqlServer.Queries;
using EventFlowAPI.Logic.Query;
using EventFlowAPI.Logic.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace EventFlowAPI.Data.SqlServer.Repositories
{
    public sealed class ReservationRepository(APIContext context) : EntityRepository<Reservation>(context), IReservationRepository
    {
        private IQueryable<Reservation> WithDetails => _context.Reservation
                                                        .Include(r => r.User)
                                                        .Include(r => r.Seats)
                                                            .ThenInclude(s => s.SeatType)
                                                        .Include(r => r.Ticket)
                                                            .ThenInclude(t => t.TicketType)
                                                        .Include(r => r.Ticket)
                                                            .ThenInclude(t => t.Event)
                                                                .ThenInclude(e => e.Hall)
                                                        .Include(r => r.Ticket)
                                                            .ThenInclude(t => t.Event)
                                                                .ThenInclude(e => e.Category)
                                                        .Include(r => r.Ticket)
                                                            .ThenInclude(t => t != null ? t.Festival : null)
                                                        .AsSplitQuery();

        private IQueryable<Reservation> Active => WithDetails.Where(r => !r.IsDeleted && r.EndDate > DateTime.Now);
        public override Task<Reservation?> GetByIdAsync(int id)
        {
            return WithDetails.FirstOrDefaultAsync(r => r.Id == id);
        }

        public Task<IReadOnlyList<Reservation>> GetPageAsync(ReservationQuery query, string? userId = null)
        {
            var reservations = WithDetails.ByQuery(query);
            if (userId != null)
            {
                reservations = reservations.Where(r => r.UserId == userId);
            }
            return ToListAsync(reservations.GetPage(query.PageNumber, query.PageSize));
        }

        public Task<IReadOnlyList<Reservation>> GetByGuidAsync(Guid reservationGuid)
        {
            return ToListAsync(WithDetails.Where(r => r.ReservationGuid == reservationGuid));
        }

        public Task<IReadOnlyList<Reservation>> GetOtherFestivalReservationsAsync(int excludedReservationId, string userId, int festivalId)
        {
            return ToListAsync(WithDetails.Where(r => r.Id != excludedReservationId &&
                                                      r.UserId == userId &&
                                                      r.Ticket.FestivalId == festivalId));
        }

        public Task<IReadOnlyList<Reservation>> GetActiveForEventAsync(int eventId)
        {
            return ToListAsync(Active.Where(r => r.Ticket.EventId == eventId));
        }

        public Task<IReadOnlyList<Reservation>> GetActiveForFestivalAsync(int festivalId)
        {
            return ToListAsync(Active.Where(r => r.Ticket.FestivalId == festivalId));
        }

        public Task<IReadOnlyList<Reservation>> GetFinishedForFestivalAsync(int festivalId)
        {
            return ToListAsync(WithDetails.Where(r => r.EndDate < DateTime.Now && !r.IsDeleted && r.Ticket.FestivalId == festivalId));
        }

        public Task<IReadOnlyList<Reservation>> GetActiveInHallsAsync(IEnumerable<int> hallIds)
        {
            var idList = hallIds.Distinct().ToList();
            return ToListAsync(Active.Where(r => idList.Contains(r.Ticket.Event.HallId)));
        }

        public Task<IReadOnlyList<Reservation>> GetActiveForDefaultHallAsync(int? defaultHallId)
        {
            return ToListAsync(Active.Where(r => r.Ticket.Event.Hall.DefaultId == defaultHallId));
        }

        public Task<IReadOnlyList<Reservation>> GetActiveForEventPassAsync(int eventPassId)
        {
            return ToListAsync(Active.Where(r => r.EventPassId == eventPassId));
        }

        public async Task<IReadOnlySet<int>> GetActiveReservedSeatIdsAsync(int eventId)
        {
            var seatIds = await Table.Where(r => !r.IsDeleted && r.EndDate >= DateTime.Now && r.Ticket.EventId == eventId)
                                     .SelectMany(r => r.Seats.Select(s => s.Id))
                                     .Distinct()
                                     .ToListAsync();
            return seatIds.ToHashSet();
        }

        public async Task<PaymentSummary> GetPaymentSummaryAsync(DateTime startDate, DateTime endDate)
        {
            var groups = await Table.Where(r => r.ReservationDate >= startDate && r.ReservationDate <= endDate &&
                                                !r.IsDeleted && r.EventPassId == null)
                                    .GroupBy(r => r.PaymentType)
                                    .Select(g => new { Type = g.Key, Count = g.Count(), Total = g.Sum(r => r.PaymentAmount) })
                                    .ToListAsync();
            return new PaymentSummary(groups.Sum(g => g.Total), groups.Sum(g => g.Count), groups.ToDictionary(g => g.Type, g => g.Count));
        }

        public Task<IReadOnlyList<Reservation>> GetMadeInPeriodAsync(DateTime startDate, DateTime endDate)
        {
            return ToListAsync(Table.AsNoTracking()
                                    .Include(r => r.Ticket)
                                        .ThenInclude(t => t.TicketType)
                                    .Include(r => r.Seats)
                                        .ThenInclude(s => s.SeatType)
                                    .AsSplitQuery()
                                    .Where(r => r.ReservationDate >= startDate && r.ReservationDate <= endDate && !r.IsDeleted));
        }

        public Task<int> CountCancelledAsync()
        {
            return Table.CountAsync(r => r.IsDeleted);
        }

        public async Task<IReadOnlyDictionary<int, TicketIncome>> GetEventTicketIncomeAsync(IEnumerable<int> eventIds)
        {
            var idList = eventIds.Distinct().ToList();
            var rows = await Paid.Where(r => r.Ticket.FestivalId == null && idList.Contains(r.Ticket.EventId))
                                 .GroupBy(r => r.Ticket.EventId)
                                 .Select(g => new { Id = g.Key, Count = g.Count(), Total = g.Sum(r => r.PaymentAmount) })
                                 .ToListAsync();
            return rows.ToDictionary(r => r.Id, r => new TicketIncome(r.Count, r.Total));
        }

        public async Task<IReadOnlyDictionary<int, TicketIncome>> GetFestivalTicketIncomeAsync(IEnumerable<int> festivalIds)
        {
            var idList = festivalIds.Distinct().Select(id => (int?)id).ToList();
            var rows = await Paid.Where(r => r.Ticket.FestivalId != null && idList.Contains(r.Ticket.FestivalId))
                                 .GroupBy(r => r.Ticket.FestivalId!.Value)
                                 .Select(g => new { Id = g.Key, Count = g.Count(), Total = g.Sum(r => r.PaymentAmount) })
                                 .ToListAsync();
            return rows.ToDictionary(r => r.Id, r => new TicketIncome(r.Count, r.Total));
        }

        private IQueryable<Reservation> Paid => Table.Where(r => !r.IsDeleted && r.EventPassId == null && !r.Ticket.IsDeleted);
    }
}
