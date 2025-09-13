using CinemagitApi.Models;
using CinemagitApi.Repository.IRepository;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace CinemagitApi.Areas.Admin
{
    [Area("Admin")]

    [Route("api/[controller]")]
    [ApiController]
    public class StaffController : ControllerBase
    {
        private readonly IStaffRepository staffRepository;
        public StaffController(IStaffRepository staffRepository)
        {
            this.staffRepository = staffRepository;
        }
        [HttpGet]
        [Route("Index")]
        public IActionResult Index(string search = null, int page = 1)
        {


            var pageSize = 5;
            var cs = staffRepository.GetAll();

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

            var staffOnPage = cs.Skip((page - 1) * pageSize).Take(pageSize).ToList();



            return Ok(staffOnPage);
        }
        [HttpPost("Create")]
        public IActionResult Create(Staff staff)
        {
            if (ModelState.IsValid)
            {
                staffRepository.Add(staff);
                staffRepository.Save();
                return Created($"{Request.Scheme}://{Request.Host}/api/staff/Details?staffId={staff.Id}", staff);
            }
            return BadRequest(staff);
        }
        [HttpGet("Details")]
        public IActionResult Details(int staffId)
        {

            var cts = staffRepository.GetOne([], e => e.Id == staffId);
            if (cts != null)
            {
                return Ok(cts);
            }

            return NotFound();
        }
        [HttpPut("Edit")]
        public IActionResult Edit(Staff staff)
        {
            if (ModelState.IsValid)
            {
                staffRepository.Edit(staff);
                staffRepository.Save();
                return Created($"{Request.Scheme}://{Request.Host}/api/staff/Details?staffId={staff.Id}", staff);
            }
            return BadRequest(staff);
        }
        [HttpDelete("Delete")]
        public IActionResult Delete(int staffId)
        {
            var staff = staffRepository.GetOne([], e => e.Id == staffId);
            if (staff != null)
            {
                staffRepository.Delete(staff);
                staffRepository.Save();
                return Ok();
            }
            return NotFound();
        }
    }
}
