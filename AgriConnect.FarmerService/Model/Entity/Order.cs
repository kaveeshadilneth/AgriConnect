using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AgriConnect.FarmerService.Model.Entity
{
    public class Order
    {
        [Key]
        public int OrderId { get; set; }

        [Required]
        public int FarmerId { get; set; }

        [Required]
        public int QuotationId { get; set; }

        public DateTime OrderDate { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal TotalAmount { get; set; }

        public string Status { get; set; } = "Confirmed";
    }
}