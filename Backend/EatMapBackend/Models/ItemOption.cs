using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EatMapBackend.Models;

/// <summary>
/// 加購選項表
/// </summary>
public partial class ItemOption
{
    [Key]
    public int ItemOptionId { get; set; }

    public int OptionGroupId { get; set; }

    [Required]
    public string OptionName { get; set; }

    public int Price { get; set; }

    public bool IsDefault { get; set; }

    public int? SortOrder { get; set; }

    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public DateTime CreatedAt { get; set; }

    [DatabaseGenerated(DatabaseGeneratedOption.Computed)]
    public DateTime UpdatedAt { get; set; }

    // Navigation properties
    [ForeignKey("OptionGroupId")]
    public virtual ItemOptionGroup ItemOptionGroup { get; set; }
}