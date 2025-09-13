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
    public class CinemaController : ControllerBase
    {
        private readonly ICinemaRepository cinemaRepository;
        public CinemaController(ICinemaRepository cinemaRepository)
        {
            this.cinemaRepository = cinemaRepository;
        }
        [HttpGet]
        [Route("Index")]
        public IActionResult Index(string search = null, int page = 1)
        {
            var pageSize = 5;
            var cs = cinemaRepository.GetAll();

            if (!string.IsNullOrEmpty(search))
            {
                search = search.Trim();
                cs = cs.Where(e => e.Name.Contains(search));

                if (!cs.Any())
                {
                    return NotFound();
                }
            }

            var totalItems = cs.Count();
            var totalPages = (int)Math.Ceiling((double)totalItems / pageSize);

            var cinemasOnPage = cs.Skip((page - 1) * pageSize).Take(pageSize).ToList();



            return Ok(cinemasOnPage);
        }
        [HttpPost("Create")]
        public IActionResult Create(CinemaDto cinemaDto)
        {
            if (ModelState.IsValid)
            {
                if (cinemaDto.CinemaLogo != null && cinemaDto.CinemaLogo.Length > 0)
                {
                    var fileName = Guid.NewGuid().ToString() + Path.GetExtension(cinemaDto.CinemaLogo.FileName);
                    var filePath = Path.Combine(Directory.GetCurrentDirectory(), "Images", fileName);

                    using (var stream = System.IO.File.Create(filePath))
                    {
                        cinemaDto.CinemaLogo.CopyTo(stream);
                    }
                    Cinema cinema = new Cinema()
                    {
                        CinemaLogo = cinemaDto.CinemaLogo.FileName,
                        Name = cinemaDto.Name,
                        Address = cinemaDto.Address,
                        Description = cinemaDto.Description
                    };

                    cinemaRepository.Add(cinema);
                    cinemaRepository.Save();

                    return Ok(cinema);

                }
                else
                {
                    return BadRequest("Please provide a valid cinema logo.");
                }
            }
            return BadRequest(ModelState);
        }

        [HttpPut("Edit")]

        public IActionResult Edit(CinemaDto cinemaDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var oldproduct = cinemaRepository.GetOne([], e => e.Id == cinemaDto.Id);

            if (oldproduct == null)
            {
                return NotFound("Cinema not found.");
            }

            if (cinemaDto.CinemaLogo != null && cinemaDto.CinemaLogo.Length > 0)
            {
                var fileName = Guid.NewGuid().ToString() + Path.GetExtension(cinemaDto.CinemaLogo.FileName);
                var filePath = Path.Combine(Directory.GetCurrentDirectory(), "Images", fileName);
                var oldfilePath = Path.Combine(Directory.GetCurrentDirectory(), "Images", oldproduct.CinemaLogo);

                using (var stream = System.IO.File.Create(filePath))
                {
                    cinemaDto.CinemaLogo.CopyTo(stream);
                }

                if (System.IO.File.Exists(oldfilePath))
                {
                    System.IO.File.Delete(oldfilePath);
                }

                oldproduct.CinemaLogo = fileName;
            }

            oldproduct.Name = cinemaDto.Name;
            oldproduct.Address = cinemaDto.Address;
            oldproduct.Description = cinemaDto.Description;

            cinemaRepository.Edit(oldproduct);
            cinemaRepository.Save();

            return Ok(oldproduct);
        }


        [HttpDelete("Delete")]

        public IActionResult Delete(int id)
        {
            var cinema = cinemaRepository.GetOne([e => e.Id == id]);
            var oldFilePath = Path.Combine(Directory.GetCurrentDirectory(), "images", cinema.CinemaLogo);

            if (System.IO.File.Exists(oldFilePath))
            {
                System.IO.File.Delete(oldFilePath);
            }
            cinemaRepository.Delete(cinema);
            cinemaRepository.Save();
            return Ok(cinema);

        }

    }
}
