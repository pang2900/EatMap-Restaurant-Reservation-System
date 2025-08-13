using System.ComponentModel.DataAnnotations;

namespace EatMapBackend.Dtos.Member
{
    public class VerifyCodeDto
    {
        [Required(ErrorMessage = "手機號碼是必填的")]
        [Phone(ErrorMessage = "手機號碼格式不正確")]
        public string PhoneNumber { get; set; } = string.Empty;

        [Required(ErrorMessage = "驗證碼是必填的")]
        [StringLength(6, MinimumLength = 6, ErrorMessage = "驗證碼必須是6位數")]
        public string Code { get; set; } = string.Empty;
    }
}
