using EatMapBackend.Models;
using EatMapBackend.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace EatMapBackend.Controllers.Admin
{
    [Route("api/admin/member-logs")]
    [ApiController]
    [Authorize(Roles = "admin")]
    public class AdminMemberLogController : ControllerBase
    {
        private readonly IMemberActionLogService _logService;
        private readonly EatMapV2Context _context;
        private readonly ILogger<AdminMemberLogController> _logger;

        public AdminMemberLogController(
            IMemberActionLogService logService,
            EatMapV2Context context,
            ILogger<AdminMemberLogController> logger)
        {
            _logService = logService;
            _context = context;
            _logger = logger;
        }

        /// <summary>
        /// 獲取會員操作日誌列表（支援分頁和篩選）
        /// </summary>
        /// <param name="memberId">會員ID (可選)</param>
        /// <param name="action">操作類型 (可選)</param>
        /// <param name="startDate">開始日期 (yyyy-MM-dd)</param>
        /// <param name="endDate">結束日期 (yyyy-MM-dd)</param>
        /// <param name="status">狀態 (可選)</param>
        /// <param name="page">頁碼 (預設為1)</param>
        /// <param name="pageSize">每頁大小 (預設為20)</param>
        /// <returns>會員操作日誌列表和分頁資訊</returns>
        [HttpGet]
        public async Task<ActionResult> GetMemberLogs(
            [FromQuery] int? memberId = null,
            [FromQuery] string? action = null,
            [FromQuery] DateTime? startDate = null,
            [FromQuery] DateTime? endDate = null,
            [FromQuery] string? status = null,
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 20)
        {
            try
            {
                var (logs, totalCount) = await _logService.GetMemberActionLogs(
                    memberId, action, startDate, endDate, status, page, pageSize);

                // 獲取相關會員資訊
                var memberIds = logs.Where(l => l.MemberId.HasValue).Select(l => l.MemberId.Value).Distinct().ToList();
                var members = await _context.Members
                    .Where(m => memberIds.Contains(m.MemberId))
                    .Select(m => new { 
                        m.MemberId, 
                        m.Nickname, 
                        Email = m.MemberLogins.Any() ? m.MemberLogins.FirstOrDefault().ProviderKey : null 
                    })
                    .ToDictionaryAsync(m => m.MemberId, m => new { m.Nickname, m.Email });

                // 轉換為回應格式
                var result = new
                {
                    logs = logs.Select(l => new
                    {
                        l.LogId,
                        l.MemberId,
                        MemberName = l.MemberId.HasValue && members.ContainsKey(l.MemberId.Value) 
                            ? members[l.MemberId.Value].Nickname 
                            : null,
                        MemberEmail = l.MemberId.HasValue && members.ContainsKey(l.MemberId.Value) 
                            ? members[l.MemberId.Value].Email 
                            : null,
                        l.Action,
                        l.Description,
                        l.TargetType,
                        l.TargetId,
                        l.Ip,
                        l.UserAgent,
                        l.Status,
                        CreatedAt = l.CreatedDate
                    }).ToList(),
                    pagination = new
                    {
                        totalCount,
                        pageSize,
                        currentPage = page,
                        totalPages = (int)Math.Ceiling(totalCount / (double)pageSize)
                    }
                };

                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "獲取會員操作日誌時發生錯誤");
                return StatusCode(500, new { message = "獲取會員操作日誌時發生錯誤", details = ex.Message });
            }
        }

        /// <summary>
        /// 獲取特定會員操作日誌的詳細資訊
        /// </summary>
        /// <param name="id">日誌ID</param>
        /// <returns>日誌詳情</returns>
        [HttpGet("{id}")]
        public async Task<ActionResult> GetMemberLogById(int id)
        {
            try
            {
                var log = await _context.MemberActionLogs
                    .FirstOrDefaultAsync(l => l.LogId == id);

                if (log == null)
                {
                    return NotFound(new { message = "找不到指定的日誌記錄" });
                }

                // 獲取會員資訊（如果有）
                var member = log.MemberId.HasValue
                    ? await _context.Members
                        .Include(m => m.MemberLogins)
                        .Where(m => m.MemberId == log.MemberId)
                        .Select(m => new { 
                            m.MemberId, 
                            m.Nickname, 
                            m.Phone,
                            Email = m.MemberLogins.Any() ? m.MemberLogins.FirstOrDefault().ProviderKey : null
                        })
                        .FirstOrDefaultAsync()
                    : null;

                // 返回日誌詳情
                return Ok(new
                {
                    log.LogId,
                    log.MemberId,
                    Member = member != null ? new
                    {
                        member.MemberId,
                        member.Nickname,
                        member.Email,
                        member.Phone
                    } : null,
                    log.Action,
                    log.Description,
                    log.TargetType,
                    log.TargetId,
                    log.Ip,
                    log.UserAgent,
                    log.Status,
                    CreatedAt = log.CreatedDate
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "獲取會員操作日誌詳情時發生錯誤: {LogId}", id);
                return StatusCode(500, new { message = "獲取會員操作日誌詳情時發生錯誤", details = ex.Message });
            }
        }

        /// <summary>
        /// 獲取會員操作日誌統計資訊
        /// </summary>
        /// <param name="startDate">開始日期 (yyyy-MM-dd)</param>
        /// <param name="endDate">結束日期 (yyyy-MM-dd)</param>
        /// <returns>日誌統計資訊</returns>
        [HttpGet("stats")]
        public async Task<ActionResult> GetMemberLogStats(
            [FromQuery] DateTime? startDate = null,
            [FromQuery] DateTime? endDate = null)
        {
            try
            {
                // 設定默認日期範圍（如果未提供）
                var effectiveStartDate = startDate ?? DateTime.UtcNow.AddDays(-30);
                var effectiveEndDate = endDate ?? DateTime.UtcNow;

                // 獲取操作類型統計
                var actionStats = await _logService.GetActionStatistics(effectiveStartDate, effectiveEndDate);

                // 獲取每日日誌數量
                var dailyStats = await _context.MemberActionLogs
                    .Where(l => l.CreatedDate >= effectiveStartDate && l.CreatedDate <= effectiveEndDate.AddDays(1))
                    .GroupBy(l => l.CreatedDate.Date)
                    .Select(g => new { Date = g.Key, Count = g.Count() })
                    .OrderBy(x => x.Date)
                    .ToDictionaryAsync(x => x.Date.ToString("yyyy-MM-dd"), x => x.Count);

                // 獲取狀態統計
                var statusStats = await _context.MemberActionLogs
                    .Where(l => l.CreatedDate >= effectiveStartDate && l.CreatedDate <= effectiveEndDate.AddDays(1))
                    .GroupBy(l => l.Status)
                    .Select(g => new { Status = g.Key, Count = g.Count() })
                    .ToDictionaryAsync(x => x.Status ?? "unknown", x => x.Count);

                // 獲取最活躍會員
                var activeMemberStats = await _context.MemberActionLogs
                    .Where(l => l.CreatedDate >= effectiveStartDate && l.CreatedDate <= effectiveEndDate.AddDays(1) && l.MemberId.HasValue)
                    .GroupBy(l => l.MemberId)
                    .Select(g => new { MemberId = g.Key, Count = g.Count() })
                    .OrderByDescending(x => x.Count)
                    .Take(10)
                    .ToListAsync();

                // 獲取會員資訊
                var memberIds = activeMemberStats.Select(s => s.MemberId.Value).ToList();
                var members = await _context.Members
                    .Where(m => memberIds.Contains(m.MemberId))
                    .ToDictionaryAsync(m => m.MemberId, m => m.Nickname);

                var topMembers = activeMemberStats.Select(s => new
                {
                    MemberId = s.MemberId,
                    MemberName = members.ContainsKey(s.MemberId.Value) ? members[s.MemberId.Value] : null,
                    ActionCount = s.Count
                }).ToList();

                return Ok(new
                {
                    DateRange = new
                    {
                        StartDate = effectiveStartDate.ToString("yyyy-MM-dd"),
                        EndDate = effectiveEndDate.ToString("yyyy-MM-dd")
                    },
                    Summary = new
                    {
                        TotalLogs = actionStats.Values.Sum(),
                        UniqueActions = actionStats.Count,
                        UniqueMembers = await _context.MemberActionLogs
                            .Where(l => l.CreatedDate >= effectiveStartDate && l.CreatedDate <= effectiveEndDate.AddDays(1) && l.MemberId.HasValue)
                            .Select(l => l.MemberId)
                            .Distinct()
                            .CountAsync()
                    },
                    ActionStats = actionStats,
                    DailyStats = dailyStats,
                    StatusStats = statusStats,
                    TopActiveMembers = topMembers
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "獲取會員操作日誌統計時發生錯誤");
                return StatusCode(500, new { message = "獲取會員操作日誌統計時發生錯誤", details = ex.Message });
            }
        }

        /// <summary>
        /// 獲取可用的操作類型列表
        /// </summary>
        /// <returns>操作類型列表</returns>
        [HttpGet("actions")]
        public async Task<ActionResult<IEnumerable<string>>> GetAvailableActions()
        {
            try
            {
                var actions = await _logService.GetDistinctActions();
                return Ok(actions);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "獲取可用操作類型列表時發生錯誤");
                return StatusCode(500, new { message = "獲取可用操作類型列表時發生錯誤", details = ex.Message });
            }
        }
    }
}