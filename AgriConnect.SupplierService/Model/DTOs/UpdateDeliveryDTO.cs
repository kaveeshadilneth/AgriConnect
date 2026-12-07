using System.ComponentModel.DataAnnotations;

namespace AgriConnect.SupplierService.Model.DTOs
{
    public class UpdateDeliveryDTO
    {
        [Required]
        public string Status { get; set; } = string.Empty;
    }
}