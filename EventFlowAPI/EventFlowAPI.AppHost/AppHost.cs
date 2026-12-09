using EventFlowAPI.AppHost.Extensions;
using EventFlowAPI.AppHost.Primitives;

var builder = DistributedApplication.CreateBuilder(args);

builder.RunDockerDesktop();

var databases = new Databases(
    builder.AddSqlServerContainer(),
    builder.AddPostgresContainer(),
    builder.AddMongoContainer());

var api = builder.AddApi(databases);

builder.AddFrontend(api);

builder.Build().Run();
