using EventFlowAPI.DB.Entities.Enums;
using EventFlowAPI.Logic.DTO.Statistics.RequestDto;
using EventFlowAPI.Logic.DTO.Statistics.ResponseDto;
using EventFlowAPI.Logic.Helpers;
using EventFlowAPI.Logic.Repositories.Interfaces;
using EventFlowAPI.Logic.Services.OtherServices.Interfaces;
using EventFlowAPI.Logic.UnitOfWork;

namespace EventFlowAPI.Logic.Services.OtherServices.Services
{
    /// <summary>
    /// Builds the admin statistics. Counts and sums are computed by the database; only the records of the
    /// requested period are loaded where a breakdown (by type, hall, user, ...) is needed.
    /// </summary>
    public class StatisticsService(IUnitOfWork unitOfWork) : IStatisticsService
    {
        private readonly IUnitOfWork _unitOfWork = unitOfWork;

        private const int MAX_ELEMENTS_IN_PLOT = 5;
        private const int MIN_MAX_ELEMENTS_IN_PLOT = 3;

        public async Task<StatisticsResponseDto> GenerateStatistics(StatisticsRequestDto statisticsRequestDto)
        {
            var startDate = statisticsRequestDto.StartDate;
            var endDate = statisticsRequestDto.EndDate;

            return new StatisticsResponseDto
            {
                StartDate = startDate,
                EndDate = endDate,
                TotalIncome = await GenerateDefaultIncomeStatistics(startDate, endDate),
                HallRentStatistics = statisticsRequestDto.IncludeStatisticsAboutHallRent ? await GenerateStatisticsAboutHallRent(startDate, endDate) : null,
                EventStatistics = statisticsRequestDto.IncludeStatisticsAboutEvent ? await GenerateStatisticsAboutEvents(startDate, endDate) : null,
                EventPassStatistics = statisticsRequestDto.IncludeStatisticsAboutEventPasses ? await GenerateStatisticsAboutEventPasses(startDate, endDate) : null,
                FestivalStatistics = statisticsRequestDto.IncludeStatisticsAboutFestivals ? await GenerateStatisticsAboutFestivals(startDate, endDate) : null,
                ReservationStatistics = statisticsRequestDto.IncludeStatisticsAboutReservations ? await GenerateStatisticsAboutReservations(startDate, endDate) : null,
                PaymentStatistics = statisticsRequestDto.IncludeStatisticsAboutPayments ? await GenerateStatisticsAboutPayments(startDate, endDate) : null,
                UserStatistics = statisticsRequestDto.IncludeStatisticsAboutUsers ? await GenerateStatisticsAboutUsers(startDate, endDate) : null,
            };
        }

        private async Task<(PaymentSummary HallRents, PaymentSummary EventPasses, PaymentSummary Reservations)> GetPaymentSummaries(DateTime startDate, DateTime endDate)
        {
            return (await _unitOfWork.HallRents.GetPaymentSummaryAsync(startDate, endDate),
                    await _unitOfWork.EventPasses.GetPaymentSummaryAsync(startDate, endDate),
                    await _unitOfWork.Reservations.GetPaymentSummaryAsync(startDate, endDate));
        }

        private async Task<TotalIncomeStatistics> GenerateDefaultIncomeStatistics(DateTime startDate, DateTime endDate)
        {
            var (hallRents, eventPasses, reservations) = await GetPaymentSummaries(startDate, endDate);

            return new TotalIncomeStatistics
            {
                HallRentsIncome = Math.Round((double)hallRents.Total, 2),
                EventPassesIncome = Math.Round((double)eventPasses.Total, 2),
                ReservationsIncome = Math.Round((double)reservations.Total, 2),
                TotalIncome = Math.Round((double)(hallRents.Total + eventPasses.Total + reservations.Total), 2),
            };
        }

        private async Task<UserStatistics> GenerateStatisticsAboutUsers(DateTime startDate, DateTime endDate)
        {
            return new UserStatistics
            {
                TotalUsersCount = await _unitOfWork.Users.CountAsync(),
                NewRegistredUsersCount = await _unitOfWork.Users.CountRegisteredInPeriodAsync(startDate, endDate),
                UsersAgeAvg = (int)(await _unitOfWork.Users.GetAverageAgeAsync() ?? 0)
            };
        }

        private async Task<PaymentStatistics> GenerateStatisticsAboutPayments(DateTime startDate, DateTime endDate)
        {
            var (hallRents, eventPasses, reservations) = await GetPaymentSummaries(startDate, endDate);
            PaymentSummary[] summaries = [hallRents, eventPasses, reservations];

            var paymentTypesDict = PaymentTypeCatalogue.All
                                    .ToDictionary(
                                        x => x.Name,
                                        x => (double)summaries.Sum(s => s.CountByType.GetValueOrDefault((PaymentType)x.Id)))
                                    .OrderByDescending(x => x.Value)
                                    .Take(MAX_ELEMENTS_IN_PLOT)
                                    .ToDictionary();

            return new PaymentStatistics
            {
                PaymentsCount = summaries.Sum(s => s.Count),
                TotalTransactionsCost = (double)summaries.Sum(s => s.Total),
                PaymentTypesDict = paymentTypesDict
            };
        }

        private async Task<ReservationStatistics> GenerateStatisticsAboutReservations(DateTime startDate, DateTime endDate)
        {
            var newReservations = await _unitOfWork.Reservations.GetMadeInPeriodAsync(startDate, endDate);
            var festivalReservationsCount = newReservations.Count(r => r.Ticket.FestivalId != null);
            var eventReservationsCount = newReservations.Count(r => r.Ticket.FestivalId == null);

            var reservationTicketsTypesDict = newReservations.GroupBy(r => r.Ticket.TicketTypeId)
                                                .ToDictionary(group => group.First().Ticket.TicketType.Name, group => (double)group.Count())
                                                .OrderByDescending(x => x.Value)
                                                .Take(MAX_ELEMENTS_IN_PLOT)
                                                .ToDictionary();

            var reservationSeatTypesDict = newReservations.SelectMany(r => r.Seats)
                                            .GroupBy(s => s.SeatTypeId)
                                            .ToDictionary(group => group.First().SeatType.Name, group => (double)group.Count())
                                            .OrderByDescending(x => x.Value)
                                            .Take(MAX_ELEMENTS_IN_PLOT)
                                            .ToDictionary();

            return new ReservationStatistics
            {
                AllNewReservationsCount = newReservations.Count,
                AllCanceledReservationsCount = await _unitOfWork.Reservations.CountCancelledAsync(),
                AllNewFestivalReservationsCount = festivalReservationsCount,
                AllNewEventReservationsCount = eventReservationsCount,
                ReservationFestivalEventsDict = new Dictionary<string, double>
                {
                    { "Wydarzenia", eventReservationsCount },
                    { "Festiwale", festivalReservationsCount }
                },
                ReservationTicketsTypesDict = reservationTicketsTypesDict,
                ReservationSeatTypesDict = reservationSeatTypesDict
            };
        }

        private async Task<FestivalStatistics> GenerateStatisticsAboutFestivals(DateTime startDate, DateTime endDate)
        {
            var festivals = await _unitOfWork.Festivals.GetTakingPlaceInPeriodAsync(startDate, endDate);
            var festivalIds = festivals.Select(f => f.Id).ToList();
            var income = await _unitOfWork.Reservations.GetFestivalTicketIncomeAsync(festivalIds);
            TicketIncome IncomeOf(int festivalId)
            {
                return income.GetValueOrDefault(festivalId) ?? new TicketIncome(0, 0);
            }

            int durationAvgInMinutes = 0;
            int eventsAvg = 0;
            if (festivals.Count > 0)
            {
                durationAvgInMinutes = (int)(festivals.Sum(f => (f.EndDate - f.StartDate).TotalMinutes) / festivals.Count);
                eventsAvg = festivals.Sum(f => f.Events.Count) / festivals.Count;
            }

            var mostPopularFestivalsDict = festivals.OrderByDescending(f => IncomeOf(f.Id).ReservationsCount)
                                                    .Take(MAX_ELEMENTS_IN_PLOT)
                                                    .ToDictionary(f => f.Name, f => (double)IncomeOf(f.Id).ReservationsCount);

            var mostProfitableFestivalsDict = festivals.OrderByDescending(f => IncomeOf(f.Id).Total)
                                                       .Take(MAX_ELEMENTS_IN_PLOT)
                                                       .ToDictionary(f => f.Name, f => (double)Math.Round(IncomeOf(f.Id).Total, 2));

            return new FestivalStatistics
            {
                AllAddedFestivalsCount = await _unitOfWork.Festivals.CountAddedInPeriodAsync(startDate, endDate),
                AllFestivalsThatTookPlaceInTimePeriod = festivals.Count,
                AllCanceledFestivalsCount = await _unitOfWork.Festivals.CountCancelledInPeriodAsync(startDate, endDate),
                DurationAvg = durationAvgInMinutes,
                EventCountAvg = eventsAvg,
                TotalFestivalsIncome = (double)Math.Round(income.Values.Sum(i => i.Total), 2),
                MostPopularFestivals = mostPopularFestivalsDict,
                MostProfitableFestivals = mostProfitableFestivalsDict,
                OrganizatorFestivalsDict = await GetTopPartners(PartnerKind.Organizer, festivalIds),
                MediaPatronFestivalsDict = await GetTopPartners(PartnerKind.MediaPatron, festivalIds),
                SponsorFestivalsDict = await GetTopPartners(PartnerKind.Sponsor, festivalIds)
            };
        }

        private async Task<Dictionary<string, double>> GetTopPartners(PartnerKind kind, IEnumerable<int> festivalIds)
        {
            return (await _unitOfWork.Partners.CountFestivalsAsync(kind, festivalIds))
                        .ToDictionary(p => p.Name, p => (double)p.FestivalCount)
                        .OrderByDescending(p => p.Value)
                        .Take(MIN_MAX_ELEMENTS_IN_PLOT)
                        .ToDictionary();
        }

        private async Task<EventPassStatistics> GenerateStatisticsAboutEventPasses(DateTime startDate, DateTime endDate)
        {
            var boughtEventPasses = await _unitOfWork.EventPasses.GetBoughtInPeriodAsync(startDate, endDate);
            var renewedEventPasses = await _unitOfWork.EventPasses.GetRenewedInPeriodAsync(startDate, endDate);
            var newOrRenewedEventPasses = boughtEventPasses.UnionBy(renewedEventPasses, ep => ep.Id).ToList();

            var mostBoughtEventPassTypesDict = newOrRenewedEventPasses.GroupBy(ep => ep.PassTypeId)
                                                .OrderByDescending(g => g.Count())
                                                .Take(MAX_ELEMENTS_IN_PLOT)
                                                .ToDictionary(group => group.First().PassType.Name, group => (double)group.Count());

            var mostProfitableEventsPassTypeDict = newOrRenewedEventPasses.GroupBy(ep => ep.PassTypeId)
                                                .ToDictionary(g => g.First().PassType.Name, g => (double)Math.Round(g.Sum(ep => ep.PaymentAmount), 2))
                                                .OrderByDescending(ep => ep.Value)
                                                .Take(MAX_ELEMENTS_IN_PLOT)
                                                .ToDictionary();

            return new EventPassStatistics
            {
                AllBougthEventPassesCount = boughtEventPasses.Count,
                AllRenewedEventPassesCount = renewedEventPasses.Count,
                AllCanceledEventPassesCount = await _unitOfWork.EventPasses.CountCancelledInPeriodAsync(startDate, endDate),
                TotalEventPassesIncome = (double)Math.Round(newOrRenewedEventPasses.Sum(ep => ep.PaymentAmount), 2),
                EventPassTypeDict = mostBoughtEventPassTypesDict,
                MostProfitableEventsPassTypeDict = mostProfitableEventsPassTypeDict
            };
        }

        private async Task<EventStatistics> GenerateStatisticsAboutEvents(DateTime startDate, DateTime endDate)
        {
            var events = await _unitOfWork.Events.GetTakingPlaceInPeriodAsync(startDate, endDate);
            var income = await _unitOfWork.Reservations.GetEventTicketIncomeAsync(events.Select(e => e.Id));
            TicketIncome IncomeOf(int eventId)
            {
                return income.GetValueOrDefault(eventId) ?? new TicketIncome(0, 0);
            }

            int durationAvgInMinutes = 0;
            if (events.Count > 0)
                durationAvgInMinutes = (int)(events.Sum(e => (e.EndDate - e.StartDate).TotalMinutes) / events.Count);

            var mostPopularEventsDict = events.OrderByDescending(e => IncomeOf(e.Id).ReservationsCount)
                                              .Take(MAX_ELEMENTS_IN_PLOT)
                                              .ToDictionary(e => e.Name, e => (double)IncomeOf(e.Id).ReservationsCount);

            var mostProfitableEventsDict = events.OrderByDescending(e => IncomeOf(e.Id).Total)
                                                 .Take(MAX_ELEMENTS_IN_PLOT)
                                                 .ToDictionary(e => e.Name, e => (double)Math.Round(IncomeOf(e.Id).Total, 2));

            var eventHallDict = events.GroupBy(e => e.Hall.HallNr)
                                      .OrderByDescending(g => g.Count())
                                      .Take(MAX_ELEMENTS_IN_PLOT)
                                      .ToDictionary(group => $"{group.Key}", group => (double)group.Count());

            var eventCategoryDict = events.GroupBy(e => e.CategoryId)
                                          .OrderByDescending(g => g.Count())
                                          .Take(MAX_ELEMENTS_IN_PLOT)
                                          .ToDictionary(group => group.First().Category.Name, group => (double)group.Count());

            return new EventStatistics
            {
                AllAddedEventsCount = await _unitOfWork.Events.CountAddedInPeriodAsync(startDate, endDate),
                AllEventsThatTookPlaceInTimePeriod = events.Count,
                AllCanceledEventsCount = await _unitOfWork.Events.CountCancelledInPeriodAsync(startDate, endDate),
                DurationAvg = durationAvgInMinutes,
                TotalEventsIncome = (double)Math.Round(income.Values.Sum(i => i.Total), 2),
                MostPopularEvents = mostPopularEventsDict,
                MostProfitableEvents = mostProfitableEventsDict,
                EventHallDict = eventHallDict,
                EventCategoryDict = eventCategoryDict,
            };
        }

        private async Task<HallRentStatistics> GenerateStatisticsAboutHallRent(DateTime startDate, DateTime endDate)
        {
            var booked = await _unitOfWork.HallRents.GetPaymentSummaryAsync(startDate, endDate);
            var hallRents = await _unitOfWork.HallRents.GetTakingPlaceInPeriodAsync(startDate, endDate);

            int durationAvgInMinutes = 0;
            if (hallRents.Count > 0)
                durationAvgInMinutes = (int)(hallRents.Sum(hr => (hr.EndDate - hr.StartDate).TotalMinutes) / hallRents.Count);

            var userReservationsDict = hallRents.GroupBy(hr => hr.UserId)
                                                .OrderByDescending(g => g.Count())
                                                .Take(MAX_ELEMENTS_IN_PLOT)
                                                .ToDictionary(group => $"{group.First().User.Name} {group.First().User.Surname}", group => (double)group.Count());

            var hallReservationsDict = hallRents.GroupBy(hr => hr.Hall.DefaultId)
                                                .OrderByDescending(g => g.Count())
                                                .Take(MAX_ELEMENTS_IN_PLOT)
                                                .ToDictionary(group => $"{group.First().Hall.HallNr}", group => (double)group.Count());

            var hallTypeReservationsDict = hallRents.GroupBy(hr => hr.Hall.HallTypeId)
                                                    .OrderByDescending(g => g.Count())
                                                    .Take(MAX_ELEMENTS_IN_PLOT)
                                                    .ToDictionary(group => group.First().Hall.Type.Name, group => (double)group.Count());

            var additionalServicesReservationsDict = hallRents.SelectMany(hr => hr.AdditionalServices)
                                                              .GroupBy(service => service.Id)
                                                              .OrderByDescending(g => g.Count())
                                                              .Take(MAX_ELEMENTS_IN_PLOT)
                                                              .ToDictionary(group => group.First().Name, group => (double)group.Count());

            return new HallRentStatistics
            {
                AllAddedHallRentsCount = booked.Count,
                AllHallRentsThatTookPlaceInTimePeriod = hallRents.Count,
                AllCanceledHallRentsCount = await _unitOfWork.HallRents.CountCancelledInPeriodAsync(startDate, endDate),
                DurationAvg = durationAvgInMinutes,
                TotalHallRentsIncome = (double)Math.Round(hallRents.Sum(hr => hr.PaymentAmount), 2),
                UserReservationsDict = userReservationsDict,
                HallReservationsDict = hallReservationsDict,
                HallTypeReservationsDict = hallTypeReservationsDict,
                HallAddtionalServicesReservationsDict = additionalServicesReservationsDict
            };
        }
    }
}
