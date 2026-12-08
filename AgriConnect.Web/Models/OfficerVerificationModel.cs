using System.ComponentModel.DataAnnotations;

namespace AgriConnect.Web.Models
{
    public class OfficerVerificationModel
    {
        public int VerificationId { get; set; }

        public int OfficerId { get; set; }

        [Range(1, int.MaxValue)]
        public int SupplyRequestId { get; set; }

        [Required]
        [Display(Name = "Is Compliant")]
        public bool? IsCompliant { get; set; }

        [Required]
        [Display(Name = "Is Suitable")]
        public bool? IsSuitable { get; set; }

        [Required]
        public string Status { get; set; } = string.Empty;

        public string Recommendations { get; set; } = string.Empty;

        public DateTime VerificationDate { get; set; }
    }
}