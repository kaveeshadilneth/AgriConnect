using System.ComponentModel.DataAnnotations;

namespace AgriConnect.OfficerService.Model.Entity
{
    public class AgricultureOfficer
    {
        [Key]
        public int OfficerId { get; set; }

        [Required]
        public string FullName { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        public string PhoneNumber { get; set; } = string.Empty;

        public string Region { get; set; } = string.Empty;

        [Required]
        public string PasswordHash { get; set; } = string.Empty;
    }
}