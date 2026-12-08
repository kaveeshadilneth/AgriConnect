using System.ComponentModel.DataAnnotations;

namespace AgriConnect.Web.Models
{
    public class AdminOfficerModel
    {
        public int OfficerId { get; set; }

        [Required]
        [Display(Name = "Full Name")]
        public string FullName { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required]
        [Display(Name = "Phone Number")]
        public string PhoneNumber { get; set; } = string.Empty;

        [Required]
        public string Region { get; set; } = string.Empty;
    }
}