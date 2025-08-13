using EatMapBackend.Dtos.Reservation;
using EatMapBackend.Models;
using EatMapBackend.Services;
using EatMapBackend.Controllers.Base;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using ReservationModel = EatMapBackend.Models.Reservation;

namespace EatMapBackend.Controllers.Old
{
    // [Route("api/member/reservations")]
    // [ApiController]
    [Authorize(Roles = "Member")]
    [Obsolete("This controller is obsolete. Use UnifiedReservationController instead.")]
    public class MemberReservationController : BaseApiController
    {
        private readonly ReservationValidationService _validationService;

        public MemberReservationController(EatMapV2Context context, ILogger<MemberReservationController> logger, ReservationValidationService validationService)
            : base(context, logger)
        {
            _validationService = validationService;
        }

        /// <summary>
        /// 獲取特定餐廳和日期的可用時間槽
        /// </summary>
        /// <param name="restaurantId">餐廳ID</param>
        /// <param name="date">查詢日期 (yyyy-MM-dd)</param>
        /// <returns>可用時間槽列表</returns>
        [HttpGet("timeslots/{restaurantId}")]
        public async Task<IActionResult> GetAvailableTimeSlots(
            int restaurantId,
            [FromQuery] DateTime date)
        {
            _logger.LogInformation("查詢時間槽，餐廳ID: {RestaurantId}, 日期: {Date}", restaurantId, date.ToString("yyyy-MM-dd"));

            try
            {
                // 驗證日期不能是過去的日期
                if (date.Date < DateTime.Now.Date)
                {
                    _logger.LogWarning("嘗試查詢過去日期的時間槽，餐廳ID: {RestaurantId}, 日期: {Date}", restaurantId, date.ToString("yyyy-MM-dd"));
                    return ErrorResponse("無法查詢過去日期的時間槽");
                }

                // 驗證餐廳是否存在
                var restaurant = await _context.Restaurants.FindAsync(restaurantId);
                if (restaurant == null)
                {
                    _logger.LogWarning("找不到指定的餐廳，餐廳ID: {RestaurantId}", restaurantId);
                    return ErrorResponse("找不到指定的餐廳", statusCode: 404);
                }

                // 獲取可用時間槽
                var timeSlots = await _context.GetAvailableTimeSlotsAsync(restaurantId, date);
                
                // 轉換為 DTO
                var timeSlotsDto = timeSlots.Select(ts => {
                    var availableSeats = ts.AvailableSeats - ts.BookedSeats;
                    var isAvailable = availableSeats > 0;
                    var endTime = ts.StartTime.AddMinutes(ts.ReservePeriod);
                    
                    return new TimeSlotDto
                    {
                        StartTime = ts.StartTime,
                        EndTime = endTime,
                        AvailableSeats = availableSeats,
                        MaxGuests = ts.MaxGuests,
                        BookedSeats = ts.BookedSeats,
                        IsAvailable = isAvailable,
                        ReservePeriod = ts.ReservePeriod,
                        TimeSlotText = $"{ts.StartTime:HH:mm}-{endTime:HH:mm}",
                        AvailabilityStatus = isAvailable ? 
                            $"可預約 ({availableSeats} 個座位)" : 
                            "已滿座"
                    };
                }).ToList();

                _logger.LogInformation("時間槽查詢成功，餐廳ID: {RestaurantId}, 找到 {Count} 個時間槽", restaurantId, timeSlotsDto.Count);

                var responseData = new
                {
                    TimeSlots = timeSlotsDto,
                    Metadata = new
                    {
                        RestaurantId = restaurantId,
                        RestaurantName = restaurant.Name,
                        QueryDate = date.ToString("yyyy-MM-dd"),
                        TotalSlots = timeSlotsDto.Count,
                        AvailableSlots = timeSlotsDto.Count(ts => ts.IsAvailable)
                    }
                };

                var message = timeSlotsDto.Any() ? 
                    $"查詢成功，找到 {timeSlotsDto.Count} 個可用時間槽" : 
                    "所選日期沒有可用的時間槽";

                return SuccessResponse(message, responseData);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "獲取時間槽時發生錯誤，餐廳ID: {RestaurantId}, 日期: {Date}", restaurantId, date.ToString("yyyy-MM-dd"));
                return ErrorResponse("獲取時間槽時發生錯誤，請稍後再試", statusCode: 500);
            }
        }
    
    /// <summary>
        /// 建立新的預約
        /// </summary>
        /// <param name="reservationDto">預約資訊</param>
        /// <returns>建立的預約</returns>
        [HttpPost]
        public async Task<IActionResult> CreateReservation([FromBody] CreateReservationDto reservationDto)
        {
            _logger.LogInformation("開始建立預約，餐廳ID: {RestaurantId}, 日期: {Date}, 時間: {Time}, 人數: {PartySize}", 
                reservationDto.RestaurantId, reservationDto.ReservationDate, reservationDto.ReservationTimeString, reservationDto.PartySize);

            try
            {
                // 1. 從 token 獲取會員 ID
                var memberId = GetMemberIdFromClaims();
                if (memberId == null)
                {
                    _logger.LogWarning("無效的用戶令牌，無法獲取會員ID");
                    return ErrorResponse("無效的用戶令牌", statusCode: 401);
                }

                // 2. 驗證日期時間格式
                var dateTimeValidation = _validationService.ValidateReservationDateTime(
                    reservationDto.ReservationDate, 
                    reservationDto.ReservationTimeString);
                
                if (!dateTimeValidation.IsValid)
                {
                    _logger.LogWarning("日期時間格式驗證失敗，會員ID: {MemberId}, 錯誤: {Errors}", 
                        memberId, string.Join(", ", dateTimeValidation.Errors));
                    return ErrorResponse(dateTimeValidation.GetErrorMessage());
                }

                // 3. 驗證人數
                var partySizeValidation = _validationService.ValidatePartySize(reservationDto.PartySize);
                if (!partySizeValidation.IsValid)
                {
                    _logger.LogWarning("人數驗證失敗，會員ID: {MemberId}, 人數: {PartySize}, 錯誤: {Errors}", 
                        memberId, reservationDto.PartySize, string.Join(", ", partySizeValidation.Errors));
                    return ErrorResponse(partySizeValidation.GetErrorMessage());
                }

                // 4. 驗證聯絡電話（如果提供）
                if (!string.IsNullOrWhiteSpace(reservationDto.ContactPhone))
                {
                    var phoneValidation = _validationService.ValidateContactPhone(reservationDto.ContactPhone);
                    if (!phoneValidation.IsValid)
                    {
                        _logger.LogWarning("電話格式驗證失敗，會員ID: {MemberId}, 電話: {Phone}, 錯誤: {Errors}", 
                            memberId, reservationDto.ContactPhone, string.Join(", ", phoneValidation.Errors));
                        return ErrorResponse(phoneValidation.GetErrorMessage());
                    }
                }

                // 5. 驗證餐廳是否存在
                var restaurant = await _context.Restaurants.FindAsync(reservationDto.RestaurantId);
                if (restaurant == null)
                {
                    _logger.LogWarning("找不到指定的餐廳，餐廳ID: {RestaurantId}", reservationDto.RestaurantId);
                    return ErrorResponse("找不到指定的餐廳", statusCode: 404);
                }

                // 6. 建立預約記錄
                var reservation = new ReservationModel
                {
                    MemberId = memberId.Value,
                    RestaurantId = reservationDto.RestaurantId,
                    // 設定新的日期時間欄位
                    ReservationDate = dateTimeValidation.ParsedDate,
                    ReservationTime = dateTimeValidation.ParsedTime,
                    // 同時設定舊的欄位以維持兼容性
                    ReserveDate = dateTimeValidation.ParsedDate!.Value,
                    ReserveTime = dateTimeValidation.ParsedTime!.Value,
                    ReserveNumber = reservationDto.PartySize,
                    ReserveNote = reservationDto.SpecialRequests ?? string.Empty,
                    Phone = reservationDto.ContactPhone ?? string.Empty,
                    ReserveStatus = 1, // 待確認狀態
                    IsActive = 1,
                    CreatedDate = DateTime.UtcNow,
                    UpdatedDate = DateTime.UtcNow,
                    IsConfirmed = false,
                    AdvancePay = false
                };

                _context.Reservations.Add(reservation);
                await _context.SaveChangesAsync();

                _logger.LogInformation("預約建立成功，預約ID: {ReservationId}, 會員ID: {MemberId}, 餐廳ID: {RestaurantId}", 
                    reservation.ReservationId, memberId, reservationDto.RestaurantId);

                // 7. 記錄會員操作日誌
                await LogMemberAction(memberId, "CreateReservation", 
                    $"建立預約成功 - 餐廳: {restaurant.Name}, 日期: {dateTimeValidation.ParsedDate:yyyy-MM-dd}, 時間: {dateTimeValidation.ParsedTime:HH:mm}, 人數: {reservationDto.PartySize}",
                    "Reservation", reservation.ReservationId);

                // 8. 準備回應資料
                var responseData = new
                {
                    ReservationId = reservation.ReservationId,
                    RestaurantId = reservation.RestaurantId,
                    RestaurantName = restaurant.Name,
                    ReservationDate = reservation.ReservationDate?.ToString("yyyy-MM-dd"),
                    ReservationTime = reservation.ReservationTime?.ToString("HH:mm"),
                    PartySize = reservation.ReserveNumber,
                    SpecialRequests = reservation.ReserveNote,
                    ContactPhone = reservation.Phone,
                    Status = "待確認",
                    CreatedDate = reservation.CreatedDate,
                    // 預覽通知訊息
                    NotificationPreview = $"您已成功預約 {restaurant.Name} 於 {reservation.ReservationDate:yyyy-MM-dd} {reservation.ReservationTime:HH:mm} 的座位，人數：{reservation.ReserveNumber}人。"
                };

                return SuccessResponse("預約建立成功", responseData);
            }
            catch (DbUpdateException ex)
            {
                _logger.LogError(ex, "資料庫更新錯誤，建立預約失敗，會員ID: {MemberId}", GetMemberIdFromClaims());
                return ErrorResponse("建立預約時發生資料庫錯誤，請稍後再試", statusCode: 500);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "建立預約時發生未預期錯誤，會員ID: {MemberId}", GetMemberIdFromClaims());
                return ErrorResponse("建立預約時發生錯誤，請稍後再試", statusCode: 500);
            }
        }        
/// <summary>
        /// 獲取預約詳情
        /// </summary>
        /// <param name="id">預約ID</param>
        /// <returns>預約詳情</returns>
        [HttpGet("{id}")]
        public async Task<IActionResult> GetReservationById(int id)
        {
            _logger.LogInformation("查詢預約詳情，預約ID: {ReservationId}", id);

            try
            {
                // 1. 從 token 獲取會員 ID
                var memberId = GetMemberIdFromClaims();
                if (memberId == null)
                {
                    _logger.LogWarning("無效的用戶令牌，無法獲取會員ID");
                    return ErrorResponse("無效的用戶令牌", statusCode: 401);
                }

                // 2. 獲取預約詳情並檢查權限
                var reservation = await _context.Reservations
                    .FirstOrDefaultAsync(r => r.ReservationId == id && r.MemberId == memberId);

                if (reservation == null)
                {
                    _logger.LogWarning("找不到指定的預約或無權限存取，預約ID: {ReservationId}, 會員ID: {MemberId}", id, memberId);
                    return ErrorResponse("找不到指定的預約", statusCode: 404);
                }

                // 3. 獲取餐廳資訊
                var restaurant = await _context.Restaurants.FindAsync(reservation.RestaurantId);

                _logger.LogInformation("預約詳情查詢成功，預約ID: {ReservationId}, 會員ID: {MemberId}", id, memberId);

                // 4. 準備回應資料
                var responseData = new
                {
                    ReservationId = reservation.ReservationId,
                    RestaurantId = reservation.RestaurantId,
                    RestaurantName = restaurant?.Name,
                    // 優先使用新欄位，如果沒有則使用舊欄位
                    ReservationDate = reservation.ReservationDate?.ToString("yyyy-MM-dd") ?? reservation.ReserveDate.ToString("yyyy-MM-dd"),
                    ReservationTime = reservation.ReservationTime?.ToString("HH:mm") ?? reservation.ReserveTime.ToString("HH:mm"),
                    PartySize = reservation.ReserveNumber,
                    SpecialRequests = reservation.ReserveNote,
                    ContactPhone = reservation.Phone,
                    Status = GetReservationStatusText(reservation.ReserveStatus),
                    IsConfirmed = reservation.IsConfirmed,
                    ConfirmedDate = reservation.ConfirmedDate,
                    CancelReason = reservation.CancelReason,
                    CancelDate = reservation.CancelDate,
                    CreatedDate = reservation.CreatedDate,
                    UpdatedDate = reservation.UpdatedDate,
                    AdvancePay = reservation.AdvancePay,
                    PaymentStatus = GetPaymentStatusText(reservation.PaymentStatus)
                };

                return SuccessResponse("預約詳情查詢成功", responseData);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "獲取預約詳情時發生錯誤，預約ID: {ReservationId}", id);
                return ErrorResponse("獲取預約詳情時發生錯誤，請稍後再試", statusCode: 500);
            }
        }

        private static string GetReservationStatusText(int? status)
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

        private static string GetPaymentStatusText(int? status)
        {
            return status switch
            {
                1 => "待付款",
                2 => "已付款",
                3 => "付款失敗",
                4 => "已退款",
                _ => "無需付款"
            };
        }  
      /// <summary>
        /// 獲取會員的所有預約
        /// </summary>
        /// <param name="includeHistory">是否包含歷史預約</param>
        /// <returns>預約列表</returns>
        [HttpGet]
        public async Task<IActionResult> GetMyReservations([FromQuery] bool includeHistory = false)
        {
            _logger.LogInformation("查詢會員預約列表，包含歷史: {IncludeHistory}", includeHistory);

            try
            {
                // 1. 從 token 獲取會員 ID
                var memberId = GetMemberIdFromClaims();
                if (memberId == null)
                {
                    _logger.LogWarning("無效的用戶令牌，無法獲取會員ID");
                    return ErrorResponse("無效的用戶令牌", statusCode: 401);
                }

                // 2. 建立查詢
                var query = _context.Reservations
                    .Where(r => r.MemberId == memberId && r.IsActive == 1);

                // 3. 根據是否包含歷史記錄過濾
                if (!includeHistory)
                {
                    var today = DateOnly.FromDateTime(DateTime.Today);
                    query = query.Where(r => 
                        (r.ReservationDate.HasValue && r.ReservationDate >= today) ||
                        (!r.ReservationDate.HasValue && r.ReserveDate >= today));
                }

                var reservations = await query
                    .OrderByDescending(r => r.CreatedDate)
                    .ToListAsync();

                _logger.LogInformation("預約列表查詢成功，會員ID: {MemberId}, 找到 {Count} 筆預約", memberId, reservations.Count);

                // 4. 獲取餐廳資訊並轉換為回應格式
                var restaurantIds = reservations.Select(r => r.RestaurantId).Distinct().ToList();
                var restaurants = await _context.Restaurants
                    .Where(r => restaurantIds.Contains(r.RestaurantId))
                    .ToDictionaryAsync(r => r.RestaurantId, r => r.Name);

                var result = reservations.Select(r => new
                {
                    ReservationId = r.ReservationId,
                    RestaurantId = r.RestaurantId,
                    RestaurantName = restaurants.GetValueOrDefault(r.RestaurantId),
                    // 優先使用新欄位，如果沒有則使用舊欄位
                    ReservationDate = r.ReservationDate?.ToString("yyyy-MM-dd") ?? r.ReserveDate.ToString("yyyy-MM-dd"),
                    ReservationTime = r.ReservationTime?.ToString("HH:mm") ?? r.ReserveTime.ToString("HH:mm"),
                    PartySize = r.ReserveNumber,
                    Status = GetReservationStatusText(r.ReserveStatus),
                    IsConfirmed = r.IsConfirmed,
                    CreatedDate = r.CreatedDate,
                    AdvancePay = r.AdvancePay,
                    PaymentStatus = GetPaymentStatusText(r.PaymentStatus)
                }).ToList();

                return SuccessResponse($"查詢成功，找到 {result.Count} 筆預約", result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "獲取預約列表時發生錯誤");
                return ErrorResponse("獲取預約列表時發生錯誤，請稍後再試", statusCode: 500);
            }
        }        
      /// <summary>
        /// 取消預約
        /// </summary>
        /// <param name="id">預約ID</param>
        /// <param name="cancelDto">取消原因</param>
        /// <returns>取消結果</returns>
        [HttpDelete("{id}")]
        public async Task<IActionResult> CancelReservation(
            int id,
            [FromBody] CancelReservationDto? cancelDto)
        {
            _logger.LogInformation("開始取消預約，預約ID: {ReservationId}", id);

            try
            {
                // 1. 從 token 獲取會員 ID
                var memberId = GetMemberIdFromClaims();
                if (memberId == null)
                {
                    _logger.LogWarning("無效的用戶令牌，無法獲取會員ID");
                    return ErrorResponse("無效的用戶令牌", statusCode: 401);
                }

                // 2. 獲取預約詳情並檢查權限
                var reservation = await _context.Reservations
                    .FirstOrDefaultAsync(r => r.ReservationId == id && r.MemberId == memberId);

                if (reservation == null)
                {
                    _logger.LogWarning("找不到指定的預約或無權限存取，預約ID: {ReservationId}, 會員ID: {MemberId}", id, memberId);
                    return ErrorResponse("找不到指定的預約", statusCode: 404);
                }

                // 3. 檢查預約是否已經取消
                if (reservation.ReserveStatus == 3) // 3 = 已取消
                {
                    _logger.LogWarning("預約已經取消，預約ID: {ReservationId}", id);
                    return ErrorResponse("此預約已經取消");
                }

                // 4. 檢查是否可以取消（例如：預約時間前2小時才能取消）
                var reservationDateTime = reservation.ReservationDate.HasValue && reservation.ReservationTime.HasValue
                    ? reservation.ReservationDate.Value.ToDateTime(reservation.ReservationTime.Value)
                    : reservation.ReserveDate.ToDateTime(reservation.ReserveTime);

                if (reservationDateTime <= DateTime.Now.AddHours(2))
                {
                    _logger.LogWarning("預約時間太近無法取消，預約ID: {ReservationId}, 預約時間: {ReservationDateTime}", id, reservationDateTime);
                    return ErrorResponse("預約時間前2小時內無法取消");
                }

                // 5. 檢查是否需要處理退款
                bool needRefund = false;
                if (reservation.AdvancePay && reservation.PaymentStatus == 2) // 2 = 已付款
                {
                    // 檢查取消時間是否超過預約時間前24小時
                    needRefund = reservationDateTime > DateTime.Now.AddHours(24);
                    _logger.LogInformation("預約有預付款，需要退款: {NeedRefund}, 預約ID: {ReservationId}", needRefund, id);
                }

                // 6. 更新預約狀態為已取消
                reservation.ReserveStatus = 3; // 已取消
                reservation.CancelReason = cancelDto?.Reason ?? "會員主動取消";
                reservation.CancelDate = DateTime.UtcNow;
                reservation.UpdatedDate = DateTime.UtcNow;

                await _context.SaveChangesAsync();

                _logger.LogInformation("預約取消成功，預約ID: {ReservationId}, 會員ID: {MemberId}", id, memberId);

                // 7. 獲取餐廳資訊
                var restaurant = await _context.Restaurants.FindAsync(reservation.RestaurantId);

                // 8. 記錄會員操作日誌
                await LogMemberAction(memberId, "CancelReservation", 
                    $"取消預約 - 餐廳: {restaurant?.Name}, 原預約時間: {reservationDateTime:yyyy-MM-dd HH:mm}, 取消原因: {reservation.CancelReason}",
                    "Reservation", id);

                // 9. 準備回應資料
                var responseData = new
                {
                    ReservationId = id,
                    CancelDate = reservation.CancelDate,
                    CancelReason = reservation.CancelReason,
                    NeedRefund = needRefund,
                    RefundMessage = needRefund ? "退款將在3-5個工作日內處理" : null,
                    NotificationPreview = $"您已取消 {restaurant?.Name} 於 {reservationDateTime:yyyy-MM-dd HH:mm} 的預約。" +
                                         (needRefund ? " 退款將在3-5個工作日內處理。" : "")
                };

                return SuccessResponse("預約已成功取消", responseData);
            }
            catch (DbUpdateException ex)
            {
                _logger.LogError(ex, "資料庫更新錯誤，取消預約失敗，預約ID: {ReservationId}", id);
                return ErrorResponse("取消預約時發生資料庫錯誤，請稍後再試", statusCode: 500);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "取消預約時發生未預期錯誤，預約ID: {ReservationId}", id);
                return ErrorResponse("取消預約時發生錯誤，請稍後再試", statusCode: 500);
            }
        }
    }
}