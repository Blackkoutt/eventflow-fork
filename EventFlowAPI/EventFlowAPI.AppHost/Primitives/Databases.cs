namespace EventFlowAPI.AppHost.Primitives
{
    internal sealed record Databases(
        IResourceBuilder<SqlServerDatabaseResource> SqlServer,
        IResourceBuilder<PostgresDatabaseResource> PostgreSql,
        IResourceBuilder<MongoDBDatabaseResource> MongoDb);
}
