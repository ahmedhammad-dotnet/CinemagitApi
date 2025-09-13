
using CinemagitApi.Models;
using CinemagitApi.Repository;
using CinemagitApi.Repository.IRepository;

namespace CinemagitApi.Repository
{
    public class ActorReposirory : Repository<Actor>, IActorRepository
    {
        private readonly ApplicationDbContext dbContext;
        public ActorReposirory(ApplicationDbContext dbContext) : base(dbContext)
        {
            this.dbContext = dbContext;
        }
    }
}
