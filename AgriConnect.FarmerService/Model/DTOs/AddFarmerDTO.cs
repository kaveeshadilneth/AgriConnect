using System.ComponentModel.DataAnnotations;

namespace AgriConnect.FarmerService.Model.DTOs
{
    public class AddFarmerDTO
    {
        [Required]
        public string FullName { get; set; }

        [Required]
        [EmailAddress]
        public string Email { get; set; }

        public string PhoneNumber { get; set; }

        public string Address { get; set; }

        [Required]
        [MinLength(8)]
        public string Password { get; set; }
    }
}