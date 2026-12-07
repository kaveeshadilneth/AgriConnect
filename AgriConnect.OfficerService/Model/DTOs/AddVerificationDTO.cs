using System.ComponentModel.DataAnnotations;

namespace AgriConnect.OfficerService.Model.DTOs
{
    public class AddVerificationDTO
    {
        [Range(1, int.MaxValue)]
        public int SupplyRequestId { get; set; }

        [Required]
        public bool? IsCompliant { get; set; }

        [Required]
        public bool? IsSuitable { get; set; }

        [Required]
        public string Status { get; set; } = string.Empty;

        public string Recommendations { get; set; } = string.Empty;
    }
}