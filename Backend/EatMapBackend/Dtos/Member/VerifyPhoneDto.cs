namespace EatMapBackend.Dtos.Member
{
    public class VerifyPhoneDto
    {
        public int MemberId { get; set; }
        public required string PhoneNumber { get; set; }
        public required string SmsCode { get; set; }
    }
}