namespace EatMapBackend.Dtos.Notification
{
    public class SendPushNotificationDto
    {
        public int MemberId { get; set; }
        public required string Title { get; set; }
        public required string Body { get; set; }
        public required string Type { get; set; } // e.g., "Reservation", "Points", "System"
        public int? TargetId { get; set; }
    }
}