using Microsoft.Extensions.Configuration;

namespace Microsoft.Extensions.Hosting
{
    public static class ConfigurationValueExtensions
    {
        public static T GetConfiguration<T>(this IConfiguration configuration, string key)
        {
            var section = configuration.GetSection(key);

            if (!section.Exists())
            {
                throw new InvalidOperationException($"Missing configuration value '{key}'");
            }

            return section.Get<T>()!;
        }

        public static T GetConfiguration<T>(this IHostApplicationBuilder builder, string key)
        {
            return builder.Configuration.GetConfiguration<T>(key);
        }
    }
}
