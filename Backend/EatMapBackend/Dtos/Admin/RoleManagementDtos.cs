using System.ComponentModel.DataAnnotations;

namespace EatMapBackend.Dtos.Admin
{
    /// <summary>
    /// 批量分配角色 DTO
    /// </summary>
    public class BatchAssignRoleDto
    {
        [Required]
        public List<int> MemberIds { get; set; } = new();

        [Required]
        public int RoleId { get; set; }

        public DateTime? EffectiveDate { get; set; }

        public DateTime? ExpireDate { get; set; }

        [StringLength(20)]
        public string? Status { get; set; } = "Active";

        [StringLength(500)]
        public string? Note { get; set; }
    }

    /// <summary>
    /// 角色權限 DTO
    /// </summary>
    public class RolePermissionDto
    {
        public int RoleId { get; set; }
        public string RoleName { get; set; } = string.Empty;
        public int Level { get; set; }
        public List<string> CurrentPermissions { get; set; } = new();
        public List<string> InheritedPermissions { get; set; } = new();
        public List<string> AllPermissions { get; set; } = new();
        public List<RoleHierarchyDto> InheritedFrom { get; set; } = new();
    }

    /// <summary>
    /// 角色層級 DTO
    /// </summary>
    public class RoleHierarchyDto
    {
        public int RoleId { get; set; }
        public string RoleName { get; set; } = string.Empty;
        public int Level { get; set; }
        public string? Description { get; set; }
        public int MemberCount { get; set; }
    }

    /// <summary>
    /// 角色統計 DTO
    /// </summary>
    public class RoleStatisticsDto
    {
        public RoleSummaryDto Summary { get; set; } = new();
        public List<RoleUsageDto> RoleUsage { get; set; } = new();
        public List<RoleLevelStatDto> LevelStatistics { get; set; } = new();
    }

    /// <summary>
    /// 角色摘要 DTO
    /// </summary>
    public class RoleSummaryDto
    {
        public int TotalRoles { get; set; }
        public int ActiveRoles { get; set; }
        public int InactiveRoles { get; set; }
        public int TotalAssignments { get; set; }
    }

    /// <summary>
    /// 角色使用情況 DTO
    /// </summary>
    public class RoleUsageDto
    {
        public int RoleId { get; set; }
        public string RoleName { get; set; } = string.Empty;
        public int Level { get; set; }
        public string Status { get; set; } = string.Empty;
        public int MemberCount { get; set; }
        public int TotalAssigned { get; set; }
    }

    /// <summary>
    /// 角色等級統計 DTO
    /// </summary>
    public class RoleLevelStatDto
    {
        public int Level { get; set; }
        public int RoleCount { get; set; }
        public int ActiveRoleCount { get; set; }
        public int TotalMembers { get; set; }
    }

    /// <summary>
    /// 更新角色權限 DTO
    /// </summary>
    public class UpdateRolePermissionsDto
    {
        [Required]
        public string[] Permissions { get; set; } = Array.Empty<string>();
        
        public string? Reason { get; set; }
    }

    /// <summary>
    /// 角色複製 DTO
    /// </summary>
    public class CopyRoleDto
    {
        [Required]
        [StringLength(50)]
        public string NewRoleName { get; set; } = string.Empty;

        [StringLength(20)]
        public string? NewRoleCode { get; set; }

        public int? NewLevel { get; set; }

        [StringLength(200)]
        public string? Description { get; set; }

        public bool CopyPermissions { get; set; } = true;
    }
}