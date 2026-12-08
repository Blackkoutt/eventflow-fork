using EventFlowAPI.Data.EfCore.Repositories.BaseRepositories;
using EventFlowAPI.DB.Entities;
using EventFlowAPI.Data.EfCore.Queries;
using EventFlowAPI.Logic.Query;
using EventFlowAPI.Logic.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace EventFlowAPI.Data.EfCore.Repositories
{
    public sealed class NewsRepository(DbContext context) : EntityRepository<News>(context), INewsRepository
    {
        public Task<IReadOnlyList<News>> GetPageAsync(NewsQuery query)
        {
            return ToListAsync(Table.SortBy(query.SortBy, query.SortDirection)
                                    .GetPage(query.PageNumber, query.PageSize));
        }

        public Task<bool> TitleExistsAsync(string title, int? excludedId = null)
        {
            return Table.AnyAsync(n => n.Id != excludedId && n.Title.ToLower() == title.ToLower());
        }
    }
}
