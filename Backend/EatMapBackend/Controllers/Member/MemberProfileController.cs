using Microsoft.AspNetCore.Mvc;
using EatMapBackend.Dtos.Member;
using EatMapBackend.Models;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using Microsoft.AspNetCore.Authorization;
using EatMapBackend.Controllers.Base;

namespace EatMapBackend.Controllers.Member
{
    [ApiController]
    [Route("api/member/profile")]
    public class MemberProfileController : BaseApiController
    {
        public MemberProfileController(EatMapV2Context context, ILogger<MemberProfileController> logger)
            : base(context, logger)
        {
        }

        [Authorize]
        [HttpGet]
        public async Task<IActionResult> GetProfile([FromQuery] int memberId)
        {
            var member = await _context.Members.FindAsync(memberId);
            if (member == null)
                return ErrorResponse("會員不存在", statusCode: 404);

            var emailLogin = await _context.MemberLogins.FirstOrDefaultAsync(l => l.MemberId == memberId && l.LoginProvider == "email");

            var result = new MemberProfileDto
            {
                MemberId = member.MemberId,
                Nickname = member!.Nickname,
                Phone = member!.Phone,
                BirthDate = member.BirthDate,
                Points = member.Points,
                Level = member.Level,
                Avatar = member.Avatar,
                AvatarBorderColor = member.AvatarBorderColor
            };

            return SuccessResponse("查詢成功", result);
        }

        [HttpPut]
        public async Task<IActionResult> UpdateProfile([FromBody] UpdateProfileDto dto)
        {
            var member = await _context.Members.FindAsync(dto.MemberId);

            if (member == null)
            {
                await LogMemberAction(dto.MemberId, "UpdateProfile", $"更新會員資料失敗：會員 {dto.MemberId} 不存在", "Member", dto.MemberId, "Failed");
                return ErrorResponse("會員不存在", statusCode: 404);
            }

            if (!string.IsNullOrEmpty(dto.Nickname)) member.Nickname = dto.Nickname;
            if (!string.IsNullOrEmpty(dto.Phone)) member.Phone = dto.Phone;
            if (dto.BirthDate != null) member.BirthDate = dto.BirthDate;
            if (dto.Avatar != null) member.Avatar = dto.Avatar;
            if (dto.AvatarBorderColor != null) member.AvatarBorderColor = dto.AvatarBorderColor;

            // Password modification
            if (!string.IsNullOrEmpty(dto.Password) && !string.IsNullOrEmpty(dto.LoginProvider))
            {
                var login = await _context.MemberLogins
                    .FirstOrDefaultAsync(l => l.MemberId == dto.MemberId && l.LoginProvider == dto.LoginProvider);

                if (login == null)
                {
                    await LogMemberAction(dto.MemberId, "UpdateProfile", $"更新會員資料失敗：登入方式 {dto.LoginProvider} 不存在", "Member", dto.MemberId, "Failed");
                    return ErrorResponse("登入方式不存在");
                }

                // Validate old password
                if (string.IsNullOrEmpty(dto.OldPassword) || string.IsNullOrEmpty(login.PasswordHash) || !BCrypt.Net.BCrypt.Verify(dto.OldPassword, login.PasswordHash))
                {
                    await LogMemberAction(dto.MemberId, "UpdateProfile", "更新會員資料失敗：舊密碼錯誤", "Member", dto.MemberId, "Failed");
                    return ErrorResponse("舊密碼錯誤");
                }

                login.PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password);
                _context.Entry(login).State = EntityState.Modified;
                await LogMemberAction(dto.MemberId, "ChangePassword", "會員密碼已修改", "Member", dto.MemberId);
            }

            _context.Entry(member).State = EntityState.Modified;
            await _context.SaveChangesAsync();

            await LogMemberAction(dto.MemberId, "UpdateProfile", "會員資料已更新", "Member", dto.MemberId);
            return SuccessResponse("修改成功");
        }


    }
}