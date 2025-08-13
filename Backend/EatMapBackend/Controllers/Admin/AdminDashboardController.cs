using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using EatMapBackend.Models;

namespace EatMapBackend.Controllers.Admin
{
    [ApiController]
    [Route("api/admin/dashboard")]
    public class AdminDashboardController : ControllerBase
    {
        private readonly EatMapV2Context _context;

        public AdminDashboardController(EatMapV2Context context)
        {
            _context = context;
        }

        [HttpGet("stats")]
        public async Task<IActionResult> GetDashboardStats()
        {
            try
            {
                var today = DateTime.Today;
                var yesterday = today.AddDays(-1);
                var thisMonth = new DateTime(today.Year, today.Month, 1);
                var lastMonth = thisMonth.AddMonths(-1);

                // 會員統計
                var totalMembers = await _context.Members.CountAsync();
                var newMembersToday = await _context.Members
                    .Where(m => m.RegisterDate.Date == today)
                    .CountAsync();
                var newMembersThisMonth = await _context.Members
                    .Where(m => m.RegisterDate >= thisMonth)
                    .CountAsync();
                var newMembersLastMonth = await _context.Members
                    .Where(m => m.RegisterDate >= lastMonth && m.RegisterDate < thisMonth)
                    .CountAsync();

                // 餐廳統計
                var totalRestaurants = await _context.Restaurants.CountAsync();
                var pendingRestaurants = await _context.Restaurants
                    .Where(r => r.IsActive == "pending")
                    .CountAsync();
                var newRestaurantsThisMonth = await _context.Restaurants
                    .Where(r => r.CreatedDate >= thisMonth)
                    .CountAsync();
                var newRestaurantsLastMonth = await _context.Restaurants
                    .Where(r => r.CreatedDate >= lastMonth && r.CreatedDate < thisMonth)
                    .CountAsync();

                // 預約統計
                var todayDateOnly = DateOnly.FromDateTime(today);
                var reservationsToday = await _context.Reservations
                    .Where(r => r.ReserveDate == todayDateOnly)
                    .CountAsync();
                var completedReservationsToday = await _context.Reservations
                    .Where(r => r.ReserveDate == todayDateOnly && r.IsConfirmed == true)
                    .CountAsync();
                
                var thisMonthDateOnly = DateOnly.FromDateTime(thisMonth);
                var lastMonthDateOnly = DateOnly.FromDateTime(lastMonth);
                var reservationsThisMonth = await _context.Reservations
                    .Where(r => r.ReserveDate >= thisMonthDateOnly)
                    .CountAsync();
                var reservationsLastMonth = await _context.Reservations
                    .Where(r => r.ReserveDate >= lastMonthDateOnly && r.ReserveDate < thisMonthDateOnly)
                    .CountAsync();

                // 計算成長率
                var memberGrowthRate = newMembersLastMonth > 0 
                    ? Math.Round(((double)(newMembersThisMonth - newMembersLastMonth) / newMembersLastMonth) * 100, 1)
                    : 0;

                var restaurantGrowthRate = newRestaurantsLastMonth > 0
                    ? Math.Round(((double)(newRestaurantsThisMonth - newRestaurantsLastMonth) / newRestaurantsLastMonth) * 100, 1)
                    : 0;

                var reservationGrowthRate = reservationsLastMonth > 0
                    ? Math.Round(((double)(reservationsThisMonth - reservationsLastMonth) / reservationsLastMonth) * 100, 1)
                    : 0;

                var stats = new
                {
                    members = new
                    {
                        total = totalMembers,
                        newToday = newMembersToday,
                        newThisMonth = newMembersThisMonth,
                        growthRate = memberGrowthRate
                    },
                    restaurants = new
                    {
                        total = totalRestaurants,
                        pending = pendingRestaurants,
                        newThisMonth = newRestaurantsThisMonth,
                        growthRate = restaurantGrowthRate
                    },
                    reservations = new
                    {
                        today = reservationsToday,
                        completed = completedReservationsToday,
                        thisMonth = reservationsThisMonth,
                        growthRate = reservationGrowthRate
                    }
                };

                return Ok(new { success = true, data = stats });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = ex.Message });
            }
        }

        [HttpGet("user-growth")]
        public async Task<IActionResult> GetUserGrowthData([FromQuery] string period = "30d")
        {
            try
            {
                var days = period switch
                {
                    "7d" => 7,
                    "30d" => 30,
                    "90d" => 90,
                    _ => 30
                };

                var startDate = DateTime.Today.AddDays(-days);
                var data = new List<object>();

                for (int i = 0; i < days; i++)
                {
                    var date = startDate.AddDays(i);
                    var nextDate = date.AddDays(1);
                    
                    var newUsers = await _context.Members
                        .Where(m => m.RegisterDate >= date && m.RegisterDate < nextDate)
                        .CountAsync();

                    data.Add(new
                    {
                        date = date.ToString("M/d"),
                        newUsers = newUsers
                    });
                }

                return Ok(new { success = true, data });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = ex.Message });
            }
        }

        [HttpGet("reservation-distribution")]
        public async Task<IActionResult> GetReservationDistribution()
        {
            try
            {
                var today = DateTime.Today;
                var thisMonth = new DateTime(today.Year, today.Month, 1);

                var thisMonthDateOnly = DateOnly.FromDateTime(thisMonth);
                var reservationStats = await _context.Reservations
                    .Where(r => r.ReserveDate >= thisMonthDateOnly)
                    .GroupBy(r => r.IsConfirmed)
                    .Select(g => new
                    {
                        status = g.Key,
                        count = g.Count()
                    })
                    .ToListAsync();

                var statusMapping = new Dictionary<bool, string>
                {
                    { true, "已確認" },
                    { false, "待確認" }
                };

                var data = reservationStats.Select(s => new
                {
                    label = statusMapping.ContainsKey(s.status) ? statusMapping[s.status] : s.status.ToString(),
                    value = s.count
                }).ToList();

                return Ok(new { success = true, data });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = ex.Message });
            }
        }

        [HttpGet("recent-activities")]
        public async Task<IActionResult> GetRecentActivities([FromQuery] int limit = 10)
        {
            try
            {
                var activities = new List<object>();

                // 最近註冊的會員
                var recentMembers = await _context.Members
                    .OrderByDescending(m => m.RegisterDate)
                    .Take(3)
                    .Select(m => new
                    {
                        type = "user",
                        icon = "fas fa-user-plus",
                        title = "新會員註冊",
                        description = $"會員 {m.Nickname} 完成註冊",
                        timestamp = m.RegisterDate
                    })
                    .ToListAsync();

                activities.AddRange(recentMembers);

                // 最近的餐廳申請
                var recentRestaurants = await _context.Restaurants
                    .Where(r => r.IsActive == "pending")
                    .OrderByDescending(r => r.CreatedDate)
                    .Take(3)
                    .Select(r => new
                    {
                        type = "restaurant",
                        icon = "fas fa-store",
                        title = "餐廳申請",
                        description = $"{r.Name} 提交合作申請",
                        timestamp = r.CreatedDate
                    })
                    .ToListAsync();

                activities.AddRange(recentRestaurants);

                // 最近的預約
                var recentReservations = await _context.Reservations
                    .OrderByDescending(r => r.CreatedDate)
                    .Take(4)
                    .Select(r => new
                    {
                        type = "reservation",
                        icon = "fas fa-calendar-check",
                        title = "新預約",
                        description = $"預約 ID: {r.ReservationId}",
                        timestamp = r.CreatedDate
                    })
                    .ToListAsync();

                activities.AddRange(recentReservations);

                // 按時間排序並限制數量
                var sortedActivities = activities
                    .OrderByDescending(a => ((dynamic)a).timestamp)
                    .Take(limit)
                    .ToList();

                return Ok(new { success = true, data = sortedActivities });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = ex.Message });
            }
        }

        [HttpGet("pending-tasks")]
        public async Task<IActionResult> GetPendingTasks()
        {
            try
            {
                var tasks = new List<object>();

                // 待審核餐廳
                var pendingRestaurants = await _context.Restaurants
                    .Where(r => r.IsActive == "pending")
                    .CountAsync();

                if (pendingRestaurants > 0)
                {
                    tasks.Add(new
                    {
                        id = 1,
                        title = "餐廳申請審核",
                        description = $"{pendingRestaurants}家餐廳等待審核",
                        icon = "fas fa-clipboard-check",
                        priority = "high",
                        count = pendingRestaurants,
                        action = "restaurant-approval",
                        createdAt = DateTime.Now.AddHours(-2)
                    });
                }

                // 待確認的預約
                var pendingReservations = await _context.Reservations
                    .Where(r => r.IsConfirmed == false)
                    .CountAsync();

                if (pendingReservations > 0)
                {
                    tasks.Add(new
                    {
                        id = 2,
                        title = "預約待確認",
                        description = $"{pendingReservations}個預約待確認",
                        icon = "fas fa-calendar-check",
                        priority = "medium",
                        count = pendingReservations,
                        action = "reservation-approval",
                        createdAt = DateTime.Now.AddHours(-4)
                    });
                }

                // 系統更新提醒（模擬）
                tasks.Add(new
                {
                    id = 3,
                    title = "系統更新",
                    description = "安全更新可用",
                    icon = "fas fa-download",
                    priority = "low",
                    count = 1,
                    action = "system-update",
                    createdAt = DateTime.Now.AddDays(-1)
                });

                return Ok(new { success = true, data = tasks });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = ex.Message });
            }
        }
    }
}