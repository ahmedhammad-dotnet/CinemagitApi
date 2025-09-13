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
    public class CinemaHallController : ControllerBase
    {
        private readonly ICinemaHallReposirory cinemaHallReposirory;
        public CinemaHallController(ICinemaHallReposirory cinemaHallReposirory)
        {
            this.cinemaHallReposirory = cinemaHallReposirory;
        }
        [HttpGet]
        [Route("Index")]
        public IActionResult Index(int search = 0, int page = 1)
        {
            var pageSize = 5;
            var cs = cinemaHallReposirory.GetAll([e => e.Cinema]);

            if (search != 0)
            {
                cs = cs.Where(e => e.number == search);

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
        public IActionResult Create(CinemaHallDtos cinemaHallDtos)
        {
            if (cinemaHallDtos == null)
            {

                return BadRequest("cinemaHall is not exist");

            }
            var cinemahall = new CinemaHall()
            {
                number = cinemaHallDtos.number,
                CinemaId = cinemaHallDtos.CinemaId,
                seats = cinemaHallDtos.seats

            };
            cinemaHallReposirory.Add(cinemahall);
            cinemaHallReposirory.Save();
            return Created($"{Request.Scheme}://{Request.Host}/api/cinemahall/Details?cinemahallId={cinemahall.Id}", cinemahall);

        }
        [HttpGet("Details")]
        public IActionResult Details(int cinemahallId)
        {

            var cts = cinemaHallReposirory.GetOne([e => e.Cinema], e => e.Id == cinemahallId);
            if (cts != null)
            {
                return Ok(cts);
            }
            return NotFound();
        }
        [HttpPut("Edit")]
        public IActionResult Edit(CinemaHallDtos cinemaHallDtos)
        {
            var cinemaHall = cinemaHallReposirory.GetOne([], e => e.Id == cinemaHallDtos.Id);
            if (cinemaHall == null)
            {

                return BadRequest("cinemaHall is not exist");

            }
            cinemaHall.number = cinemaHallDtos.number;
            cinemaHall.CinemaId = cinemaHallDtos.CinemaId;
            cinemaHall.seats = cinemaHallDtos.seats;
            cinemaHallReposirory.Edit(cinemaHall);
            cinemaHallReposirory.Save();
            return Created($"{Request.Scheme}://{Request.Host}/api/cinemaHall/Details?cinemahallId={cinemaHall.Id}", cinemaHall);

        }
        [HttpDelete("Delete")]
        public IActionResult Delete(int cinemahallId)
        {
            var cinemaHall = cinemaHallReposirory.GetOne([], e => e.Id == cinemahallId);
            if (cinemaHall != null)
            {
                cinemaHallReposirory.Delete(cinemaHall);
                cinemaHallReposirory.Save();
                return Ok();
            }
            return NotFound();
        }
    }
}
