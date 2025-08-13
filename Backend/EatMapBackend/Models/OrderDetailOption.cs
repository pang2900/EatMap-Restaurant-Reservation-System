using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EatMapBackend.Models;

/// <summary>
/// 訂單明細加購快照表
/// </summary>
[Table("OrderDetailOptions")]
public partial class OrderDetailOption
{
    [Key, Column(Order = 0)]
    public int OrderDetailId { get; set; }

    [Key, Column(Order = 1)]
    public int ItemOptionId { get; set; }

    public int Quantity { get; set; }

    public int PriceSnapshot { get; set; }

    public string Note { get; set; }

    // Navigation properties
    [ForeignKey("OrderDetailId")]
    public virtual OrderDetail OrderDetail { get; set; }

    [ForeignKey("ItemOptionId")]
    public virtual ItemOption ItemOption { get; set; }
}