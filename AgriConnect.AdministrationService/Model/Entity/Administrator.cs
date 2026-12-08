using System.ComponentModel.DataAnnotations;

namespace AgriConnect.AdministrationService.Model.Entity
{
    public class Administrator
    {
        [Key]
        public int AdministratorId { get; set; }

        [Required]
        public string FullName { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required]
        public string PasswordHash { get; set; } = string.Empty;
    }
}