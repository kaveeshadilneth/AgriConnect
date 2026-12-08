namespace AgriConnect.Web.Models
{
    public class MarketplaceModel
    {
        public int CropListingId { get; set; }

        public string CropName { get; set; } = string.Empty;

        public int Quantity { get; set; }

        public decimal Price { get; set; }

        public string Location { get; set; } = string.Empty;

        public string FullName { get; set; } = string.Empty;

        public string PhoneNumber { get; set; } = string.Empty;
    }
}