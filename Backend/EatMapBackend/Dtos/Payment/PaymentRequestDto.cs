using System.ComponentModel.DataAnnotations;

namespace EatMapBackend.Dtos.Payment
{
    public class PaymentRequestDto
    {
        [Required]
        public int ReservationId { get; set; }
        
        [Required]
        [Range(0.01, 10000, ErrorMessage = "金額必須大於0且不超過10000")]
        public decimal Amount { get; set; }
        
        public string? ReturnUrl { get; set; }
    }
}