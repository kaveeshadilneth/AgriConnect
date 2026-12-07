using System.ComponentModel.DataAnnotations;

namespace AgriConnect.SupplierService.Model.DTOs
{
    public class AddInventoryDTO
    {
        [Required]
        public string ItemName { get; set; } = string.Empty;

        [Range(0, int.MaxValue)]
        public int StockQuantity { get; set; }

        [Range(0.01, double.MaxValue)]
        public decimal UnitPrice { get; set; }
    }
}