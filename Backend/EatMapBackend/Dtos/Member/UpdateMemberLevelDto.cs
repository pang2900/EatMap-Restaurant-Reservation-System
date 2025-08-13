using System.ComponentModel.DataAnnotations;

namespace EatMapBackend.Dtos.Member
{
    /// <summary>
    /// 更新會員等級 DTO
    /// </summary>
    public class UpdateMemberLevelDto
    {
        [Required]
        [Range(1, 10, ErrorMessage = "會員等級必須在 1-10 之間")]
        public int Level { get; set; }
        
        public string? Reason { get; set; }
    }
}