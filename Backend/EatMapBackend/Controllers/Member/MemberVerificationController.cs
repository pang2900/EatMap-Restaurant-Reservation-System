using Microsoft.AspNetCore.Mvc;
using EatMapBackend.Dtos.Member;
using EatMapBackend.Models;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Text;
using Microsoft.Extensions.Configuration;
using EatMapBackend.Controllers.Base;

namespace EatMapBackend.Controllers.Member
{
    [ApiController]
    [Route("api/member/verification")]
    public class MemberVerificationController : BaseApiController {
        private readonly IConfiguration _configuration;

        public MemberVerificationController(EatMapV2Context context, IConfiguration configuration, ILogger<MemberVerificationController> logger)
            : base(context, logger) {
            _configuration = configuration;
        }

        [HttpPost("verify-code")]
        public async Task<IActionResult> VerifyCode([FromBody] VerifyCodeDto dto) {
            if (!ModelState.IsValid) {
                return ValidationErrorResponse();
            }

            // For testing, the code is hardcoded to "000000"
            if (dto.Code != "000000") {
                await LogMemberAction(null, "VerifyCode", $"驗證失敗：驗證碼 {dto.Code} 錯誤", status: "Failed");
                return ErrorResponse("驗證碼錯誤");
            }

            var member = await _context.Members.FirstOrDefaultAsync(m => m.Phone == dto.PhoneNumber);

            if (member == null) {
                await LogMemberAction(null, "VerifyCode", $"驗證失敗：手機號碼 {dto.PhoneNumber} 不存在", status: "Failed");
                return ErrorResponse("手機號碼不存在");
            }

            // Update member's IsTemp status to false upon successful verification (become a full member)
            member.IsTemp = false;
            _context.Entry(member).State = EntityState.Modified;

            // Also update the MemberLogins verification status
            var login = await _context.MemberLogins.FirstOrDefaultAsync(l => l.MemberId == member.MemberId && l.LoginProvider == "phone");
            if (login != null) {
                login!.Verified = true;
                _context.Entry(login).State = EntityState.Modified;
            }

            await _context.SaveChangesAsync();

            // Generate JWT for auto-login
            var token = await GenerateJwtToken(member);

            await LogMemberAction(member.MemberId, "VerifyCode", "手機驗證成功並自動登入", "Member", member.MemberId);
            return SuccessResponse("手機驗證成功並自動登入", new { token });
        }

        [HttpPost("verify-phone")]
        public async Task<IActionResult> VerifyPhone([FromBody] VerifyPhoneDto dto) {
            var member = await _context.Members.FindAsync(dto.MemberId);
            if (member == null || member.Phone != dto.PhoneNumber) {
                await LogMemberAction(dto.MemberId, "VerifyPhone", $"手機驗證失敗：會員 {dto.MemberId} 或手機號碼 {dto.PhoneNumber} 不匹配", status: "Failed");
                return ErrorResponse("會員或手機錯誤");
            }

            var verificationCodeRecord = await _context.VerificationCodes
                .Where(vc => vc.Target == dto.PhoneNumber && vc.Code == dto.SmsCode && (vc.Type == "PhoneVerification" || vc.Type == "Register") && !vc.IsUsed && vc.ExpireDate > DateTime.UtcNow)
                .OrderByDescending(vc => vc.CreatedDate)
                .FirstOrDefaultAsync();

            if (verificationCodeRecord == null) {
                await LogMemberAction(dto.MemberId, "VerifyPhone", $"手機驗證失敗：驗證碼 {dto.SmsCode} 無效、已過期或已使用", status: "Failed");
                return ErrorResponse("驗證碼錯誤或已過期");
            }

            // Mark code as used
            verificationCodeRecord.IsUsed = true;
            _context.Entry(verificationCodeRecord).State = EntityState.Modified;

            // Update member status
            member!.IsTemp = false;
            _context.Entry(member).State = EntityState.Modified;

            // Update member login status
            var login = await _context.MemberLogins.FirstOrDefaultAsync(l => l.MemberId == dto.MemberId && l.LoginProvider == "phone");
            if (login != null) {
                login.Verified = true;
                _context.Entry(login).State = EntityState.Modified;
            }

            await _context.SaveChangesAsync();

            await LogMemberAction(dto.MemberId, "VerifyPhone", "手機驗證成功，已升級正式會員", "Member", dto.MemberId);
            return SuccessResponse("手機驗證完成，已升級正式會員");
        }

        [HttpPost("send-verification-code")]
        public async Task<IActionResult> SendVerificationCode([FromBody] SendVerificationCodeDto dto) {
            if (string.IsNullOrEmpty(dto.PhoneNumber) && string.IsNullOrEmpty(dto.Email)) {
                await LogMemberAction(null, "SendVerificationCode", "發送驗證碼失敗：缺少手機號碼或Email", status: "Failed");
                return ErrorResponse("缺少手機號碼或Email");
            }

            string target = dto.PhoneNumber ?? dto.Email;
            string type = dto.Type; // e.g., "Register", "PasswordReset", "PhoneVerification"

            // If it's a temporary user and the type is "phone", assume it's for social registration completion
            // Only attempt to get MemberId if the user is authenticated.
            if (User.Identity != null && User.Identity.IsAuthenticated)
            {
                var memberId = GetMemberIdFromClaims();
                if (memberId != null)
                {
                    var member = await _context.Members.FindAsync(memberId.Value);
                    if (member != null && member.IsTemp && type == "phone")
                    {
                        type = "CompleteRegistration";
                        _logger.LogInformation("Overriding verification type to CompleteRegistration for temporary user {MemberId}", memberId);
                    }
                }
            }

            // Generate and save verification code
            string verificationCode = await GenerateAndSaveVerificationCode(target, type);

            // In a real application, this would call SMS service or email service to send the verification code
            if (!string.IsNullOrEmpty(dto.PhoneNumber)) {
                Console.WriteLine($"發送手機驗證碼到 {dto.PhoneNumber}: {verificationCode}");
                await LogMemberAction(null, "SendVerificationCode", $"發送手機驗證碼到 {dto.PhoneNumber}");
            } else if (!string.IsNullOrEmpty(dto.Email)) {
                Console.WriteLine($"發送Email驗證碼到 {dto.Email}: {verificationCode}");
                await LogMemberAction(null, "SendVerificationCode", $"發送Email驗證碼到 {dto.Email}");
            }

            return SuccessResponse("驗證碼已發送");
        }

        [Authorize]
        [HttpPost("send-phone-verification")]
        public async Task<IActionResult> SendPhoneVerification([FromBody] SendPhoneVerificationRequestDto dto) {
            var memberId = GetMemberIdFromClaims();
            if (memberId == null) {
                return ErrorResponse("Invalid token.", statusCode: 401);
            }

            var member = await _context.Members.FindAsync(memberId.Value);
            if (member == null) {
                return ErrorResponse("Member not found.");
            }

            // Normalize phone number
            var normalizedPhone = NormalizePhone(dto.PhoneNumber);

            // Check if phone number is already registered by another user
            var existingLogin = await _context.MemberLogins
                .FirstOrDefaultAsync(l => l.LoginProvider == "phone" && l.ProviderKey == normalizedPhone && l.MemberId != memberId.Value);

            if (existingLogin != null) {
                return ErrorResponse("Phone number is already registered by another user.");
            }

            // Generate and save verification code
            string verificationCode = await GenerateAndSaveVerificationCode(normalizedPhone, "PhoneVerification");

            // In a real application, this would call SMS service to send the verification code
            Console.WriteLine($"發送手機驗證碼到 {normalizedPhone}: {verificationCode}");

            await LogMemberAction(memberId, "SendPhoneVerification", $"發送手機驗證碼到 {normalizedPhone}", "Member", memberId);

            return SuccessResponse("Phone verification code sent.");
        }

        #region Helper Methods

        private async Task<string> GenerateJwtToken(EatMapBackend.Models.Member member, bool isTemp = false, string? email = null) {
            var tokenHandler = new JwtSecurityTokenHandler();
            var jwtKey = _configuration["JwtSettings:SecretKey"] ?? "your-super-secret-jwt-key-that-should-be-at-least-32-characters-long";
            var key = Encoding.UTF8.GetBytes(jwtKey);

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, member.MemberId.ToString()),
                new Claim(JwtRegisteredClaimNames.Sub, member.MemberId.ToString()),
                new Claim("http://schemas.xmlsoap.org/ws/2005/05/identity/claims/name", member.Nickname ?? "Unknown"),
                new Claim("http://schemas.xmlsoap.org/ws/2005/05/identity/claims/mobilephone", member.Phone ?? ""),
                new Claim("http://schemas.microsoft.com/ws/2008/06/identity/claims/role", "member"),
                new Claim("IsTemp", isTemp.ToString()),
                new Claim("Phone", member.Phone ?? ""),
                new Claim("Email", email ?? "")
            };

            var tokenDescriptor = new SecurityTokenDescriptor {
                Subject = new ClaimsIdentity(claims),
                Expires = DateTime.UtcNow.AddDays(7),
                Issuer = _configuration["JwtSettings:Issuer"],
                Audience = _configuration["JwtSettings:Audience"],
                SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature)
            };
            var token = tokenHandler.CreateToken(tokenDescriptor);
            return tokenHandler.WriteToken(token);
        }

        #endregion
    }
}