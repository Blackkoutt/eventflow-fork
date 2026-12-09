using Aspire.Hosting.Dotnet;
using EventFlowAPI.AppHost.Configuration;
using EventFlowAPI.AppHost.Primitives;
using Microsoft.Extensions.Hosting;

namespace EventFlowAPI.AppHost.Extensions
{
    internal static class HostApplicationExtensions
    {
        internal static IResourceBuilder<DotnetProjectResource> AddApi(this IDistributedApplicationBuilder builder, Databases databases)
        {
            var options = builder.Configuration.GetConfiguration<DatabaseOptions>(DatabaseOptions.Section);

            var api = builder.AddDotnetProject("api", "../EventFlowAPI/EventFlowAPI.csproj")
                .WithEnvironment("Database__Provider", options.Provider.ToString())
                .WithEnvironment("Database__Initialize", "true")
                .WithSwaggerLink()
                .WithHttpHealthCheck("/health")
                .WithExternalHttpEndpoints();

            return options.Provider switch
            {
                DatabaseProvider.SqlServer => api.WithReference(databases.SqlServer).WaitFor(databases.SqlServer),
                DatabaseProvider.PostgreSql => api.WithReference(databases.PostgreSql).WaitFor(databases.PostgreSql),
                DatabaseProvider.MongoDb => api.WithReference(databases.MongoDb).WaitFor(databases.MongoDb),
                _ => throw new InvalidOperationException($"Unknown database provider '{options.Provider}'.")
            };
        }

        internal static void AddFrontend(this IDistributedApplicationBuilder builder, IResourceBuilder<DotnetProjectResource> api)
        {
            var options = builder.Configuration.GetConfiguration<FrontendOptions>(FrontendOptions.Section);

            builder.AddViteApp("client", "../../EventFlowClient")
                .WithNpm()
                .WithHttpsDeveloperCertificate()
                .WithEndpoint("http", endpoint =>
                {
                    endpoint.UriScheme = "https";
                    endpoint.Port = options.Port;
                })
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
