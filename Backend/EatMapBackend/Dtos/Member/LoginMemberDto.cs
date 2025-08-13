namespace EatMapBackend.Dtos.Member
{
    public class LoginMemberDto
    {
        public required string LoginProvider { get; set; } // "phone", "email", "google", "facebook"
        public required string ProviderKey { get; set; }   // 手機號碼、email、第三方id
        public required string Password { get; set; }      // 僅密碼型登入時使用
    }
}