namespace AgriConnect.Web.Models
{
    public class AdminLoginResponseModel
    {
        public string Message { get; set; } = string.Empty;

        public int AdministratorId { get; set; }

        public string FullName { get; set; } = string.Empty;
    }
}