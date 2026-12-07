using System.ComponentModel.DataAnnotations;

namespace AgriConnect.Web.Models
{
    public class SupplierDeliveryModel
    {
        public int DeliveryId { get; set; }

        public int OrderId { get; set; }

        public int SupplierId { get; set; }

        [Required]
        [Display(Name = "Delivery Status")]
        public string Status { get; set; } = string.Empty;
    }
}