using EatMapBackend.Dtos;
using EatMapBackend.Models;
using EatMapBackend.Utilities; // Add this for PhoneHelper
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using System.Text.RegularExpressions;

namespace EatMapBackend.Controllers.Restaurant
{
    [Route("api/Restaurants")]
    [ApiController]
    public class RestaurantApplicationController : ControllerBase
    {
        private readonly EatMapV2Context _context;
        private readonly ILogger<RestaurantApplicationController> _logger;

        public RestaurantApplicationController(EatMapV2Context context, ILogger<RestaurantApplicationController> logger)
        {
            _context = context;
            _logger = logger;
        }

        /// <summary>
        /// 會員提交餐廳經理申請。
        /// </summary>
        /// <param name="request">申請資訊，包含餐廳名稱、地址和電話。</param>
        /// <returns>如果申請成功，返回201 Created；如果存在待處理的重複申請，返回409 Conflict。</returns>
        /// <response code="201">申請成功，並返回新建立的申請資源位置。</response>
        /// <response code="400">請求資料無效。</response>
        /// <response code="401">未經授權。</response>
        /// <response code="409">已存在待處理的申請。</response>
        /// <response code="500">伺服器內部錯誤。</response>
        [HttpPost("apply")]
        [Authorize]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> SubmitApplication([FromBody] RestaurantApplyRequest request)
        {
            // 驗證電話格式
            if (!PhoneHelper.IsValidPhoneNumber(request.Phone))
            {
                _logger.LogWarning("Invalid phone format for application submission: {Phone}", request.Phone);
                // 發送錯誤通知給申請者
                var memberIdClaimForNotification = User.FindFirst(ClaimTypes.NameIdentifier);
                if (memberIdClaimForNotification != null && int.TryParse(memberIdClaimForNotification.Value, out int memberIdForNotification))
                {
                    await _context.Notifications.AddAsync(new Notification
                    {
                        ReceiverMemberId = memberIdForNotification,
                        SenderType = "System",
                        NotificationType = "RestaurantApplyError",
                        Title = "餐廳經理申請失敗",
                        Content = $"您的餐廳經理申請因電話號碼格式無效而失敗。請輸入 6-20 位有效電話號碼，允許特殊符號如空格、連字號 '-'、括號 '()'。您輸入的電話號碼為: {request.Phone}",
                        CreatedDate = DateTime.Now,
                        IsPush = true,
                        Priority = 1,
                        TargetType = "RestaurantApplication",
                        TargetId = null // No application ID yet
                    });
                    await _context.SaveChangesAsync();
                }
                return BadRequest("電話號碼格式無效，請輸入 6-20 位有效電話號碼，允許特殊符號如空格、連字號 '-'、括號 '()'。");
            }

            var memberIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
            if (memberIdClaim == null || !int.TryParse(memberIdClaim.Value, out int memberId))
            {
                _logger.LogError("Member ID claim not found or invalid.");
                return Unauthorized("無法識別會員身份。");
            }

            // 檢查是否已有待處理的申請
            var existingApplication = await _context.RestaurantManagerApplications
                .FirstOrDefaultAsync(a => a.MemberId == memberId && a.Status == "Pending");

            if (existingApplication != null)
            {
                _logger.LogWarning("Member {MemberId} already has a pending application (ApplicationId: {ApplicationId}).", memberId, existingApplication.ApplicationId);
                return Conflict("您已有待處理的餐廳經理申請，請勿重複提交。");
            }

            var application = new RestaurantManagerApplication
            {
                MemberId = memberId,
                RestaurantName = request.RestaurantName,
                Address = request.Address,
                Phone = request.Phone,
                NormalizedPhone = PhoneHelper.NormalizePhoneNumber(request.Phone), // 儲存正規化後的電話號碼
                Status = "Pending",
                SubmittedAt = DateTime.Now
            };

            await _context.RestaurantManagerApplications.AddAsync(application);
            await _context.SaveChangesAsync();

            // 記錄會員操作日誌
            await _context.MemberActionLogs.AddAsync(new MemberActionLog
            {
                MemberId = memberId,
                Action = "SubmitRestaurantManagerApplication",
                Description = $"提交餐廳經理申請: {request.RestaurantName}, 電話: {request.Phone}",
                CreatedDate = DateTime.Now,
                Status = "Success",
                Ip = HttpContext.Connection.RemoteIpAddress?.ToString(),
                TargetType = "RestaurantManagerApplication",
                TargetId = application.ApplicationId
            });
            await _context.SaveChangesAsync();

            // 通知所有管理員有新的申請
            var adminRole = await _context.Roles.FirstOrDefaultAsync(r => r.RoleCode == "SystemAdmin");
            if (adminRole != null)
            {
                var adminMembers = await _context.MemberRoles
                    .Where(mr => mr.RoleId == adminRole.RoleId)
                    .Select(mr => mr.MemberId)
                    .ToListAsync();

                foreach (var adminId in adminMembers)
                {
                    await _context.Notifications.AddAsync(new Notification
                    {
                        ReceiverMemberId = adminId,
                        SenderType = "System",
                        NotificationType = "RestaurantApply",
                        Title = "新的餐廳經理申請",
                        Content = $"會員 {memberId} 提交了新的餐廳經理申請：{request.RestaurantName} (電話: {request.Phone})。",
                        CreatedDate = DateTime.Now,
                        IsPush = true,
                        Priority = 2,
                        TargetType = "RestaurantManagerApplication",
                        TargetId = application.ApplicationId
                    });
                }
                await _context.SaveChangesAsync();
            }
            else
            {
                _logger.LogWarning("SystemAdmin role not found for sending notifications.");
            }

            _logger.LogInformation("Member {MemberId} successfully submitted restaurant manager application (ApplicationId: {ApplicationId}).", memberId, application.ApplicationId);
            return Created($"/api/Restaurants/applications/{application.ApplicationId}", application);
        }

        [ApiExplorerSettings(IgnoreApi = true)] // Hide from Swagger
        private async Task<ActionResult<RestaurantManagerApplication>> GetApplicationById(int id)
        {
            var application = await _context.RestaurantManagerApplications.FindAsync(id);

            if (application == null)
            {
                return NotFound();
            }

            return application;
        }
    }
}
