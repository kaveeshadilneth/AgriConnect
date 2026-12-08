namespace AgriConnect.Web.Models
{
    public class AdminActivityLogModel
    {
        public int ActivityLogId { get; set; }

        public string ServiceName { get; set; } = string.Empty;

        public int UserId { get; set; }

        public string UserRole { get; set; } = string.Empty;

        public string Activity { get; set; } = string.Empty;

        public DateTime ActivityDate { get; set; }
    }
}