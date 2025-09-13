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
    public class MovieController : ControllerBase
    {

        private readonly IMovieRepository movieRepository;
        private readonly ICinemaRepository cinemaRepository;
        private readonly ICategoryRepository categoryRepository;
        public MovieController(IMovieRepository movieRepository, ICinemaRepository cinemaRepository, ICategoryRepository categoryRepository)
        {
            this.movieRepository = movieRepository;
            this.cinemaRepository = cinemaRepository;
            this.categoryRepository = categoryRepository;

        }
        [HttpGet]
        [Route("Index")]
        public IActionResult Index(string search = null, int page = 1)
        {
            var pageSize = 5;
            var cs = movieRepository.GetAll([e => e.Category, e => e.Cinema]);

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

            var moviesOnPage = cs.Skip((page - 1) * pageSize).Take(pageSize).ToList();



            return Ok(moviesOnPage);
        }
        [HttpPost("Create")]
        public IActionResult Create(MovieDto movieDto)
        {
            if (ModelState.IsValid)
            {
                var cinema = cinemaRepository.GetOne([], e => e.Id == movieDto.CinemaId);
                var category = categoryRepository.GetOne([], e => e.Id == movieDto.CategoryId);
                if (cinema == null)
                {

                    return BadRequest("cinema is not exist");

                }
                if (category == null)
                {

                    return BadRequest("category is not exist");

                }
                if (movieDto.ImgUrl != null && movieDto.ImgUrl.Length > 0)
                {
                    var fileName = Guid.NewGuid().ToString() + Path.GetExtension(movieDto.ImgUrl.FileName);
                    var filePath = Path.Combine(Directory.GetCurrentDirectory(), "Images", fileName);

                    using (var stream = System.IO.File.Create(filePath))
                    {
                        movieDto.ImgUrl.CopyTo(stream);
                    }
                    Movie movie = new Movie()
                    {
                        ImgUrl = movieDto.ImgUrl.FileName,
                        TrailerUrl = movieDto.TrailerUrl.FileName,

                        Name = movieDto.Name,
                        Price = movieDto.Price,
                        StartDate = movieDto.StartDate,
                        EndDate = movieDto.EndDate,
                        CinemaId = movieDto.CinemaId,
                        CategoryId = movieDto.CategoryId,

                        Description = movieDto.Description
                    };

                    movieRepository.Add(movie);
                    movieRepository.Save();

                    return Ok(movie);

                }
                else
                {
                    return BadRequest("Please provide a valid movie logo.");
                }
            }
            return BadRequest(ModelState);
        }

        [HttpPut("Edit")]

        public IActionResult Edit(MovieDto movieDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            var cinema = cinemaRepository.GetOne([], e => e.Id == movieDto.CinemaId);
            var category = categoryRepository.GetOne([], e => e.Id == movieDto.CategoryId);
            var oldProduct = movieRepository.GetOne([], e => e.MovieId == movieDto.MovieId);

            if (oldProduct == null)
            {
                return NotFound("Movie not found.");
            }


            if (movieDto.ImgUrl != null && movieDto.ImgUrl.Length > 0)
            {
                var fileName = Guid.NewGuid().ToString() + Path.GetExtension(movieDto.ImgUrl.FileName);
                var filePath = Path.Combine(Directory.GetCurrentDirectory(), "Images", fileName);
                var oldFilePath = Path.Combine(Directory.GetCurrentDirectory(), "Images", oldProduct.ImgUrl);

                using (var stream = System.IO.File.Create(filePath))
                {
                    movieDto.ImgUrl.CopyTo(stream);
                }

                if (System.IO.File.Exists(oldFilePath))
                {
                    System.IO.File.Delete(oldFilePath);
                }

                oldProduct.ImgUrl = fileName;
            }


            if (movieDto.TrailerUrl != null && movieDto.TrailerUrl.Length > 0)
            {
                var videoFileName = Guid.NewGuid().ToString() + Path.GetExtension(movieDto.TrailerUrl.FileName);
                var videoFilePath = Path.Combine(Directory.GetCurrentDirectory(), "Videos", videoFileName);


                var videoDirectory = Path.GetDirectoryName(videoFilePath);
                if (!Directory.Exists(videoDirectory))
                {
                    Directory.CreateDirectory(videoDirectory);
                }

                var oldVideoFilePath = Path.Combine(Directory.GetCurrentDirectory(), "Videos", oldProduct.TrailerUrl);

                using (var stream = System.IO.File.Create(videoFilePath))
                {
                    movieDto.TrailerUrl.CopyTo(stream);
                }

                if (System.IO.File.Exists(oldVideoFilePath))
                {
                    System.IO.File.Delete(oldVideoFilePath);
                }

                oldProduct.TrailerUrl = videoFileName;
            }

            oldProduct.Name = movieDto.Name;
            oldProduct.Price = movieDto.Price;
            oldProduct.StartDate = movieDto.StartDate;
            oldProduct.EndDate = movieDto.EndDate;
            oldProduct.CinemaId = movieDto.CinemaId;
            oldProduct.CategoryId = movieDto.CategoryId;
            oldProduct.Description = movieDto.Description;

            movieRepository.Edit(oldProduct);
            movieRepository.Save();

            return Ok(oldProduct);
        }



        [HttpDelete("Delete")]

        public IActionResult Delete(int id)
        {
            var movie = movieRepository.GetOne([e => e.MovieId == id]);
            var oldFilePath = Path.Combine(Directory.GetCurrentDirectory(), "images", movie.ImgUrl);

            if (System.IO.File.Exists(oldFilePath))
            {
                System.IO.File.Delete(oldFilePath);
            }
            movieRepository.Delete(movie);
            movieRepository.Save();
            return Ok(movie);

        }

    }
}
