using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EatMapBackend.Models;

public enum ReservationStatus
{
    Confirmed = 1,
    Completed = 2,
    Cancelled = 3
}

public class ReservationNew
{
    [Key]
    public int Id { get; set; }

    [Required]
    public int MemberId { get; set; }

    [Required]
    public int RestaurantId { get; set; }

    [Required]
    public DateTime ReservationTime { get; set; }

    [Required]
    [Range(1, 20, ErrorMessage = "派對人數必須在1到20人之間")]
    public int PartySize { get; set; }

    [Required]
    public ReservationStatus Status { get; set; } = ReservationStatus.Confirmed;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime? UpdatedAt { get; set; }

    [StringLength(500)]
    public string? SpecialRequests { get; set; }

    [StringLength(500)]
    public string? CancelReason { get; set; }

    public DateTime? CancelledAt { get; set; }

    // Navigation properties
    [ForeignKey("MemberId")]
    public virtual Member Member { get; set; }

    [ForeignKey("RestaurantId")]
    public virtual Restaurant Restaurant { get; set; }

    //[NotMapped]
    public virtual ICollection<Payment> Payments { get; set; } = new List<Payment>();
    
    public virtual ICollection<NotificationNew> Notifications { get; set; } = new List<NotificationNew>();
}