using CinemagitApi.Models;
using CinemagitApi.Repository.IRepository;

namespace CinemagitApi.Repository
{
    public class FavoriteMovieRepository : Repository<FavoriteMovie>, IFavoriteMovieRepository
    {
        private readonly ApplicationDbContext dbContext;
        public FavoriteMovieRepository(ApplicationDbContext dbContext) : base(dbContext)
        {
            this.dbContext = dbContext;
        }
    }
}
