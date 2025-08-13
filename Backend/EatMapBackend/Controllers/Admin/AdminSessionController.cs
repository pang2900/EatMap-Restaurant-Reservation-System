using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using EatMapBackend.Models;
using EatMapBackend.Services.Interfaces;
using EatMapBackend.Controllers.Base;
using EatMapBackend.Dtos.Admin;

namespace EatMapBackend.Controllers.Admin
{
    /// <summary>
    /// 管理員會話管理控制器
    /// 提供會話查看、控制和管理功能
    /// </summary>
    [ApiController]
    [Route("api/admin/sessions")]
    [Authorize(Roles = "admin,SystemAdmin")]
    public class AdminSessionController : BaseApiController
    {
        private readonly ISessionService _sessionService;

        public AdminSessionController(
            EatMapV2Context context, 
            ILogger<AdminSessionController> logger,
            ISessionService sessionService) 
            : base(context, logger)
        {
            _sessionService = sessionService;
        }

        /// <summary>
        /// 獲取所有活躍會話列表（支援分頁和篩選）
        /// </summary>
        /// <param name="memberId">會員ID篩選（可選）</param>
        /// <param name="page">頁碼（預設為1）</param>
        /// <param name="pageSize">每頁大小（預設為20）</param>
        /// <returns>活躍會話列表</returns>
        [HttpGet("active")]
        public async Task<IActionResult> GetActiveSessions(
            [FromQuery] int? memberId = null,
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 20)
        {
            try
            {
                var query = _context.UserSessions
                    .Include(s => s.Member)
                    .Where(s => !s.IsLoggedOut && s.ExpiresAt > DateTime.UtcNow);

                if (memberId.HasValue)
                {
                    query = query.Where(s => s.MemberId == memberId.Value);
                }

                var totalCount = await query.CountAsync();
                var sessions = await query
                    .OrderByDescending(s => s.LastActivityAt)
                    .Skip((page - 1) * pageSize)
                    .Take(pageSize)
                    .Select(s => new
                    {
                        s.SessionId,
                        s.MemberId,
                        MemberName = s.Member.Nickname,
                        MemberPhone = s.Member.Phone,
                        s.DeviceInfo,
                        s.IpAddress,
                        s.CreatedAt,
                        s.LastActivityAt,
                        s.ExpiresAt,
                        IsExpiringSoon = s.ExpiresAt <= DateTime.UtcNow.AddMinutes(5)
                    })
                    .ToListAsync();

                return SuccessResponse("獲取活躍會話成功", new
                {
                    sessions,
                    pagination = new
                    {
                        totalCount,
                        pageSize,
                        currentPage = page,
                        totalPages = (int)Math.Ceiling(totalCount / (double)pageSize)
                    }
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "獲取活躍會話列表時發生錯誤");
                return ErrorResponse("獲取活躍會話列表失敗");
            }
        }

        /// <summary>
        /// 獲取特定會員的所有會話（包含歷史會話）
        /// </summary>
        /// <param name="memberId">會員ID</param>
        /// <param name="page">頁碼</param>
        /// <param name="pageSize">每頁大小</param>
        /// <returns>會員會話列表</returns>
        [HttpGet("member/{memberId}")]
        public async Task<IActionResult> GetMemberSessions(
            int memberId,
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 20)
        {
            try
            {
                // 檢查會員是否存在
                var member = await _context.Members.FindAsync(memberId);
                if (member == null)
                {
                    return ErrorResponse("會員不存在");
                }

                var query = _context.UserSessions
                    .Where(s => s.MemberId == memberId);

                var totalCount = await query.CountAsync();
                var sessions = await query
                    .OrderByDescending(s => s.CreatedAt)
                    .Skip((page - 1) * pageSize)
                    .Take(pageSize)
                    .Select(s => new
                    {
                        s.SessionId,
                        s.DeviceInfo,
                        s.IpAddress,
                        s.CreatedAt,
                        s.LastActivityAt,
                        s.ExpiresAt,
                        s.IsLoggedOut,
                        s.LoggedOutAt,
                        Status = s.IsLoggedOut ? "已登出" : 
                                s.ExpiresAt <= DateTime.UtcNow ? "已過期" : "活躍中"
                    })
                    .ToListAsync();

                return SuccessResponse("獲取會員會話成功", new
                {
                    member = new { member.MemberId, member.Nickname, member.Phone },
                    sessions,
                    pagination = new
                    {
                        totalCount,
                        pageSize,
                        currentPage = page,
                        totalPages = (int)Math.Ceiling(totalCount / (double)pageSize)
                    }
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "獲取會員會話時發生錯誤: MemberId={MemberId}", memberId);
                return ErrorResponse("獲取會員會話失敗");
            }
        }

        /// <summary>
        /// 強制登出特定會話
        /// </summary>
        /// <param name="sessionId">會話ID</param>
        /// <returns>操作結果</returns>
        [HttpPost("{sessionId}/logout")]
        public async Task<IActionResult> ForceLogoutSession(int sessionId)
        {
            try
            {
                var session = await _context.UserSessions
                    .Include(s => s.Member)
                    .FirstOrDefaultAsync(s => s.SessionId == sessionId);

                if (session == null)
                {
                    return ErrorResponse("會話不存在");
                }

                if (session.IsLoggedOut)
                {
                    return ErrorResponse("會話已經登出");
                }

                // 標記會話為已登出
                session.IsLoggedOut = true;
                session.LoggedOutAt = DateTime.UtcNow;

                _context.Entry(session).State = EntityState.Modified;
                await _context.SaveChangesAsync();

                // 記錄管理員操作
                var adminId = GetMemberIdFromClaims();
                await LogMemberAction(adminId, "ForceLogoutSession", 
                    $"管理員強制登出會話 (SessionId: {sessionId}, MemberId: {session.MemberId})", 
                    "UserSession", sessionId);

                return SuccessResponse($"已強制登出會員 {session.Member.Nickname} 的會話");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "強制登出會話時發生錯誤: SessionId={SessionId}", sessionId);
                return ErrorResponse("強制登出會話失敗");
            }
        }

        /// <summary>
        /// 強制登出會員的所有會話
        /// </summary>
        /// <param name="memberId">會員ID</param>
        /// <returns>操作結果</returns>
        [HttpPost("member/{memberId}/logout-all")]
        public async Task<IActionResult> ForceLogoutMemberAllSessions(int memberId)
        {
            try
            {
                var member = await _context.Members.FindAsync(memberId);
                if (member == null)
                {
                    return ErrorResponse("會員不存在");
                }

                // 使用 SessionService 強制登出所有會話
                await _sessionService.ForceLogoutMemberAsync(memberId);

                // 記錄管理員操作
                var adminId = GetMemberIdFromClaims();
                await LogMemberAction(adminId, "ForceLogoutMemberAllSessions", 
                    $"管理員強制登出會員所有會話 (MemberId: {memberId})", 
                    "Member", memberId);

                return SuccessResponse($"已強制登出會員 {member.Nickname} 的所有會話");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "強制登出會員所有會話時發生錯誤: MemberId={MemberId}", memberId);
                return ErrorResponse("強制登出會員所有會話失敗");
            }
        }

        /// <summary>
        /// 獲取會話統計資訊
        /// </summary>
        /// <returns>會話統計資訊</returns>
        [HttpGet("statistics")]
        public async Task<IActionResult> GetSessionStatistics()
        {
            try
            {
                var now = DateTime.UtcNow;
                var today = now.Date;
                var yesterday = today.AddDays(-1);
                var thisWeek = today.AddDays(-(int)today.DayOfWeek);
                var thisMonth = new DateTime(today.Year, today.Month, 1);

                // 活躍會話統計
                var activeSessionsCount = await _context.UserSessions
                    .CountAsync(s => !s.IsLoggedOut && s.ExpiresAt > now);

                var expiringSoonCount = await _context.UserSessions
                    .CountAsync(s => !s.IsLoggedOut && s.ExpiresAt > now && s.ExpiresAt <= now.AddMinutes(5));

                // 今日登入統計
                var todayLoginsCount = await _context.UserSessions
                    .CountAsync(s => s.CreatedAt >= today && s.CreatedAt < today.AddDays(1));

                // 昨日登入統計
                var yesterdayLoginsCount = await _context.UserSessions
                    .CountAsync(s => s.CreatedAt >= yesterday && s.CreatedAt < today);

                // 本週登入統計
                var thisWeekLoginsCount = await _context.UserSessions
                    .CountAsync(s => s.CreatedAt >= thisWeek);

                // 本月登入統計
                var thisMonthLoginsCount = await _context.UserSessions
                    .CountAsync(s => s.CreatedAt >= thisMonth);

                // 設備類型統計
                var deviceStats = await _context.UserSessions
                    .Where(s => s.CreatedAt >= thisMonth && !string.IsNullOrEmpty(s.DeviceInfo))
                    .GroupBy(s => s.DeviceInfo.Contains("Mobile") ? "Mobile" : 
                                 s.DeviceInfo.Contains("Chrome") ? "Chrome" :
                                 s.DeviceInfo.Contains("Firefox") ? "Firefox" :
                                 s.DeviceInfo.Contains("Safari") ? "Safari" : "Other")
                    .Select(g => new { Device = g.Key, Count = g.Count() })
                    .ToDictionaryAsync(x => x.Device, x => x.Count);

                // 每日登入趨勢（最近7天）
                var dailyLoginTrend = new Dictionary<string, int>();
                for (int i = 6; i >= 0; i--)
                {
                    var date = today.AddDays(-i);
                    var count = await _context.UserSessions
                        .CountAsync(s => s.CreatedAt >= date && s.CreatedAt < date.AddDays(1));
                    dailyLoginTrend[date.ToString("yyyy-MM-dd")] = count;
                }

                return SuccessResponse("獲取會話統計成功", new
                {
                    activeSessions = new
                    {
                        total = activeSessionsCount,
                        expiringSoon = expiringSoonCount
                    },
                    loginStats = new
                    {
                        today = todayLoginsCount,
                        yesterday = yesterdayLoginsCount,
                        thisWeek = thisWeekLoginsCount,
                        thisMonth = thisMonthLoginsCount,
                        dailyTrend = dailyLoginTrend
                    },
                    deviceStats,
                    lastUpdated = now
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "獲取會話統計時發生錯誤");
                return ErrorResponse("獲取會話統計失敗");
            }
        }

        /// <summary>
        /// 清理過期會話
        /// </summary>
        /// <returns>清理結果</returns>
        [HttpPost("cleanup")]
        public async Task<IActionResult> CleanupExpiredSessions()
        {
            try
            {
                await _sessionService.CleanupExpiredSessionsAsync();

                // 記錄管理員操作
                var adminId = GetMemberIdFromClaims();
                await LogMemberAction(adminId, "CleanupExpiredSessions", 
                    "管理員手動清理過期會話", "System");

                return SuccessResponse("過期會話清理完成");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "清理過期會話時發生錯誤");
                return ErrorResponse("清理過期會話失敗");
            }
        }

        /// <summary>
        /// 獲取會話詳細資訊
        /// </summary>
        /// <param name="sessionId">會話ID</param>
        /// <returns>會話詳細資訊</returns>
        [HttpGet("{sessionId}")]
        public async Task<IActionResult> GetSessionDetails(int sessionId)
        {
            try
            {
                var session = await _sessionService.GetSessionDetailAsync(sessionId);

                if (session == null)
                {
                    return ErrorResponse("會話不存在");
                }

                // 獲取相關操作日誌數量
                var logCount = await _context.MemberActionLogs
                    .CountAsync(l => l.MemberId == session.MemberId && 
                                    l.CreatedDate >= session.CreatedAt);

                var sessionDetails = new SessionDetailDto
                {
                    SessionId = session.SessionId,
                    MemberId = session.MemberId,
                    Member = new MemberBasicInfoDto
                    {
                        MemberId = session.Member.MemberId,
                        Nickname = session.Member.Nickname,
                        Phone = session.Member.Phone,
                        RegisterDate = session.Member.RegisterDate,
                        LastLoginDate = session.Member.LastLoginDate,
                        IsTemp = session.Member.IsTemp,
                        StatusId = session.Member.StatusId
                    },
                    DeviceInfo = session.DeviceInfo,
                    IpAddress = session.IpAddress,
                    CreatedAt = session.CreatedAt,
                    LastActivityAt = session.LastActivityAt,
                    ExpiresAt = session.ExpiresAt,
                    IsLoggedOut = session.IsLoggedOut,
                    LoggedOutAt = session.LoggedOutAt,
                    Status = session.IsLoggedOut ? "已登出" : 
                            session.ExpiresAt <= DateTime.UtcNow ? "已過期" : "活躍中",
                    Duration = session.LoggedOutAt?.Subtract(session.CreatedAt) ?? 
                              DateTime.UtcNow.Subtract(session.CreatedAt),
                    IsExpiringSoon = !session.IsLoggedOut && session.ExpiresAt <= DateTime.UtcNow.AddMinutes(5),
                    TokenHashPreview = session.TokenHash?.Length > 8 ? session.TokenHash[..8] + "..." : session.TokenHash,
                    RelatedLogCount = logCount
                };

                return SuccessResponse("獲取會話詳情成功", sessionDetails);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "獲取會話詳情時發生錯誤: SessionId={SessionId}", sessionId);
                return ErrorResponse("獲取會話詳情失敗");
            }
        }

        /// <summary>
        /// 延長會話過期時間
        /// </summary>
        /// <param name="sessionId">會話ID</param>
        /// <param name="extendMinutes">延長分鐘數</param>
        /// <returns>操作結果</returns>
        [HttpPost("{sessionId}/extend")]
        public async Task<IActionResult> ExtendSession(int sessionId, [FromBody] int extendMinutes = 30)
        {
            try
            {
                if (extendMinutes < 1 || extendMinutes > 1440) // 最多延長24小時
                {
                    return ErrorResponse("延長時間必須在1-1440分鐘之間");
                }

                var session = await _context.UserSessions
                    .Include(s => s.Member)
                    .FirstOrDefaultAsync(s => s.SessionId == sessionId);

                if (session == null)
                {
                    return ErrorResponse("會話不存在");
                }

                if (session.IsLoggedOut)
                {
                    return ErrorResponse("無法延長已登出的會話");
                }

                await _sessionService.ExtendSessionAsync(sessionId, extendMinutes);

                // 記錄管理員操作
                var adminId = GetMemberIdFromClaims();
                await LogMemberAction(adminId, "ExtendSession", 
                    $"管理員延長會話 {extendMinutes} 分鐘 (SessionId: {sessionId}, MemberId: {session.MemberId})", 
                    "UserSession", sessionId);

                return SuccessResponse($"已延長會員 {session.Member.Nickname} 的會話 {extendMinutes} 分鐘");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "延長會話時發生錯誤: SessionId={SessionId}", sessionId);
                return ErrorResponse("延長會話失敗");
            }
        }

        /// <summary>
        /// 批量會話操作
        /// </summary>
        /// <param name="request">批量操作請求</param>
        /// <returns>操作結果</returns>
        [HttpPost("batch")]
        public async Task<IActionResult> BatchSessionOperation([FromBody] BatchSessionOperationDto request)
        {
            if (!ModelState.IsValid)
            {
                return ErrorResponse("請求參數無效");
            }

            try
            {
                var adminId = GetMemberIdFromClaims();
                var successCount = 0;
                var failedCount = 0;

                switch (request.Operation.ToLower())
                {
                    case "logout":
                        await _sessionService.BatchLogoutSessionsAsync(request.SessionIds);
                        successCount = request.SessionIds.Count;
                        
                        await LogMemberAction(adminId, "BatchLogoutSessions", 
                            $"管理員批量登出 {successCount} 個會話，原因：{request.Reason ?? "無"}", 
                            "UserSession");
                        break;

                    case "extend":
                        if (!request.ExtendMinutes.HasValue)
                        {
                            return ErrorResponse("延長操作需要指定延長時間");
                        }

                        foreach (var sessionId in request.SessionIds)
                        {
                            try
                            {
                                await _sessionService.ExtendSessionAsync(sessionId, request.ExtendMinutes.Value);
                                successCount++;
                            }
                            catch
                            {
                                failedCount++;
                            }
                        }

                        await LogMemberAction(adminId, "BatchExtendSessions", 
                            $"管理員批量延長 {successCount} 個會話 {request.ExtendMinutes} 分鐘，失敗 {failedCount} 個，原因：{request.Reason ?? "無"}", 
                            "UserSession");
                        break;

                    default:
                        return ErrorResponse("不支援的操作類型");
                }

                var message = failedCount > 0 
                    ? $"批量{request.Operation}操作完成，成功 {successCount} 個，失敗 {failedCount} 個"
                    : $"批量{request.Operation}操作成功，處理了 {successCount} 個會話";

                return SuccessResponse(message, new { successCount, failedCount });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "批量會話操作時發生錯誤: Operation={Operation}", request.Operation);
                return ErrorResponse("批量會話操作失敗");
            }
        }
    }
}