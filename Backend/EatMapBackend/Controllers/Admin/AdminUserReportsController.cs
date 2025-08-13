using Microsoft.AspNetCore.Mvc;
using EatMapBackend.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;
using System.ComponentModel.DataAnnotations;

namespace EatMapBackend.Controllers.Admin
{
    [ApiController]
    [Route("api/admin/reports/users")]
    [Authorize(Roles = "admin,SystemAdmin")]
    public class AdminUserReportsController : ControllerBase
    {
        private readonly EatMapV2Context _context;

        public AdminUserReportsController(EatMapV2Context context)
        {
            _context = context;
        }

        /// <summary>
        /// 獲取用戶統計概覽
        /// </summary>
        [HttpGet("overview")]
        public async Task<IActionResult> GetUserOverview()
        {
            try
            {
                var today = DateTime.Today;
                var sevenDaysAgo = today.AddDays(-7);

                var totalUsers = await _context.Members.CountAsync();
                var newUsersToday = await _context.Members.CountAsync(m => m.RegisterDate.Date == today);
                var activeUsers = await _context.Members.CountAsync(m => m.LastLoginDate >= sevenDaysAgo);
                var tempUsers = await _context.Members.CountAsync(m => m.IsTemp);
                var blockedUsers = await _context.Members.CountAsync(m => m.StatusId == 3); // 假設 3 是封鎖狀態

                return Ok(new
                {
                    success = true,
                    data = new
                    {
                        totalUsers,
                        newUsersToday,
                        activeUsers,
                        tempUsers,
                        blockedUsers
                    }
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = ex.Message });
            }
        }

        /// <summary>
        /// 獲取用戶等級分布
        /// </summary>
        [HttpGet("level-distribution")]
        public async Task<IActionResult> GetLevelDistribution()
        {
            try
            {
                var levelStats = await _context.Members
                    .GroupBy(m => m.Level)
                    .Select(g => new
                    {
                        Level = g.Key,
                        Count = g.Count()
                    })
                    .OrderBy(x => x.Level)
                    .ToListAsync();

                return Ok(new
                {
                    success = true,
                    data = levelStats
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = ex.Message });
            }
        }

        /// <summary>
        /// 獲取用戶註冊趨勢
        /// </summary>
        [HttpGet("registration-trend")]
        public async Task<IActionResult> GetRegistrationTrend([FromQuery] int days = 30)
        {
            try
            {
                var startDate = DateTime.Today.AddDays(-days);
                
                // 先檢查總會員數
                var totalMembers = await _context.Members.CountAsync();
                
                var registrationData = await _context.Members
                    .Where(m => m.RegisterDate >= startDate)
                    .GroupBy(m => m.RegisterDate.Date)
                    .Select(g => new
                    {
                        Date = g.Key,
                        Count = g.Count()
                    })
                    .OrderBy(x => x.Date)
                    .ToListAsync();

                // 填補缺失的日期
                var result = new List<object>();
                for (int i = 0; i < days; i++)
                {
                    var date = startDate.AddDays(i);
                    var count = registrationData.FirstOrDefault(r => r.Date == date)?.Count ?? 0;
                    result.Add(new
                    {
                        Date = date.ToString("yyyy-MM-dd"),
                        Count = count
                    });
                }

                return Ok(new
                {
                    success = true,
                    data = result,
                    debug = new
                    {
                        totalMembers = totalMembers,
                        startDate = startDate.ToString("yyyy-MM-dd"),
                        registrationDataCount = registrationData.Count,
                        resultCount = result.Count
                    }
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = ex.Message });
            }
        }

        /// <summary>
        /// 獲取最活躍用戶
        /// </summary>
        [HttpGet("top-active-users")]
        public async Task<IActionResult> GetTopActiveUsers([FromQuery] int limit = 10)
        {
            try
            {
                // 基於預約次數來判斷活躍度
                var activeUsers = await (from member in _context.Members
                                        let reservationCount = _context.Reservations
                                            .Count(r => r.MemberId == member.MemberId)
                                        where reservationCount > 0
                                        orderby reservationCount descending
                                        select new
                                        {
                                            member.MemberId,
                                            member.Nickname,
                                            member.Level,
                                            member.Avatar,
                                            member.LastLoginDate,
                                            ReservationCount = reservationCount
                                        })
                                        .Take(limit)
                                        .ToListAsync();

                return Ok(new
                {
                    success = true,
                    data = activeUsers
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = ex.Message });
            }
        }

        /// <summary>
        /// 導出用戶報表
        /// </summary>
        [HttpPost("export")]
        public async Task<IActionResult> ExportUserReport([FromBody] ExportRequest request)
        {
            try
            {
                var data = new List<object>();

                if (request.IncludeUserList)
                {
                    var users = await _context.Members
                        .Select(m => new
                        {
                            m.MemberId,
                            m.Nickname,
                            m.Level,
                            m.RegisterDate,
                            m.LastLoginDate,
                            m.IsTemp,
                            StatusText = m.StatusId == 1 ? "正常" : m.StatusId == 2 ? "暫停" : "封鎖",
                            ReservationCount = _context.Reservations.Count(r => r.MemberId == m.MemberId)
                        })
                        .ToListAsync();
                    
                    data.AddRange(users);
                }

                // 這裡應該實現實際的文件生成邏輯
                // 目前返回數據供前端處理
                return Ok(new
                {
                    success = true,
                    data = data,
                    message = "報表數據準備完成"
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = ex.Message });
            }
        }
    }

    public class ExportRequest
    {
        public bool IncludeUserList { get; set; } = true;
        public bool IncludeStatistics { get; set; } = true;
        public bool IncludeBehavior { get; set; } = false;
        public string Format { get; set; } = "excel";
    }
}