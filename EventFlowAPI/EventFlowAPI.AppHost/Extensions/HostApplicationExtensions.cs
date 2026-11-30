using Aspire.Hosting.Dotnet;
using EventFlowAPI.AppHost.Configuration;
using Microsoft.Extensions.Hosting;

namespace EventFlowAPI.AppHost.Extensions
{
    internal static class HostApplicationExtensions
    {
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
            var options = builder.Configuration.GetConfiguration<FrontendOptions>(FrontendOptions.Section);

            builder.AddViteApp("client", "../../EventFlowClient")
                .WithNpm()
                .WithEndpoint("http", endpoint => endpoint.Port = options.Port)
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
