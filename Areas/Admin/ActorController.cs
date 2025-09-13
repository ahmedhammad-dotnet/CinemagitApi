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
    public class ActorController : ControllerBase
    {
        private readonly IActorRepository actorRepository;
        private readonly IActorMovieRepository actorMovieRepository;
        private readonly IMovieRepository movieRepository;
        public ActorController(IActorRepository actorRepository, IActorMovieRepository actorMovieRepository, IMovieRepository movieRepository)
        {
            this.actorRepository = actorRepository;
            this.actorMovieRepository = actorMovieRepository;
            this.movieRepository = movieRepository;
        }
        [HttpGet]
        [Route("Index")]
        public IActionResult Index(string search = null, int page = 1)
        {
            int pageSize = 10;
            var totalActors = actorRepository.GetAll().Count();
            var totalPages = (int)Math.Ceiling((double)totalActors / pageSize);

            if (page <= 0) page = 1;
            if (page > totalPages) page = totalPages;

            var actors = actorRepository.GetAll()
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            var moviesCount = actors.ToDictionary(
               actor => actor.ActorId,
               actor => actorMovieRepository.GetAll([], e => e.ActorId == actor.ActorId).Count()
           );



            return Ok(actors);
        }
        [HttpPost("Create")]
        public IActionResult Create(ActorDto actorDto)
        {
            if (actorDto.ProfilePicture != null && actorDto.ProfilePicture.Length > 0)
            {
                var fileName = Guid.NewGuid().ToString() + Path.GetExtension(actorDto.ProfilePicture.FileName);
                var filePath = Path.Combine(Directory.GetCurrentDirectory(), "Images", fileName);

                using (var stream = System.IO.File.Create(filePath))
                {
                    actorDto.ProfilePicture.CopyTo(stream);
                }

            }
            var actor = new Actor()
            {
                FirstName = actorDto.FirstName,
                ProfilePicture = actorDto.ProfilePicture.FileName,
                LastName = actorDto.LastName,
                Bio = actorDto.Bio,
                News = actorDto.News,
            };
            actorRepository.Add(actor);
            actorRepository.Save();

            return Ok(actor);
        }

        [HttpPut("Edit")]
        public IActionResult Edit(ActorDto actorDto)
        {
            var oldproduct = actorRepository.GetOne([], e => e.ActorId == actorDto.ActorId);

            if (oldproduct == null)
            {
                return RedirectToAction("");
            }
            if (actorDto.ProfilePicture != null && actorDto.ProfilePicture.Length > 0)
            {
                var fileName = Guid.NewGuid().ToString() + Path.GetExtension(actorDto.ProfilePicture.FileName);
                var filePath = Path.Combine(Directory.GetCurrentDirectory(), "Images", fileName);
                var oldfilePath = Path.Combine(Directory.GetCurrentDirectory(), "Images", oldproduct.ProfilePicture);

                using (var stream = System.IO.File.Create(filePath))
                {
                    actorDto.ProfilePicture.CopyTo(stream);
                }
                if (System.IO.File.Exists(oldfilePath))
                {
                    System.IO.File.Delete(oldfilePath);
                }
                oldproduct.ProfilePicture = fileName;
            }
            else
            {
                oldproduct.ProfilePicture = oldproduct.ProfilePicture;
            }
            oldproduct.FirstName = actorDto.FirstName;
            oldproduct.ProfilePicture = actorDto.ProfilePicture.FileName;
            oldproduct.LastName = actorDto.LastName;
            oldproduct.Bio = actorDto.Bio;
            oldproduct.News = actorDto.News;
            actorRepository.Edit(oldproduct);
            actorRepository.Save();
            return Ok(oldproduct);

        }
        [HttpDelete("Delete")]

        public IActionResult Delete(int id)
        {
            var actor = actorRepository.GetOne([e => e.ActorId == id]);
            var oldFilePath = Path.Combine(Directory.GetCurrentDirectory(), "images", actor.ProfilePicture);

            if (System.IO.File.Exists(oldFilePath))
            {
                System.IO.File.Delete(oldFilePath);
            }
            actorRepository.Delete(actor);
            actorRepository.Save();
            return Ok(actor);

        }
    }
}
