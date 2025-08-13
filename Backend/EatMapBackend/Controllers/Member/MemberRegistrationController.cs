using Microsoft.AspNetCore.Mvc;
using EatMapBackend.Dtos.Member;
using EatMapBackend.Models;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;
using EatMapBackend.Controllers.Base;

namespace EatMapBackend.Controllers.Member
{
    [ApiController]
    [Route("api/member/registration")]
    public class MemberRegistrationController : BaseApiController
    {
        public MemberRegistrationController(EatMapV2Context context, ILogger<MemberRegistrationController> logger)
            : base(context, logger)
        {
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterMemberDto dto)
        {
            if (!ModelState.IsValid)
            {
                await LogMemberAction(null, "Register", "註冊失敗：輸入資料驗證失敗", status: "Failed");
                return ValidationErrorResponse();
            }

            try
            {
                if (dto.LoginProvider != "email" && dto.LoginProvider != "phone")
                {
                    await LogMemberAction(null, "Register", $"註冊失敗：不支援的登入提供者 {dto.LoginProvider}", status: "Failed");
                    return ErrorResponse("不支援的登入提供者");
                }

                // Prevent duplicate registration
                if (await _context.MemberLogins.AnyAsync(l => l.LoginProvider == dto.LoginProvider && l.ProviderKey == dto.ProviderKey))
                {
                    await LogMemberAction(null, "Register", "註冊失敗：帳號已被註冊", status: "Failed");
                    return ErrorResponse("帳號已被註冊", statusCode: 409);
                }

                var member = new EatMapBackend.Models.Member
                {
                    Nickname = dto.Nickname,
                    Phone = dto.LoginProvider == "phone" ? dto.ProviderKey : dto.PhoneNumber, // Use ProviderKey for phone if LoginProvider is phone
                    RegisterDate = DateTime.UtcNow,
                    BirthDate = dto.BirthDate,
                    StatusId = 1, // Assuming 1 is active status
                    Points = 0,
                    Level = 1,
                    IsTemp = true // New registrations are temporary until verified
                };
                _context.Members.Add(member);
                await _context.SaveChangesAsync(); // Save member to get MemberId

                var login = new MemberLogin
                {
                    MemberId = member.MemberId,
                    LoginProvider = dto.LoginProvider,
                    ProviderKey = dto.ProviderKey,
                    PasswordHash = !string.IsNullOrEmpty(dto.Password) ? BCrypt.Net.BCrypt.HashPassword(dto.Password) : null,
                    Verified = false, // Set to false, will be verified by code
                    BindDate = DateTime.UtcNow
                };
                _context.MemberLogins.Add(login);
                await _context.SaveChangesAsync();

                // Send verification code based on LoginProvider
                if (dto.LoginProvider == "phone")
                {
                    await GenerateAndSaveVerificationCode(dto.ProviderKey, "Register");
                    // In a real application, you would send the SMS here
                    Console.WriteLine($"發送手機驗證碼到 {dto.ProviderKey} for registration.");
                }
                else if (dto.LoginProvider == "email")
                {
                    await GenerateAndSaveVerificationCode(dto.ProviderKey, "Register");
                    // In a real application, you would send the email here
                    Console.WriteLine($"發送Email驗證碼到 {dto.ProviderKey} for registration.");
                }

                await LogMemberAction(member.MemberId, "Register", "註冊成功", "Member", member.MemberId);
                return SuccessResponse("註冊成功，請驗證您的帳號", new
                {
                    member = new
                    {
                        memberId = member.MemberId,
                        nickname = member.Nickname,
                        phone = member.Phone,
                        loginProvider = dto.LoginProvider,
                        providerKey = dto.ProviderKey
                    }
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "註冊失敗：{Message}", ex.Message);
                await LogMemberAction(null, "Register", "註冊失敗：伺服器內部錯誤", status: "Failed");
                return ErrorResponse("後端內部錯誤：" + ex.Message, statusCode: 500);
            }
        }

        [HttpPost("quick-register")]
        public async Task<IActionResult> QuickRegister([FromBody] QuickRegisterMemberDto dto)
        {
            if (!ModelState.IsValid)
            {
                await LogMemberAction(null, "QuickRegister", "快速註冊失敗：輸入資料驗證失敗", status: "Failed");
                return ValidationErrorResponse();
            }

            if (await _context.MemberLogins.AnyAsync(l => l.LoginProvider == "phone" && l.ProviderKey == dto.PhoneNumber))
            {
                await LogMemberAction(null, "QuickRegister", "快速註冊失敗：手機號碼已被註冊", status: "Failed");
                return ErrorResponse("手機號碼已被註冊", statusCode: 409);
            }

            var member = new EatMapBackend.Models.Member
            {
                Nickname = dto.Nickname,
                Phone = dto.PhoneNumber,
                RegisterDate = DateTime.UtcNow,
                StatusId = 1,
                Points = 0,
                Level = 1,
                IsTemp = false // New quick-register members are not verified yet
            };
            _context.Members.Add(member);
            await _context.SaveChangesAsync();

            var login = new MemberLogin
            {
                MemberId = member.MemberId,
                LoginProvider = "phone",
                ProviderKey = dto.PhoneNumber,
                PasswordHash = null,
                Verified = false, // Not verified yet
                BindDate = DateTime.UtcNow
            };
            _context.MemberLogins.Add(login);
            await _context.SaveChangesAsync();

            // Send verification code
            await GenerateAndSaveVerificationCode(dto.PhoneNumber, "QuickRegister");
            Console.WriteLine($"發送手機驗證碼到 {dto.PhoneNumber} for quick registration.");

            await LogMemberAction(member.MemberId, "QuickRegister", "手機快速註冊成功", "Member", member.MemberId);
            return SuccessResponse("手機快速註冊成功，請驗證您的手機號碼", new
            {
                memberId = member.MemberId,
                nickname = member.Nickname,
                phone = member.Phone
            });
        }

        [Authorize]
        [HttpPost("complete-social-registration")]
        public async Task<IActionResult> CompleteSocialRegistration([FromBody] CompleteSocialRegistrationDto completeSocialRegistrationDto)
        {
            var memberId = GetMemberIdFromClaims();
            if (memberId == null)
            {
                return ErrorResponse("Invalid token.", statusCode: 401);
            }

            var member = await _context.Members.FindAsync(memberId.Value);
            if (member == null)
            {
                return ErrorResponse("Member not found.");
            }

            if (!member.IsTemp)
            {
                return ErrorResponse("Member is already verified.");
            }

            // Normalize phone number
            var normalizedPhone = NormalizePhone(completeSocialRegistrationDto.PhoneNumber);

            // Check if phone number is already registered
            if (await _context.MemberLogins.AnyAsync(l => l.LoginProvider == "phone" && l.ProviderKey == normalizedPhone))
            {
                return ErrorResponse("Phone number is already registered.");
            }

            // Update member information
            member.Phone = normalizedPhone;
            member.Nickname = completeSocialRegistrationDto.Nickname ?? member.Nickname;

            // Add phone login
            var phoneLogin = new MemberLogin
            {
                MemberId = member.MemberId,
                LoginProvider = "phone",
                ProviderKey = normalizedPhone,
                Verified = false,
                BindDate = DateTime.UtcNow
            };

            _context.MemberLogins.Add(phoneLogin);
            _context.Entry(member).State = EntityState.Modified;
            await _context.SaveChangesAsync();

            // Send verification code
            await GenerateAndSaveVerificationCode(normalizedPhone, "CompleteRegistration");
            Console.WriteLine($"發送手機驗證碼到 {normalizedPhone} for completing social registration.");

            await LogMemberAction(member.MemberId, "CompleteSocialRegistration", "社群註冊完成，等待手機驗證", "Member", member.MemberId);

            return SuccessResponse("Registration completed. Please verify your phone number.", new
            {
                memberId = member.MemberId,
                nickname = member.Nickname,
                phone = member.Phone
            });
        }


    }
}