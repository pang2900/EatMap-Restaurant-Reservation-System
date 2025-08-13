using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EatMapBackend.Models;

/// <summary>
/// 訂單表
/// </summary>
public partial class Order
{
    [Key]
    public int OrderId { get; set; }

    public int MemberId { get; set; }

    public int RestaurantId { get; set; }

    public DateTime OrderTime { get; set; }

    public int TotalAmount { get; set; }

    public bool IsPaid { get; set; }

    public string PaymentMethod { get; set; }

    public string PaymentStatus { get; set; }

    public string OrderStatus { get; set; }

    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public DateTime CreatedAt { get; set; }

    [DatabaseGenerated(DatabaseGeneratedOption.Computed)]
    public DateTime UpdatedAt { get; set; }

    // Navigation properties
    [ForeignKey("MemberId")]
    public virtual Member Member { get; set; }

    [ForeignKey("RestaurantId")]
    public virtual Restaurant Restaurant { get; set; }

    public virtual ICollection<OrderDetail> OrderDetails { get; set; } = new List<OrderDetail>();
}