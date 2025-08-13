namespace EatMapBackend.Dtos.Role
{
    public class RoleDto
    {
        public int RoleId { get; set; }
        public required string RoleName { get; set; }
        public string? RoleCode { get; set; }
        public int Level { get; set; }
        public string? Permissions { get; set; }
        public string? Description { get; set; }
        public string? Status { get; set; }
    }
}