using QuestPDF.Drawing;
using QuestPDF.Infrastructure;

namespace EventFlowAPI.Extensions
{
    public static class BuilderExtensionsPdf
    {
        public static void AddPdfGeneration(this WebApplicationBuilder builder)
        {
            QuestPDF.Settings.License = LicenseType.Community;

            foreach (var font in builder.Configuration.GetSection("Assets:Fonts").GetChildren())
            {
                if (font.Value is null)
                {
                    continue;
                }

                var fontPath = Path.GetFullPath(font.Value, builder.Environment.ContentRootPath);
                if (!File.Exists(fontPath))
                {
                    continue;
                }

                using var fontStream = File.OpenRead(fontPath);
                FontManager.RegisterFontWithCustomName(font.Key.Split('-')[0], fontStream);
            }
        }
    }
}
