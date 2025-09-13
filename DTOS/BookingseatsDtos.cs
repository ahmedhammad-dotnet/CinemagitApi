namespace CinemagitApi.DTOS
{
    public class BookingseatsDtos
    {
        public int CinemaHallId { get; set; }
        public int CinemaId { get; set; }
        public int MovieId { get; set; }
        public DateTime DateTime { get; set; }

        public int Id { get; set; }
        public int? from { get; set; }
        public int? to { get; set; }
        public int? numberseat { get; set; }
    }
}
