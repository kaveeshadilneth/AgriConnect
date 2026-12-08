using System.ComponentModel.DataAnnotations;

namespace AgriConnect.Web.Models
{
    public class InventoryModel
    {
        public int InventoryId { get; set; }

        [Required]
        [Display(Name = "Item Name")]
        public string ItemName { get; set; } = string.Empty;

        [Range(0, int.MaxValue)]
        [Display(Name = "Stock Quantity")]
        public int StockQuantity { get; set; }

        [Range(0.01, double.MaxValue)]
        [Display(Name = "Unit Price")]
        public decimal UnitPrice { get; set; }
    }
}