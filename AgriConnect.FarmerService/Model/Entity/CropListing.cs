using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AgriConnect.FarmerService.Model.Entity
{
    public class CropListing
    {
        [Key]
        public int CropListingId { get; set; }

        [Required]
        public int FarmerId { get; set; }

        [Required]
        public string CropName { get; set; } = string.Empty;

        [Range(1, int.MaxValue)]
        public int Quantity { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal Price { get; set; }

        [Required]
        public string Location { get; set; } = string.Empty;
    }
}