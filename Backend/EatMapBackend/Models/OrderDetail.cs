using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EatMapBackend.Models;

/// <summary>
/// 訂單明細表
/// </summary>
public partial class OrderDetail
{
    [Key]
    public int OrderDetailId { get; set; }

    public int OrderId { get; set; }

    public int MenuId { get; set; }

    public string MenuNameSnapshot { get; set; }

    public int Quantity { get; set; }

    public string Note { get; set; }

    public int UnitPriceSnapshot { get; set; }

    // Navigation properties
    [ForeignKey("OrderId")]
    public virtual Order Order { get; set; }

    [ForeignKey("MenuId")]
    public virtual Menu Menu { get; set; }

    public virtual ICollection<OrderDetailOption> OrderDetailOptions { get; set; } = new List<OrderDetailOption>();
}