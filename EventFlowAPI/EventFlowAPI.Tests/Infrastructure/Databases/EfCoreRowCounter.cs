using System.Reflection;
using Microsoft.EntityFrameworkCore;

namespace EventFlowAPI.Tests.Infrastructure
{
    public static class EfCoreRowCounter
    {
        private static readonly MethodInfo SetMethod = typeof(DbContext).GetMethod(nameof(DbContext.Set), Type.EmptyTypes)!;

        public static async Task<Dictionary<string, int>> CountAsync(DbContext context)
        {
            var result = new Dictionary<string, int>();
            foreach (var entityType in context.Model.GetEntityTypes())
            {
                if (entityType.HasSharedClrType || entityType.IsOwned() || entityType.FindPrimaryKey() == null)
                {
                    continue;
                }

                var set = (IQueryable<object>)SetMethod.MakeGenericMethod(entityType.ClrType).Invoke(context, null)!;
                result[entityType.ClrType.Name] = await set.CountAsync();
            }

            return result;
        }
    }
}
