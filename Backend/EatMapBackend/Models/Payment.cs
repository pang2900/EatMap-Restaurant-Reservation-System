using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EatMapBackend.Models;

public enum PaymentStatus
{
    Paid = 1,
    Pending = 2,
    Failed = 3,
    Refunded = 4
}

public enum PaymentType
{
    Deposit = 0,
    Refund = 1
}

public class Payment
{
    [Key]
    public int Id { get; set; }

    [Required]
    public int ReservationId { get; set; }

    [Required]
    [StringLength(100)]
    public string TransactionId { get; set; }

    [Required]
    [Column(TypeName = "decimal(10,2)")]
    [Range(0.01, 10000, ErrorMessage = "金額必須大於0且小於10000")]
    public decimal Amount { get; set; }

    [Required]
    public PaymentStatus Status { get; set; } = PaymentStatus.Pending;

    [Required]
    public PaymentType Type { get; set; } = PaymentType.Deposit;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime? UpdatedAt { get; set; }

    [StringLength(2000)]
    public string? ECPayResponse { get; set; }

    // Navigation properties
    [ForeignKey("ReservationId")]
    public virtual Reservation Reservation { get; set; }
}