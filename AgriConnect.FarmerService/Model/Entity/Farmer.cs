using System.ComponentModel.DataAnnotations;

namespace AgriConnect.FarmerService.Model.Entity
{
    public class Farmer
    {
        [Key]
        public int FarmerId { get; set; }

        [Required]
        public string FullName { get; set; }

        [Required]
        [EmailAddress]
        public string Email { get; set; }

        public string PhoneNumber { get; set; }

        public string Address { get; set; }

        [Required]
        public string PasswordHash { get; set; }
    }
}