using EventFlowAPI.Data.EfCore;
using EventFlowAPI.Data.Postgres.Context;
using EventFlowAPI.Data.Postgres.Repositories;
using EventFlowAPI.Logic.UnitOfWork;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Npgsql;
using Npgsql.NameTranslation;
using EventFlowAPI.DB.Entities.Enums;

namespace EventFlowAPI.Data.Postgres
{
    public static class PostgresServiceCollectionExtensions
    {
        public static IServiceCollection AddPostgresDatabase(this IServiceCollection services, string connectionString)
        {
            services.AddDbContext<PostgresContext>(options => options.UsePostgres(connectionString));
            services.AddEfCoreUnitOfWork<PostgresContext>(new PostgresRepositoryFactory());
            services.AddScoped<IDatabaseInitializer, PostgresDatabaseInitializer>();
            return services;
        }

        private static readonly NpgsqlNullNameTranslator EnumNameTranslator = new();

        internal static DbContextOptionsBuilder UsePostgres(this DbContextOptionsBuilder options, string connectionString)
        {
            var connection = new NpgsqlConnectionStringBuilder(connectionString) { SearchPath = "app,public", Timezone = "UTC" };
            return options.UseNpgsql(connection.ConnectionString, npgsql => npgsql
                .MapEnum<Roles>("UserRole", nameTranslator: EnumNameTranslator)
                .MapEnum<PartnerKind>("PartnerKind", nameTranslator: EnumNameTranslator)
                .MapEnum<PaymentType>("PaymentMethod", nameTranslator: EnumNameTranslator));
        }
    }
}
