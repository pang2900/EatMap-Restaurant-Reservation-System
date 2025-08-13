using System;

namespace EatMapBackend.Dtos.Member
{
    public class UpdateMyProfileDto
    {
        public string? Nickname { get; set; }
        public DateTime? BirthDate { get; set; }
        public string? Avatar { get; set; }
        public string? AvatarBorderColor { get; set; }
    }
}
