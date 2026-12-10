using System.Globalization;

namespace EventFlowAPI.Data.Mongo.Context
{
    internal static class UserIds
    {
        private const string NumericPrefix = "00000000-0000-0000-0000-";

        public static Guid ToDocumentId(string userId)
        {
            if (Guid.TryParse(userId, out var guid))
            {
                return guid;
            }

            if (long.TryParse(userId, NumberStyles.None, CultureInfo.InvariantCulture, out var number))
            {
                return Guid.Parse(NumericPrefix + number.ToString("D12", CultureInfo.InvariantCulture));
            }

            throw new FormatException($"The user id '{userId}' cannot be stored as a UUID.");
        }

        public static string ToEntityId(Guid documentId)
        {
            var text = documentId.ToString("D");
            if (text.StartsWith(NumericPrefix, StringComparison.Ordinal))
            {
                return long.Parse(text[NumericPrefix.Length..], CultureInfo.InvariantCulture).ToString(CultureInfo.InvariantCulture);
            }

            return text;
        }
    }
}
