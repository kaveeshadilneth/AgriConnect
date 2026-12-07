using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AgriConnect.SupplierService.Model.Entity
{
    public class Inventory
    {
        [Key]
        public int InventoryId { get; set; }

        public int SupplierId { get; set; }

        [Required]
        public string ItemName { get; set; } = string.Empty;

        [Range(0, int.MaxValue)]
        public int StockQuantity { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal UnitPrice { get; set; }
    }
}