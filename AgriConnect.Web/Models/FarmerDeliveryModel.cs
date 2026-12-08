namespace AgriConnect.Web.Models
{
    public class FarmerDeliveryModel
    {
        public int DeliveryId { get; set; }

        public int OrderId { get; set; }

        public int SupplierId { get; set; }

        public string Status { get; set; } = string.Empty;
    }
}