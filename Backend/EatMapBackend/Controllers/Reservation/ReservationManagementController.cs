using EatMapBackend.Dtos.Reservation;
using EatMapBackend.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Globalization;
using System.Security.Claims;

namespace EatMapBackend.Controllers.Reservation {
    [ApiController]
    [Route("api/restaurant/reservations")]
    [Authorize(Roles = "restaurantowner")]
    public class ReservationManagementController : ControllerBase {
        private readonly EatMapV2Context _context;
        private readonly ILogger<ReservationManagementController> _logger;

        public ReservationManagementController(EatMapV2Context context, ILogger<ReservationManagementController> logger) {
            _context = context;
            _logger = logger;
        }

        private int? GetMemberIdFromToken() {
            var id = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            return int.TryParse(id, out var mid) ? mid : (int?)null;
        }

        // 讀取餐廳該月預約月曆
        // GET: api/restaurant/reservations/{restaurantId}/monthly-settings
        [HttpGet("{restaurantId}/monthly-settings")]
        [Authorize(Roles = "restaurantowner")]
        public async Task<IActionResult> GetMonthlySettings(int restaurantId, int year, int month) {
            if (month < 1 || month > 12)
                return BadRequest("月份必須介於 1 到 12");

            var startDate = new DateTime(year, month, 1);
            var endDate = startDate.AddMonths(1).AddDays(-1);

            var rawSlots = await _context.AvailableDateTimeSlots
                .Where(s => s.RestaurantId == restaurantId && s.AvailableDate >= startDate && s.AvailableDate <= endDate)
                .ToListAsync(); // 先查出所有資料

            var groupedSettings = rawSlots
            .GroupBy(s => s.AvailableDate.Date)
            .ToDictionary(
                g => g.Key.ToString("yyyy-MM-dd"),
                g => g.ToDictionary(
                    x => x.AvailableTime.ToString(@"HH\:mm"),
                    x => new {
                        status = x.IsActive == 0 ? "closed" : "open",
                        availableSeats = x.MaxGuests
                    }
                )
            );

            return Ok(groupedSettings);
        }

        // 修改餐廳單天預約
        // POST: api/restaurant/reservations/{restaurantId}/daily-settings/{date}
        [HttpPost("{restaurantId}/daily-settings/{date}")]
        [Authorize(Roles = "restaurantowner")]
        public async Task<IActionResult> SaveDailySettings(int restaurantId, DateTime date, [FromBody] Dictionary<string, TimeSlotDetailDto> timeSlots) {
            var memberId = GetMemberIdFromToken();
            if (!memberId.HasValue)
                return Unauthorized("Invalid Member ID.");

            var isOwner = await _context.RestaurantStaff
                .AnyAsync(rs => rs.MemberId == memberId && rs.RestaurantId == restaurantId && rs.StaffRoleId == 1);

            if (!isOwner)
                return Forbid("您無權設定此餐廳的預約時段");

            var ownerName = await _context.Members
                .Where(r => r.MemberId == memberId)
                .Select(r => r.Nickname)
                .FirstOrDefaultAsync();

            var now = DateTime.UtcNow;

            // 刪除該天的所有時段
            var existingSlots = await _context.AvailableDateTimeSlots
                .Where(s => s.RestaurantId == restaurantId &&
                    s.AvailableDate.Year == date.Year &&
                    s.AvailableDate.Month == date.Month &&
                    s.AvailableDate.Day == date.Day)
                .ToListAsync();

            _context.AvailableDateTimeSlots.RemoveRange(existingSlots);

            var slots = new List<AvailableDateTimeSlot>();

            var availableDate = new DateTime(date.Year, date.Month, date.Day).AddHours(8);

            foreach (var entry in timeSlots) {
                if (!TimeOnly.TryParseExact(entry.Key, "HH:mm", CultureInfo.InvariantCulture, DateTimeStyles.None, out var timeOnly))
                    continue;

                slots.Add(new AvailableDateTimeSlot {
                    RestaurantId = restaurantId,
                    AvailableDate = availableDate,
                    AvailableTime = timeOnly,
                    MaxGuests = entry.Value.AvailableSeats,
                    IsActive = entry.Value.Status == "open" ? 1 : 0,
                    ReservePeriod = 60, // 預設為60分鐘
                    CreatedDate = now,
                    UpdatedDate = now,
                    LastModifiedBy = ownerName
                });
            }

            _context.AvailableDateTimeSlots.AddRange(slots);
            await _context.SaveChangesAsync();

            return Ok(new { message = $"已儲存 {slots.Count} 筆時段設定" });
        }



        // 讀取餐廳的"通用"可預約時間
        // GET: api/restaurant/reservations/{restaurantId}/timeslots
        [HttpGet("{restaurantId}/timeslots")]
        [Authorize(Roles = "restaurantowner")]
        public async Task<IActionResult> GetTimeSlot(int restaurantId) {
            // 1. 檢查餐廳是否存在（可選）
            var restaurantExists = await _context.Restaurants
                .AnyAsync(r => r.RestaurantId == restaurantId);

            if (!restaurantExists) {
                return NotFound($"餐廳 ID {restaurantId} 不存在");
            }

            // 2. 查詢通用時段
            var timeSlots = await _context.TimeSlots
                .Where(t => t.RestaurantId == restaurantId)
                .OrderBy(t => t.StartTime)
                .ToListAsync();

            // 台北時區
            var taipeiZone = TimeZoneInfo.FindSystemTimeZoneById("Taipei Standard Time");

            // 3. 映射為 DTO
            var result = timeSlots.Select(t => new SelectedTimeDto {
                TimeSlotId = t.Id,
                StartTime = TimeZoneInfo.ConvertTimeFromUtc(t.StartTime, taipeiZone).ToString("HH:mm"),
                Seats = t.AvailableSeats
            });

            // 4. 回傳結果
            return Ok(result);
        }


        // 新增餐廳的"通用"可預約時間
        // POST: api/restaurant/reservations/{restaurantId}/timeslots
        [HttpPost("{restaurantId}/timeslots")]
        [Authorize(Roles = "restaurantowner")]
        public async Task<IActionResult> CreateTimeSlot(int restaurantId, [FromBody] CreateTimeSlotDto dto) {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var memberId = GetMemberIdFromToken();
            if (!memberId.HasValue)
                return Unauthorized("Invalid Member ID.");

            // 確認該餐廳是此使用者管理的
            var isOwner = await _context.RestaurantStaff
                .AnyAsync(rs => rs.MemberId == memberId && rs.RestaurantId == restaurantId && rs.StaffRoleId == 1);

            if (!isOwner)
                return Forbid("您無權新增此餐廳的預約時段");

            // 台北時區
            var taipeiZone = TimeZoneInfo.FindSystemTimeZoneById("Taipei Standard Time");

            // 把 TimeOnly 轉成 UTC DateTime（固定日期 + 台北時間 → UTC）
            var localDateTime = new DateTime(2000, 1, 1).Add(dto.StartTime.ToTimeSpan());
            var utcDateTime = TimeZoneInfo.ConvertTimeToUtc(localDateTime, taipeiZone);

            // 檢查是否已有相同TimeSlot
            var isDuplicate = await _context.TimeSlots
                .AnyAsync(ts => ts.RestaurantId == restaurantId
                    && ts.StartTime == utcDateTime
                    && ts.AvailableSeats == dto.AvailableSeats);

            if (isDuplicate)
                return Conflict("已有相同時間與席數的預約時段，請調整後再試");

            var timeSlot = new TimeSlot {
                RestaurantId = restaurantId,
                StartTime = new DateTime(2000, 1, 1).Add(dto.StartTime.ToTimeSpan()), // 固定日期
                AvailableSeats = dto.AvailableSeats,
                BookedSeats = 0,
                IsActive = true
            };

            try {
                _context.TimeSlots.Add(timeSlot);
                await _context.SaveChangesAsync();
                return Ok(new { message = "預約時段新增成功", timeSlotId = timeSlot.Id });
            } catch (DbUpdateException ex) {
                _logger.LogError(ex, "新增預約時段失敗");
                return StatusCode(500, "新增失敗，請稍後再試");
            }
        }

        // 刪除餐廳的"通用"可預約時間
        // DELETE: api/restaurant/reservations/{restaurantId}/timeslots/{timeSlotId}
        [HttpDelete("{restaurantId}/timeslots/{timeSlotId}")]
        public async Task<IActionResult> DeleteTimeSlotByTimeAndCapacity(int restaurantId, int timeSlotId) {
            var memberId = GetMemberIdFromToken();
            if (!memberId.HasValue)
                return Unauthorized("Invalid Member ID.");

            var isOwner = await _context.RestaurantStaff
                .AnyAsync(rs => rs.MemberId == memberId && rs.RestaurantId == restaurantId && rs.StaffRoleId == 1);

            if (!isOwner)
                return Forbid("您無權刪除此餐廳的預約時段");

            var timeSlot = await _context.TimeSlots
                .FirstOrDefaultAsync(ts => ts.RestaurantId == restaurantId && ts.Id == timeSlotId);

            if (timeSlot == null)
                return NotFound("找不到符合條件的預約時段");

            _context.TimeSlots.Remove(timeSlot);
            await _context.SaveChangesAsync();

            return Ok(new { message = "預約時段已成功刪除" });
        }

        // 查詢餐廳該月預約筆數
        // GET: api/restaurant/reservations/{restaurantId}/monthly-reservations
        [HttpGet("{restaurantId}/monthly-reservations")]
        [Authorize(Roles = "restaurantowner")]
        public async Task<IActionResult> GetMonthlyReservationCount(int restaurantId, int year, int month) {
            if (month < 1 || month > 12)
                return BadRequest("月份必須介於 1 到 12");

            var memberId = GetMemberIdFromToken();
            if (!memberId.HasValue)
                return Unauthorized("Invalid Member ID.");

            var isOwner = await _context.RestaurantStaff
                .AnyAsync(rs => rs.MemberId == memberId && rs.RestaurantId == restaurantId && rs.StaffRoleId == 1);

            if (!isOwner)
                return Forbid("您無權查詢此餐廳的預約資料");

            var startDate = new DateOnly(year, month, 1);
            var endDate = startDate.AddMonths(1).AddDays(-1);

            var count = await _context.Reservations
                .Where(r => r.RestaurantId == restaurantId &&
                            r.ReserveDate >= startDate &&
                            r.ReserveDate <= endDate)
                .CountAsync();

            return Ok(new {
                restaurantId,
                year,
                month,
                reservationCount = count
            });
        }
    }
}
