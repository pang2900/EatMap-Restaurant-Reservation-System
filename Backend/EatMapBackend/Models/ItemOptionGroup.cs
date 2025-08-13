using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EatMapBackend.Models;

/// <summary>
/// 加購選項組表
/// </summary>
public partial class ItemOptionGroup
{
    [Key]
    public int OptionGroupId { get; set; }

    [Required]
    public string GroupName { get; set; }

    public string Description { get; set; }

    public string SelectionType { get; set; }

    public int? MaxSelectable { get; set; }

    public int? SortOrder { get; set; }

    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public DateTime CreatedAt { get; set; }

    [DatabaseGenerated(DatabaseGeneratedOption.Computed)]
    public DateTime UpdatedAt { get; set; }

    // Navigation properties
    public virtual ICollection<ItemOption> ItemOptions { get; set; } = new List<ItemOption>();
    
    public virtual ICollection<MenuOptionGroup> MenuOptionGroups { get; set; } = new List<MenuOptionGroup>();
}