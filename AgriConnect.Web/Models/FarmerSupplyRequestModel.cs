namespace AgriConnect.Web.Models
{
    public class FarmerSupplyRequestModel
    {
        public int SupplyRequestId { get; set; }

        public int FarmerId { get; set; }

        public string ItemName { get; set; } = string.Empty;

        public int Quantity { get; set; }

        public string DeliveryLocation { get; set; } = string.Empty;

        public DateTime PreferredDeliveryDate { get; set; }

        public string Status { get; set; } = string.Empty;
    }
}