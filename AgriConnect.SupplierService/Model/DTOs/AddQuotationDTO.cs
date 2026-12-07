using System.ComponentModel.DataAnnotations;

namespace AgriConnect.SupplierService.Model.DTOs
{
    public class AddQuotationDTO
    {
        [Range(1, int.MaxValue)]
        public int SupplyRequestId { get; set; }

        [Range(0.01, double.MaxValue)]
        public decimal Price { get; set; }

        [Range(1, int.MaxValue)]
        public int StockQuantity { get; set; }

        [Required]
        public DateTime? EstimatedDeliveryDate { get; set; }
    }
}