using System.ComponentModel.DataAnnotations;

namespace AgriConnect.SupplierService.Model.Entity
{
    public class Delivery
    {
        [Key]
        public int DeliveryId { get; set; }

        public int OrderId { get; set; }

        public int SupplierId { get; set; }

        public string Status { get; set; } = "Pending";
    }
}