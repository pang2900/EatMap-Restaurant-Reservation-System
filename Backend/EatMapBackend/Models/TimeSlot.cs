using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EatMapBackend.Models;

public class TimeSlot
{
    [Key]
    public int Id { get; set; }

    [Required]
    public int RestaurantId { get; set; }

    [Required]
    public DateTime StartTime { get; set; }

    [Required]
    [Range(1, 100, ErrorMessage = "可用座位數必須在1到100之間")]
    public int AvailableSeats { get; set; }

    [Required]
    [Range(0, 100, ErrorMessage = "已預訂座位數必須在0到100之間")]
    public int BookedSeats { get; set; }

    [Required]
    public bool IsActive { get; set; } = true;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime? UpdatedAt { get; set; }

    // Navigation properties
    [ForeignKey("RestaurantId")]
    public virtual Restaurant Restaurant { get; set; }

    public virtual ICollection<ReservationNew> Reservations { get; set; } = new List<ReservationNew>();
}