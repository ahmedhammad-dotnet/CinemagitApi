
using CinemagitApi.Models;
using CinemagitApi.Repository.IRepository;
using Microsoft.EntityFrameworkCore;

namespace CinemagitApi.Repository
{
    public class MovieRepository : Repository<Movie>, IMovieRepository
    {
        private readonly ApplicationDbContext dbContext;
        DbSet<Movie> dbSet;
        public MovieRepository(ApplicationDbContext dbContext) : base(dbContext)
        {
            this.dbContext = dbContext;
            dbSet = dbContext.Set<Movie>();
        }


    }
}
