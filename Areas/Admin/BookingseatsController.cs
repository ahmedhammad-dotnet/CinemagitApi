using CinemagitApi.DTOS;
using CinemagitApi.Models;
using CinemagitApi.Repository.IRepository;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace CinemagitApi.Areas.Admin
{
    [Area("Admin")]

    [Route("api/[controller]")]
    [ApiController]
    public class BookingseatsController : ControllerBase
    {
        private readonly IBookingseatsRepository bookingseatsRepository;
        public BookingseatsController(IBookingseatsRepository bookingseatsRepository)
        {
            this.bookingseatsRepository = bookingseatsRepository;
        }
        [HttpGet]
        [Route("Index")]
        public IActionResult Index(int search = 0, int page = 1)
        {
            var pageSize = 5;
            var cs = bookingseatsRepository.GetAll([e => e.Cinema, e => e.CinemaHall, e => e.Movie]);

            if (search != 0)
            {
                cs = cs.Where(e => e.CinemaHall.number == search);

                if (!cs.Any())
                {
                    return NotFound();
                }
            }

            var totalItems = cs.Count();

            var totalPages = (int)Math.Ceiling((double)totalItems / pageSize);

            var itemsOnPage = cs.Skip((page - 1) * pageSize).Take(pageSize).ToList();


            return Ok(itemsOnPage);
        }
        [HttpPost("Create")]
        public IActionResult Create(BookingseatsDtos bookingseatsDtos)
        {
            if (bookingseatsDtos == null)
            {

                return BadRequest("bookingseat is not exist");

            }
            var bookingseat = new Bookingseats()
            {
                DateTime = bookingseatsDtos.DateTime,
                CinemaId = bookingseatsDtos.CinemaId,
                MovieId = bookingseatsDtos.MovieId,
                CinemaHallId = bookingseatsDtos.CinemaHallId,
                from = bookingseatsDtos.from,
                to = bookingseatsDtos.to,
                numberseat = bookingseatsDtos.numberseat

            };
            bookingseatsRepository.Add(bookingseat);
            bookingseatsRepository.Save();
            return Created($"{Request.Scheme}://{Request.Host}/api/bookingseat/Details?bookingseatId={bookingseat.Id}", bookingseat);

        }
        [HttpGet("Details")]
        public IActionResult Details(int bookingseatId)
        {

            var cts = bookingseatsRepository.GetOne([e => e.Cinema], e => e.Id == bookingseatId);
            if (cts != null)
            {
                return Ok(cts);
            }
            return NotFound();
        }
        [HttpPut("Edit")]
        public IActionResult Edit(BookingseatsDtos bookingseatsDtos)
        {
            var bookingseat = bookingseatsRepository.GetOne([], e => e.Id == bookingseatsDtos.Id);
            if (bookingseat == null)
            {

                return BadRequest("bookingseat is not exist");

            }
            bookingseat.DateTime = bookingseatsDtos.DateTime;
            bookingseat.CinemaId = bookingseatsDtos.CinemaId;
            bookingseat.MovieId = bookingseatsDtos.MovieId;
            bookingseat.CinemaHallId = bookingseatsDtos.CinemaHallId;
            bookingseat.from = bookingseatsDtos.from;
            bookingseat.to = bookingseatsDtos.to;
            bookingseat.numberseat = bookingseatsDtos.numberseat;
            bookingseatsRepository.Edit(bookingseat);
            bookingseatsRepository.Save();
            return Created($"{Request.Scheme}://{Request.Host}/api/bookingseat/Details?bookingseatId={bookingseat.Id}", bookingseat);

        }
        [HttpDelete("Delete")]
        public IActionResult Delete(int bookingseatId)
        {
            var bookingseat = bookingseatsRepository.GetOne([], e => e.Id == bookingseatId);
            if (bookingseat != null)
            {
                bookingseatsRepository.Delete(bookingseat);
                bookingseatsRepository.Save();
                return Ok();
            }
            return NotFound();
        }
    }
}
