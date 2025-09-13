namespace CinemagitApi.Models
{
    public class MovieRating
    {
        public int Id { get; set; }
        public int MovieId { get; set; }

        public string Name { get; set; }
        public int? Rating { get; set; }
        public string? Review { get; set; }
    }
}
