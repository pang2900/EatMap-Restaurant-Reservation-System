using EatMapBackend.Dtos.Reservation;
using EatMapBackend.Models;
using EatMapBackend.Services;
using EatMapBackend.Controllers.Base;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Authorization;
using EatMapBackend.Dtos.Notification;
using ReservationModel = EatMapBackend.Models.Reservation;

namespace EatMapBackend.Controllers.Reservation
{
    [Route("api/reservations")]
    [ApiController]
    [AllowAnonymous]
    public class UnifiedReservationController : BaseApiController
    {
        private readonly ReservationValidationService _validationService;
        private readonly IConfiguration _configuration;
        private readonly INotificationService _notificationService;

        public UnifiedReservationController(
            EatMapV2Context context, 
            ILogger<UnifiedReservationController> logger, 
            ReservationValidationService validationService,
            IConfiguration configuration,
            INotificationService notificationService)
            : base(context, logger)
        {
            _validationService = validationService;
            _configuration = configuration;
            _notificationService = notificationService;
        }

        /// <summary>
        /// 獲取特定餐廳和日期的可用時間槽 - 無需登入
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
                if (date.Date < DateTime.Now.Date)
                {
                    _logger.LogWarning("嘗試查詢過去日期的時間槽，餐廳ID: {RestaurantId}, 日期: {Date}", restaurantId, date.ToString("yyyy-MM-dd"));
                    return ErrorResponse("無法查詢過去日期的時間槽");
                }

                var restaurant = await _context.Restaurants.FindAsync(restaurantId);
                if (restaurant == null)
                {
                    _logger.LogWarning("找不到指定的餐廳，餐廳ID: {RestaurantId}", restaurantId);
                    return ErrorResponse("找不到指定的餐廳", statusCode: 404);
                }

                var timeSlots = await _context.GetAvailableTimeSlotsAsync(restaurantId, date);
                
                var timeSlotsDto = timeSlots.Select(ts => {
                    var availableSeats = ts.AvailableSeats - ts.BookedSeats;
                    var isAvailable = availableSeats > 0;
                    var endTime = ts.StartTime.AddHours(8).AddMinutes(ts.ReservePeriod);
                    
                    return new TimeSlotDto
                    {
                        StartTime = ts.StartTime,
                        EndTime = endTime,
                        AvailableSeats = availableSeats,
                        MaxGuests = ts.MaxGuests,
                        BookedSeats = ts.BookedSeats,
                        IsAvailable = isAvailable,
                        ReservePeriod = ts.ReservePeriod,
                        TimeSlotText = $"{ts.StartTime.AddHours(8):HH:mm}-{endTime:HH:mm}",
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
        /// 統一預約API - 支援會員和非會員
        /// </summary>
        /// <param name="reservationDto">預約資訊</param>
        /// <returns>建立的預約</returns>
        [HttpPost]
        public async Task<IActionResult> CreateReservation([FromBody] UnifiedCreateReservationDto reservationDto)
        {
            _logger.LogInformation("開始建立預約，餐廳ID: {RestaurantId}, 日期: {Date}, 時間: {Time}, 人數: {PartySize}", 
                reservationDto.RestaurantId, reservationDto.ReservationDate, reservationDto.ReservationTime, reservationDto.PartySize);

            try
            {
                // 1. 驗證日期時間格式
                var dateTimeValidation = _validationService.ValidateReservationDateTime(
                    reservationDto.ReservationDate, 
                    reservationDto.ReservationTime);
                
                if (!dateTimeValidation.IsValid)
                {
                    _logger.LogWarning("日期時間格式驗證失敗，錯誤: {Errors}", 
                        string.Join(", ", dateTimeValidation.Errors));
                    return ErrorResponse(dateTimeValidation.GetErrorMessage());
                }

                // 2. 驗證人數
                var partySizeValidation = _validationService.ValidatePartySize(reservationDto.PartySize);
                if (!partySizeValidation.IsValid)
                {
                    _logger.LogWarning("人數驗證失敗，人數: {PartySize}, 錯誤: {Errors}", 
                        reservationDto.PartySize, string.Join(", ", partySizeValidation.Errors));
                    return ErrorResponse(partySizeValidation.GetErrorMessage());
                }

                // 3. 驗證餐廳是否存在
                var restaurant = await _context.Restaurants.FindAsync(reservationDto.RestaurantId);
                if (restaurant == null)
                {
                    _logger.LogWarning("找不到指定的餐廳，餐廳ID: {RestaurantId}", reservationDto.RestaurantId);
                    return ErrorResponse("找不到指定的餐廳", statusCode: 404);
                }

                // 4. 處理會員邏輯
                EatMapBackend.Models.Member member;
                bool isNewMember = false;
                bool isExistingMember = false;
                
                var memberIdFromToken = GetMemberIdFromClaims();
                
                if (memberIdFromToken.HasValue)
                {
                    member = await _context.Members.FindAsync(memberIdFromToken.Value);
                    if (member == null)
                    {
                        return ErrorResponse("會員資料不存在", statusCode: 401);
                    }
                    isExistingMember = true;
                    _logger.LogInformation("使用已登入會員，會員ID: {MemberId}", member.MemberId);
                }
                else
                {
                    if (string.IsNullOrEmpty(reservationDto.PhoneNumber) || string.IsNullOrEmpty(reservationDto.Nickname))
                    {
                        return ErrorResponse("非會員預約需要提供手機號碼和暱稱");
                    }

                    var phoneValidation = _validationService.ValidateContactPhone(reservationDto.PhoneNumber);
                    if (!phoneValidation.IsValid)
                    {
                        _logger.LogWarning("手機號碼格式驗證失敗，手機: {Phone}, 錯誤: {Errors}", 
                            reservationDto.PhoneNumber, string.Join(", ", phoneValidation.Errors));
                        return ErrorResponse(phoneValidation.GetErrorMessage());
                    }

                    var existingMember = await _context.Members
                        .FirstOrDefaultAsync(m => m.Phone == reservationDto.PhoneNumber);
                    
                    if (existingMember != null)
                    {
                        member = existingMember;
                        _logger.LogInformation("使用現有會員，會員ID: {MemberId}, 手機: {Phone}", 
                            member.MemberId, member.Phone);
                    }
                    else
                    {
                        member = new EatMapBackend.Models.Member
                        {
                            Nickname = reservationDto.Nickname,
                            Phone = reservationDto.PhoneNumber,
                            RegisterDate = DateTime.UtcNow,
                            Points = 0,
                            Level = 1,
                            StatusId = 1,
                            IsTemp = true,
                            Note = "預約時自動建立"
                        };

                        _context.Members.Add(member);
                        await _context.SaveChangesAsync();
                        isNewMember = true;

                        _logger.LogInformation("建立新臨時會員成功，會員ID: {MemberId}, 手機: {Phone}, 暱稱: {Nickname}", 
                            member.MemberId, member.Phone, member.Nickname);

                        var memberLogin = new EatMapBackend.Models.MemberLogin
                        {
                            MemberId = member.MemberId,
                            LoginProvider = "phone",
                            ProviderKey = reservationDto.PhoneNumber,
                            Verified = false,
                            BindDate = DateTime.UtcNow
                        };

                        _context.MemberLogins.Add(memberLogin);
                        await _context.SaveChangesAsync();
                    }
                }

                // 5. 建立預約記錄 (優先使用新欄位，同時設定舊欄位以保持相容性，待移除)
                var reservation = new ReservationModel
                {
                    MemberId = member.MemberId,
                    RestaurantId = reservationDto.RestaurantId,
                    ReservationDate = dateTimeValidation.ParsedDate, // 新欄位
                    ReservationTime = dateTimeValidation.ParsedTime, // 新欄位
                    ReserveDate = dateTimeValidation.ParsedDate.Value,     // 舊欄位，待移除
                    ReserveTime = dateTimeValidation.ParsedTime.Value,     // 舊欄位，待移除
                    ReserveNumber = reservationDto.PartySize,
                    ReserveNote = reservationDto.SpecialRequests ?? string.Empty,
                    Phone = reservationDto.ContactPhone,
                    ReserveStatus = 1,
                    PaymentStatus = 2, // 預設為未付款
                    IsActive = 1,
                    CreatedDate = DateTime.UtcNow,
                    UpdatedDate = DateTime.UtcNow,
                    IsConfirmed = false,
                    AdvancePay = false,
                    LastModifiedBy = member.MemberId.ToString() // 新增：設定 LastModifiedBy
                };

                _context.Reservations.Add(reservation);
                await _context.SaveChangesAsync();

                _logger.LogInformation("預約建立成功，預約ID: {ReservationId}, 會員ID: {MemberId}, 餐廳ID: {RestaurantId}", 
                    reservation.ReservationId, member.MemberId, reservationDto.RestaurantId);

                // 6. 發送通知
                // 發送給會員
                var memberNotification = new SendPushNotificationDto
                {
                    MemberId = member.MemberId,
                    Title = "預約成功",
                    Body = $"您已成功預約 {restaurant.Name}，預約時間：{reservation.ReservationDate.Value.ToString("yyyy-MM-dd")} {reservation.ReservationTime.Value.ToString("HH:mm")}",
                    Type = "Reservation",
                    TargetId = reservation.ReservationId
                };
                await _notificationService.SendPushNotificationAsync(memberNotification);

                // 發送給餐廳擁有者
                var restaurantManager = await _context.RestaurantManagers
                                                .FirstOrDefaultAsync(rm => rm.RestaurantId == restaurant.RestaurantId);

                if (restaurantManager != null)
                {
                    var restaurantNotification = new SendPushNotificationDto
                    {
                        MemberId = restaurantManager.UserId,
                        Title = "新的預約",
                        Body = $"您收到了來自 {member.Nickname} 的新預約，預約時間：{reservation.ReservationDate.Value.ToString("yyyy-MM-dd")} {reservation.ReservationTime.Value.ToString("HH:mm")}",
                        Type = "Reservation",
                        TargetId = reservation.ReservationId
                    };
                    await _notificationService.SendPushNotificationAsync(restaurantNotification);
                }

                // 7. 記錄會員操作日誌
                await LogMemberAction(member.MemberId, "CreateReservation", 
                    $"預約建立成功 - 餐廳: {restaurant.Name}, 日期: {dateTimeValidation.ParsedDate:yyyy-MM-dd}, 時間: {dateTimeValidation.ParsedTime:HH:mm}, 人數: {reservationDto.PartySize}",
                    "Reservation", reservation.ReservationId);

                // 7. 準備回應資料 (僅返回新欄位)
                var responseData = new
                {
                    ReservationId = reservation.ReservationId,
                    RestaurantId = reservation.RestaurantId,
                    RestaurantName = restaurant.Name,
                    ReservationDate = reservation.ReservationDate.Value.ToString("yyyy-MM-dd"),
                    ReservationTime = reservation.ReservationTime.Value.ToString("HH:mm"),
                    PartySize = reservation.ReserveNumber,
                    PhoneNumber = reservation.Phone,
                    Nickname = member.Nickname,
                    SpecialRequests = reservation.ReserveNote,
                    Status = "待確認",
                    CreatedDate = reservation.CreatedDate,
                    MemberId = member.MemberId,
                    IsNewMember = isNewMember,
                    IsExistingMember = isExistingMember,
                    IsTemp = member.IsTemp,
                    TempToken = isNewMember ? await GenerateTempToken(member) : null,
                    NotificationPreview = $"您已成功預約 {restaurant.Name} 於 {reservation.ReservationDate:yyyy-MM-dd} {reservation.ReservationTime:HH:mm} 的座位，人數：{reservation.ReserveNumber}人。" +
                                         (isNewMember ? " 我們已為您建立臨時帳戶，您可以隨時升級為正式會員。" : ""),
                    MemberBenefits = isExistingMember && !member.IsTemp ? new
                    {
                        PointsEarned = CalculatePointsForReservation(reservation.ReserveNumber),
                        Message = "恭喜！您獲得了會員積分獎勵"
                    } : null
                };

                // 8. 如果是正式會員，給予積分獎勵
                if (isExistingMember && !member.IsTemp)
                {
                    var pointsEarned = CalculatePointsForReservation(reservation.ReserveNumber);
                    member.Points += pointsEarned;
                    await _context.SaveChangesAsync();
                    
                    _logger.LogInformation("會員獲得積分獎勵，會員ID: {MemberId}, 獲得積分: {Points}", 
                        member.MemberId, pointsEarned);
                }

                var message = isNewMember ? 
                    "預約建立成功，已為您自動建立臨時帳戶" : 
                    isExistingMember ? "預約建立成功" : "預約建立成功";

                return SuccessResponse(message, responseData);
            }
            catch (DbUpdateException ex)
            {
                _logger.LogError(ex, "資料庫更新錯誤，建立預約失敗");
                return ErrorResponse("建立預約時發生資料庫錯誤，請稍後再試", statusCode: 500);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "建立預約時發生未預期錯誤");
                return ErrorResponse("建立預約時發生錯誤，請稍後再試", statusCode: 500);
            }
        }

        #region Helper Methods

        /// <summary>
        /// 生成臨時Token
        /// </summary>
        private async Task<string> GenerateTempToken(EatMapBackend.Models.Member member)
        {
            var tokenHandler = new JwtSecurityTokenHandler();
            var key = Encoding.ASCII.GetBytes(_configuration["JwtSettings:SecretKey"]);
            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(new[]
                {
                    new Claim(ClaimTypes.NameIdentifier, member.MemberId.ToString()),
                    new Claim(ClaimTypes.Name, member.Nickname),
                    new Claim(ClaimTypes.MobilePhone, member.Phone ?? ""),
                    new Claim("IsTemp", member.IsTemp.ToString()),
                    new Claim("TokenType", "TempReservation")
                }),
                Expires = DateTime.UtcNow.AddDays(30),
                SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature)
            };
            var token = tokenHandler.CreateToken(tokenDescriptor);
            return tokenHandler.WriteToken(token);
        }

        /// <summary>
        /// 計算預約積分獎勵
        /// </summary>
        private int CalculatePointsForReservation(int partySize)
        {
            return partySize * 10;
        }

        #endregion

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
                    query = query.Where(r => r.ReservationDate >= today);
                }

                var reservations = await query
                    .OrderByDescending(r => r.CreatedDate)
                    .ToListAsync();

                _logger.LogInformation("預約列表查詢成功，會員ID: {MemberId}, 找到 {Count} 筆預約", memberId, reservations.Count);

                // 4. 獲取餐廳資訊並轉換為回應格式
                var restaurantIds = reservations.Select(r => r.RestaurantId).Distinct().ToList();
                var restaurants = await _context.Restaurants
                    .Where(r => restaurantIds.Contains(r.RestaurantId))
                    .ToDictionaryAsync(r => r.RestaurantId, r => new { r.Name, r.Phone});

                var result = reservations.Select(r => {
                    // 檢查是否回退到舊欄位
                    if (!r.ReservationDate.HasValue || !r.ReservationTime.HasValue)
                    {
                        _logger.LogWarning("預約ID: {ReservationId} 使用了舊欄位 ReserveDate/ReserveTime，需遷移數據", r.ReservationId);
                    }

                    return new
                    {
                        ReservationId = r.ReservationId,
                        RestaurantId = r.RestaurantId,
                        RestaurantName = restaurants.GetValueOrDefault(r.RestaurantId)?.Name,
                        RestaurantPhone = restaurants.GetValueOrDefault(r.RestaurantId)?.Phone,
                        ReservationDate = r.ReservationDate?.ToString("yyyy-MM-dd") ?? r.ReserveDate.ToString("yyyy-MM-dd"),
                        ReservationTime = r.ReservationTime?.ToString("HH:mm") ?? r.ReserveTime.ToString("HH:mm"),
                        ReservationPhone = r.Phone,
                        PartySize = r.ReserveNumber,
                        Status = GetReservationStatusText(r.ReserveStatus),
                        reserveNote = r.ReserveNote,
                        IsConfirmed = r.IsConfirmed,
                        CreatedDate = r.CreatedDate,
                        AdvancePay = r.AdvancePay,
                        PaymentStatus = GetPaymentStatusText(r.PaymentStatus)
                    };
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
        /// 獲取預 optimum詳情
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

                // 3. 檢查是否回退到舊欄位
                if (!reservation.ReservationDate.HasValue || !reservation.ReservationTime.HasValue)
                {
                    _logger.LogWarning("預約ID: {ReservationId} 使用了舊欄位 ReserveDate/ReserveTime，需遷移數據", reservation.ReservationId);
                }

                // 4. 獲取餐廳資訊
                var restaurant = await _context.Restaurants.FindAsync(reservation.RestaurantId);

                _logger.LogInformation("預約詳情查詢成功，預約ID: {ReservationId}, 會員ID: {MemberId}", id, memberId);

                // 5. 準備回應資料 (僅返回新欄位)
                var responseData = new
                {
                    ReservationId = reservation.ReservationId,
                    RestaurantId = reservation.RestaurantId,
                    RestaurantName = restaurant?.Name,
                    RestaurantPhone = restaurant?.Phone,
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
                1 => "已確認",
                2 => "已完成",
                3 => "已取消",
                _ => "未知狀態"
            };
        }

        private static string GetPaymentStatusText(int? status)
        {
            return status switch
            {
                1 => "已付款",
                2 => "待付款",
                3 => "付款失敗",
                4 => "已退款",
                _ => "無需付款"
            };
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

                // 3. 檢查是否已經取消
                if (reservation.ReserveStatus == 3)
                {
                    _logger.LogWarning("預約已經取消，預約ID: {ReservationId}", id);
                    return ErrorResponse("此預約已經取消");
                }

                // 4. 檢查是否可以取消（預約時間前2小時）
                var reservationDateTime = reservation.ReservationDate.HasValue && reservation.ReservationTime.HasValue
                    ? reservation.ReservationDate.Value.ToDateTime(reservation.ReservationTime.Value)
                    : reservation.ReserveDate.ToDateTime(reservation.ReserveTime);

                if (!reservation.ReservationDate.HasValue || !reservation.ReservationTime.HasValue)
                {
                    _logger.LogWarning("預約ID: {ReservationId} 使用了舊欄位 ReserveDate/ReserveTime，需遷移數據", reservation.ReservationId);
                }

                if (reservationDateTime <= DateTime.Now.AddHours(2))
                {
                    _logger.LogWarning("預約時間太近無法取消，預約ID: {ReservationId}, 預約時間: {ReservationDateTime}", id, reservationDateTime);
                    return ErrorResponse("預約時間前2小時內無法取消");
                }

                // 5. 檢查是否需要處理退款
                bool needRefund = false;
                if (reservation.AdvancePay && reservation.PaymentStatus == 2)
                {
                    needRefund = reservationDateTime > DateTime.Now.AddHours(24);
                    _logger.LogInformation("預約有預付款，需要退款: {NeedRefund}, 預約ID: {ReservationId}", needRefund, id);
                }

                // 6. 更新預約狀態為已取消
                reservation.ReserveStatus = (int)ReservationStatus.Cancelled;
                reservation.PaymentStatus = null; // 更新為已退款狀態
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
                    NotificationPreview = $"您已取消 {restaurant?.Name} 於 {reservation.ReservationDate?.ToString("yyyy-MM-dd") ?? reservation.ReserveDate.ToString("yyyy-MM-dd")} {reservation.ReservationTime?.ToString("HH:mm") ?? reservation.ReserveTime.ToString("HH:mm")} 的預約。" +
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

        // 修改預約資料（限會員本人）
        // PUT: /api/reservations/{id}
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateReservation(int id, [FromBody] Dictionary<string, object> updateData) {
            _logger.LogInformation("開始更新預約，預約ID: {ReservationId}", id);

            try {
                var memberId = GetMemberIdFromClaims();
                if (memberId == null) {
                    _logger.LogWarning("無效的用戶令牌，無法獲取會員ID");
                    return ErrorResponse("無效的用戶令牌", statusCode: 401);
                }

                // Step 1: Verify the reservation exists and belongs to the member, without tracking it.
                var existingReservation = await _context.Reservations
                    .AsNoTracking()
                    .FirstOrDefaultAsync(r => r.ReservationId == id && r.MemberId == memberId);

                if (existingReservation == null) {
                    _logger.LogWarning("找不到指定的預約或無權限存取，預約ID: {ReservationId}, 會員ID: {MemberId}", id, memberId);
                    return ErrorResponse("找不到指定的預約", statusCode: 404);
                }

                // Step 2: Create a new entity instance and attach it. Only this instance will be tracked.
                var reservationToUpdate = new ReservationModel { ReservationId = id };
                var entry = _context.Attach(reservationToUpdate);

                // Step 3: Mark only the properties from the input as modified.
                if (updateData.TryGetValue("reserveDate", out var dateObj) &&
                    DateOnly.TryParse(dateObj?.ToString(), out var reserveDate)) {
                    reservationToUpdate.ReserveDate = reserveDate;
                    reservationToUpdate.ReservationDate = reserveDate;
                    entry.Property(e => e.ReserveDate).IsModified = true;
                    entry.Property(e => e.ReservationDate).IsModified = true;
                }

                if (updateData.TryGetValue("reserveTime", out var timeObj)) {
                    var timeRange = timeObj?.ToString();
                    if (!string.IsNullOrEmpty(timeRange) && timeRange.Contains("-")) {
                        var parts = timeRange.Split('-');
                        if (TimeOnly.TryParse(parts[0], out var startTime)) {
                            reservationToUpdate.ReserveTime = startTime;
                            reservationToUpdate.ReservationTime = startTime;
                            entry.Property(e => e.ReserveTime).IsModified = true;
                            entry.Property(e => e.ReservationTime).IsModified = true;
                        }
                    } else if (TimeOnly.TryParse(timeRange, out var singleTime)) {
                        reservationToUpdate.ReserveTime = singleTime;
                        reservationToUpdate.ReservationTime = singleTime;
                        entry.Property(e => e.ReserveTime).IsModified = true;
                        entry.Property(e => e.ReservationTime).IsModified = true;
                    }
                }

                if (updateData.TryGetValue("reserveNumber", out var numberObj) &&
                    int.TryParse(numberObj?.ToString(), out var reserveNumber)) {
                    reservationToUpdate.ReserveNumber = reserveNumber;
                    entry.Property(e => e.ReserveNumber).IsModified = true;
                }

                if (updateData.TryGetValue("phone", out var phoneObj)) {
                    reservationToUpdate.Phone = phoneObj?.ToString() ?? existingReservation.Phone;
                    entry.Property(e => e.Phone).IsModified = true;
                }

                if (updateData.TryGetValue("reserveNote", out var noteObj)) {
                    reservationToUpdate.ReserveNote = noteObj?.ToString() ?? string.Empty;
                    entry.Property(e => e.ReserveNote).IsModified = true;
                }

                // Step 4: Update metadata fields
                reservationToUpdate.UpdatedDate = DateTime.UtcNow;
                entry.Property(e => e.UpdatedDate).IsModified = true;

                var member = await _context.Members.FindAsync(memberId);
                reservationToUpdate.LastModifiedBy = member?.Nickname ?? memberId.ToString();
                entry.Property(e => e.LastModifiedBy).IsModified = true;

                // Step 5: Save changes. This will generate a targeted UPDATE statement.
                await _context.SaveChangesAsync();

                _logger.LogInformation("預約更新成功，預約ID: {ReservationId}, 會員ID: {MemberId}", id, memberId);

                return SuccessResponse("預約已成功更新", new {
                    ReservationId = reservationToUpdate.ReservationId,
                    UpdatedDate = reservationToUpdate.UpdatedDate,
                    LastModifiedBy = reservationToUpdate.LastModifiedBy
                });
            } catch (Exception ex) {
                _logger.LogError(ex, "更新預約時發生錯誤，預約ID: {ReservationId}", id);
                return ErrorResponse("更新預約時發生錯誤，請稍後再試", statusCode: 500);
            }
        }
    }
}