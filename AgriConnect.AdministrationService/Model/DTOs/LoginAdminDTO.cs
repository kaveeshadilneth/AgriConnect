using System.ComponentModel.DataAnnotations;

namespace AgriConnect.AdministrationService.Model.DTOs
{
    public class LoginAdminDTO
    {
        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required]
        public string Password { get; set; } = string.Empty;
    }
}