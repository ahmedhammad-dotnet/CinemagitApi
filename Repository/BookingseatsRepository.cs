
using CinemagitApi.Models;
using CinemagitApi.Repository.IRepository;

namespace CinemagitApi.Repository
{
    public class BookingseatsRepository : Repository<Bookingseats>, IBookingseatsRepository
    {
        private readonly ApplicationDbContext dbContext;
        public BookingseatsRepository(ApplicationDbContext dbContext) : base(dbContext)
        {
            this.dbContext = dbContext;
        }
    }
}
