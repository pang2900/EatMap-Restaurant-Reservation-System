namespace EatMapBackend.Dtos.Role
{
    public class AssignRoleDto
    {
        public int MemberId { get; set; }
        public int RoleId { get; set; }
        public DateTime? EffectiveDate { get; set; }
        public DateTime? ExpireDate { get; set; }
        public required string Status { get; set; }
        public required string Note { get; set; }
    }
}