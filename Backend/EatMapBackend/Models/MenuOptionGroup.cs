using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EatMapBackend.Models;

/// <summary>
/// 菜單-加購組對應表
/// </summary>
[Table("MenuOptionGroups")]
public partial class MenuOptionGroup
{
    [Key, Column(Order = 0)]
    public int MenuId { get; set; }

    [Key, Column(Order = 1)]
    public int OptionGroupId { get; set; }

    // Navigation properties
    [ForeignKey("MenuId")]
    public virtual Menu Menu { get; set; }

    [ForeignKey("OptionGroupId")]
    public virtual ItemOptionGroup ItemOptionGroup { get; set; }
}