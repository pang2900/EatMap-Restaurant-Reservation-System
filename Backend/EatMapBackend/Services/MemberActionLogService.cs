using EatMapBackend.Models;
using EatMapBackend.Services.Interfaces;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace EatMapBackend.Services
{
    public class MemberActionLogService : IMemberActionLogService
    {
        private readonly EatMapV2Context _context;
        private readonly ILogger<MemberActionLogService> _logger;

        public MemberActionLogService(EatMapV2Context context, ILogger<MemberActionLogService> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task LogMemberAction(int? memberId, string action, string description, 
            string? targetType = null, int? targetId = null, string? ip = null, string? userAgent = null, string status = "success")
        {
            try
            {
                var log = new MemberActionLog
                {
                    MemberId = memberId,
                    Action = action,
                    Description = description,
                    TargetType = targetType,
                    TargetId = targetId,
                    Ip = ip,
                    UserAgent = userAgent,
                    Status = status,
                    CreatedDate = DateTime.UtcNow
                };

                await _context.MemberActionLogs.AddAsync(log);
                await _context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "記錄會員操作失敗: {Action}, {Description}, 會員ID: {MemberId}", action, description, memberId);
                // 不拋出異常，避免影響主要業務流程
            }
        }

        public async Task<(IEnumerable<MemberActionLog> Logs, int TotalCount)> GetMemberActionLogs(
            int? memberId = null,
            string? action = null,
            DateTime? startDate = null,
            DateTime? endDate = null,
            string? status = null,
            int page = 1,
            int pageSize = 20)
        {
            var query = _context.MemberActionLogs.AsQueryable();

            // 套用篩選條件
            if (memberId.HasValue)
            {
                query = query.Where(l => l.MemberId == memberId.Value);
            }

            if (!string.IsNullOrEmpty(action))
            {
                query = query.Where(l => l.Action == action);
            }

            if (startDate.HasValue)
            {
                query = query.Where(l => l.CreatedDate >= startDate.Value);
            }

            if (endDate.HasValue)
            {
                // 包含整個結束日期
                var nextDay = endDate.Value.AddDays(1);
                query = query.Where(l => l.CreatedDate < nextDay);
            }

            if (!string.IsNullOrEmpty(status))
            {
                query = query.Where(l => l.Status == status);
            }

            // 計算總數
            var totalCount = await query.CountAsync();

            // 套用分頁並獲取結果
            var logs = await query
                .OrderByDescending(l => l.CreatedDate)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return (logs, totalCount);
        }

        public async Task<IEnumerable<string>> GetDistinctActions()
        {
            return await _context.MemberActionLogs
                .Select(l => l.Action)
                .Distinct()
                .ToListAsync();
        }

        public async Task<Dictionary<string, int>> GetActionStatistics(DateTime? startDate = null, DateTime? endDate = null)
        {
            var query = _context.MemberActionLogs.AsQueryable();

            if (startDate.HasValue)
            {
                query = query.Where(l => l.CreatedDate >= startDate.Value);
            }

            if (endDate.HasValue)
            {
                var nextDay = endDate.Value.AddDays(1);
                query = query.Where(l => l.CreatedDate < nextDay);
            }

            return await query
                .GroupBy(l => l.Action)
                .Select(g => new { Action = g.Key, Count = g.Count() })
                .ToDictionaryAsync(x => x.Action, x => x.Count);
        }
    }
}