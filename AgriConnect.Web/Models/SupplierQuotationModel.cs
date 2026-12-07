using System.ComponentModel.DataAnnotations;

namespace AgriConnect.Web.Models
{
    public class SupplierQuotationModel
    {
        public int QuotationId { get; set; }

        public int SupplierId { get; set; }

        [Range(1, int.MaxValue)]
        public int SupplyRequestId { get; set; }

        [Range(0.01, double.MaxValue)]
        [Display(Name = "Price")]
        public decimal Price { get; set; }

        [Range(1, int.MaxValue)]
        [Display(Name = "Stock Quantity")]
        public int StockQuantity { get; set; }

        [Required]
        [DataType(DataType.Date)]
        [Display(Name = "Estimated Delivery Date")]
        public DateTime? EstimatedDeliveryDate { get; set; }
    }
}