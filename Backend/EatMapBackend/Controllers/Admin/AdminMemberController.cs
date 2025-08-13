using Microsoft.AspNetCore.Mvc;
using EatMapBackend.Models;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using EatMapBackend.Dtos;
using EatMapBackend.Dtos.Role;
using EatMapBackend.Dtos.Member;
using AdminDtos = EatMapBackend.Dtos.Admin;
using Microsoft.Extensions.Logging;
using System.Security.Claims;
using MemberModel = EatMapBackend.Models.Member;
using EatMapBackend.Controllers.Base;
using EatMapBackend.Services.Interfaces;
using EatMapBackend.Common;

namespace EatMapBackend.Controllers.Admin
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "admin,SystemAdmin")]
    public class AdminMemberController : EnhancedBaseApiController
    {
        private readonly IMemberService _memberService;

        public AdminMemberController(EatMapV2Context context, ILogger<AdminMemberController> logger, IMemberService memberService)
            : base(context, logger)
        {
            _memberService = memberService;
        }

        /// <summary>
        /// 獲取所有會員 (分頁、篩選) - 重構後版本：從 85 行縮減至 5 行
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> GetAllMembers([FromQuery] MemberQueryParameters queryParameters)
        {
            return await HandlePagedRequestAsync(
                () => _memberService.GetMembersAsync(queryParameters),
                "查詢會員成功"
            );
        }

        /// <summary>
        /// 獲取臨時會員列表 - 重構後版本：使用統一分頁處理
        /// </summary>
        [HttpGet("temp-members")]
        public async Task<IActionResult> GetTempMembers([FromQuery] int page = 1, [FromQuery] int pageSize = 20)
        {
            return await HandlePagedRequestAsync(
                () => _memberService.GetTempMembersAsync(page, pageSize),
                "查詢臨時會員成功"
            );
        }

        /// <summary>
        /// 創建會員 - 重構後版本：統一驗證處理
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> CreateMember([FromBody] AdminDtos.CreateMemberDto dto)
        {
            if (!ModelState.IsValid)
                return ValidationErrorResponse();
            
            try
            {
                var member = await _memberService.CreateMemberAsync(dto);
                return SuccessResponse(member, "會員創建成功");
            }
            catch (Exception ex)
            {
                return HandleException(ex, "創建會員失敗");
            }
        }

        /// <summary>
        /// 更新會員狀態 - 重構後版本：統一權限檢查和錯誤處理
        /// </summary>
        [HttpPut("{id}/status")]
        public async Task<IActionResult> UpdateMemberStatus(int id, [FromBody] AdminDtos.UpdateMemberStatusDto dto)
        {
            return await WithMemberIdAsync(async adminId =>
            {
                try
                {
                    var result = await _memberService.UpdateMemberStatusAsync(id, dto, adminId);
                    return SuccessResponse(result, "會員狀態更新成功");
                }
                catch (KeyNotFoundException)
                {
                    return NotFoundErrorResponse("會員");
                }
                catch (Exception ex)
                {
                    return HandleException(ex, "更新會員狀態失敗");
                }
            });
        }

        /// <summary>
        /// 更新會員等級 - 重構後版本：統一權限檢查和錯誤處理
        /// </summary>
        [HttpPut("{id}/level")]
        public async Task<IActionResult> UpdateMemberLevel(int id, [FromBody] AdminDtos.UpdateMemberLevelDto dto)
        {
            return await WithMemberIdAsync(async adminId =>
            {
                try
                {
                    var member = await _context.Members.FindAsync(id);
                    if (member == null)
                        return NotFoundErrorResponse("會員");

                    var oldLevel = member.Level;
                    member.Level = dto.Level;
                    await _context.SaveChangesAsync();

                    await LogMemberActionAsync(adminId, "UpdateMemberLevel", 
                        $"成功更新會員 {id} 等級：{oldLevel} -> {dto.Level}。原因：{dto.Reason ?? "無"}");

                    return SuccessResponse(new { member.MemberId, member.Level }, "會員等級更新成功");
                }
                catch (Exception ex)
                {
                    return HandleException(ex, "更新會員等級失敗");
                }
            });
        }

        /// <summary>
        /// 更新會員基本資料 - 重構後版本：統一權限檢查和錯誤處理
        /// </summary>
        [HttpPut("{id}/profile")]
        public async Task<IActionResult> UpdateMemberProfile(int id, [FromBody] AdminDtos.UpdateMemberProfileDto dto)
        {
            return await WithMemberIdAsync(async adminId =>
            {
                try
                {
                    var member = await _context.Members.FindAsync(id);
                    if (member == null)
                        return NotFoundErrorResponse("會員");

                    var changes = new List<string>();

                    if (!string.IsNullOrEmpty(dto.Nickname) && dto.Nickname != member.Nickname)
                    {
                        changes.Add($"暱稱：{member.Nickname} -> {dto.Nickname}");
                        member.Nickname = dto.Nickname;
                    }

                    if (dto.Avatar != null && dto.Avatar != member.Avatar)
                    {
                        changes.Add("頭像已更新");
                        member.Avatar = dto.Avatar;
                    }

                    if (dto.AvatarBorderColor != null && dto.AvatarBorderColor != member.AvatarBorderColor)
                    {
                        changes.Add($"頭像邊框顏色：{member.AvatarBorderColor} -> {dto.AvatarBorderColor}");
                        member.AvatarBorderColor = dto.AvatarBorderColor;
                    }

                    if (dto.BirthDate != member.BirthDate)
                    {
                        changes.Add("生日已更新");
                        member.BirthDate = dto.BirthDate;
                    }

                    if (dto.Note != null && dto.Note != member.Note)
                    {
                        changes.Add("備註已更新");
                        member.Note = dto.Note;
                    }

                    if (changes.Count == 0)
                    {
                        return SuccessResponse("沒有資料需要更新");
                    }

                    await _context.SaveChangesAsync();

                    await LogMemberActionAsync(adminId, "UpdateMemberProfile", 
                        $"成功更新會員 {id} 資料：{string.Join(", ", changes)}");

                    return SuccessResponse(member, "會員資料更新成功");
                }
                catch (Exception ex)
                {
                    return HandleException(ex, "更新會員資料失敗");
                }
            });
        }

        /// <summary>
        /// 轉換臨時會員為正式會員 - 重構後版本：統一權限檢查和錯誤處理
        /// </summary>
        [HttpPost("{id}/convert-temp")]
        public async Task<IActionResult> ConvertTempMember(int id, [FromBody] AdminDtos.ConvertTempMemberDto dto)
        {
            return await WithMemberIdAsync(async adminId =>
            {
                try
                {
                    var member = await _context.Members.FindAsync(id);
                    if (member == null)
                        return NotFoundErrorResponse("會員");

                    if (!member.IsTemp)
                        return ErrorResponse("該會員不是臨時會員", 400);

                    member.IsTemp = false;
                    
                    if (!string.IsNullOrEmpty(dto.Nickname))
                        member.Nickname = dto.Nickname;
                    
                    if (!string.IsNullOrEmpty(dto.Phone))
                        member.Phone = dto.Phone;
                    
                    if (dto.StatusId.HasValue)
                        member.StatusId = dto.StatusId.Value;
                    
                    if (!string.IsNullOrEmpty(dto.Note))
                        member.Note = dto.Note;

                    await _context.SaveChangesAsync();

                    await LogMemberActionAsync(adminId, "ConvertTempMember", 
                        $"成功將臨時會員 {id} 轉換為正式會員");

                    return SuccessResponse(member, "臨時會員轉換成功");
                }
                catch (Exception ex)
                {
                    return HandleException(ex, "轉換臨時會員失敗");
                }
            });
        }

        /// <summary>
        /// 賦予角色給會員 - 重構後版本：統一權限檢查和錯誤處理
        /// </summary>
        [HttpPost("assign-role")]
        public async Task<IActionResult> AssignRole([FromBody] AssignRoleDto dto)
        {
            return await WithMemberIdAsync(async adminId =>
            {
                try
                {
                    var member = await _context.Members.FindAsync(dto.MemberId);
                    if (member == null)
                        return NotFoundErrorResponse("會員");

                    var role = await _context.Roles.FindAsync(dto.RoleId);
                    if (role == null)
                        return NotFoundErrorResponse("角色");

                    var existingMemberRole = await _context.MemberRoles
                        .FirstOrDefaultAsync(mr => mr.MemberId == dto.MemberId && mr.RoleId == dto.RoleId);

                    if (existingMemberRole != null)
                        return ErrorResponse("會員已擁有此角色", 409);

                    var memberRole = new MemberRole
                    {
                        MemberId = dto.MemberId,
                        RoleId = dto.RoleId,
                        EffectiveDate = dto.EffectiveDate ?? DateTime.UtcNow,
                        ExpireDate = dto.ExpireDate,
                        Status = dto.Status ?? "Active",
                        Note = dto.Note
                    };

                    _context.MemberRoles.Add(memberRole);
                    await _context.SaveChangesAsync();

                    await LogMemberActionAsync(adminId, "AssignRole", 
                        $"成功賦予會員 {dto.MemberId} 角色 {role.RoleName}");

                    return SuccessResponse(memberRole, $"已成功賦予會員 {member.Nickname} ({dto.MemberId}) 角色 {role.RoleName}");
                }
                catch (Exception ex)
                {
                    return HandleException(ex, "賦予角色失敗");
                }
            });
        }

        /// <summary>
        /// 獲取會員統計資料 - 重構後版本：統一錯誤處理
        /// </summary>
        [HttpGet("statistics")]
        public async Task<IActionResult> GetMemberStatistics([FromQuery] DateTime? startDate = null, [FromQuery] DateTime? endDate = null)
        {
            try
            {
                var effectiveStartDate = startDate ?? DateTime.UtcNow.AddMonths(-1);
                var effectiveEndDate = endDate ?? DateTime.UtcNow;

                var totalMembers = await _context.Members.CountAsync();
                var activeMembers = await _context.Members.CountAsync(m => m.StatusId == 1);
                var inactiveMembers = await _context.Members.CountAsync(m => m.StatusId != 1);
                var tempMembers = await _context.Members.CountAsync(m => m.IsTemp);
                var blockedMembers = await _context.Members.CountAsync(m => m.StatusId == 3);
                
                var thisMonth = new DateTime(DateTime.UtcNow.Year, DateTime.UtcNow.Month, 1);
                var newMembersThisMonth = await _context.Members
                    .CountAsync(m => m.RegisterDate >= thisMonth);

                var membersByLevel = await _context.Members
                    .GroupBy(m => m.Level)
                    .Select(g => new { Level = g.Key, Count = g.Count() })
                    .ToDictionaryAsync(x => $"Level {x.Level}", x => x.Count);

                var membersByStatus = await _context.Members
                    .GroupBy(m => m.StatusId)
                    .Select(g => new { StatusId = g.Key, Count = g.Count() })
                    .ToDictionaryAsync(x => $"Status {x.StatusId}", x => x.Count);

                var registrationTrendData = await _context.Members
                    .Where(m => m.RegisterDate >= effectiveStartDate && m.RegisterDate <= effectiveEndDate)
                    .GroupBy(m => m.RegisterDate.Date)
                    .Select(g => new 
                    {
                        Date = g.Key,
                        Count = g.Count(),
                        TempCount = g.Count(m => m.IsTemp),
                        RegularCount = g.Count(m => !m.IsTemp)
                    })
                    .OrderBy(x => x.Date)
                    .ToListAsync();

                var registrationTrend = registrationTrendData.Select(x => new AdminDtos.MemberRegistrationTrendDto
                {
                    Date = x.Date.ToString("yyyy-MM-dd"),
                    Count = x.Count,
                    TempCount = x.TempCount,
                    RegularCount = x.RegularCount
                }).ToList();

                var statistics = new AdminDtos.MemberStatisticsDto
                {
                    TotalMembers = totalMembers,
                    ActiveMembers = activeMembers,
                    InactiveMembers = inactiveMembers,
                    TempMembers = tempMembers,
                    BlacklistedMembers = blockedMembers,
                    MembersByLevel = membersByLevel,
                    MembersByStatus = membersByStatus,
                    RegistrationTrend = registrationTrend,
                    NewMembersThisMonth = newMembersThisMonth
                };

                return SuccessResponse(statistics, "獲取會員統計資料成功");
            }
            catch (Exception ex)
            {
                return HandleException(ex, "獲取會員統計資料失敗");
            }
        }

        /// <summary>
        /// 獲取會員詳細資料（包含登入資訊和操作日誌）
        /// </summary>
        [HttpGet("{id}/detail")]
        public async Task<IActionResult> GetMemberDetail(int id)
        {
            try
            {
                var memberDetail = await _memberService.GetMemberDetailAsync(id);
                if (memberDetail == null)
                    return NotFoundErrorResponse("會員");
                
                return SuccessResponse(memberDetail, "獲取會員詳細資料成功");
            }
            catch (Exception ex)
            {
                return HandleException(ex, "獲取會員詳細資料失敗");
            }
        }

        /// <summary>
        /// 獲取會員操作日誌
        /// </summary>
        [HttpGet("action-logs")]
        public async Task<IActionResult> GetMemberActionLogs([FromQuery] AdminDtos.MemberActionLogQueryDto query)
        {
            return await HandlePagedRequestAsync(
                () => _memberService.GetMemberActionLogsAsync(query),
                "獲取會員操作日誌成功"
            );
        }

        /// <summary>
        /// 獲取會員安全資訊
        /// </summary>
        [HttpGet("{id}/security")]
        public async Task<IActionResult> GetMemberSecurityInfo(int id)
        {
            try
            {
                var securityInfo = await _memberService.GetMemberSecurityInfoAsync(id);
                if (securityInfo == null)
                    return NotFoundErrorResponse("會員");
                
                return SuccessResponse(securityInfo, "獲取會員安全資訊成功");
            }
            catch (Exception ex)
            {
                return HandleException(ex, "獲取會員安全資訊失敗");
            }
        }

        /// <summary>
        /// 重置會員登入狀態
        /// </summary>
        [HttpPost("{id}/reset-login")]
        public async Task<IActionResult> ResetMemberLogin(int id, [FromBody] AdminDtos.ResetMemberLoginDto dto)
        {
            return await WithMemberIdAsync(async adminId =>
            {
                try
                {
                    var success = await _memberService.ResetMemberLoginAsync(id, dto, adminId);
                    if (!success)
                        return NotFoundErrorResponse("會員登入資訊");
                    
                    return SuccessResponse("會員登入狀態重置成功");
                }
                catch (Exception ex)
                {
                    return HandleException(ex, "重置會員登入狀態失敗");
                }
            });
        }

        /// <summary>
        /// 解鎖會員帳號
        /// </summary>
        [HttpPost("{id}/unlock")]
        public async Task<IActionResult> UnlockMemberAccount(int id)
        {
            return await WithMemberIdAsync(async adminId =>
            {
                try
                {
                    var success = await _memberService.UnlockMemberAccountAsync(id, adminId);
                    if (!success)
                        return ErrorResponse("該會員沒有被鎖定的登入方式", 400);
                    
                    return SuccessResponse("會員帳號解鎖成功");
                }
                catch (Exception ex)
                {
                    return HandleException(ex, "解鎖會員帳號失敗");
                }
            });
        }

        /// <summary>
        /// 獲取會員的登入歷史摘要
        /// </summary>
        [HttpGet("{id}/login-summary")]
        public async Task<IActionResult> GetMemberLoginSummary(int id)
        {
            try
            {
                var member = await _context.Members
                    .Include(m => m.MemberLogins)
                    .FirstOrDefaultAsync(m => m.MemberId == id);
                
                if (member == null)
                    return NotFoundErrorResponse("會員");
                
                var loginSummary = new
                {
                    MemberId = member.MemberId,
                    Nickname = member.Nickname,
                    LastLoginDate = member.LastLoginDate,
                    LoginMethods = member.MemberLogins.Select(login => new
                    {
                        login.MemberLoginId,
                        login.LoginProvider,
                        login.Verified,
                        login.BindDate,
                        login.IsLocked,
                        login.LockoutEnd,
                        login.FailedLoginAttempts,
                        HasBiometric = !string.IsNullOrEmpty(login.BiometricType)
                    }).ToList(),
                    TotalLoginMethods = member.MemberLogins.Count,
                    VerifiedMethods = member.MemberLogins.Count(l => l.Verified),
                    LockedMethods = member.MemberLogins.Count(l => l.IsLocked),
                    FailedAttempts = member.MemberLogins.Sum(l => l.FailedLoginAttempts)
                };
                
                return SuccessResponse(loginSummary, "獲取會員登入摘要成功");
            }
            catch (Exception ex)
            {
                return HandleException(ex, "獲取會員登入摘要失敗");
            }
        }
    }
}