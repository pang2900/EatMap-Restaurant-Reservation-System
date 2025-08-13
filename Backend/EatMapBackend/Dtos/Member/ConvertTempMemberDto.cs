using System.ComponentModel.DataAnnotations;

namespace EatMapBackend.Dtos.Member
{
    /// <summary>
    /// 轉換臨時會員為正式會員 DTO
    /// </summary>
    public class ConvertTempMemberDto
    {
        [Required]
        [StringLength(50, ErrorMessage = "暱稱長度不能超過 50 個字符")]
        public required string Nickname { get; set; }
        
        [StringLength(20, ErrorMessage = "電話號碼長度不能超過 20 個字符")]
        public string? Phone { get; set; }
        
        public DateTime? BirthDate { get; set; }
        
        public string? ConvertReason { get; set; }
    }
}