
using CinemagitApi.Models;
using CinemagitApi.Repository.IRepository;
using Microsoft.EntityFrameworkCore;

namespace CinemagitApi.Repository
{
    public class CartRepository : Repository<Cart>, ICartRepository
    {
        private readonly ApplicationDbContext dbContext;
        DbSet<Movie> dbSet;
        public CartRepository(ApplicationDbContext dbContext) : base(dbContext)
        {
            this.dbContext = dbContext;
            dbSet = dbContext.Set<Movie>();
        }

    }

}
