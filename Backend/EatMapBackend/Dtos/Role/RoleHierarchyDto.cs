namespace EatMapBackend.Dtos.Role
{
    /// <summary>
    /// 角色層級管理 DTO
    /// </summary>
    public class RoleHierarchyDto
    {
        public int RoleId { get; set; }
        public required string RoleName { get; set; }
        public int Level { get; set; }
        public required string Status { get; set; }
        public List<string> InheritedPermissions { get; set; } = new List<string>();
        public List<RoleHierarchyDto> ChildRoles { get; set; } = new List<RoleHierarchyDto>();
    }
}