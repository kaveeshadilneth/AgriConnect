namespace AgriConnect.Web.Models
{
    public class SupplierDashboardModel
    {
        public int TotalInventoryItems { get; set; }

        public int TotalQuotations { get; set; }

        public int TotalDeliveries { get; set; }

        public int PendingDeliveries { get; set; }

        public int DispatchedDeliveries { get; set; }

        public int CompletedDeliveries { get; set; }
    }
}