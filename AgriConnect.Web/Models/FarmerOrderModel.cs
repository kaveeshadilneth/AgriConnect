namespace AgriConnect.Web.Models
{
    public class FarmerOrderModel
    {
        public int OrderId { get; set; }

        public int FarmerId { get; set; }

        public int QuotationId { get; set; }

        public DateTime OrderDate { get; set; }

        public decimal TotalAmount { get; set; }

        public string Status { get; set; } = string.Empty;
    }
}