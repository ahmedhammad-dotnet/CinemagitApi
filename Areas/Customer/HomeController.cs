using CinemagitApi.Models;
using CinemagitApi.Repository.IRepository;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace CinemagitApi.Areas.Customer
{
    [Area("customer")]
    [Route("api/[controller]")]
    [ApiController]
    public class HomeController : ControllerBase
    {
        private readonly IMovieRepository movieRepository;
        private readonly IActorMovieRepository actorMovieRepository;
        private readonly IFavoriteMovieRepository favoriteMovieRepository;
        private readonly IReviewRepository reviewRepository;
        private readonly UserManager<ApplicationUser> userManager;


        public HomeController(IFavoriteMovieRepository favoriteMovieRepository, UserManager<ApplicationUser> userManager, IMovieRepository movieRepository, IActorMovieRepository actorMovieRepository, IReviewRepository reviewRepository)
        {
            this.favoriteMovieRepository = favoriteMovieRepository;
            this.userManager = userManager;

            this.movieRepository = movieRepository;
            this.actorMovieRepository = actorMovieRepository;
            this.reviewRepository = reviewRepository;
        }
        [HttpGet]
        [Route("Index")]
        public IActionResult Index()
        {

            var c = movieRepository.GetAll([e => e.Cinema, e => e.Category]);
            return Ok(c.ToList());
        }
        [HttpGet]
        [Route("Details")]
        public IActionResult Details(int movieId)
        {



            var movie = movieRepository.GetOne([e => e.Category, e => e.Cinema], e => e.MovieId == movieId);
            if (movie == null)
            {
                return NotFound();
            }
            return Ok(movie);
        }

        [HttpGet]
        [Route("FAV")]
        public IActionResult FAV()
        {
            var movies = movieRepository.GetAll([e => e.Cinema, e => e.Category], e => e.IsFavorite == true).ToList();
            return Ok(movies);
        }
        [HttpPost("SubmitReview")]
        public IActionResult SubmitReview(MovieRating movieRating)
        {
            reviewRepository.Add(movieRating);
            reviewRepository.Save();
            return Ok(movieRating);

        }

        [HttpGet]
        public IActionResult Search(string word)
        {
            var results = movieRepository.GetAll([e => e.Category, e => e.Cinema], e => e.Name.Contains(word));
            return Ok(results);
        }
    }
}
