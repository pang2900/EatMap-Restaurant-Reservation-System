using System.ComponentModel.DataAnnotations;

namespace EatMapBackend.Dtos.Reservation
{
    public class CancelReservationDto
    {
        [StringLength(500)]
        public string? Reason { get; set; }
    }
}