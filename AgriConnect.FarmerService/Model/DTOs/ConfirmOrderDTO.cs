using System.ComponentModel.DataAnnotations;

namespace AgriConnect.FarmerService.Model.DTOs
{
    public class ConfirmOrderDTO
    {
        [Range(1, int.MaxValue)]
        public int FarmerId { get; set; }

        [Range(1, int.MaxValue)]
        public int QuotationId { get; set; }
    }
}