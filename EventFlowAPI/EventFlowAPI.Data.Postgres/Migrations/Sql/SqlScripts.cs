using System.Reflection;

namespace EventFlowAPI.Data.Postgres.Migrations.Sql
{
    internal static class SqlScripts
    {
        internal static string Drop => Read("00_Drop.sql");

        internal static string Schema => Read("01_Schema.sql");

        internal static string AppLayer => Read("02_AppLayer.sql");

        private static string Read(string fileName)
        {
            var assembly = Assembly.GetExecutingAssembly();
            var resourceName = assembly.GetManifestResourceNames().Single(name => name.EndsWith($".{fileName}", StringComparison.Ordinal));
            using var stream = assembly.GetManifestResourceStream(resourceName)!;
            using var reader = new StreamReader(stream);
            return reader.ReadToEnd();
        }
    }
}
