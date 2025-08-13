using System.ComponentModel.DataAnnotations;

namespace EatMapBackend.Dtos.Member
{
    /// <summary>
    /// 管理員更新會員資料 DTO
    /// </summary>
    public class UpdateMemberProfileAdminDto
    {
        [StringLength(50, ErrorMessage = "暱稱長度不能超過 50 個字符")]
        public string? Nickname { get; set; }
        
        [StringLength(255, ErrorMessage = "頭像 URL 長度不能超過 255 個字符")]
        public string? Avatar { get; set; }
        
        [StringLength(7, ErrorMessage = "頭像邊框顏色格式不正確")]
        public string? AvatarBorderColor { get; set; }
        
        public DateTime? BirthDate { get; set; }
        
        [StringLength(500, ErrorMessage = "備註長度不能超過 500 個字符")]
        public string? Note { get; set; }
        
        public string? UpdateReason { get; set; }
    }
}