namespace EatMapBackend.Dtos.Role
{
    /// <summary>
    /// 角色使用統計 DTO
    /// </summary>
    public class RoleUsageStatsDto
    {
        public int RoleId { get; set; }
        public required string RoleName { get; set; }
        public int Level { get; set; }
        public required string Status { get; set; }
        public int ActiveMemberCount { get; set; }
        public int TotalMemberCount { get; set; }
        public DateTime? LastAssignedDate { get; set; }
        public List<MemberRoleAssignmentDto> RecentAssignments { get; set; } = new List<MemberRoleAssignmentDto>();
    }

    public class MemberRoleAssignmentDto
    {
        public int MemberId { get; set; }
        public required string MemberNickname { get; set; }
        public DateTime AssignedDate { get; set; }
        public required string Status { get; set; }
        public DateTime? ExpireDate { get; set; }
    }
}