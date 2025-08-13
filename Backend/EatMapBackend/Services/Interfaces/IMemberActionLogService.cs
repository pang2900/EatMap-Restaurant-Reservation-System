using EatMapBackend.Models;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EatMapBackend.Services.Interfaces
{
    public interface IMemberActionLogService
    {
        Task LogMemberAction(int? memberId, string action, string description, 
            string? targetType = null, int? targetId = null, string? ip = null, 
            string? userAgent = null, string status = "success");
            
        Task<(IEnumerable<MemberActionLog> Logs, int TotalCount)> GetMemberActionLogs(
            int? memberId = null,
            string? action = null,
            DateTime? startDate = null,
            DateTime? endDate = null,
            string? status = null,
            int page = 1,
            int pageSize = 20);
            
        Task<IEnumerable<string>> GetDistinctActions();
        
        Task<Dictionary<string, int>> GetActionStatistics(DateTime? startDate = null, DateTime? endDate = null);
    }
}