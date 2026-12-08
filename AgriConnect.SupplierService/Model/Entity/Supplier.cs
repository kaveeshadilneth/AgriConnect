using System.ComponentModel.DataAnnotations;

namespace AgriConnect.SupplierService.Model.Entity
{
    public class Supplier
    {
        [Key]
        public int SupplierId { get; set; }

        [Required]
        public string CompanyName { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        public string PhoneNumber { get; set; } = string.Empty;

        public string Address { get; set; } = string.Empty;

        [Required]
        public string PasswordHash { get; set; } = string.Empty;
    }
}