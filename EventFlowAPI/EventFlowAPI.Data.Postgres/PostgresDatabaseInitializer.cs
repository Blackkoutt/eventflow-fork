using EventFlowAPI.Data.Postgres.Context;
using EventFlowAPI.Data.Seed;
using EventFlowAPI.DB.Entities;
using EventFlowAPI.Logic.UnitOfWork;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace EventFlowAPI.Data.Postgres
{
    internal sealed class PostgresDatabaseInitializer(PostgresContext context) : IDatabaseInitializer
    {
        public async Task InitializeAsync(CancellationToken cancellationToken = default)
        {
            context.Database.SetCommandTimeout(TimeSpan.FromMinutes(5));
            await context.Database.MigrateAsync(cancellationToken);
            await ReloadTypesAsync(cancellationToken);

            if (await context.Set<User>().AnyAsync(cancellationToken))
            {
                return;
            }

            await SeedAsync(cancellationToken);
        }

        private async Task ReloadTypesAsync(CancellationToken cancellationToken)
        {
            var connection = (NpgsqlConnection)context.Database.GetDbConnection();
            await context.Database.OpenConnectionAsync(cancellationToken);
            try
            {
                await connection.ReloadTypesAsync(cancellationToken);
            }
            finally
            {
                await context.Database.CloseConnectionAsync();
            }
        }

        private async Task SeedAsync(CancellationToken cancellationToken)
        {
            var seed = new SeedData();
            context.AddRange(seed.Users);
            context.AddRange(seed.FAQs);
            context.AddRange(seed.News);
            context.AddRange(seed.Partners);
            context.AddRange(seed.AdditionalServices);
            context.AddRange(seed.Equipment);
            context.AddRange(seed.EventCategories);
            context.AddRange(seed.EventPassTypes);
            context.AddRange(seed.HallTypes);
            context.AddRange(seed.SeatTypes);
            context.AddRange(seed.TicketTypes);
            context.AddRange(seed.Festivals);
            context.AddRange(seed.Halls);
            context.AddRange(seed.HallTypeEquipment);
            context.AddRange(seed.FestivalPartners);
            context.AddRange(seed.Events);
            context.AddRange(seed.Seats);
            context.AddRange(seed.EventPasses);
            context.AddRange(seed.HallRents);
            context.AddRange(seed.Tickets);
            context.AddRange(seed.FestivalEvents);
            context.AddRange(seed.HallRentAdditionalServices);
            context.AddRange(seed.Reservations);
            context.AddRange(seed.ReservationSeats);

            await using var transaction = await context.Database.BeginTransactionAsync(cancellationToken);
            await context.SaveChangesAsync(cancellationToken);
            await context.Database.ExecuteSqlRawAsync("SELECT app.reset_sequences()", cancellationToken);
            await transaction.CommitAsync(cancellationToken);
            context.ChangeTracker.Clear();
        }
    }
}
