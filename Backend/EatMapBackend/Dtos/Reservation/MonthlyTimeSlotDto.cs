namespace EatMapBackend.Dtos.Reservation {
    public class TimeSlotDetailDto {
        public string Status { get; set; } // "open" or "closed"
        public int AvailableSeats { get; set; }
    }
    public class MonthlyTimeSlotDto : Dictionary<string, Dictionary<string, TimeSlotDetailDto>> { }
}
