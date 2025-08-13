using Microsoft.AspNetCore.Mvc;
using EatMapBackend.Models;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using EatMapBackend.Dtos.Member;
using System.Linq;

namespace EatMapBackend.Controllers.Admin
{
    [ApiController]
    [Route("api/admin/points")]
    [Authorize(Roles = "admin,SystemAdmin")]
    public class AdminPointController : ControllerBase
    {
        private readonly EatMapV2Context _context;

        public AdminPointController(EatMapV2Context context)
        {
            _context = context;
        }

        [HttpPost("transaction")]
        public async Task<IActionResult> AddPointTransaction([FromBody] PointTransactionDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(new { success = false, message = "輸入資料驗證失敗", errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage) });
            }

            var member = await _context.Members.FindAsync(dto.MemberId);
            if (member == null)
            {
                return NotFound(new { success = false, message = "會員不存在" });
            }

            if (dto.Points == 0)
            {
                return BadRequest(new { success = false, message = "積分變動量不能為零" });
            }

            var allowedTypes = new[] { "AdminAdjustment", "ManualCorrection" };
            if (!allowedTypes.Contains(dto.Type))
            {
                return BadRequest(new { success = false, message = "不支援的積分交易類型" });
            }

            var balanceBefore = member.Points;
            member.Points += dto.Points;
            var balanceAfter = member.Points;

            var pointLog = new MemberPointLog
            {
                MemberId = dto.MemberId,
                Points = dto.Points,
                Type = dto.Type,
                Description = dto.Description,
                BalanceBefore = balanceBefore,
                BalanceAfter = balanceAfter,
                Status = "Completed",
                CreatedDate = System.DateTime.UtcNow
            };

            _context.MemberPointLogs.Add(pointLog);
            _context.Entry(member).State = EntityState.Modified;
            await _context.SaveChangesAsync();

            return Ok(new { success = true, message = "積分交易成功", currentPoints = member.Points });
        }

        [HttpGet("top-members-by-points")]
        public async Task<IActionResult> GetTopMembersByPoints([FromQuery] int topN = 10)
        {
            var topMembers = await _context.Members
                .OrderByDescending(m => m.Points)
                .Take(topN)
                .Select(m => new { m.MemberId, m.Nickname, m.Points })
                .ToListAsync();

            return Ok(new { success = true, data = topMembers });
        }
    }
}
