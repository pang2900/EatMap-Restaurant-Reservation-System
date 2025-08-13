namespace EatMapBackend.Dtos.Member
{
    public class MemberProfileDto
    {
        public int MemberId { get; set; }
        public required string Nickname { get; set; }
        public required string Phone { get; set; }
        public DateTime? BirthDate { get; set; }
        public int Points { get; set; }
        public int Level { get; set; }
        public string? Avatar { get; set; }
        public string? AvatarBorderColor { get; set; }
    }
}