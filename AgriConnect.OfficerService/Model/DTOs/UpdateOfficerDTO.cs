using System.ComponentModel.DataAnnotations;

namespace AgriConnect.OfficerService.Model.DTOs
{
    public class UpdateOfficerDTO
    {
        [Required]
        public string FullName { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        public string PhoneNumber { get; set; } = string.Empty;

        public string Region { get; set; } = string.Empty;
    }
}