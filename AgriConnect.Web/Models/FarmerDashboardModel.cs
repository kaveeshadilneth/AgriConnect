namespace AgriConnect.Web.Models
{
    public class FarmerDashboardModel
    {
        public int TotalSupplyRequests { get; set; }

        public int PendingRequests { get; set; }

        public int ApprovedRequests { get; set; }

        public int RejectedRequests { get; set; }

        public int TotalCropListings { get; set; }

        public int TotalConfirmedOrders { get; set; }
    }
}