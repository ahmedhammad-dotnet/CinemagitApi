using System.ComponentModel.DataAnnotations;

namespace CinemagitApi.DTOS
{
    public class ApplicationUserDTOs
    {
        public int id { get; set; }
        [Required]

        public string name { get; set; }
        public string Address { get; set; }
        [Required]
        [DataType(DataType.EmailAddress)]
        public string email { get; set; }
        [Required]
        [DataType(DataType.Password)]

        public string Password { get; set; }
        [Required]
        [DataType(DataType.Password)]
        [Compare(nameof(Password))]
        public string Confirmpassword { get; set; }
    }
}
