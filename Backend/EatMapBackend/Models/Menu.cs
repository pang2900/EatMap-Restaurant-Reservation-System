using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EatMapBackend.Models;

/// <summary>
/// 菜單品項表
/// </summary>
public partial class Menu
{
    [Key]
    public int MenuId { get; set; }

    public int RestaurantId { get; set; }

    public int? MenuCategoryId { get; set; }

    [Required]
    public string Name { get; set; }

    public string Description { get; set; }

    public int Price { get; set; }

    public bool IsAvailable { get; set; }

    public string ImageUrl { get; set; }

    public int? SortOrder { get; set; }

    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public DateTime CreatedAt { get; set; }

    [DatabaseGenerated(DatabaseGeneratedOption.Computed)]
    public DateTime UpdatedAt { get; set; }

    // Navigation properties
    [ForeignKey("RestaurantId")]
    public virtual Restaurant Restaurant { get; set; }

    [ForeignKey("MenuCategoryId")]
    public virtual MenuCategory MenuCategory { get; set; }
    
    public virtual ICollection<MenuOptionGroup> MenuOptionGroups { get; set; } = new List<MenuOptionGroup>();
    
    public virtual ICollection<OrderDetail> OrderDetails { get; set; } = new List<OrderDetail>();
}