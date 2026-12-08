using System.ComponentModel.DataAnnotations;

namespace AgriConnect.SupplierService.Model.DTOs
{
    public class ReceiveOrderDTO
    {
        [Range(1, int.MaxValue)]
        public int OrderId { get; set; }

        [Range(1, int.MaxValue)]
        public int QuotationId { get; set; }

        [Required]
        public string ItemName { get; set; } = string.Empty;

        [Range(1, int.MaxValue)]
        public int Quantity { get; set; }
    }
}