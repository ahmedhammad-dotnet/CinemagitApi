
using CinemagitApi.Models;
using CinemagitApi.Repository.IRepository;

namespace CinemagitApi.Repository
{
    public class StaffRepository : Repository<Staff>, IStaffRepository
    {
        private readonly ApplicationDbContext dbContext;
        public StaffRepository(ApplicationDbContext dbContext) : base(dbContext)
        {
            this.dbContext = dbContext;
        }
    }
}
