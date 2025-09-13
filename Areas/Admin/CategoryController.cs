using CinemagitApi.Models;
using CinemagitApi.Repository.IRepository;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace CinemagitApi.Areas.Admin
{
    [Area("Admin")]
    [Route("api/[controller]")]
    [ApiController]
    public class CategoryController : ControllerBase
    {
        private readonly ICategoryRepository categoryRepository;
        public CategoryController(ICategoryRepository categoryRepository)
        {
            this.categoryRepository = categoryRepository;
        }
        [HttpGet]
        [Route("Index")]
        public IActionResult Index(string search = null, int page = 1)
        {


            var pageSize = 5;
            var cs = categoryRepository.GetAll();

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

            var categoriesOnPage = cs.Skip((page - 1) * pageSize).Take(pageSize).ToList();



            return Ok(categoriesOnPage);
        }
        [HttpPost("Create")]
        public IActionResult Create(Category category)
        {
            if (ModelState.IsValid)
            {
                categoryRepository.Add(category);
                categoryRepository.Save();
                return Created($"{Request.Scheme}://{Request.Host}/api/Category/Details?categoryId={category.Id}", category);
            }
            return BadRequest(category);
        }
        [HttpGet("Details")]
        public IActionResult Details(int categoryId)
        {

            var cts = categoryRepository.GetOne([], e => e.Id == categoryId);
            if (cts != null)
            {
                return Ok(cts);
            }

            return NotFound();
        }
        [HttpPut("Edit")]
        public IActionResult Edit(Category category)
        {
            if (ModelState.IsValid)
            {
                categoryRepository.Edit(category);
                categoryRepository.Save();
                return Created($"{Request.Scheme}://{Request.Host}/api/Category/Details?categoryId={category.Id}", category);
            }
            return BadRequest(category);
        }
        [HttpDelete("Delete")]
        public IActionResult Delete(int categoryId)
        {
            var category = categoryRepository.GetOne([], e => e.Id == categoryId);
            if (category != null)
            {
                categoryRepository.Delete(category);
                categoryRepository.Save();
                return Ok();
            }
            return NotFound();
        }
    }
}
