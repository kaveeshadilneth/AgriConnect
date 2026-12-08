namespace AgriConnect.Web.Models
{
    public class OfficerQuotationModel
    {
        public int QuotationId { get; set; }

        public int SupplierId { get; set; }

        public int SupplyRequestId { get; set; }

        public decimal Price { get; set; }

        public int StockQuantity { get; set; }

        public DateTime EstimatedDeliveryDate { get; set; }
    }
}