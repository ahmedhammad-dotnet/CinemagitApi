
using CinemagitApi.Models;
using CinemagitApi.Repository.IRepository;

namespace CinemagitApi.Repository
{
    public class CinemaHallReposirory : Repository<CinemaHall>, ICinemaHallReposirory
    {
        private readonly ApplicationDbContext dbContext;
        public CinemaHallReposirory(ApplicationDbContext dbContext) : base(dbContext)
        {
            this.dbContext = dbContext;
        }
    }
}
