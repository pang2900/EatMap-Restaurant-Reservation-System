
using Microsoft.AspNetCore.Mvc;
using EatMapBackend.Dtos.Member;
using EatMapBackend.Models;
using EatMapBackend.Services;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;

namespace EatMapBackend.Controllers.Member
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize] // Require authentication for all actions in this controller
    public class MemberCenterController : ControllerBase
    {
        private readonly EatMapV2Context _context;
        private readonly IFileUploadService _fileUploadService;

        public MemberCenterController(EatMapV2Context context, IFileUploadService fileUploadService)
        {
            _context = context;
            _fileUploadService = fileUploadService;
        }

        // GET: api/MemberCenter/profile
        [HttpGet("profile")]
        public async Task<IActionResult> GetProfile()
        {
            var memberId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(memberId))
            {
                return Unauthorized(new { success = false, message = "無法取得使用者資訊" });
            }

            var member = await _context.Members.FindAsync(int.Parse(memberId));
            if (member == null)
            {
                return NotFound(new { success = false, message = "會員不存在" });
            }

            var emailLogin = await _context.MemberLogins.FirstOrDefaultAsync(l => l.MemberId == member.MemberId && l.LoginProvider == "email");

            var result = new MemberProfileDto
            {
                MemberId = member.MemberId,
                Nickname = member.Nickname,
                Phone = member.Phone,
                BirthDate = member.BirthDate,
                Points = member.Points,
                Level = member.Level,
                Avatar = string.IsNullOrEmpty(member.Avatar) ? null : _fileUploadService.GetAvatarUrl(member.Avatar),
                AvatarBorderColor = member.AvatarBorderColor
            };

            return Ok(new { success = true, message = "查詢成功", data = result });
        }

        // PUT: api/MemberCenter/profile
        [HttpPut("profile")]
        public async Task<IActionResult> UpdateProfile([FromBody] UpdateMyProfileDto dto)
        {
            var memberId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(memberId))
            {
                return Unauthorized(new { success = false, message = "無法取得使用者資訊" });
            }

            var member = await _context.Members.FindAsync(int.Parse(memberId));
            if (member == null)
            {
                return NotFound(new { success = false, message = "會員不存在" });
            }

            if (!string.IsNullOrEmpty(dto.Nickname)) member.Nickname = dto.Nickname;
            if (dto.BirthDate.HasValue) member.BirthDate = dto.BirthDate;

            // For simplicity, this example does not handle password or email/phone updates.
            // A more complete implementation would require additional verification steps.

            _context.Entry(member).State = EntityState.Modified;
            await _context.SaveChangesAsync();

            return Ok(new { success = true, message = "修改成功" });
        }

        // GET: api/MemberCenter/reservations
        [HttpGet("reservations")]
        public async Task<IActionResult> GetReservations()
        {
            var memberId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(memberId))
            {
                return Unauthorized(new { success = false, message = "無法取得使用者資訊" });
            }

            var reservations = await _context.Reservations
                .Where(r => r.MemberId == int.Parse(memberId))
                .ToListAsync();

            return Ok(new { success = true, data = reservations });
        }

        // GET: api/MemberCenter/comments
        [HttpGet("comments")]
        public async Task<IActionResult> GetComments()
        {
            var memberId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(memberId))
            {
                return Unauthorized(new { success = false, message = "無法取得使用者資訊" });
            }

            var comments = await _context.Comments
                .Where(c => c.MemberId == int.Parse(memberId))
                .ToListAsync();

            return Ok(new { success = true, data = comments });
        }
    }
}
