using System.ComponentModel.DataAnnotations;

namespace AgriConnect.AdministrationService.Model.Entity
{
    public class ActivityLog
    {
        [Key]
        public int ActivityLogId { get; set; }

        [Required]
        public string ServiceName { get; set; } = string.Empty;

        public int UserId { get; set; }

        [Required]
        public string UserRole { get; set; } = string.Empty;

        [Required]
        public string Activity { get; set; } = string.Empty;

        public DateTime ActivityDate { get; set; }
    }
}