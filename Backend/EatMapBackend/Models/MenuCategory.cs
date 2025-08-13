using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace EatMapBackend.Models;

/// <summary>
/// 菜單分類表
/// </summary>
public partial class MenuCategory
{
    [Key]
    public int MenuCategoryId { get; set; }

    [Required]
    public string CategoryName { get; set; }

    // Navigation property
    public virtual ICollection<Menu> Menus { get; set; } = new List<Menu>();
}