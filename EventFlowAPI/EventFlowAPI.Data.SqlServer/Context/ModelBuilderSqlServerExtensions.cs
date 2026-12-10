using EventFlowAPI.DB.Entities;
using Microsoft.EntityFrameworkCore;

namespace EventFlowAPI.Data.SqlServer.Context
{
    internal static class ModelBuilderSqlServerExtensions
    {
        internal static void AddSqlServerSequences(this ModelBuilder modelBuilder)
        {
            modelBuilder.HasSequence<int>("EventIdSequence").StartsAt(13);
            modelBuilder.Entity<Event>().Property(x => x.Id).UseSequence("EventIdSequence");

            modelBuilder.HasSequence<int>("FestivalIdSequence").StartsAt(4);
            modelBuilder.Entity<Festival>().Property(x => x.Id).UseSequence("FestivalIdSequence");
        }

        internal static void AddSqlServerEnumConversions(this ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<User>().Property(x => x.Role).HasConversion<string>().HasMaxLength(20);
            modelBuilder.Entity<Partner>().Property(x => x.Kind).HasConversion<string>().HasMaxLength(20);
        }
    }
}
