using System.ComponentModel.DataAnnotations;

namespace EatMapBackend.Dtos.Order
{
    /// <summary>
    /// 用於更新訂單狀態的 DTO
    /// </summary>
    public class UpdateOrderStatusDto
    {
        /// <summary>
        /// 新的訂單狀態
        /// </summary>
        [Required]
        public string Status { get; set; }
    }
}
