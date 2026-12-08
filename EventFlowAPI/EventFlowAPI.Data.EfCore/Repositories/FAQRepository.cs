using EventFlowAPI.Data.EfCore.Repositories.BaseRepositories;
using EventFlowAPI.DB.Entities;
using EventFlowAPI.Data.EfCore.Queries;
using EventFlowAPI.Logic.Query;
using EventFlowAPI.Logic.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace EventFlowAPI.Data.EfCore.Repositories
{
    public sealed class FAQRepository(DbContext context) : EntityRepository<FAQ>(context), IFAQRepository
    {
        public Task<IReadOnlyList<FAQ>> GetPageAsync(FAQQuery query)
        {
            return ToListAsync(Table.SortBy(query.SortBy, query.SortDirection)
                                    .GetPage(query.PageNumber, query.PageSize));
        }

        public Task<bool> QuestionExistsAsync(string question, int? excludedId = null)
        {
            return Table.AnyAsync(f => f.Id != excludedId && f.Question.ToLower() == question.ToLower());
        }
    }
}
