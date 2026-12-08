namespace AgriConnect.Web.Models
{
    public class OfficerLoginResponseModel
    {
        public string Message { get; set; } = string.Empty;

        public int OfficerId { get; set; }

        public string FullName { get; set; } = string.Empty;
    }
}