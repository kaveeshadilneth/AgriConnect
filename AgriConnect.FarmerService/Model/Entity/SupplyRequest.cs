using System.ComponentModel.DataAnnotations;

namespace AgriConnect.FarmerService.Model.Entity
{
    public class SupplyRequest
    {
        [Key]
        public int SupplyRequestId { get; set; }

        [Required]
        public int FarmerId { get; set; }

        [Required]
        public string ItemName { get; set; } = string.Empty;

        [Range(1, int.MaxValue)]
        public int Quantity { get; set; }

        [Required]
        public string DeliveryLocation { get; set; } = string.Empty;

        public DateTime PreferredDeliveryDate { get; set; }

        public string Status { get; set; } = "Pending";
    }
}