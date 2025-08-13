using Microsoft.AspNetCore.Mvc;
using EatMapBackend.Dtos.Member;
using EatMapBackend.Models;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.Extensions.Configuration;
using Microsoft.AspNetCore.Authorization;
using System.ComponentModel.DataAnnotations; // Added for data annotations
using Microsoft.Extensions.Logging; // <--- 新增這一行
using System.Text.Json;
using Google.Apis.Auth; // Add this for Google OAuth
using EatMapBackend.Controllers.Member;

//D:\iSpanProject\EatMap_BackEnd\EatMapBackend\Controllers\MemberAccountController.cs
namespace EatMapBackend.Controllers.Member
{
    /// <summary>
    /// 代理 Controller - 保持向後相容性，將請求轉發到對應的專門 Controller
    /// Proxy Controller - Maintains backward compatibility by forwarding requests to specialized controllers
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public class MemberAccountController : ControllerBase
    {
        // 工具函式：所有 Phone 進出都用這個
        public static string NormalizePhone(string raw)
        {
            if (string.IsNullOrWhiteSpace(raw)) return raw;
            var p = raw.Trim();
            if (p.StartsWith("+886")) p = "0" + p.Substring(4);
            return p;
        }
        
        private readonly EatMapV2Context _context;
        private readonly IConfiguration _configuration;
        private readonly ILogger<MemberAccountController> _logger;

        // 專門的 Controller 實例用於代理轉發
        private readonly MemberAuthController _authController;
        private readonly MemberRegistrationController _registrationController;
        private readonly MemberVerificationController _verificationController;
        private readonly MemberProfileController _profileController;

        // Constants for login security
        private const int MaxFailedAttempts = 5;
        private static readonly TimeSpan LockoutDuration = TimeSpan.FromMinutes(15);

        public MemberAccountController(
            EatMapV2Context context, 
            IConfiguration configuration, 
            ILogger<MemberAccountController> logger,
            MemberAuthController authController,
            MemberRegistrationController registrationController,
            MemberVerificationController verificationController,
            MemberProfileController profileController)
        {
            _context = context;
            _configuration = configuration;
            _logger = logger;
            _authController = authController;
            _registrationController = registrationController;
            _verificationController = verificationController;
            _profileController = profileController;
        }

        // 1. 正式會員註冊（支援email、phone、可擴充第三方）- 代理到 MemberRegistrationController
        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterMemberDto dto)
        {
            try
            {
                _logger.LogInformation("代理轉發 Register 請求到 MemberRegistrationController");
                return await _registrationController.Register(dto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "代理轉發 Register 請求時發生錯誤");
                return StatusCode(500, new { success = false, message = "代理轉發請求時發生錯誤：" + ex.Message });
            }
        }

        // 2. 手機快速註冊（臨時會員，無密碼）- 代理到 MemberRegistrationController
        [HttpPost("quick-register")]
        public async Task<IActionResult> QuickRegister([FromBody] QuickRegisterMemberDto dto)
        {
            try
            {
                _logger.LogInformation("代理轉發 QuickRegister 請求到 MemberRegistrationController");
                return await _registrationController.QuickRegister(dto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "代理轉發 QuickRegister 請求時發生錯誤");
                return StatusCode(500, new { success = false, message = "代理轉發請求時發生錯誤：" + ex.Message });
            }
        }

        // 驗證碼驗證 - 代理到 MemberVerificationController
        [HttpPost("verify-code")]
        public async Task<IActionResult> VerifyCode([FromBody] VerifyCodeDto dto)
        {
            try
            {
                _logger.LogInformation("代理轉發 VerifyCode 請求到 MemberVerificationController");
                return await _verificationController.VerifyCode(dto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "代理轉發 VerifyCode 請求時發生錯誤");
                return StatusCode(500, new { success = false, message = "代理轉發請求時發生錯誤：" + ex.Message });
            }
        }

        // 3. 登入 - 代理到 MemberAuthController
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginMemberDto dto)
        {
            try
            {
                _logger.LogInformation("代理轉發 Login 請求到 MemberAuthController");
                return await _authController.Login(dto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "代理轉發 Login 請求時發生錯誤");
                return StatusCode(500, new { success = false, message = "代理轉發請求時發生錯誤：" + ex.Message });
            }
        }

        // 4. 查詢會員資料 - 代理到 MemberProfileController
        [Authorize]
        [HttpGet("profile")]
        public async Task<IActionResult> GetProfile()
        {
            var memberId = GetMemberIdFromClaims();
            if (!memberId.HasValue)
            {
                return Unauthorized(new { success = false, message = "無法識別使用者或令牌無效" });
            }

            try
            {
                _logger.LogInformation($"代理轉發 GetProfile 請求到 MemberProfileController，會員 ID：{memberId.Value}");
                return await _profileController.GetProfile(memberId.Value);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "代理轉發 GetProfile 請求時發生錯誤");
                return StatusCode(500, new { success = false, message = "代理轉發請求時發生錯誤：" + ex.Message });
            }
        }

        // 5. 修改會員資料/密碼 - 代理到 MemberProfileController
        [HttpPut("profile")]
        public async Task<IActionResult> UpdateProfile([FromBody] UpdateProfileDto dto)
        {
            try
            {
                _logger.LogInformation("代理轉發 UpdateProfile 請求到 MemberProfileController");
                return await _profileController.UpdateProfile(dto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "代理轉發 UpdateProfile 請求時發生錯誤");
                return StatusCode(500, new { success = false, message = "代理轉發請求時發生錯誤：" + ex.Message });
            }
        }

        // 6. 社群第三方登入（Google、FB、Line...）- 代理到 MemberAuthController
        [HttpPost("social-login")]
        public async Task<IActionResult> SocialLogin([FromBody] SocialLoginDto dto)
        {
            try
            {
                _logger.LogInformation("代理轉發 SocialLogin 請求到 MemberAuthController");
                return await _authController.SocialLogin(dto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "代理轉發 SocialLogin 請求時發生錯誤");
                return StatusCode(500, new { success = false, message = "代理轉發請求時發生錯誤：" + ex.Message });
            }
        }

        // 7. 手機驗證 - 代理到 MemberVerificationController
        [HttpPost("verify-phone")]
        public async Task<IActionResult> VerifyPhone([FromBody] VerifyPhoneDto dto)
        {
            try
            {
                _logger.LogInformation("代理轉發 VerifyPhone 請求到 MemberVerificationController");
                return await _verificationController.VerifyPhone(dto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "代理轉發 VerifyPhone 請求時發生錯誤");
                return StatusCode(500, new { success = false, message = "代理轉發請求時發生錯誤：" + ex.Message });
            }
        }

        // 8. 忘記密碼 - 代理到 MemberAuthController
        [HttpPost("forgot-password")]
        public async Task<IActionResult> ForgotPassword([FromBody] ForgotPasswordDto dto)
        {
            try
            {
                _logger.LogInformation("代理轉發 ForgotPassword 請求到 MemberAuthController");
                return await _authController.ForgotPassword(dto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "代理轉發 ForgotPassword 請求時發生錯誤");
                return StatusCode(500, new { success = false, message = "代理轉發請求時發生錯誤：" + ex.Message });
            }
        }

        // 9. 重設密碼 - 代理到 MemberAuthController
        [HttpPost("reset-password")]
        public async Task<IActionResult> ResetPassword([FromBody] ResetPasswordDto dto)
        {
            try
            {
                _logger.LogInformation("代理轉發 ResetPassword 請求到 MemberAuthController");
                return await _authController.ResetPassword(dto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "代理轉發 ResetPassword 請求時發生錯誤");
                return StatusCode(500, new { success = false, message = "代理轉發請求時發生錯誤：" + ex.Message });
            }
        }

        // 10. 發送驗證碼 (手機/Email) - 代理到 MemberVerificationController
        [HttpPost("send-verification-code")]
        public async Task<IActionResult> SendVerificationCode([FromBody] SendVerificationCodeDto dto)
        {
            try
            {
                _logger.LogInformation("代理轉發 SendVerificationCode 請求到 MemberVerificationController");
                return await _verificationController.SendVerificationCode(dto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "代理轉發 SendVerificationCode 請求時發生錯誤");
                return StatusCode(500, new { success = false, message = "代理轉發請求時發生錯誤：" + ex.Message });
            }
        }

        #region Helper Methods (kept for backward compatibility)
        
        // These helper methods are kept in the proxy controller for any legacy code that might still reference them
        // The actual implementation is now handled by the specialized controllers and BaseApiController
        
        private int? GetMemberIdFromClaims()
        {
            var idValue = User.FindFirstValue(ClaimTypes.NameIdentifier)
                        ?? User.FindFirstValue(JwtRegisteredClaimNames.Sub);

            _logger.LogInformation("GetMemberIdFromClaims: idValue={IdValue}", idValue);

            if (int.TryParse(idValue, out var id))
            {
                _logger.LogInformation("GetMemberIdFromClaims: Parsed memberId={MemberId}", id);
                return id;
            }
            _logger.LogWarning("GetMemberIdFromClaims: No valid Id claim (got {IdValue})", idValue);
            return null;
        }
        
        private async Task LogMemberAction(int? memberId, string action, string description, 
            string entityType = "Member", int? entityId = null, string status = "Success")
        {
            try
            {
                var log = new MemberActionLog
                {
                    MemberId = memberId,
                    Action = action,
                    Description = description,
                    TargetType = entityType,
                    TargetId = entityId,
                    Status = status,
                    CreatedDate = DateTime.UtcNow,
                    Ip = HttpContext?.Connection?.RemoteIpAddress?.ToString() ?? "Unknown",
                    UserAgent = HttpContext?.Request?.Headers["User-Agent"].ToString() ?? "Unknown"
                };

                _context.MemberActionLogs.Add(log);
                await _context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to log member action: {Action} for member {MemberId}", action, memberId);
                // Don't throw here to avoid breaking the main operation
            }
        }

        #endregion

        // 11. [Temporary User] Send Phone Verification Code - 代理到 MemberVerificationController
        [Authorize]
        [HttpPost("send-phone-verification")]
        public async Task<IActionResult> SendPhoneVerification([FromBody] SendPhoneVerificationRequestDto dto)
        {
            try
            {
                _logger.LogInformation("代理轉發 SendPhoneVerification 請求到 MemberVerificationController");
                return await _verificationController.SendPhoneVerification(dto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "代理轉發 SendPhoneVerification 請求時發生錯誤");
                return StatusCode(500, new { success = false, message = "代理轉發請求時發生錯誤：" + ex.Message });
            }
        }

        // 12. [Temporary User] Complete Social Registration - 代理到 MemberRegistrationController
        [Authorize]
        [HttpPost("complete-social-registration")]
        public async Task<IActionResult> CompleteSocialRegistration([FromBody] CompleteSocialRegistrationDto completeSocialRegistrationDto)
        {
            try
            {
                _logger.LogInformation("代理轉發 CompleteSocialRegistration 請求到 MemberRegistrationController");
                return await _registrationController.CompleteSocialRegistration(completeSocialRegistrationDto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "代理轉發 CompleteSocialRegistration 請求時發生錯誤");
                return StatusCode(500, new { success = false, message = "代理轉發請求時發生錯誤：" + ex.Message });
            }
        }

        // 13. 登出 - 直接實現（避免控制器間調用的上下文問題）
        [Authorize]
        [HttpPost("logout")]
        public async Task<IActionResult> Logout()
        {
            try
            {
                _logger.LogInformation("處理 Logout 請求");
                
                // 檢查 Request 是否為 null
                if (Request == null)
                {
                    _logger.LogError("Logout failed: Request is null");
                    return StatusCode(500, new { success = false, message = "請求上下文無效" });
                }
                
                // 檢查 Headers 是否可用
                if (Request.Headers == null)
                {
                    _logger.LogError("Logout failed: Request.Headers is null");
                    return StatusCode(500, new { success = false, message = "請求標頭無效" });
                }
                
                var authHeader = Request.Headers["Authorization"].FirstOrDefault();
                if (authHeader != null && authHeader.StartsWith("Bearer "))
                {
                    var token = authHeader.Substring("Bearer ".Length).Trim();
                    
                    // 檢查 token 是否為空
                    if (string.IsNullOrWhiteSpace(token))
                    {
                        _logger.LogWarning("Logout failed: Empty token");
                        return StatusCode(400, new { success = false, message = "無效的令牌" });
                    }
                    
                    // 使用 SessionService 登出會話
                    var sessionService = HttpContext.RequestServices.GetService<EatMapBackend.Services.Interfaces.ISessionService>();
                    if (sessionService != null)
                    {
                        await sessionService.LogoutSessionAsync(token);
                    }
                    
                    // 獲取當前用戶ID並記錄操作
                    var memberIdClaim = User?.FindFirst("sub")?.Value;
                    if (memberIdClaim != null && int.TryParse(memberIdClaim, out int memberId))
                    {
                        await LogMemberAction(memberId, "Logout", "用戶主動登出", "Member", memberId);
                    }
                    
                    return Ok(new { success = true, message = "登出成功" });
                }
                
                return StatusCode(400, new { success = false, message = "無效的授權標頭" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Logout 請求處理時發生錯誤");
                return StatusCode(500, new { success = false, message = "登出失敗：" + ex.Message });
            }
        }

        // 14. 登出所有設備 - 直接實現（避免控制器間調用的上下文問題）
        [Authorize]
        [HttpPost("logout-all")]
        public async Task<IActionResult> LogoutAll()
        {
            try
            {
                _logger.LogInformation("處理 LogoutAll 請求");
                
                var memberIdClaim = User?.FindFirst("sub")?.Value;
                if (memberIdClaim != null && int.TryParse(memberIdClaim, out int memberId))
                {
                    // 使用 SessionService 強制登出所有會話
                    var sessionService = HttpContext.RequestServices.GetService<EatMapBackend.Services.Interfaces.ISessionService>();
                    if (sessionService != null)
                    {
                        await sessionService.ForceLogoutMemberAsync(memberId);
                    }
                    
                    await LogMemberAction(memberId, "LogoutAll", "用戶登出所有設備", "Member", memberId);
                    
                    return Ok(new { success = true, message = "已登出所有設備" });
                }
                
                return StatusCode(400, new { success = false, message = "無法獲取用戶資訊" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "LogoutAll 請求處理時發生錯誤");
                return StatusCode(500, new { success = false, message = "登出所有設備失敗：" + ex.Message });
            }
        }

    }
}