using System.ComponentModel.DataAnnotations;

namespace AgriConnect.FarmerService.Model.DTOs
{
    public class AddCropListingDTO
    {
        [Range(1, int.MaxValue)]
        public int FarmerId { get; set; }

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