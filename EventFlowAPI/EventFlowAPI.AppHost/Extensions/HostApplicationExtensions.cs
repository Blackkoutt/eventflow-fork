using Aspire.Hosting.Dotnet;

namespace EventFlowAPI.AppHost.Extensions
{
    internal static class HostApplicationExtensions
    {
        private const int FrontendPort = 5173;

        internal static IResourceBuilder<DotnetProjectResource> AddApi(this IDistributedApplicationBuilder builder, IResourceBuilder<SqlServerDatabaseResource> database)
        {
            return builder.AddDotnetProject("api", "../EventFlowAPI/EventFlowAPI.csproj")
                .WithReference(database)
                .WithEnvironment("Database__Provider", "SqlServer")
                .WithEnvironment("Database__ApplyMigrations", "true")
                .WaitFor(database)
                .WithSwaggerLink()
                .WithHttpHealthCheck("/health")
                .WithExternalHttpEndpoints();
        }

        internal static void AddFrontend(this IDistributedApplicationBuilder builder, IResourceBuilder<DotnetProjectResource> api)
        {
            builder.AddViteApp("client", "../../EventFlowClient")
                .WithNpm()
                .WithEndpoint("http", endpoint => endpoint.Port = FrontendPort)
                .WithEnvironment("VITE_API_URL", ReferenceExpression.Create($"{api.GetEndpoint("https")}/api"))
                .WithReference(api)
                .WaitFor(api);
        }

        private static IResourceBuilder<DotnetProjectResource> WithSwaggerLink(this IResourceBuilder<DotnetProjectResource> project)
        {
            return project.WithUrlForEndpoint("https", url =>
            {
                url.DisplayText = "Swagger";
                url.Url = "/swagger";
            });
        }
    }
}
