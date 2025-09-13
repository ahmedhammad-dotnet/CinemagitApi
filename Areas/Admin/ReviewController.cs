using CinemagitApi.Repository.IRepository;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace CinemagitApi.Areas.Admin
{
    [Area("Admin")]

    [Route("api/[controller]")]
    [ApiController]
    public class ReviewController : ControllerBase
    {
        private readonly IReviewRepository reviewRepository;
        public ReviewController(IReviewRepository reviewRepository)
        {
            this.reviewRepository = reviewRepository;
        }
        [HttpGet]
        [Route("Index")]
        public IActionResult Index(string search = null, int page = 1)
        {


            var pageSize = 5;
            var cs = reviewRepository.GetAll();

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

            var reviewsOnPage = cs.Skip((page - 1) * pageSize).Take(pageSize).ToList();



            return Ok(reviewsOnPage);
        }
        [HttpDelete("Delete")]
        public IActionResult Delete(int reviewId)
        {
            var staff = reviewRepository.GetOne([], e => e.Id == reviewId);
            if (staff != null)
            {
                reviewRepository.Delete(staff);
                reviewRepository.Save();
                return Ok();
            }
            return NotFound();
        }
    }
}
