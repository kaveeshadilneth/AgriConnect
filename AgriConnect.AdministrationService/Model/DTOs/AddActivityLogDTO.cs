using System.ComponentModel.DataAnnotations;

namespace AgriConnect.AdministrationService.Model.DTOs
{
    public class AddActivityLogDTO
    {
        [Required]
        public string ServiceName { get; set; } = string.Empty;

        [Range(1, int.MaxValue)]
        public int UserId { get; set; }

        [Required]
        public string UserRole { get; set; } = string.Empty;

        [Required]
        public string Activity { get; set; } = string.Empty;
    }
}