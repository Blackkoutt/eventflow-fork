using EventFlowAPI.AppHost.Configuration;
using Microsoft.Extensions.Hosting;

namespace EventFlowAPI.AppHost.Extensions
{
    internal static class DatabaseExtensions
    {
        internal static IResourceBuilder<SqlServerDatabaseResource> AddSqlServerContainer(this IDistributedApplicationBuilder builder)
        {
            var sqlServer = builder.AddSqlServer("sqlserver")
                .WithDataVolume("eventflow-sqlserver-data")
                .WithLifetime(ContainerLifetime.Persistent)
                .WithDbGate(dbGate => dbGate.ConfigureDbGate());

            return sqlServer.AddDatabase("MSSQLEventFlowDB", databaseName: "EventFlow");
        }

        internal static IResourceBuilder<PostgresDatabaseResource> AddPostgresContainer(this IDistributedApplicationBuilder builder)
        {
            var postgres = builder.AddPostgres("postgres")
                .WithDataVolume("eventflow-postgres-data")
                .WithLifetime(ContainerLifetime.Persistent)
                .WithDbGate(dbGate => dbGate.ConfigureDbGate());

            return postgres.AddDatabase("PostgresEventFlowDB", databaseName: "eventflow");
        }

        internal static IResourceBuilder<MongoDBDatabaseResource> AddMongoContainer(this IDistributedApplicationBuilder builder)
        {
            var mongo = builder.AddMongoDB("mongodb")
                .WithReplicaSet()
                .WithArgs("--setParameter", "tlsWithholdClientCertificate=true")
                .WithDataVolume("eventflow-mongodb-data")
                .WithLifetime(ContainerLifetime.Persistent)
                .WithDbGate(dbGate => dbGate.ConfigureDbGate());

            return mongo.AddDatabase("MongoEventFlowDB", databaseName: "eventflow");
        }

        private static IResourceBuilder<DbGateContainerResource> ConfigureDbGate(this IResourceBuilder<DbGateContainerResource> dbGate)
        {
            var options = dbGate.ApplicationBuilder.Configuration.GetConfiguration<DbGateOptions>(DbGateOptions.Section);

            return dbGate
                .WithHostPort(options.Port)
                .WithLifetime(ContainerLifetime.Persistent);
        }
    }
}
