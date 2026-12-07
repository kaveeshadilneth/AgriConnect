using System.ComponentModel.DataAnnotations;

namespace AgriConnect.Web.Models
{
    public class CropListingModel
    {
        [Required]
        public string CropName { get; set; } = string.Empty;

        [Range(1, int.MaxValue)]
        public int Quantity { get; set; }

        [Range(0.01, double.MaxValue)]
        public decimal Price { get; set; }

        [Required]
        public string Location { get; set; } = string.Empty;
    }
}