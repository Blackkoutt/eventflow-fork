using EventFlowAPI.Data.EfCore.Repositories;
using EventFlowAPI.Logic.Repositories.Interfaces;

namespace EventFlowAPI.Data.EfCore
{
    public class EfCoreRepositoryFactory
    {
        public virtual IEventRepository CreateEvents(DbContext context)
        {
            return new EventRepository(context);
        }

        public virtual IHallRentRepository CreateHallRents(DbContext context)
        {
            return new HallRentRepository(context);
        }
    }
}
