using System.ComponentModel.DataAnnotations;

namespace AgriConnect.OfficerService.Model.DTOs
{
    public class LoginOfficerDTO
    {
        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required]
        public string Password { get; set; } = string.Empty;
    }
}