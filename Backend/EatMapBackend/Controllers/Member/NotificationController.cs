using Microsoft.AspNetCore.Mvc;
using EatMapBackend.Models;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;
using EatMapBackend.Services;

namespace EatMapBackend.Controllers.Member
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize] // 所有通知相關的API都需要授權
    public class NotificationController : ControllerBase
    {
        private readonly INotificationService _notificationService;

        public NotificationController(INotificationService notificationService)
        {
            _notificationService = notificationService;
        }

        /// <summary>
        /// 獲取會員的通知列表
        /// </summary>
        /// <param name="isRead">可選：過濾已讀/未讀通知</param>
        /// <returns>通知列表</returns>
        [HttpGet]
        public async Task<IActionResult> GetNotifications([FromQuery] bool? isRead = null)
        {
            var memberIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
            if (memberIdClaim == null || !int.TryParse(memberIdClaim.Value, out int memberId))
            {
                return Unauthorized(new { success = false, message = "無效的會員ID" });
            }

            var notifications = await _notificationService.GetNotificationsAsync(memberId, isRead);
            return Ok(new { success = true, data = notifications });
        }

        /// <summary>
        /// 將指定通知標記為已讀
        /// </summary>
        /// <param name="id">通知ID</param>
        /// <returns>操作結果</returns>
        [HttpPut("{id}/read")]
        public async Task<IActionResult> MarkAsRead(int id)
        {
            var memberIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
            if (memberIdClaim == null || !int.TryParse(memberIdClaim.Value, out int memberId))
            {
                return Unauthorized(new { success = false, message = "無效的會員ID" });
            }

            var success = await _notificationService.MarkAsReadAsync(id, memberId);

            if (!success)
            {
                return NotFound(new { success = false, message = "通知不存在、不屬於當前會員或已被標記為已讀" });
            }

            return Ok(new { success = true, message = "通知已標記為已讀" });
        }

        /// <summary>
        /// 刪除指定通知
        /// </summary>
        /// <param name="id">通知ID</param>
        /// <returns>操作結果</returns>
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteNotification(int id)
        {
            var memberIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
            if (memberIdClaim == null || !int.TryParse(memberIdClaim.Value, out int memberId))
            {
                return Unauthorized(new { success = false, message = "無效的會員ID" });
            }

            var success = await _notificationService.DeleteNotificationAsync(id, memberId);

            if (!success)
            {
                return NotFound(new { success = false, message = "通知不存在或不屬於當前會員" });
            }

            return Ok(new { success = true, message = "通知已成功刪除" });
        }

        /// <summary>
        /// 將所有未讀通知標記為已讀
        /// </summary>
        /// <returns>操作結果</returns>
        [HttpPut("read-all")]
        public async Task<IActionResult> MarkAllAsRead()
        {
            var memberIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
            if (memberIdClaim == null || !int.TryParse(memberIdClaim.Value, out int memberId))
            {
                return Unauthorized(new { success = false, message = "無效的會員ID" });
            }

            var count = await _notificationService.MarkAllAsReadAsync(memberId);
            return Ok(new { success = true, message = $"已將 {count} 則通知標記為已讀" });
        }

        /// <summary>
        /// 獲取未讀通知的數量
        /// </summary>
        /// <returns>未讀通知數量</returns>
        [HttpGet("unread-count")]
        public async Task<IActionResult> GetUnreadCount()
        {
            var memberIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
            if (memberIdClaim == null || !int.TryParse(memberIdClaim.Value, out int memberId))
            {
                return Unauthorized(new { success = false, message = "無效的會員ID" });
            }

            var count = await _notificationService.GetUnreadCountAsync(memberId);
            return Ok(new { success = true, data = new { unreadCount = count } });
        }
    }
}