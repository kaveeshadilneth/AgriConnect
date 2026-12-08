namespace AgriConnect.Web.Models
{
    public class OfficerDashboardModel
    {
        public int TotalVerifications { get; set; }

        public int ApprovedRequests { get; set; }

        public int RejectedRequests { get; set; }

        public int TotalRecommendations { get; set; }
    }
}