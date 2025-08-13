using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using EatMapBackend.Models;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using EatMapBackend.Dtos.Member;

namespace EatMapBackend.Controllers.Member
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize] // 所有積分相關的API都需要授權
    public class PointController : ControllerBase
    {
        private readonly EatMapV2Context _context;

        public PointController(EatMapV2Context context)
        {
            _context = context;
        }

        /// <summary>
        /// 獲取會員的積分歷史記錄。管理員可查詢指定會員，一般會員僅能查詢自身紀錄。
        /// </summary>
        /// <param name="memberId">可選的會員 ID。如果提供，將查詢該會員的紀錄（需要管理員權限）。如果省略，則查詢當前登入使用者的紀錄。</param>
        /// <returns>積分歷史記錄列表</returns>
        [HttpGet("history/{memberId:int?}")]
        public async Task<IActionResult> GetPointHistory(int? memberId)
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
            if (userIdClaim == null || !int.TryParse(userIdClaim.Value, out int currentUserId))
            {
                return Unauthorized("無法識別使用者。");
            }

            int targetMemberId;

            if (memberId.HasValue)
            {
                targetMemberId = memberId.Value;
                // If a specific memberId is requested, check for permissions
                if (currentUserId != targetMemberId)
                {
                    var isAdmin = User.IsInRole("Admin") || User.IsInRole("SystemAdmin");
                    if (!isAdmin)
                    {
                        return Forbid("您沒有權限查詢其他會員的積分歷史。");
                    }
                }
            }
            else
            {
                // If no memberId is provided, default to the currently logged-in user
                targetMemberId = currentUserId;
            }

            var member = await _context.Members.FindAsync(targetMemberId);
            if (member == null)
            {
                return NotFound(new { success = false, message = "會員不存在" });
            }

            var history = await _context.MemberPointLogs
                .Where(log => log.MemberId == targetMemberId)
                .OrderByDescending(log => log.CreatedDate)
                .ToListAsync();

            return Ok(new { success = true, data = history, pointBalance = member.Points });
        }

        /// <summary>
        /// 會員積分兌換
        /// </summary>
        /// <param name="dto">包含兌換積分數量的DTO</param>
        /// <returns>操作結果</returns>
        [HttpPost("redeem")]
        public async Task<IActionResult> RedeemPoints([FromBody] RedeemPointsDto dto)
        {
            var memberIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
            if (memberIdClaim == null || !int.TryParse(memberIdClaim.Value, out int memberId))
            {
                return Unauthorized(new { success = false, message = "無效的會員ID" });
            }

            var member = await _context.Members.FindAsync(memberId);
            if (member == null)
            {
                return NotFound(new { success = false, message = "會員不存在" });
            }

            if (dto.PointsToRedeem <= 0)
            {
                return BadRequest(new { success = false, message = "兌換積分數量必須大於零" });
            }

            if (member.Points < dto.PointsToRedeem)
            {
                return BadRequest(new { success = false, message = "積分不足" });
            }

            var balanceBefore = member.Points;
            member.Points -= dto.PointsToRedeem;
            var balanceAfter = member.Points;

            var pointLog = new MemberPointLog
            {
                MemberId = memberId,
                Points = -dto.PointsToRedeem, // 兌換為負數
                Type = "Redeem",
                Description = dto.RedeemItemId.HasValue ? $"兌換商品ID: {dto.RedeemItemId.Value}" : $"積分兌換: {dto.PointsToRedeem}",
                BalanceBefore = balanceBefore,
                BalanceAfter = balanceAfter,
                Status = "Completed",
                CreatedDate = DateTime.UtcNow
            };

            _context.MemberPointLogs.Add(pointLog);
            _context.Entry(member).State = EntityState.Modified;
            await _context.SaveChangesAsync();

            return Ok(new { success = true, message = "積分兌換成功", currentPoints = member.Points });
        }
    }
}
