namespace EatMapBackend.Dtos.Member
{
    public class UpdateProfileDto
    {
        public int MemberId { get; set; }
        public string? Nickname { get; set; }
        public string? Phone { get; set; }
        public string? Email { get; set; }
        public string? Password { get; set; }
        public DateTime? BirthDate { get; set;}
        public string? LoginProvider { get; set; }
        public string? OldPassword { get; set; }
        public string? Avatar { get; set; }
        public string? AvatarBorderColor { get; set; }
    }
}