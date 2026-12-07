namespace AgriConnect.Web.Models
{
    public class SupplierLoginResponseModel
    {
        public string Message { get; set; } = string.Empty;

        public int SupplierId { get; set; }

        public string CompanyName { get; set; } = string.Empty;
    }
}