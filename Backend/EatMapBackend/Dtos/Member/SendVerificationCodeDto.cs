namespace EatMapBackend.Dtos.Member
{
    public class SendVerificationCodeDto
    {
        public string? PhoneNumber { get; set; }
        public string? Email { get; set; }
        public required string Type { get; set; } // e.g., "Register", "PasswordReset"
    }
}