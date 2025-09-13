namespace CinemagitApi.DTOS
{
    public enum MovieStatus
    {
        Upcoming,
        Available,
        Expired
    }
    public class MovieDto
    {
        public int MovieId { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public double Price { get; set; }
        public IFormFile ImgUrl { get; set; }
        public IFormFile TrailerUrl { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate
        {
            get; set;
        }

        public int CinemaId { get; set; }
        public int CategoryId { get; set; }

    }
}
