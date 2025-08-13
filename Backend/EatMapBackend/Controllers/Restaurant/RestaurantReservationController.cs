using EatMapBackend.Controllers.Reservation;
using EatMapBackend.Dtos.Reservation;
using EatMapBackend.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;

namespace EatMapBackend.Controllers.Restaurant
{
    [Route("api/restaurant/reservations")]
    [ApiController]
    [Authorize(Roles = "restaurantowner,restaurantstaff")]
    public class RestaurantReservationController : ControllerBase {
        private readonly EatMapV2Context _context;
        private readonly ILogger<ReservationManagementController> _logger;

        public RestaurantReservationController(EatMapV2Context context, ILogger<ReservationManagementController> logger) {
            _context = context;
            _logger = logger;
        }

        /// <summary>
        /// 獲取餐廳的預約列表
        /// </summary>
        /// <param name="startDate">開始日期 (yyyy-MM-dd)</param>
        /// <param name="endDate">結束日期 (yyyy-MM-dd)</param>
        /// <param name="status">預約狀態 (可選)</param>
        /// <param name="page">頁碼 (預設為1)</param>
        /// <param name="pageSize">每頁大小 (預設為20)</param>
        /// <returns>預約列表和分頁資訊</returns>
        [HttpGet]
        public async Task<ActionResult<IEnumerable<ReservationNew>>> GetRestaurantReservations(
            [FromQuery] string startDate = null,
            [FromQuery] string endDate = null,
            [FromQuery] ReservationStatus? status = null,
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 20) {
            // 1. 從 token 獲取餐廳管理者 ID
            var userIdClaim = User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier);
            if (userIdClaim == null || !int.TryParse(userIdClaim.Value, out var userId)) {
                return Unauthorized(new { message = "無效的用戶令牌" });
            }

            try {
                // 2. 解析日期參數
                DateTime? parsedStartDate = null;
                DateTime? parsedEndDate = null;

                if (!string.IsNullOrEmpty(startDate))
                {
                    if (!DateTime.TryParse(startDate, out var start))
                    {
                        return BadRequest(new { message = "開始日期格式無效，請使用 yyyy-MM-dd 格式" });
                    }
                    parsedStartDate = start;
                }

                if (!string.IsNullOrEmpty(endDate))
                {
                    if (!DateTime.TryParse(endDate, out var end))
                    {
                        return BadRequest(new { message = "結束日期格式無效，請使用 yyyy-MM-dd 格式" });
                    }
                    parsedEndDate = end;
                }

                // 3. 獲取管理者所屬的餐廳 ID
                var restaurantId = await _context.GetManagerRestaurantIdAsync(userId);
                if (restaurantId == null) {
                    return Forbid();
                }

                // 4. 獲取餐廳的預約列表
                var (reservations, totalCount) = await _context.GetRestaurantReservationsAsync(
                    restaurantId.Value,
                    parsedStartDate,
                    parsedEndDate,
                    status,
                    page,
                    pageSize);

                // 4. 轉換為回應格式
                var result = new {
                    reservations = reservations.Select(r => new {
                        r.Id,
                        r.MemberId,
                        MemberName = r.Member?.Nickname,
                        MemberPhone = r.Member?.Phone,
                        r.ReservationTime,
                        r.PartySize,
                        r.Status,
                        r.SpecialRequests,
                        r.CreatedAt,
                        r.UpdatedAt,
                        r.CancelReason,
                        r.CancelledAt,
                        HasPayment = r.Payments.Any(p => p.Status == PaymentStatus.Paid)
                    }).ToList(),
                    pagination = new {
                        totalCount,
                        pageSize,
                        currentPage = page,
                        totalPages = (int)Math.Ceiling(totalCount / (double)pageSize)
                    }
                };

                return Ok(result);
            } catch (Exception ex) {
                // 記錄錯誤
                return StatusCode(500, new { message = "獲取預約列表時發生錯誤", details = ex.Message });
            }
        }

        /// <summary>
        /// 獲取特定預約的詳細資訊
        /// </summary>
        /// <param name="id">預約ID</param>
        /// <returns>預約詳情</returns>
        [HttpGet("{id}")]
        public async Task<ActionResult<ReservationNew>> GetReservationById(int id) {
            // 1. 從 token 獲取餐廳管理者 ID
            var userIdClaim = User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier);
            if (userIdClaim == null || !int.TryParse(userIdClaim.Value, out var userId)) {
                return Unauthorized(new { message = "無效的用戶令牌" });
            }

            try {
                // 2. 獲取管理者所屬的餐廳 ID
                var restaurantId = await _context.GetManagerRestaurantIdAsync(userId);
                if (restaurantId == null) {
                    return Forbid();
                }

                // 3. 獲取預約詳情
                var reservation = await _context.GetReservationDetailsAsync(id);
                if (reservation == null) {
                    return NotFound(new { message = "找不到指定的預約" });
                }

                // 4. 檢查預約是否屬於該餐廳
                if (reservation.RestaurantId != restaurantId) {
                    return Forbid();
                }

                // 5. 返回預約詳情
                return Ok(new {
                    reservation.Id,
                    reservation.MemberId,
                    MemberName = reservation.Member?.Nickname,
                    MemberPhone = reservation.Member?.Phone,
                    reservation.ReservationTime,
                    reservation.PartySize,
                    reservation.Status,
                    reservation.SpecialRequests,
                    reservation.CreatedAt,
                    reservation.UpdatedAt,
                    reservation.CancelReason,
                    reservation.CancelledAt,
                    Payments = reservation.Payments.Select(p => new {
                        p.Id,
                        p.TransactionId,
                        p.Amount,
                        p.Status,
                        p.Type,
                        p.CreatedAt,
                        p.UpdatedAt
                    }).ToList(),
                    Notifications = reservation.Notifications?.Select(n => new {
                        n.Id,
                        n.Message,
                        n.Type,
                        n.Status,
                        n.CreatedAt,
                        n.SentAt
                    }).ToList()
                });
            } catch (Exception ex) {
                // 記錄錯誤
                return StatusCode(500, new { message = "獲取預約詳情時發生錯誤", details = ex.Message });
            }
        }

        /// <summary>
        /// 獲取餐廳特定日期的預約統計
        /// </summary>
        /// <param name="date">查詢日期 (yyyy-MM-dd)</param>
        /// <returns>預約統計資訊</returns>
        [HttpGet("stats/daily")]
        public async Task<ActionResult> GetDailyReservationStats([FromQuery] DateTime date) {
            // 1. 從 token 獲取餐廳管理者 ID
            var userIdClaim = User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier);
            if (userIdClaim == null || !int.TryParse(userIdClaim.Value, out var userId)) {
                return Unauthorized(new { message = "無效的用戶令牌" });
            }

            try {
                // 2. 獲取管理者所屬的餐廳 ID
                var restaurantId = await _context.GetManagerRestaurantIdAsync(userId);
                if (restaurantId == null) {
                    return Forbid();
                }

                // 3. 獲取指定日期的預約統計
                var stats = await _context.GetDailyReservationStatsAsync(restaurantId.Value, date);

                // 4. 返回統計資訊
                return Ok(stats);
            } catch (Exception ex) {
                // 記錄錯誤
                return StatusCode(500, new { message = "獲取預約統計時發生錯誤", details = ex.Message });
            }
        }

        /// <summary>
        /// 更新預約狀態
        /// </summary>
        /// <param name="id">預約ID</param>
        /// <param name="updateDto">更新資訊</param>
        /// <returns>更新結果</returns>
        [HttpPatch("{id}/status")]
        public async Task<ActionResult> UpdateReservationStatus(
            int id,
            [FromBody] UpdateReservationStatusDto updateDto) {
            // 1. 從 token 獲取餐廳管理者 ID
            var userIdClaim = User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier);
            if (userIdClaim == null || !int.TryParse(userIdClaim.Value, out var userId)) {
                return Unauthorized(new { message = "無效的用戶令牌" });
            }

            try {
                // 2. 獲取管理者所屬的餐廳 ID
                var restaurantId = await _context.GetManagerRestaurantIdAsync(userId);
                if (restaurantId == null) {
                    return Forbid();
                }

                // 3. 獲取預約詳情
                var reservation = await _context.GetReservationDetailsAsync(id);
                if (reservation == null) {
                    return NotFound(new { message = "找不到指定的預約" });
                }

                // 4. 檢查預約是否屬於該餐廳
                if (reservation.RestaurantId != restaurantId) {
                    return Forbid();
                }

                // 5. 更新預約狀態
                var updatedReservation = await _context.UpdateReservationStatusAsync(
                    id,
                    updateDto.Status,
                    updateDto.CancelReason);

                // 6. 返回更新結果
                return Ok(new {
                    success = true,
                    message = $"預約狀態已更新為 {updateDto.Status}",
                    reservation = new {
                        updatedReservation.Id,
                        updatedReservation.Status,
                        updatedReservation.UpdatedAt
                    }
                });
            } catch (Exception ex) {
                // 記錄錯誤
                return StatusCode(500, new { message = "更新預約狀態時發生錯誤", details = ex.Message });
            }
        }

        /// <summary>
        /// 取得餐廳的預約列表
        /// </summary>
        /// GET: api/restaurant/reservations/getReservations
        [HttpGet("getReservations")]
        public async Task<ActionResult> GetReservations(
            [FromQuery] DateOnly? startDate,
            [FromQuery] DateOnly? endDate,
            [FromQuery] string? status,
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 20) {

            _logger.LogInformation("收到查詢: startDate={Start}, page={Page}, pageSize={Size}", startDate, page, pageSize);

            // 取得使用者 ID
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
            if (userIdClaim == null || !int.TryParse(userIdClaim.Value, out var userId))
                return Unauthorized(new { message = "無效的使用者憑證" });

            // 取得餐廳 ID
            var restaurantId = await _context.GetManagerRestaurantIdAsync(userId);
            if (restaurantId == null)
                return Forbid();

            // 查詢預約資料
            var query = _context.Reservations
                // .Include(r => r.Payments) // 移除 Include 避免因模型不匹配導致的 SqlException
                .Where(r => r.RestaurantId == restaurantId);

            if (startDate.HasValue) 
                query = query.Where(r => r.ReservationDate >= startDate);

            if (endDate.HasValue)
                query = query.Where(r => r.ReservationDate <= endDate.Value);

            if (!string.IsNullOrEmpty(status)) 
                query = query.Where(r => r.ReserveStatus == ParseStatusText(status));
            

            var totalCount = await query.CountAsync();

            var reservations = await query
                .OrderByDescending(r => r.ReservationTime)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .AsNoTracking()
                .ToListAsync();

            var taipeiTimeZone = TimeZoneInfo.FindSystemTimeZoneById("Taipei Standard Time");

            var result = new {
                reservations = reservations.Select(r => new {
                    r.ReservationId,
                    r.ReservationDate,
                    r.ReservationTime,
                    r.ReserveNumber,
                    ReserveStatus = GetReservationStatusText(r.ReserveStatus),
                    r.ReserveNote,
                    CreatedDate = TimeZoneInfo.ConvertTimeFromUtc(r.CreatedDate, taipeiTimeZone),
                    UpdatedDate = TimeZoneInfo.ConvertTimeFromUtc(r.UpdatedDate, taipeiTimeZone),
                    CancelDate = r.CancelDate.HasValue
                        ? TimeZoneInfo.ConvertTimeFromUtc(r.CancelDate.Value, taipeiTimeZone)
                        : (DateTime?)null,
                    r.CancelReason,
                    Member = _context.Members
                        .Where(m => m.MemberId == r.MemberId)
                        .Select(m => new {
                            m.MemberId,
                            m.Nickname,
                            m.Phone
                        })
                        .FirstOrDefault(),
                    // 改為使用 Reservation 模型自帶的 PaymentStatus 欄位
                    HasPayment = GetPaymentStatusText(r.PaymentStatus)
                }),
                pagination = new {
                    totalCount,
                    pageSize,
                    currentPage = page,
                    totalPages = (int)Math.Ceiling(totalCount / (double)pageSize)
                }
            };

            return Ok(result);
        }

        private static string GetReservationStatusText(int? status) {
            return status switch {
                1 => "已確認",
                2 => "已完成",
                3 => "已取消",
                _ => "未知狀態"
            };
        }

        private static string GetPaymentStatusText(int? status) {
            return status switch {
                1 => "已付款",
                2 => "待付款",
                3 => "付款失敗",
                4 => "已退款",
                _ => "無需付款"
            };
        }

        private static int? ParseStatusText(string statusText) {
            return statusText switch {
                "已確認" => 1,
                "已完成" => 2,
                "已取消" => 3,
                _ => null
            };
        }
    }
}