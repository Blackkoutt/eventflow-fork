using Aspire.Hosting.ApplicationModel;

var builder = DistributedApplication.CreateBuilder(args);

var sqlServer = builder.AddSqlServer("sqlserver")
    .WithDataVolume()
    .WithLifetime(ContainerLifetime.Persistent)
    .WithDbGate(dbGate => dbGate.WithHostPort(3000).WithLifetime(ContainerLifetime.Persistent));
var sqlServerDatabase = sqlServer.AddDatabase("MSSQLEventFlowDB", "EventFlow");

builder.AddPostgres("postgres")
    .WithDataVolume()
    .WithLifetime(ContainerLifetime.Persistent)
    .WithDbGate(dbGate => dbGate.WithHostPort(3000).WithLifetime(ContainerLifetime.Persistent))
    .AddDatabase("PostgresEventFlowDB", "eventflow");

builder.AddMongoDB("mongodb")
    .WithDataVolume()
    .WithLifetime(ContainerLifetime.Persistent)
    .WithDbGate(dbGate => dbGate.WithHostPort(3000).WithLifetime(ContainerLifetime.Persistent))
    .AddDatabase("MongoEventFlowDB", "eventflow");

var api = builder.AddDotnetProject("api", "../EventFlowAPI/EventFlowAPI.csproj")
    .WithHttpHealthCheck("/health")
    .WithReference(sqlServerDatabase)
    .WithEnvironment("Database__Provider", "SqlServer")
    .WithEnvironment("Database__ApplyMigrations", "true")
    .WaitFor(sqlServerDatabase);

builder.AddViteApp("client", "../../EventFlowClient")
    .WithNpm()
    .WithEndpoint("http", endpoint => endpoint.Port = 5173)
    .WithEnvironment("VITE_API_URL", ReferenceExpression.Create($"{api.GetEndpoint("https")}/api"))
    .WithReference(api)
    .WaitFor(api);

builder.Build().Run();
