using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AgriConnect.SupplierService.Model.Entity
{
    public class Quotation
    {
        [Key]
        public int QuotationId { get; set; }

        public int SupplierId { get; set; }

        public int SupplyRequestId { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal Price { get; set; }

        public int StockQuantity { get; set; }

        public DateTime EstimatedDeliveryDate { get; set; }
    }
}