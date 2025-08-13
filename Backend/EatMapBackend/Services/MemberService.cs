using EatMapBackend.Common;
using EatMapBackend.Dtos.Member;
using EatMapBackend.Models;
using EatMapBackend.Services.Interfaces;
using Microsoft.EntityFrameworkCore;
using AdminDtos = EatMapBackend.Dtos.Admin;

namespace EatMapBackend.Services
{
    /// <summary>
    /// 會員服務實作
    /// </summary>
    public class MemberService : IMemberService
    {
        private readonly EatMapV2Context _context;
        private readonly ILogger<MemberService> _logger;
        
        public MemberService(EatMapV2Context context, ILogger<MemberService> logger)
        {
            _context = context;
            _logger = logger;
        }
        
        /// <summary>
        /// 獲取分頁會員列表
        /// </summary>
        public async Task<EnhancedPagedResult<MemberListItemDto>> GetMembersAsync(MemberQueryParameters queryParameters)
        {
            try
            {
                IQueryable<Member> query = _context.Members;
                
                // 應用篩選條件
                query = ApplyFilters(query, queryParameters);
                
                var totalCount = await query.CountAsync();
                var items = await query
                    .Include(m => m.MemberRoles)
                        .ThenInclude(mr => mr.Role)
                    .OrderBy(m => m.MemberId) // 增加排序以確保分頁穩定性
                    .Skip((queryParameters.PageNumber - 1) * queryParameters.PageSize)
                    .Take(queryParameters.PageSize)
                    .ToListAsync();
                
                // 將 Member 實體映射到 MemberListItemDto
                var dtoList = items.Select(m => new MemberListItemDto
                {
                    MemberId = m.MemberId,
                    Nickname = m.Nickname,
                    Phone = m.Phone,
                    Avatar = m.Avatar,
                    RegisterDate = m.RegisterDate,
                    LastLoginDate = m.LastLoginDate,
                    StatusId = m.StatusId,
                    Level = m.Level,
                    IsTemp = m.IsTemp,
                    MemberRoles = m.MemberRoles.Select(mr => new MemberRoleInListItemDto
                    {
                        MemberRoleId = mr.MemberRoleId,
                        Role = mr.Role != null ? new RoleInListItemDto
                        {
                            RoleId = mr.Role.RoleId,
                            RoleName = mr.Role.RoleName,
                            RoleCode = mr.Role.RoleCode // 確保這裡使用 RoleCode
                        } : null
                    }).ToList()
                }).ToList();

                return new EnhancedPagedResult<MemberListItemDto>(dtoList, totalCount, queryParameters.PageNumber, queryParameters.PageSize);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting members with parameters: {@Parameters}", queryParameters);
                throw;
            }
        }
        
        /// <summary>
        /// 根據 ID 獲取會員
        /// </summary>
        public async Task<Member?> GetMemberByIdAsync(int id)
        {
            try
            {
                return await _context.Members.FindAsync(id);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting member by id: {Id}", id);
                throw;
            }
        }
        
        /// <summary>
        /// 創建會員
        /// </summary>
        public async Task<Member> CreateMemberAsync(AdminDtos.CreateMemberDto dto)
        {
            try
            {
                var member = new Member
                {
                    Nickname = dto.Nickname,
                    Phone = NormalizePhone(dto.PhoneNumber),
                    RegisterDate = DateTime.UtcNow,
                    Level = dto.Level,
                    StatusId = dto.StatusId,
                    Note = dto.Note
                };
                
                _context.Members.Add(member);
                await _context.SaveChangesAsync();
                
                _logger.LogInformation("Member created successfully: {MemberId}", member.MemberId);
                return member;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating member: {@Dto}", dto);
                throw;
            }
        }
        
        /// <summary>
        /// 更新會員狀態
        /// </summary>
        public async Task<Member> UpdateMemberStatusAsync(int id, AdminDtos.UpdateMemberStatusDto dto, int adminId)
        {
            try
            {
                var member = await _context.Members.FindAsync(id);
                if (member == null)
                    throw new KeyNotFoundException($"Member with id {id} not found");
                
                member.StatusId = dto.StatusId;
                await _context.SaveChangesAsync();
                
                // 記錄操作日誌
                await LogMemberActionAsync(adminId, "UpdateMemberStatus", 
                    $"更新會員 {id} 狀態為 {dto.StatusId}，原因：{dto.Reason}");
                
                _logger.LogInformation("Member status updated: {MemberId} to status {StatusId}", id, dto.StatusId);
                return member;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating member status: {Id}, {@Dto}", id, dto);
                throw;
            }
        }
        
        /// <summary>
        /// 獲取臨時會員列表
        /// </summary>
        public async Task<EnhancedPagedResult<Member>> GetTempMembersAsync(int page, int pageSize)
        {
            try
            {
                var query = _context.Members.Where(m => m.IsTemp);
                var totalCount = await query.CountAsync();
                var items = await query
                    .Skip((page - 1) * pageSize)
                    .Take(pageSize)
                    .ToListAsync();
                
                return new EnhancedPagedResult<Member>(items, totalCount, page, pageSize);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting temp members: page {Page}, pageSize {PageSize}", page, pageSize);
                throw;
            }
        }
        
        /// <summary>
        /// 刪除會員
        /// </summary>
        public async Task<bool> DeleteMemberAsync(int id)
        {
            try
            {
                var member = await _context.Members.FindAsync(id);
                if (member == null)
                    return false;
                
                _context.Members.Remove(member);
                await _context.SaveChangesAsync();
                
                _logger.LogInformation("Member deleted: {MemberId}", id);
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting member: {Id}", id);
                throw;
            }
        }
        
        #region 私有輔助方法
        
        /// <summary>
        /// 應用篩選條件
        /// </summary>
        private static IQueryable<Member> ApplyFilters(IQueryable<Member> query, MemberQueryParameters parameters)
        {
            if (!string.IsNullOrWhiteSpace(parameters.Name))
            {
                query = query.Where(m => m.Nickname.Contains(parameters.Name));
            }
            
            if (!string.IsNullOrWhiteSpace(parameters.RoleCode))
            {
                query = query.Where(m => m.MemberRoles.Any(mr => mr.Role != null && mr.Role.RoleCode == parameters.RoleCode));
            }

            if (parameters.Level.HasValue)
            {
                query = query.Where(m => m.Level == parameters.Level.Value);
            }
            
            if (parameters.JoinDate.HasValue)
            {
                query = query.Where(m => m.RegisterDate.Date == parameters.JoinDate.Value.Date);
            }
            
            return query;
        }
        
        /// <summary>
        /// 標準化手機號碼
        /// </summary>
        private static string NormalizePhone(string raw)
        {
            if (string.IsNullOrWhiteSpace(raw)) return raw;
            var normalized = EatMapBackend.Utilities.PhoneHelper.NormalizePhoneNumber(raw);
            // 處理台灣國際格式 +886
            if (normalized.StartsWith("886") && normalized.Length == 12)
            {
                normalized = "0" + normalized.Substring(3);
            }
            return normalized;
        }
        
        /// <summary>
        /// 記錄會員操作日誌
        /// </summary>
        private async Task LogMemberActionAsync(int? memberId, string action, string description)
        {
            try
            {
                var log = new MemberActionLog
                {
                    MemberId = memberId,
                    Action = action,
                    Description = description,
                    TargetType = "Member",
                    Status = "Success",
                    CreatedDate = DateTime.UtcNow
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
        
        /// <summary>
        /// 獲取會員詳細資料（包含登入資訊和操作日誌）
        /// </summary>
        public async Task<AdminDtos.MemberDetailDto?> GetMemberDetailAsync(int id)
        {
            try
            {
                var member = await _context.Members
                    .Include(m => m.MemberLogins)
                    .FirstOrDefaultAsync(m => m.MemberId == id);
                
                if (member == null)
                    return null;
                
                // 獲取最近的操作日誌
                var recentActions = await _context.MemberActionLogs
                    .Where(log => log.MemberId == id)
                    .OrderByDescending(log => log.CreatedDate)
                    .Take(10)
                    .Select(log => new AdminDtos.MemberActionLogDto
                    {
                        LogId = log.LogId,
                        Action = log.Action,
                        Description = log.Description,
                        TargetType = log.TargetType,
                        TargetId = log.TargetId,
                        Ip = log.Ip,
                        UserAgent = log.UserAgent,
                        Status = log.Status,
                        CreatedDate = log.CreatedDate
                    })
                    .ToListAsync();
                
                // 計算統計資訊
                var totalActions = await _context.MemberActionLogs
                    .CountAsync(log => log.MemberId == id);
                
                var lastActionDate = await _context.MemberActionLogs
                    .Where(log => log.MemberId == id)
                    .OrderByDescending(log => log.CreatedDate)
                    .Select(log => log.CreatedDate)
                    .FirstOrDefaultAsync();
                
                var daysSinceRegistration = (DateTime.UtcNow - member.RegisterDate).Days;
                
                var memberDetail = new AdminDtos.MemberDetailDto
                {
                    MemberId = member.MemberId,
                    Nickname = member.Nickname,
                    Phone = member.Phone,
                    Avatar = member.Avatar,
                    AvatarBorderColor = member.AvatarBorderColor,
                    RegisterDate = member.RegisterDate,
                    BirthDate = member.BirthDate,
                    Points = member.Points,
                    Level = member.Level,
                    LastLoginDate = member.LastLoginDate,
                    StatusId = member.StatusId,
                    IsTemp = member.IsTemp,
                    Note = member.Note,
                    LoginMethods = member.MemberLogins.Select(login => new AdminDtos.MemberLoginDto
                    {
                        MemberLoginId = login.MemberLoginId,
                        LoginProvider = login.LoginProvider,
                        ProviderKey = login.ProviderKey,
                        Verified = login.Verified,
                        BindDate = login.BindDate,
                        BiometricType = login.BiometricType,
                        DeviceId = login.DeviceId,
                        IsLocked = login.IsLocked,
                        LockoutEnd = login.LockoutEnd,
                        FailedLoginAttempts = login.FailedLoginAttempts
                    }).ToList(),
                    RecentActions = recentActions,
                    Stats = new AdminDtos.MemberStatsSummaryDto
                    {
                        TotalActions = totalActions,
                        LastActionDate = lastActionDate,
                        LastLoginDate = member.LastLoginDate,
                        LoginMethodsCount = member.MemberLogins.Count,
                        HasFailedLogins = member.MemberLogins.Any(l => l.FailedLoginAttempts > 0),
                        DaysSinceRegistration = daysSinceRegistration
                    }
                };
                
                return memberDetail;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting member detail: {Id}", id);
                throw;
            }
        }
        
        /// <summary>
        /// 獲取會員操作日誌
        /// </summary>
        public async Task<EnhancedPagedResult<AdminDtos.MemberActionLogDto>> GetMemberActionLogsAsync(AdminDtos.MemberActionLogQueryDto query)
        {
            try
            {
                var logsQuery = _context.MemberActionLogs.AsQueryable();
                
                // 應用篩選條件
                if (query.MemberId.HasValue)
                    logsQuery = logsQuery.Where(log => log.MemberId == query.MemberId.Value);
                
                if (!string.IsNullOrEmpty(query.Action))
                    logsQuery = logsQuery.Where(log => log.Action.Contains(query.Action));
                
                if (!string.IsNullOrEmpty(query.Status))
                    logsQuery = logsQuery.Where(log => log.Status == query.Status);
                
                if (query.StartDate.HasValue)
                    logsQuery = logsQuery.Where(log => log.CreatedDate >= query.StartDate.Value);
                
                if (query.EndDate.HasValue)
                    logsQuery = logsQuery.Where(log => log.CreatedDate <= query.EndDate.Value);
                
                // 排序
                logsQuery = logsQuery.OrderByDescending(log => log.CreatedDate);
                
                var totalCount = await logsQuery.CountAsync();
                var items = await logsQuery
                    .Skip((query.PageNumber - 1) * query.PageSize)
                    .Take(query.PageSize)
                    .Select(log => new AdminDtos.MemberActionLogDto
                    {
                        LogId = log.LogId,
                        Action = log.Action,
                        Description = log.Description,
                        TargetType = log.TargetType,
                        TargetId = log.TargetId,
                        Ip = log.Ip,
                        UserAgent = log.UserAgent,
                        Status = log.Status,
                        CreatedDate = log.CreatedDate
                    })
                    .ToListAsync();
                
                return new EnhancedPagedResult<AdminDtos.MemberActionLogDto>(items, totalCount, query.PageNumber, query.PageSize);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting member action logs: {@Query}", query);
                throw;
            }
        }
        
        /// <summary>
        /// 獲取會員安全資訊
        /// </summary>
        public async Task<AdminDtos.MemberSecurityInfoDto?> GetMemberSecurityInfoAsync(int id)
        {
            try
            {
                var member = await _context.Members
                    .Include(m => m.MemberLogins)
                    .FirstOrDefaultAsync(m => m.MemberId == id);
                
                if (member == null)
                    return null;
                
                // 獲取最近的安全相關事件
                var securityEvents = await _context.MemberActionLogs
                    .Where(log => log.MemberId == id && 
                                 (log.Action.Contains("Login") || 
                                  log.Action.Contains("Password") || 
                                  log.Action.Contains("Security") ||
                                  log.Status == "Failed"))
                    .OrderByDescending(log => log.CreatedDate)
                    .Take(20)
                    .Select(log => new AdminDtos.SecurityEventDto
                    {
                        EventTime = log.CreatedDate,
                        EventType = log.Action,
                        Description = log.Description,
                        IpAddress = log.Ip,
                        Status = log.Status
                    })
                    .ToListAsync();
                
                var failedLoginCount = member.MemberLogins.Sum(l => l.FailedLoginAttempts);
                var hasSuspiciousActivity = securityEvents.Count(e => e.Status == "Failed") > 5;
                
                return new AdminDtos.MemberSecurityInfoDto
                {
                    MemberId = member.MemberId,
                    Nickname = member.Nickname,
                    LoginMethods = member.MemberLogins.Select(login => new AdminDtos.MemberLoginDto
                    {
                        MemberLoginId = login.MemberLoginId,
                        LoginProvider = login.LoginProvider,
                        ProviderKey = login.ProviderKey,
                        Verified = login.Verified,
                        BindDate = login.BindDate,
                        BiometricType = login.BiometricType,
                        DeviceId = login.DeviceId,
                        IsLocked = login.IsLocked,
                        LockoutEnd = login.LockoutEnd,
                        FailedLoginAttempts = login.FailedLoginAttempts
                    }).ToList(),
                    RecentSecurityEvents = securityEvents,
                    HasSuspiciousActivity = hasSuspiciousActivity,
                    FailedLoginCount = failedLoginCount,
                    LastSuccessfulLogin = member.LastLoginDate
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting member security info: {Id}", id);
                throw;
            }
        }
        
        /// <summary>
        /// 重置會員登入狀態
        /// </summary>
        public async Task<bool> ResetMemberLoginAsync(int memberId, AdminDtos.ResetMemberLoginDto dto, int adminId)
        {
            try
            {
                var memberLogin = await _context.MemberLogins
                    .FirstOrDefaultAsync(ml => ml.MemberLoginId == dto.MemberLoginId && ml.MemberId == memberId);
                
                if (memberLogin == null)
                    return false;
                
                // 重置登入狀態
                memberLogin.IsLocked = false;
                memberLogin.LockoutEnd = null;
                memberLogin.FailedLoginAttempts = 0;
                
                await _context.SaveChangesAsync();
                
                // 記錄操作日誌
                await LogMemberActionAsync(adminId, "ResetMemberLogin", 
                    $"重置會員 {memberId} 的登入狀態，登入方式：{memberLogin.LoginProvider}，原因：{dto.Reason ?? "無"}");
                
                _logger.LogInformation("Member login reset: {MemberId}, LoginId: {LoginId}", memberId, dto.MemberLoginId);
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error resetting member login: {MemberId}, {@Dto}", memberId, dto);
                throw;
            }
        }
        
        /// <summary>
        /// 解鎖會員帳號
        /// </summary>
        public async Task<bool> UnlockMemberAccountAsync(int memberId, int adminId)
        {
            try
            {
                var memberLogins = await _context.MemberLogins
                    .Where(ml => ml.MemberId == memberId && ml.IsLocked)
                    .ToListAsync();
                
                if (!memberLogins.Any())
                    return false;
                
                // 解鎖所有登入方式
                foreach (var login in memberLogins)
                {
                    login.IsLocked = false;
                    login.LockoutEnd = null;
                    login.FailedLoginAttempts = 0;
                }
                
                await _context.SaveChangesAsync();
                
                // 記錄操作日誌
                await LogMemberActionAsync(adminId, "UnlockMemberAccount", 
                    $"解鎖會員 {memberId} 的所有登入方式，共 {memberLogins.Count} 個");
                
                _logger.LogInformation("Member account unlocked: {MemberId}, {Count} login methods", memberId, memberLogins.Count);
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error unlocking member account: {MemberId}", memberId);
                throw;
            }
        }
        
        #endregion
    }
}