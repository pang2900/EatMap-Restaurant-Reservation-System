namespace EatMapBackend.Dtos.Member
{
    public class MemberListItemDto
    {
        public int MemberId { get; set; }
        public string Nickname { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string? Avatar { get; set; }
        public DateTime RegisterDate { get; set; }
        public DateTime? LastLoginDate { get; set; }
        public int StatusId { get; set; }
        public int Level { get; set; }
        public bool IsTemp { get; set; }
        public List<MemberRoleInListItemDto> MemberRoles { get; set; } = new();
    }

    public class MemberRoleInListItemDto
    {
        public int MemberRoleId { get; set; }
        public RoleInListItemDto? Role { get; set; }
    }

    public class RoleInListItemDto
    {
        public int RoleId { get; set; }
        public string RoleName { get; set; } = string.Empty;
        public string RoleCode { get; set; } = string.Empty; // 確保這裡使用 RoleCode
    }
} 