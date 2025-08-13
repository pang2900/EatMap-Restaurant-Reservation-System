using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EatMapBackend.Models;

public enum NotificationType
{
    Email = 0,
    SMS = 1
}

public enum NotificationStatus
{
    Pending = 0,
    Sent = 1,
    Failed = 2
}

public class NotificationNew
{
    [Key]
    public int Id { get; set; }

    [Required]
    public int UserId { get; set; }

    [Required]
    [StringLength(500)]
    public string Message { get; set; }

    [Required]
    public NotificationType Type { get; set; } = NotificationType.Email;

    [Required]
    public NotificationStatus Status { get; set; } = NotificationStatus.Pending;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime? SentAt { get; set; }

    [StringLength(500)]
    public string? ErrorMessage { get; set; }

    [Required]
    public int? ReservationId { get; set; }

    // Navigation properties
    [ForeignKey("UserId")]
    public virtual Member User { get; set; }

    [ForeignKey("ReservationId")]
    public virtual ReservationNew Reservation { get; set; }
}