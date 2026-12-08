using EventFlowAPI.Logic.UnitOfWork;
using Microsoft.Extensions.DependencyInjection;

namespace EventFlowAPI.Data.EfCore
{
    public static class EfCoreServiceCollectionExtensions
    {
        public static IServiceCollection AddEfCoreUnitOfWork<TContext>(this IServiceCollection services) where TContext : DbContext
        {
            services.AddTransient<IUnitOfWork>(provider => new UnitOfWork(provider.GetRequiredService<TContext>()));
            return services;
        }
    }
}
