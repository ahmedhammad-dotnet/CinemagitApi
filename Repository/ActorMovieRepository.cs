
using CinemagitApi.Repository;
using CinemagitApi.Models;
using CinemagitApi.Repository.IRepository;

namespace CinemagitApi.Repository
{
    public class ActorMovieRepository : Repository<ActorMovie>, IActorMovieRepository
    {
        private readonly ApplicationDbContext dbContext;
        public ActorMovieRepository(ApplicationDbContext dbContext) : base(dbContext)
        {
            this.dbContext = dbContext;

        }
    }
}
