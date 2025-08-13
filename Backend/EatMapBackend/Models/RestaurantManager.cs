using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EatMapBackend.Models;

public class RestaurantManager
{
    [Key]
    public int Id { get; set; }

    [Required]
    public int UserId { get; set; }

    [Required]
    public int RestaurantId { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Navigation properties
    [ForeignKey("RestaurantId")]
    public virtual Restaurant Restaurant { get; set; }

    [ForeignKey("UserId")]
    public virtual Member User { get; set; }
}