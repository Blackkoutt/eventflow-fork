using EventFlowAPI.Logic.UnitOfWork;
using Microsoft.Extensions.DependencyInjection;

namespace EventFlowAPI.Data.EfCore
{
    public static class EfCoreServiceCollectionExtensions
    {
        public static IServiceCollection AddEfCoreUnitOfWork<TContext>(this IServiceCollection services, EfCoreRepositoryFactory? repositories = null) where TContext : DbContext
        {
            var repositoryFactory = repositories ?? new EfCoreRepositoryFactory();
            services.AddTransient<IUnitOfWork>(provider => new UnitOfWork(provider.GetRequiredService<TContext>(), repositoryFactory));
            return services;
        }
    }
}
