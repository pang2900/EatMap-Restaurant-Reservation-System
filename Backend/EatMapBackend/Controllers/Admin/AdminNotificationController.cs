using Microsoft.AspNetCore.Mvc;
using EatMapBackend.Models;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using EatMapBackend.Dtos.Notification;
using EatMapBackend.Services;
using EatMapBackend.Dtos;

namespace EatMapBackend.Controllers.Admin
{
    [ApiController]
    [Route("api/admin/notifications")]
    [Authorize(Roles = "admin,SystemAdmin")]
    public class AdminNotificationController : ControllerBase
    {
        private readonly INotificationService _notificationService;

        public AdminNotificationController(INotificationService notificationService)
        {
            _notificationService = notificationService;
        }

        [HttpPost("send-push")]
        public async Task<IActionResult> SendPushNotification([FromBody] SendPushNotificationDto dto)
        {
            var success = await _notificationService.SendPushNotificationAsync(dto);
            if (success)
            {
                return Ok(new { success = true, message = "推播通知已模擬發送" });
            }
            return BadRequest(new { success = false, message = "發送失敗" });
        }

        [HttpGet]
        public async Task<IActionResult> GetAllNotifications([FromQuery] PagingParameters pagingParameters)
        {
            var notifications = await _notificationService.GetAllNotificationsAsync(pagingParameters);
            return Ok(new { success = true, data = notifications });
        }
    }
}
