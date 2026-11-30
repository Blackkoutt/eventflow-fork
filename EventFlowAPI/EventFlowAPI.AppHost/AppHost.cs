using EventFlowAPI.AppHost.Extensions;

var builder = DistributedApplication.CreateBuilder(args);

builder.RunDockerDesktop();

var sqlServerDatabase = builder.AddSqlServerContainer();
builder.AddPostgresContainer();
builder.AddMongoContainer();

var api = builder.AddApi(sqlServerDatabase);

builder.AddFrontend(api);

builder.Build().Run();
