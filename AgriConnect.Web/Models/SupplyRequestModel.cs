using System.ComponentModel.DataAnnotations;

namespace AgriConnect.Web.Models
{
    public class SupplyRequestModel
    {
        [Required]
        public string ItemName { get; set; } = string.Empty;

        [Range(1, int.MaxValue)]
        public int Quantity { get; set; }

        [Required]
        public string DeliveryLocation { get; set; } = string.Empty;

        [Required]
        [DataType(DataType.Date)]
        public DateTime? PreferredDeliveryDate { get; set; }
    }
}