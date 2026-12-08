using System.ComponentModel.DataAnnotations;

namespace AgriConnect.FarmerService.Model.DTOs
{
    public class UpdateRequestStatusDTO
    {
        [Required]
        public string Status { get; set; } = string.Empty;
    }
}