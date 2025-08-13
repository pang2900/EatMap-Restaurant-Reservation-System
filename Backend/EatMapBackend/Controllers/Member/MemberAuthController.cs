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
using Microsoft.Extensions.Logging;
using Google.Apis.Auth;
using EatMapBackend.Controllers.Base;
using EatMapBackend.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;

namespace EatMapBackend.Controllers.Member
{
    [ApiController]
    [Route("api/member/auth")]
    public class MemberAuthController : BaseApiController
    {
        private readonly IConfiguration _configuration;
        private readonly ISessionService _sessionService;

        // Constants for login security
        private const int MaxFailedAttempts = 5;
        private static readonly TimeSpan LockoutDuration = TimeSpan.FromMinutes(15);

        public MemberAuthController(EatMapV2Context context, IConfiguration configuration, 
            ILogger<MemberAuthController> logger, ISessionService sessionService)
            : base(context, logger)
        {
            _configuration = configuration;
            _sessionService = sessionService;
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginMemberDto dto)
        {
            _logger.LogInformation("=== Login API 進來了 ===");
            _logger.LogInformation("LoginDTO: {LoginProvider} {ProviderKey} {Password}", dto.LoginProvider, dto.ProviderKey, dto.Password);
            try
            {
                var login = await _context.MemberLogins
                    .FirstOrDefaultAsync(l => l.LoginProvider == dto.LoginProvider && l.ProviderKey == dto.ProviderKey);

                if (login == null)
                {
                    await LogMemberAction(null, "Login", $"登入失敗：帳號 {dto.LoginProvider}/{dto.ProviderKey} 不存在", status: "Failed");
                    return ErrorResponse("帳號不存在");
                }

                var member = await _context.Members
                    .Include(m => m.MemberRoles)
                    .ThenInclude(mr => mr.Role)
                    .FirstOrDefaultAsync(m => m.MemberId == login.MemberId);
                if (member == null)
                {
                    await LogMemberAction(login.MemberId, "Login", $"登入失敗：會員不存在 (MemberId: {login.MemberId})", status: "Failed");
                    return ErrorResponse("會員不存在");
                }

                // Check if member is verified
                if (member.IsTemp)
                {
                    await LogMemberAction(member.MemberId, "Login", "登入失敗：帳號尚未驗證", status: "Failed");
                    return ErrorResponse("帳號尚未驗證，請先完成手機驗證", statusCode: 401);
                }

                // Check if account is locked
                if (login.IsLocked && login.LockoutEnd > DateTime.UtcNow)
                {
                    await LogMemberAction(login.MemberId, "Login", $"登入失敗：帳戶已被鎖定 (帳號: {dto.LoginProvider}/{dto.ProviderKey})", status: "Failed");
                    return ErrorResponse("帳戶已被鎖定，請稍後再試");
                }

                // Password-based login
                if (!string.IsNullOrEmpty(dto.Password))
                {
                    if (string.IsNullOrEmpty(login.PasswordHash) || !BCrypt.Net.BCrypt.Verify(dto.Password ?? "", login.PasswordHash ?? ""))
                    {
                        await LogMemberAction(login.MemberId, "Login", $"登入失敗：密碼錯誤 (帳號: {dto.LoginProvider}/{dto.ProviderKey})", status: "Failed");

                        // Increment failed attempts and lock if threshold reached
                        login.FailedLoginAttempts++;
                        if (login.FailedLoginAttempts >= MaxFailedAttempts)
                        {
                            login.IsLocked = true;
                            login.LockoutEnd = DateTime.UtcNow.Add(LockoutDuration);
                        }
                        _context.Entry(login).State = EntityState.Modified;
                        await _context.SaveChangesAsync();

                        return ErrorResponse("密碼錯誤");
                    }
                }

                // Successful login, reset failed attempts and update last login date
                login.FailedLoginAttempts = 0;
                login.IsLocked = false;
                login.LockoutEnd = null;
                
                // Update member's last login date
                member.LastLoginDate = DateTime.UtcNow.AddHours(8);
                
                _context.Entry(login).State = EntityState.Modified;
                _context.Entry(member).State = EntityState.Modified;
                await _context.SaveChangesAsync();

                // Generate JWT
                var token = await GenerateJwtToken(member);
                _logger.LogInformation("Generated JWT Token: {Token}", token);

                // Create session
                await _sessionService.CreateOrUpdateSessionAsync(member.MemberId, token);

                await LogMemberAction(member.MemberId, "Login", "登入成功", "Member", member.MemberId);
                var response = new { token };
                _logger.LogInformation("Login Success Response: {Response}", System.Text.Json.JsonSerializer.Serialize(response));
                return SuccessResponse("登入成功", response);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Login failed...");
                Console.WriteLine("==== EXCEPTION ====");
                Console.WriteLine(ex.ToString());
                throw; // 讓 exception 繼續往上丟，系統一定要有紅字
            }
        }

        [HttpPost("social-login")]
        public async Task<IActionResult> SocialLogin([FromBody] SocialLoginDto dto)
        {
            if (dto.Provider != "Google")
            {
                return ErrorResponse("Unsupported provider.");
            }

            try
            {
                var payload = await GoogleJsonWebSignature.ValidateAsync(dto.IdToken);
                if (payload == null)
                {
                    return ErrorResponse("Invalid Google ID token.");
                }

                var googleId = payload.Subject;
                var name = payload.Name;

                var memberLogin = await _context.MemberLogins
                    .Include(ml => ml.Member)
                    .FirstOrDefaultAsync(ml => ml.LoginProvider == "Google" && ml.ProviderKey == googleId);

                if (memberLogin != null)
                {
                    // User exists
                    var member = memberLogin.Member;
                    
                    // Update last login date for social login
                    member.LastLoginDate = DateTime.UtcNow;
                    _context.Entry(member).State = EntityState.Modified;
                    await _context.SaveChangesAsync();
                    
                    if (member.IsTemp)
                    {
                        var tempToken = await GenerateJwtToken(member, true);
                        
                        // Create session for temp user
                        var deviceInfo = Request.Headers["User-Agent"].ToString();
                        var ipAddress = HttpContext.Connection.RemoteIpAddress?.ToString();
                        await _sessionService.CreateOrUpdateSessionAsync(member.MemberId, tempToken, deviceInfo, ipAddress);
                        
                        return SuccessResponse("Google account linked, please verify phone number.", new { needsVerification = true, token = tempToken });
                    }
                    else
                    {
                        var token = await GenerateJwtToken(member, false);
                        
                        // Create session for verified user
                        var deviceInfo = Request.Headers["User-Agent"].ToString();
                        var ipAddress = HttpContext.Connection.RemoteIpAddress?.ToString();
                        await _sessionService.CreateOrUpdateSessionAsync(member.MemberId, token, deviceInfo, ipAddress);
                        
                        return SuccessResponse("Login successful.", new { needsVerification = false, token });
                    }
                }
                else
                {
                    // New user, create a temporary account
                    var newMember = new EatMapBackend.Models.Member
                    {
                        Nickname = name,
                        RegisterDate = DateTime.UtcNow,
                        IsTemp = true,
                        StatusId = 1 // Active
                    };

                    var newLogin = new MemberLogin
                    {
                        Member = newMember,
                        LoginProvider = "Google",
                        ProviderKey = googleId,
                        Verified = true,
                        BindDate = DateTime.UtcNow
                    };

                    _context.Members.Add(newMember);
                    _context.MemberLogins.Add(newLogin);

                    _logger.LogInformation("SocialLogin - Current DB Connection String: {Conn}", _context.Database.GetDbConnection().ConnectionString);

                    foreach (var e in _context.ChangeTracker.Entries())
                    {
                        _logger.LogInformation("SocialLogin - Entity: {Type}, State: {State}",
                            e.Entity.GetType().Name, e.State);
                    }

                    var rowsAffected = await _context.SaveChangesAsync();
                    _logger.LogInformation("SocialLogin - SaveChanges affected {Rows} rows", rowsAffected);

                    var tempToken = await GenerateJwtToken(newMember, true, payload.Email);
                    return SuccessResponse("Google account recognized, please complete registration.", new { needsVerification = true, token = tempToken });
                }
            }
            catch (InvalidJwtException ex)
            {
                _logger.LogError(ex, "Invalid Google JWT.");
                return ErrorResponse("Invalid Google token.", new { error = ex.Message });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An unexpected error occurred during social login.");
                return ErrorResponse("An unexpected error occurred.", new { error = ex.Message }, 500);
            }
        }

        [HttpPost("forgot-password")]
        public async Task<IActionResult> ForgotPassword([FromBody] ForgotPasswordDto dto)
        {
            var login = await _context.MemberLogins
                .FirstOrDefaultAsync(l => l.LoginProvider == "email" && l.ProviderKey == dto.EmailOrPhone ||
                                          l.LoginProvider == "phone" && l.ProviderKey == dto.EmailOrPhone);

            if (login == null)
            {
                await LogMemberAction(null, "ForgotPassword", $"忘記密碼請求失敗：帳號 {dto.EmailOrPhone} 不存在", status: "Failed");
                return ErrorResponse("帳號不存在");
            }

            // Generate and save a reset token
            var resetToken = await GenerateAndSaveVerificationCode(dto.EmailOrPhone, "PasswordReset");

            // In a real application, this should send an email or SMS containing the resetToken to the user
            Console.WriteLine($"Password Reset Token for {dto.EmailOrPhone}: {resetToken}");

            await LogMemberAction(login.MemberId, "ForgotPassword", "忘記密碼請求成功", "Member", login.MemberId);
            return SuccessResponse("密碼重設連結已發送至您的郵箱或手機");
        }

        [HttpPost("reset-password")]
        public async Task<IActionResult> ResetPassword([FromBody] ResetPasswordDto dto)
        {
            var verificationCodeRecord = await _context.VerificationCodes
                .Where(vc => vc.Code == dto.Token && vc.Type == "PasswordReset" && !vc.IsUsed && vc.ExpireDate > DateTime.UtcNow)
                .OrderByDescending(vc => vc.CreatedDate)
                .FirstOrDefaultAsync();

            if (verificationCodeRecord == null)
            {
                await LogMemberAction(null, "ResetPassword", "重設密碼失敗：無效、已過期或已使用的令牌", status: "Failed");
                return ErrorResponse("無效或過期的令牌");
            }

            var login = await _context.MemberLogins.FirstOrDefaultAsync(l => l.ProviderKey == verificationCodeRecord.Target);

            if (login == null)
            {
                await LogMemberAction(null, "ResetPassword", $"重設密碼失敗：找不到與令牌 {dto.Token} 相關聯的帳號", status: "Failed");
                return ErrorResponse("找不到相關帳號");
            }

            // Mark code as used
            verificationCodeRecord.IsUsed = true;
            _context.Entry(verificationCodeRecord).State = EntityState.Modified;

            login!.PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.NewPassword);
            _context.Entry(login).State = EntityState.Modified;
            await _context.SaveChangesAsync();

            await LogMemberAction(login.MemberId, "ResetPassword", "密碼重設成功", "Member", login.MemberId);
            return SuccessResponse("密碼已成功重設");
        }

        [HttpPost("logout")]
        [Authorize]
        public async Task<IActionResult> Logout()
        {
            try
            {
                // 檢查 Request 是否為 null
                if (Request == null)
                {
                    _logger.LogError("Logout failed: Request is null");
                    return ErrorResponse("請求上下文無效");
                }
                
                // 檢查 Headers 是否可用
                if (Request.Headers == null)
                {
                    _logger.LogError("Logout failed: Request.Headers is null");
                    return ErrorResponse("請求標頭無效");
                }
                
                var authHeader = Request.Headers["Authorization"].FirstOrDefault();
                if (authHeader != null && authHeader.StartsWith("Bearer "))
                {
                    var token = authHeader.Substring("Bearer ".Length).Trim();
                    
                    // 檢查 token 是否為空
                    if (string.IsNullOrWhiteSpace(token))
                    {
                        _logger.LogWarning("Logout failed: Empty token");
                        return ErrorResponse("無效的令牌");
                    }
                    
                    // 檢查 SessionService 是否為 null
                    if (_sessionService == null)
                    {
                        _logger.LogError("Logout failed: SessionService is null");
                        return ErrorResponse("會話服務未初始化");
                    }
                    
                    // 登出會話
                    await _sessionService.LogoutSessionAsync(token);
                    
                    // 獲取當前用戶ID
                    var memberIdClaim = User?.FindFirst("sub")?.Value;
                    if (memberIdClaim != null && int.TryParse(memberIdClaim, out int memberId))
                    {
                        await LogMemberAction(memberId, "Logout", "用戶主動登出", "Member", memberId);
                    }
                    else
                    {
                        _logger.LogWarning("Logout: Could not extract member ID from claims");
                        // 即使無法記錄操作日誌，也要返回成功，因為會話已經登出
                    }
                    
                    return SuccessResponse("登出成功");
                }
                
                return ErrorResponse("無效的授權標頭");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Logout failed with exception: {Message}", ex.Message);
                return ErrorResponse("登出失敗");
            }
        }

        [HttpPost("logout-all")]
        [Authorize]
        public async Task<IActionResult> LogoutAll()
        {
            try
            {
                var memberIdClaim = User.FindFirst("sub")?.Value;
                if (memberIdClaim != null && int.TryParse(memberIdClaim, out int memberId))
                {
                    // 檢查 SessionService 是否為 null
                    if (_sessionService == null)
                    {
                        _logger.LogError("LogoutAll failed: SessionService is null");
                        return ErrorResponse("會話服務未初始化");
                    }
                    
                    // 強制登出所有會話
                    await _sessionService.ForceLogoutMemberAsync(memberId);
                    
                    await LogMemberAction(memberId, "LogoutAll", "用戶登出所有設備", "Member", memberId);
                    
                    return SuccessResponse("已登出所有設備");
                }
                
                return ErrorResponse("無法獲取用戶資訊");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "LogoutAll failed with exception: {Message}", ex.Message);
                return ErrorResponse("登出所有設備失敗");
            }
        }

        #region Helper Methods
        
        private async Task<string> GenerateJwtToken(EatMapBackend.Models.Member member, bool isTemp = false, string? email = null)
        {
            var tokenHandler = new JwtSecurityTokenHandler();
            var jwtKey = _configuration["JwtSettings:SecretKey"] ?? "your-super-secret-jwt-key-that-should-be-at-least-32-characters-long";
            var key = Encoding.UTF8.GetBytes(jwtKey);
            
            // Get roles from database
            var roles = new List<string> { "member" }; // Default role
            
            if (member.MemberRoles != null && member.MemberRoles.Any())
            {
                var activeRoles = member.MemberRoles
                    .Where(mr => mr.Status == "Active" && 
                                mr.EffectiveDate <= DateTime.UtcNow && 
                                (mr.ExpireDate == null || mr.ExpireDate > DateTime.UtcNow))
                    .Select(mr => mr.Role?.RoleCode?.ToLower())
                    .Where(roleCode => !string.IsNullOrEmpty(roleCode))
                    .ToList();
                
                if (activeRoles.Any())
                {
                    roles.AddRange(activeRoles);
                }
            }

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, member.MemberId.ToString()),
                new Claim(JwtRegisteredClaimNames.Sub, member.MemberId.ToString()),
                new Claim("http://schemas.xmlsoap.org/ws/2005/05/identity/claims/name", member.Nickname ?? "Unknown"),
                new Claim("http://schemas.xmlsoap.org/ws/2005/05/identity/claims/mobilephone", member.Phone ?? ""),
                new Claim("IsTemp", isTemp.ToString()),
                new Claim("Phone", member.Phone ?? ""),
                new Claim("Email", email ?? "")
            };

            // Add role claims
            foreach (var role in roles)
            {
                claims.Add(new Claim("http://schemas.microsoft.com/ws/2008/06/identity/claims/role", role));
            }

            var tokenDescriptor = new SecurityTokenDescriptor
            {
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