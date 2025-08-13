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
using ReservationModel = EatMapBackend.Models.Reservation;

namespace EatMapBackend.Controllers.Admin
{
    [Route("api/admin/reservations")]
    [ApiController]
    [Authorize(Roles = "admin")]
    public class AdminReservationController : ControllerBase
    {
        private readonly EatMapV2Context _context;

        public AdminReservationController(EatMapV2Context context)
        {
            _context = context;
        }

        /// <summary>
        /// 測試當前用戶的角色和權限
        /// </summary>
        [HttpGet("test-auth")]
        public ActionResult TestAuth()
        {
            var userClaims = User.Claims.Select(c => new { c.Type, c.Value }).ToList();
            var userRoles = User.Claims.Where(c => c.Type == ClaimTypes.Role || c.Type == "role").Select(c => c.Value).ToList();
            var isInAdminRole = User.IsInRole("admin");
            var isInAdminRoleCapital = User.IsInRole("Admin");
            
            return Ok(new
            {
                IsAuthenticated = User.Identity.IsAuthenticated,
                UserName = User.Identity.Name,
                Claims = userClaims,
                Roles = userRoles,
                IsInAdminRole = isInAdminRole,
                IsInAdminRoleCapital = isInAdminRoleCapital,
                ClaimTypes_Role = ClaimTypes.Role
            });
        }

        /// <summary>
        /// 獲取系統中的所有預約（支援分頁和篩選）
        /// </summary>
        /// <param name="startDate">開始日期 (yyyy-MM-dd)</param>
        /// <param name="endDate">結束日期 (yyyy-MM-dd)</param>
        /// <param name="status">預約狀態 (可選)</param>
        /// <param name="restaurantId">餐廳ID (可選)</param>
        /// <param name="page">頁碼 (預設為1)</param>
        /// <param name="pageSize">每頁大小 (預設為20)</param>
        /// <returns>預約列表和分頁資訊</returns>
        [HttpGet]
        public async Task<ActionResult<IEnumerable<ReservationResponseDto>>> GetAllReservations(
            [FromQuery] DateTime? startDate = null,
            [FromQuery] DateTime? endDate = null,
            [FromQuery] ReservationStatus? status = null,
            [FromQuery] int? restaurantId = null,
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 20)
        {
            try
            {
                // 建立基本查詢 - 使用舊版表格以匹配前端寫入的資料
                var query = _context.Reservations
                    .Where(r => r.IsActive == 1) // 只查詢有效的預約
                    .AsQueryable();

                // 套用篩選條件 - 簡化查詢，避免複雜的日期時間比較
                if (startDate.HasValue)
                {
                    var startDateOnly = DateOnly.FromDateTime(startDate.Value);
                    query = query.Where(r => 
                        (r.ReservationDate.HasValue && r.ReservationDate.Value >= startDateOnly) ||
                        (!r.ReservationDate.HasValue && r.ReserveDate >= startDateOnly));
                }

                if (endDate.HasValue)
                {
                    var endDateOnly = DateOnly.FromDateTime(endDate.Value);
                    query = query.Where(r => 
                        (r.ReservationDate.HasValue && r.ReservationDate.Value <= endDateOnly) ||
                        (!r.ReservationDate.HasValue && r.ReserveDate <= endDateOnly));
                }

                if (status.HasValue)
                    query = query.Where(r => r.ReserveStatus == (int)status.Value);

                if (restaurantId.HasValue)
                    query = query.Where(r => r.RestaurantId == restaurantId.Value);

                // 計算總數
                var totalCount = await query.CountAsync();

                // 套用分頁
                var reservations = await query
                    .OrderByDescending(r => r.CreatedDate)
                    .Skip((page - 1) * pageSize)
                    .Take(pageSize)
                    .AsNoTracking()
                    .ToListAsync();

                // 需要手動載入關聯資料
                var memberIds = reservations.Select(r => r.MemberId).Distinct().ToList();
                var restaurantIds = reservations.Select(r => r.RestaurantId).Distinct().ToList();
                
                var members = await _context.Members
                    .Where(m => memberIds.Contains(m.MemberId))
                    .ToDictionaryAsync(m => m.MemberId, m => m);
                    
                var restaurants = await _context.Restaurants
                    .Where(r => restaurantIds.Contains(r.RestaurantId))
                    .ToDictionaryAsync(r => r.RestaurantId, r => r);

                // 轉換為回應格式 - 使用舊版欄位
                var result = new
                {
                    reservations = reservations.Select(r => new
                    {
                        Id = r.ReservationId, // 使用舊版主鍵
                        r.MemberId,
                        MemberName = members.ContainsKey(r.MemberId) ? members[r.MemberId].Nickname : null,
                        MemberPhone = members.ContainsKey(r.MemberId) ? members[r.MemberId].Phone : r.Phone,
                        r.RestaurantId,
                        RestaurantName = restaurants.ContainsKey(r.RestaurantId) ? restaurants[r.RestaurantId].Name : null,
                        RestaurantAddress = restaurants.ContainsKey(r.RestaurantId) ? restaurants[r.RestaurantId].Address : null,
                        // 優先使用新欄位，如果沒有則使用舊欄位
                        ReservationTime = r.ReservationDate.HasValue && r.ReservationTime.HasValue 
                            ? r.ReservationDate.Value.ToDateTime(r.ReservationTime.Value)
                            : r.ReserveDate.ToDateTime(r.ReserveTime),
                        PartySize = r.ReserveNumber, // 使用舊版欄位名稱
                        Status = r.ReserveStatus, // 使用舊版狀態欄位
                        SpecialRequests = r.ReserveNote, // 使用舊版欄位名稱
                        CreatedAt = r.CreatedDate, // 使用舊版欄位名稱
                        UpdatedAt = r.UpdatedDate, // 使用舊版欄位名稱
                        r.CancelReason,
                        CancelledAt = r.CancelDate, // 使用舊版欄位名稱
                        HasPayment = r.AdvancePay && r.PaymentStatus == 2, // 使用舊版付款欄位
                        PaymentAmount = r.AdvancePay && r.PaymentStatus == 2 ? "已付款" : "未付款"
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
        public async Task<ActionResult<ReservationResponseDto>> GetReservationById(int id)
        {
            try
            {
                // 獲取預約詳情 - 使用舊版表格以匹配前端寫入的資料
                var reservation = await _context.Reservations
                    .Where(r => r.ReservationId == id && r.IsActive == 1)
                    .AsNoTracking()
                    .FirstOrDefaultAsync();

                if (reservation == null)
                {
                    return NotFound(new { message = "找不到指定的預約" });
                }

                // 手動載入關聯資料
                var member = await _context.Members
                    .Include(m => m.MemberLogins)
                    .FirstOrDefaultAsync(m => m.MemberId == reservation.MemberId);

                var restaurant = await _context.Restaurants
                    .FirstOrDefaultAsync(r => r.RestaurantId == reservation.RestaurantId);

                // 返回預約詳情 - 使用舊版欄位
                return Ok(new
                {
                    Id = reservation.ReservationId, // 使用舊版主鍵
                    reservation.MemberId,
                    MemberName = member?.Nickname,
                    MemberPhone = member?.Phone ?? reservation.Phone,
                    MemberEmail = member?.MemberLogins?.FirstOrDefault()?.ProviderKey,
                    reservation.RestaurantId,
                    RestaurantName = restaurant?.Name,
                    RestaurantAddress = restaurant?.Address,
                    RestaurantPhone = restaurant?.Phone,
                    // 優先使用新欄位，如果沒有則使用舊欄位
                    ReservationTime = reservation.ReservationDate.HasValue && reservation.ReservationTime.HasValue 
                        ? reservation.ReservationDate.Value.ToDateTime(reservation.ReservationTime.Value)
                        : reservation.ReserveDate.ToDateTime(reservation.ReserveTime),
                    PartySize = reservation.ReserveNumber, // 使用舊版欄位名稱
                    Status = reservation.ReserveStatus, // 使用舊版狀態欄位
                    SpecialRequests = reservation.ReserveNote, // 使用舊版欄位名稱
                    CreatedAt = reservation.CreatedDate, // 使用舊版欄位名稱
                    UpdatedAt = reservation.UpdatedDate, // 使用舊版欄位名稱
                    reservation.CancelReason,
                    CancelledAt = reservation.CancelDate, // 使用舊版欄位名稱
                    // 簡化付款資訊（因為舊版表格沒有完整的付款關聯）
                    Payments = reservation.AdvancePay ? new[]
                    {
                        new
                        {
                            Id = reservation.AdvancePaymentId ?? 0,
                            TransactionId = reservation.PaymentOrderNo ?? "",
                            Amount = 0, // 舊版表格沒有金額欄位
                            Status = reservation.PaymentStatus ?? 0,
                            Type = "Deposit",
                            CreatedAt = reservation.PaymentDate ?? reservation.CreatedDate,
                            UpdatedAt = reservation.PaymentDate ?? reservation.UpdatedDate,
                            ECPayResponse = reservation.PaymentResponse ?? ""
                        }
                    } : new object[0],
                    // 舊版表格沒有通知關聯
                    Notifications = new object[0]
                });
            }
            catch (Exception ex)
            {
                // 記錄錯誤
                return StatusCode(500, new { message = "獲取預約詳情時發生錯誤", details = ex.Message });
            }
        }

        /// <summary>
        /// 獲取系統預約統計資訊
        /// </summary>
        /// <param name="startDate">開始日期 (yyyy-MM-dd)</param>
        /// <param name="endDate">結束日期 (yyyy-MM-dd)</param>
        /// <returns>預約統計資訊</returns>
        [HttpGet("stats")]
        public async Task<ActionResult> GetReservationStats(
            [FromQuery] DateTime? startDate = null,
            [FromQuery] DateTime? endDate = null)
        {
            try
            {
                // 設定默認日期範圍（如果未提供）
                var effectiveStartDate = startDate ?? DateTime.Now.AddDays(-30);
                var effectiveEndDate = endDate ?? DateTime.Now.AddDays(30);

                // 獲取所有有效預約，然後在記憶體中篩選日期範圍
                var allReservations = await _context.Reservations
                    .Where(r => r.IsActive == 1)
                    .AsNoTracking()
                    .ToListAsync();

                // 在記憶體中篩選日期範圍，避免複雜的資料庫查詢
                var reservations = allReservations.Where(r =>
                {
                    DateTime reservationDateTime;
                    if (r.ReservationDate.HasValue && r.ReservationTime.HasValue)
                    {
                        reservationDateTime = r.ReservationDate.Value.ToDateTime(r.ReservationTime.Value);
                    }
                    else
                    {
                        reservationDateTime = r.ReserveDate.ToDateTime(r.ReserveTime);
                    }
                    
                    return reservationDateTime >= effectiveStartDate && reservationDateTime <= effectiveEndDate;
                }).ToList();

                // 手動載入關聯資料
                var restaurantIds = reservations.Select(r => r.RestaurantId).Distinct().ToList();
                var restaurants = await _context.Restaurants
                    .Where(r => restaurantIds.Contains(r.RestaurantId))
                    .ToDictionaryAsync(r => r.RestaurantId, r => r);

                // 計算統計資訊 - 使用舊版欄位
                var totalReservations = reservations.Count;
                var confirmedReservations = reservations.Count(r => r.ReserveStatus == 2); // 已確認
                var pendingReservations = reservations.Count(r => r.ReserveStatus == 1); // 待確認
                var cancelledReservations = reservations.Count(r => r.ReserveStatus == 3); // 已取消
                var totalPartySize = reservations.Sum(r => r.ReserveNumber); // 使用舊版欄位
                var totalPayments = reservations.Where(r => r.AdvancePay && r.PaymentStatus == 2).Count(); // 簡化付款統計

                // 按餐廳分組統計
                var restaurantStats = reservations
                    .GroupBy(r => new { r.RestaurantId, RestaurantName = restaurants.ContainsKey(r.RestaurantId) ? restaurants[r.RestaurantId].Name : "未知餐廳" })
                    .Select(g => new
                    {
                        g.Key.RestaurantId,
                        g.Key.RestaurantName,
                        TotalReservations = g.Count(),
                        ConfirmedReservations = g.Count(r => r.ReserveStatus == 2),
                        PendingReservations = g.Count(r => r.ReserveStatus == 1),
                        CancelledReservations = g.Count(r => r.ReserveStatus == 3),
                        TotalPartySize = g.Sum(r => r.ReserveNumber),
                        TotalPayments = g.Count(r => r.AdvancePay && r.PaymentStatus == 2)
                    })
                    .OrderByDescending(s => s.TotalReservations)
                    .ToList();

                // 按日期分組統計 - 在記憶體中處理，避免資料庫查詢問題
                var dailyStats = reservations
                    .Select(r => new
                    {
                        Reservation = r,
                        Date = (r.ReservationDate.HasValue && r.ReservationTime.HasValue 
                            ? r.ReservationDate.Value.ToDateTime(r.ReservationTime.Value)
                            : r.ReserveDate.ToDateTime(r.ReserveTime)).Date
                    })
                    .GroupBy(x => x.Date)
                    .Select(g => new
                    {
                        Date = g.Key.ToString("yyyy-MM-dd"),
                        TotalReservations = g.Count(),
                        ConfirmedReservations = g.Count(x => x.Reservation.ReserveStatus == 2),
                        PendingReservations = g.Count(x => x.Reservation.ReserveStatus == 1),
                        CancelledReservations = g.Count(x => x.Reservation.ReserveStatus == 3),
                        TotalPartySize = g.Sum(x => x.Reservation.ReserveNumber)
                    })
                    .OrderBy(s => s.Date)
                    .ToList();

                return Ok(new
                {
                    DateRange = new
                    {
                        StartDate = effectiveStartDate.ToString("yyyy-MM-dd"),
                        EndDate = effectiveEndDate.ToString("yyyy-MM-dd")
                    },
                    Summary = new
                    {
                        TotalReservations = totalReservations,
                        ConfirmedReservations = confirmedReservations,
                        PendingReservations = pendingReservations,
                        CancelledReservations = cancelledReservations,
                        TotalPartySize = totalPartySize,
                        TotalPayments = totalPayments
                    },
                    RestaurantStats = restaurantStats,
                    DailyStats = dailyStats
                });
            }
            catch (Exception ex)
            {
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
            [FromBody] UpdateReservationStatusDto updateDto)
        {
            try
            {
                // 獲取預約詳情 - 使用舊版表格以匹配前端寫入的資料
                var reservation = await _context.Reservations
                    .Where(r => r.ReservationId == id && r.IsActive == 1)
                    .FirstOrDefaultAsync();

                if (reservation == null)
                {
                    return NotFound(new { message = "找不到指定的預約" });
                }

                // 更新預約狀態 - 使用舊版欄位
                reservation.ReserveStatus = (int)updateDto.Status;
                reservation.UpdatedDate = DateTime.UtcNow;

                if (updateDto.Status == ReservationStatus.Cancelled)
                {
                    reservation.CancelReason = updateDto.CancelReason;
                    reservation.CancelDate = DateTime.UtcNow;
                }

                await _context.SaveChangesAsync();

                // 返回更新結果 - 使用舊版欄位
                return Ok(new
                {
                    success = true,
                    message = $"預約狀態已更新為 {GetStatusText((int)updateDto.Status)}",
                    reservation = new
                    {
                        Id = reservation.ReservationId, // 使用舊版主鍵
                        Status = reservation.ReserveStatus, // 使用舊版狀態欄位
                        UpdatedAt = reservation.UpdatedDate, // 使用舊版欄位名稱
                        reservation.CancelReason,
                        CancelledAt = reservation.CancelDate // 使用舊版欄位名稱
                    }
                });
            }
            catch (Exception ex)
            {
                // 記錄錯誤
                return StatusCode(500, new { message = "更新預約狀態時發生錯誤", details = ex.Message });
            }
        }

        /// <summary>
        /// 取得狀態文字
        /// </summary>
        private static string GetStatusText(int status)
        {
            return status switch
            {
                1 => "待確認",
                2 => "已確認",
                3 => "已取消",
                4 => "已完成",
                _ => "未知狀態"
            };
        }
    }
}