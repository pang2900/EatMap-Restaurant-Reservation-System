using System.ComponentModel.DataAnnotations;

namespace EatMapBackend.Dtos.Member
{
    public class RegisterMemberDto
    {
        [Required(ErrorMessage = "暱稱是必填的")]
        [StringLength(50, ErrorMessage = "暱稱長度不能超過50個字元")]
        public string Nickname { get; set; } = string.Empty;

        [Required(ErrorMessage = "登入提供者是必填的")]
        [StringLength(10, ErrorMessage = "登入提供者長度不能超過10個字元")]
        public string LoginProvider { get; set; } = string.Empty; // "email" or "phone"

        [Required(ErrorMessage = "提供者金鑰是必填的")]
        [StringLength(100, ErrorMessage = "提供者金鑰長度不能超過100個字元")]
        public string ProviderKey { get; set; } = string.Empty;

        [StringLength(100, MinimumLength = 8, ErrorMessage = "密碼長度必須在8到100個字元之間")]
        [RegularExpression("^(?=.*[a-z])(?=.*[A-Z])(?=.*\\d)(?=.*[^\\da-zA-Z]).{8,}$", ErrorMessage = "密碼必須包含至少一個大寫字母、一個小寫字母、一個數字和一個特殊字元")]
        public string Password { get; set; } = string.Empty;

        [Phone(ErrorMessage = "手機號碼格式不正確")]
        public string PhoneNumber { get; set; } = string.Empty;

        [EmailAddress(ErrorMessage = "Email格式不正確")]
        public string? Email { get; set; }

        public DateTime? BirthDate { get; set; }
    }

    public class QuickRegisterMemberDto
    {
        [Required(ErrorMessage = "暱稱是必填的")]
        [StringLength(50, ErrorMessage = "暱稱長度不能超過50個字元")]
        public string Nickname { get; set; } = string.Empty;

        [Required(ErrorMessage = "手機號碼是必填的")]
        [Phone(ErrorMessage = "手機號碼格式不正確")]
        public string PhoneNumber { get; set; } = string.Empty;
    }
}