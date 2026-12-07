using System.ComponentModel.DataAnnotations;

namespace AgriConnect.OfficerService.Model.Entity
{
    public class Verification
    {
        [Key]
        public int VerificationId { get; set; }

        public int OfficerId { get; set; }

        public int SupplyRequestId { get; set; }

        public bool IsCompliant { get; set; }

        public bool IsSuitable { get; set; }

        [Required]
        public string Status { get; set; } = "Pending";

        public string Recommendations { get; set; } = string.Empty;

        public DateTime VerificationDate { get; set; }
    }
}