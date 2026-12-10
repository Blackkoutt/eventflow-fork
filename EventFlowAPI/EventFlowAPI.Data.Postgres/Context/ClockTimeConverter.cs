using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace EventFlowAPI.Data.Postgres.Context
{
    internal sealed class ClockTimeConverter() : ValueConverter<DateTime, DateTime>(
        value => DateTime.SpecifyKind(value, DateTimeKind.Unspecified),
        value => DateTime.SpecifyKind(value, DateTimeKind.Unspecified));
}
