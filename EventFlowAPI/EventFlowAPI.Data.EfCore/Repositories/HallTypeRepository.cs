using EventFlowAPI.Data.EfCore.Repositories.BaseRepositories;
using EventFlowAPI.DB.Entities;
using EventFlowAPI.Data.EfCore.Queries;
using EventFlowAPI.Logic.Query;
using EventFlowAPI.Logic.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace EventFlowAPI.Data.EfCore.Repositories
{
    public sealed class HallTypeRepository(DbContext context) : EntityRepository<HallType>(context), IHallTypeRepository
    {
        private IQueryable<HallType> WithEquipment => Table.Include(ht => ht.Equipments);

        public override Task<HallType?> GetByIdAsync(int id)
        {
            return WithEquipment.FirstOrDefaultAsync(ht => ht.Id == id);
        }

        public Task<IReadOnlyList<HallType>> GetPageAsync(HallTypeQuery query)
        {
            return ToListAsync(WithEquipment.Where(ht => !ht.IsDeleted)
                                            .ByName(query)
                                            .SortBy(query.SortBy, query.SortDirection)
                                            .GetPage(query.PageNumber, query.PageSize));
        }

        public Task<bool> ActiveNameExistsAsync(string name, int? excludedId = null)
        {
            return Table.AnyAsync(ht => ht.Id != excludedId && !ht.IsDeleted && ht.Name.ToLower() == name.ToLower());
        }

        public Task<bool> IsUsedAsync(int id)
        {
            return _context.Set<Hall>().AnyAsync(h => h.HallTypeId == id);
        }
    }
}
