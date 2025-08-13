using System.ComponentModel.DataAnnotations;

namespace EatMapBackend.Dtos.Member
{
    /// <summary>
    /// 更新會員狀態 DTO
    /// </summary>
    public class UpdateMemberStatusDto
    {
        [Required]
        public int StatusId { get; set; }
        
        public string? Reason { get; set; }
    }
}