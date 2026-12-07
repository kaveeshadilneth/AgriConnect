using System.ComponentModel.DataAnnotations;

namespace AgriConnect.SupplierService.Model.DTOs
{
    public class LoginSupplierDTO
    {
        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required]
        public string Password { get; set; } = string.Empty;
    }
}