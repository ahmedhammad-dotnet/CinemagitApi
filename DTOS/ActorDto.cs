namespace CinemagitApi.DTOS
{
    public class ActorDto
    {
        public int ActorId { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Bio { get; set; }
        public IFormFile ProfilePicture { get; set; }

        public string News { get; set; }
    }
}
