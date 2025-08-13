using System.ComponentModel.DataAnnotations;

namespace EatMapBackend.Dtos.Reservation {
    public class CreateTimeSlotDto {
        [Required]
        public TimeOnly StartTime { get; set; }

        [Range(1, 100)]
        public int AvailableSeats { get; set; }
    }
}
