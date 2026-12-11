using EventFlowAPI.Data.Mongo.Context;
using EventFlowAPI.Data.Mongo.Serialization;
using EventFlowAPI.Logic.UnitOfWork;
using Microsoft.Extensions.DependencyInjection;
using MongoDB.Driver;

namespace EventFlowAPI.Data.Mongo
{
    public static class MongoServiceCollectionExtensions
    {
        public static IServiceCollection AddMongoDatabase(this IServiceCollection services, string connectionString)
        {
            MongoSerialization.Register();
            var url = MongoUrl.Create(connectionString);
            var databaseName = string.IsNullOrEmpty(url.DatabaseName) ? "eventflow" : url.DatabaseName;

            services.AddSingleton<IMongoClient>(_ => new MongoClient(url));
            services.AddSingleton(provider => provider.GetRequiredService<IMongoClient>().GetDatabase(databaseName));
            services.AddScoped<MongoContext>();
            services.AddTransient<IUnitOfWork, MongoUnitOfWork>();
            services.AddScoped<IDatabaseInitializer, MongoDatabaseInitializer>();
            return services;
        }
    }
}
