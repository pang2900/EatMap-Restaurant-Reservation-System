using EatMapBackend.Models;
using System.ComponentModel.DataAnnotations;

namespace EatMapBackend.Dtos.Reservation
{
    public class UpdateReservationStatusDto
    {
        [Required]
        public ReservationStatus Status { get; set; }
        
        public string? CancelReason { get; set; }
    }
}