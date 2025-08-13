namespace EatMapBackend.Dtos.Member
{
    public class SocialLoginDto
    {
        public required string Provider { get; set; } // 例如 "Google"
        public required string IdToken { get; set; }  // Google 提供的 ID token
    }
}