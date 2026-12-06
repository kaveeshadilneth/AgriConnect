using System.ComponentModel.DataAnnotations;

namespace AgriConnect.FarmerService.Model.DTOs
{
    public class AddSupplyRequestDTO
    {
        [Range(1, int.MaxValue)]
        public int FarmerId { get; set; }

        [Required]
        public string ItemName { get; set; } = string.Empty;

        [Range(1, int.MaxValue)]
        public int Quantity { get; set; }

        [Required]
        public string DeliveryLocation { get; set; } = string.Empty;

        [Required]
        public DateTime? PreferredDeliveryDate { get; set; }
    }
}