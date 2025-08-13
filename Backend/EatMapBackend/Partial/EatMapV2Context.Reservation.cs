using Microsoft.EntityFrameworkCore;
using System.Data;
using System.Linq;

namespace EatMapBackend.Models
{
    public partial class EatMapV2Context
    {
        #region Restaurant Manager Methods

        /// <summary>
        /// 獲取餐廳管理者所屬的餐廳 ID
        /// </summary>
        /// <param name="userId">用戶 ID</param>
        /// <returns>餐廳 ID，如果不是餐廳管理者則返回 null</returns>
        public async Task<int?> GetManagerRestaurantIdAsync(int userId)
        {
            // 查詢用戶是否為餐廳管理者，並獲取其管理的餐廳 ID
            var restaurantStaff = await RestaurantStaff
                .FirstOrDefaultAsync(rs => rs.MemberId == userId && rs.StaffRoleId == 1); // 假设 StaffRoleId 1 代表管理者

            return restaurantStaff?.RestaurantId;
        }

        /// <summary>
        /// 獲取餐廳特定日期的預約統計
        /// </summary>
        /// <param name="restaurantId">餐廳 ID</param>
        /// <param name="date">查詢日期</param>
        /// <returns>預約統計資訊</returns>
        public async Task<object> GetDailyReservationStatsAsync(int restaurantId, DateTime date)
        {
            // 確保只查詢指定日期的預約
            var startDate = date.Date;
            var endDate = startDate.AddDays(1);

            // 獲取指定日期的所有預約
            var reservations = await ReservationsNew
                .Where(r => r.RestaurantId == restaurantId)
                .Where(r => r.ReservationTime >= startDate && r.ReservationTime < endDate)
                .ToListAsync();

            // 計算統計資訊
            var totalReservations = reservations.Count;
            var confirmedReservations = reservations.Count(r => r.Status == ReservationStatus.Confirmed);
            var pendingReservations = reservations.Count(r => r.Status == ReservationStatus.Completed);
            var cancelledReservations = reservations.Count(r => r.Status == ReservationStatus.Cancelled);
            var totalPartySize = reservations.Sum(r => r.PartySize);

            // 按小時統計預約數量
            var hourlyStats = Enumerable.Range(0, 24)
                .Select(hour => new
                {
                    Hour = hour,
                    Count = reservations.Count(r => r.ReservationTime.Hour == hour),
                    PartySize = reservations.Where(r => r.ReservationTime.Hour == hour).Sum(r => r.PartySize)
                })
                .ToList();

            return new
            {
                Date = startDate.ToString("yyyy-MM-dd"),
                TotalReservations = totalReservations,
                ConfirmedReservations = confirmedReservations,
                PendingReservations = pendingReservations,
                CancelledReservations = cancelledReservations,
                TotalPartySize = totalPartySize,
                HourlyStats = hourlyStats
            };
        }

        #endregion

        #region TimeSlot Methods

        /// <summary>
        /// 取得特定餐廳和日期的可用時間槽
        /// </summary>
        /// <param name="restaurantId">餐廳ID</param>
        /// <param name="date">查詢日期</param>
        /// <returns>可用時間槽列表</returns>
        public async Task<List<TimeSlotInfo>> GetAvailableTimeSlotsAsync(int restaurantId, DateTime date)
        {
            var queryDate = DateOnly.FromDateTime(date);

            // 從 AvailableDateTimeSlots 取得該餐廳在指定日期的所有時間槽
            var availableSlots = await AvailableDateTimeSlots
                .Where(slot => slot.RestaurantId == restaurantId 
                              && DateOnly.FromDateTime(slot.AvailableDate) == queryDate
                              && slot.IsActive == 1)
                .OrderBy(slot => slot.AvailableTime)
                .ToListAsync();

            if (!availableSlots.Any())
            {
                return new List<TimeSlotInfo>();
            }

            var result = new List<TimeSlotInfo>();

            foreach (var slot in availableSlots)
            {
                // 計算該時間槽已預訂的座位數（從舊的預約系統）
                var bookedSeatsOld = await Reservations
                    .Where(r => r.RestaurantId == restaurantId
                               && r.ReserveDate == queryDate
                               && r.ReserveTime == slot.AvailableTime
                               && r.IsActive == 1
                               && (r.ReserveStatus == null || r.ReserveStatus != 3)) // 排除已取消的預約
                    .SumAsync(r => r.ReserveNumber);

                // 計算該時間槽已預訂的座位數（從新的預約系統）
                var slotStartTime = date.Date.Add(slot.AvailableTime.ToTimeSpan());
                var slotEndTime = slotStartTime.AddMinutes(slot.ReservePeriod ?? 30);
                
                var bookedSeatsNew = await ReservationsNew
                    .Where(r => r.RestaurantId == restaurantId
                               && r.ReservationTime >= slotStartTime
                               && r.ReservationTime < slotEndTime
                               && r.Status != ReservationStatus.Cancelled)
                    .SumAsync(r => r.PartySize);

                var totalBookedSeats = bookedSeatsOld + bookedSeatsNew;

                // 建立時間槽資訊
                var timeSlotInfo = new TimeSlotInfo
                {
                    StartTime = DateTime.SpecifyKind(slotStartTime, DateTimeKind.Local).ToUniversalTime(),
                    AvailableSeats = slot.MaxGuests,
                    BookedSeats = totalBookedSeats,
                    IsActive = slot.IsActive == 1,
                    ReservePeriod = slot.ReservePeriod ?? 30, // 預設 30 分鐘
                    MaxGuests = slot.MaxGuests
                };

                // 只包含有可用座位的時間槽
                if (timeSlotInfo.AvailableSeats > timeSlotInfo.BookedSeats)
                {
                    result.Add(timeSlotInfo);
                }
            }

            return result;
        }

        /// <summary>
        /// 檢查時間槽是否可用於指定人數的預約
        /// </summary>
        /// <param name="timeSlotId">時間槽ID</param>
        /// <param name="partySize">預約人數</param>
        /// <returns>時間槽是否可用</returns>
        public async Task<bool> IsTimeSlotAvailableAsync(int timeSlotId, int partySize)
        {
            var timeSlot = await TimeSlots
                .Where(ts => ts.Id == timeSlotId)
                .Where(ts => ts.IsActive)
                .FirstOrDefaultAsync();

            if (timeSlot == null)
                return false;

            return timeSlot.AvailableSeats - timeSlot.BookedSeats >= partySize;
        }

        /// <summary>
        /// 檢查特定餐廳和時間的時間槽是否可用於指定人數的預約
        /// </summary>
        /// <param name="restaurantId">餐廳ID</param>
        /// <param name="reservationTime">預約時間</param>
        /// <param name="partySize">預約人數</param>
        /// <returns>時間槽是否可用</returns>
        public async Task<bool> IsTimeSlotAvailableAsync(int restaurantId, DateTime reservationTime, int partySize)
        {
            // 查找最接近預約時間的時間槽
            var timeSlot = await TimeSlots
                .Where(ts => ts.RestaurantId == restaurantId)
                .Where(ts => ts.StartTime <= reservationTime && reservationTime < ts.StartTime.AddMinutes(30))
                .Where(ts => ts.IsActive)
                .FirstOrDefaultAsync();

            if (timeSlot == null)
                return false;

            return timeSlot.AvailableSeats - timeSlot.BookedSeats >= partySize;
        }

        /// <summary>
        /// 取得特定餐廳的時間槽，如果不存在則創建
        /// </summary>
        /// <param name="restaurantId">餐廳ID</param>
        /// <param name="startTime">開始時間</param>
        /// <returns>時間槽</returns>
        public async Task<TimeSlot> GetOrCreateTimeSlotAsync(int restaurantId, DateTime startTime)
        {
            // 查找最接近預約時間的時間槽
            var timeSlot = await TimeSlots
                .Where(ts => ts.RestaurantId == restaurantId)
                .Where(ts => ts.StartTime == startTime.Date.AddHours(startTime.Hour).AddMinutes(startTime.Minute))
                .FirstOrDefaultAsync();

            if (timeSlot == null)
            {
                // 如果時間槽不存在，則創建新的時間槽
                var restaurant = await Restaurants.FindAsync(restaurantId);
                if (restaurant == null)
                    throw new ArgumentException("餐廳不存在", nameof(restaurantId));

                timeSlot = new TimeSlot
                {
                    RestaurantId = restaurantId,
                    StartTime = startTime.Date.AddHours(startTime.Hour).AddMinutes(startTime.Minute),
                    AvailableSeats = restaurant.Capacity ?? 20, // 使用餐廳容量或默認值
                    BookedSeats = 0,
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow
                };

                TimeSlots.Add(timeSlot);
                await SaveChangesAsync();
            }

            return timeSlot;
        }

        #endregion

        #region Reservation Methods

        /// <summary>
        /// 創建新的預約
        /// </summary>
        /// <param name="memberId">會員ID</param>
        /// <param name="restaurantId">餐廳ID</param>
        /// <param name="reservationTime">預約時間</param>
        /// <param name="partySize">預約人數</param>
        /// <param name="specialRequests">特殊要求</param>
        /// <returns>創建的預約</returns>
        public async Task<ReservationNew> CreateReservationAsync(
            int memberId, 
            int restaurantId, 
            DateTime reservationTime, 
            int partySize, 
            string? specialRequests = null)
        {
            // 驗證輸入
            if (partySize < 1)
                throw new ArgumentOutOfRangeException(nameof(partySize), "預約人數必須至少為1人");

            if (reservationTime < DateTime.Now)
                throw new ArgumentException("預約時間不能是過去時間", nameof(reservationTime));

            // 使用交易確保原子性
            using var transaction = await Database.BeginTransactionAsync(IsolationLevel.ReadCommitted);
            try
            {
                // 步驟 1: 查找對應的可用時間槽設定
                var queryDate = DateOnly.FromDateTime(reservationTime);
                var queryTime = TimeOnly.FromDateTime(reservationTime);

                var availableSlot = await AvailableDateTimeSlots
                    .FirstOrDefaultAsync(s => s.RestaurantId == restaurantId &&
                                              DateOnly.FromDateTime(s.AvailableDate) == queryDate &&
                                              s.AvailableTime == queryTime &&
                                              s.IsActive == 1);

                if (availableSlot == null)
                {
                    throw new InvalidOperationException("所選時間不可預約，請重新選擇。");
                }

                // 步驟 2: 重新計算當前已預訂的總座位數 (即時檢查)
                // 計算舊系統的預約
                var bookedSeatsOld = await Reservations
                    .Where(r => r.RestaurantId == restaurantId &&
                               r.ReserveDate == queryDate &&
                               r.ReserveTime == queryTime &&
                               r.IsActive == 1 &&
                               (r.ReserveStatus == null || r.ReserveStatus != 3))
                    .SumAsync(r => r.ReserveNumber);

                // 計算新系統的預約
                var slotStartTime = reservationTime;
                var slotEndTime = slotStartTime.AddMinutes(availableSlot.ReservePeriod ?? 30);
                var bookedSeatsNew = await ReservationsNew
                    .Where(r => r.RestaurantId == restaurantId &&
                               r.ReservationTime >= slotStartTime &&
                               r.ReservationTime < slotEndTime &&
                               r.Status != ReservationStatus.Cancelled)
                    .SumAsync(r => r.PartySize);

                var totalBookedSeats = bookedSeatsOld + bookedSeatsNew;

                // 步驟 3: 最終驗證
                // 檢查預約人數是否超過單次預約的最大限制
                if (partySize > availableSlot.MaxGuests)
                {
                    throw new InvalidOperationException($"單次預約人數不能超過 {availableSlot.MaxGuests} 人");
                }

                // 檢查剩餘座位是否足夠
                if (availableSlot.MaxGuests - totalBookedSeats < partySize)
                {
                    throw new InvalidOperationException("所選時間槽已無足夠座位，請重新選擇或調整人數");
                }

                // 步驟 4: 創建預約
                var reservation = new ReservationNew
                {
                    MemberId = memberId,
                    RestaurantId = restaurantId,
                    ReservationTime = reservationTime,
                    PartySize = partySize,
                    Status = ReservationStatus.Confirmed, // 預設為待處理，直到付款完成
                    SpecialRequests = specialRequests,
                    CreatedAt = DateTime.UtcNow
                };

                ReservationsNew.Add(reservation);
                await SaveChangesAsync();

                // 提交交易
                await transaction.CommitAsync();
                return reservation;
            }
            catch
            {
                // 發生錯誤時回滾交易
                await transaction.RollbackAsync();
                throw;
            }
        }

        /// <summary>
        /// 更新預約狀態
        /// </summary>
        /// <param name="reservationId">預約ID</param>
        /// <param name="status">新狀態</param>
        /// <param name="cancelReason">取消原因（如果是取消狀態）</param>
        /// <returns>更新後的預約</returns>
        public async Task<ReservationNew> UpdateReservationStatusAsync(
            int reservationId, 
            ReservationStatus status, 
            string cancelReason = null)
        {
            // 使用交易確保原子性
            using var transaction = await Database.BeginTransactionAsync(IsolationLevel.ReadCommitted);
            try
            {
                // 獲取預約
                var reservation = await ReservationsNew
                    .Include(r => r.Payments)
                    .FirstOrDefaultAsync(r => r.Id == reservationId);

                if (reservation == null)
                    throw new KeyNotFoundException($"找不到ID為 {reservationId} 的預約");

                // 如果狀態沒有變化，直接返回
                if (reservation.Status == status)
                    return reservation;

                // 更新預約狀態
                reservation.Status = status;
                reservation.UpdatedAt = DateTime.UtcNow;

                // 如果是取消狀態，設置取消原因和時間
                if (status == ReservationStatus.Cancelled)
                {
                    reservation.CancelReason = cancelReason;
                    reservation.CancelledAt = DateTime.UtcNow;

                    // 釋放時間槽的座位
                    var timeSlot = await TimeSlots
                        .FirstOrDefaultAsync(ts => 
                            ts.RestaurantId == reservation.RestaurantId && 
                            ts.StartTime <= reservation.ReservationTime && 
                            reservation.ReservationTime < ts.StartTime.AddMinutes(30));

                    if (timeSlot != null)
                    {
                        timeSlot.BookedSeats -= reservation.PartySize;
                        if (timeSlot.BookedSeats < 0) timeSlot.BookedSeats = 0;
                        timeSlot.UpdatedAt = DateTime.UtcNow;
                    }
                }

                // 保存變更
                await SaveChangesAsync();

                // 提交交易
                await transaction.CommitAsync();
                return reservation;
            }
            catch
            {
                // 發生錯誤時回滾交易
                await transaction.RollbackAsync();
                throw;
            }
        }

        /// <summary>
        /// 獲取會員的預約列表
        /// </summary>
        /// <param name="memberId">會員ID</param>
        /// <param name="includeHistory">是否包含歷史預約</param>
        /// <returns>預約列表</returns>
        public async Task<List<ReservationNew>> GetMemberReservationsAsync(int memberId, bool includeHistory = false)
        {
            var query = ReservationsNew
                .Include(r => r.Restaurant)
                .Include(r => r.Payments)
                .Where(r => r.MemberId == memberId);

            if (!includeHistory)
            {
                var now = DateTime.Now;
                query = query.Where(r => r.ReservationTime >= now || r.Status == ReservationStatus.Completed);
            }

            return await query
                .OrderByDescending(r => r.CreatedAt)
                .AsNoTracking()
                .ToListAsync();
        }

        /// <summary>
        /// 獲取餐廳的預約列表
        /// </summary>
        /// <param name="restaurantId">餐廳ID</param>
        /// <param name="startDate">開始日期</param>
        /// <param name="endDate">結束日期</param>
        /// <param name="status">預約狀態（可選）</param>
        /// <param name="page">頁碼</param>
        /// <param name="pageSize">每頁大小</param>
        /// <returns>預約列表和總數</returns>
        public async Task<(List<ReservationNew> Reservations, int TotalCount)> GetRestaurantReservationsAsync(
            int restaurantId, 
            DateTime? startDate = null, 
            DateTime? endDate = null, 
            ReservationStatus? status = null, 
            int page = 1, 
            int pageSize = 20)
        {
            var query = ReservationsNew
                .Include(r => r.Member)
                .Include(r => r.Payments)
                .Where(r => r.RestaurantId == restaurantId);

            if (startDate.HasValue)
                query = query.Where(r => r.ReservationTime >= startDate.Value);

            if (endDate.HasValue)
                query = query.Where(r => r.ReservationTime <= endDate.Value);

            if (status.HasValue)
                query = query.Where(r => r.Status == status.Value);

            var totalCount = await query.CountAsync();

            var reservations = await query
                .OrderByDescending(r => r.ReservationTime)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .AsNoTracking()
                .ToListAsync();

            return (reservations, totalCount);
        }

        /// <summary>
        /// 獲取預約詳情
        /// </summary>
        /// <param name="reservationId">預約ID</param>
        /// <returns>預約詳情</returns>
        public async Task<ReservationNew?> GetReservationDetailsAsync(int reservationId)
        {
            return await ReservationsNew
                .Include(r => r.Member)
                    .ThenInclude(m => m.MemberLogins)
                .Include(r => r.Restaurant)
                .Include(r => r.Payments)
                .Include(r => r.Notifications)
                .AsNoTracking()
                .FirstOrDefaultAsync(r => r.Id == reservationId);
        }

        /// <summary>
        /// 檢查會員是否有權限操作預約
        /// </summary>
        /// <param name="reservationId">預約ID</param>
        /// <param name="memberId">會員ID</param>
        /// <returns>是否有權限</returns>
        public async Task<bool> CanMemberAccessReservationAsync(int reservationId, int memberId)
        {
            return await ReservationsNew
                .AnyAsync(r => r.Id == reservationId && r.MemberId == memberId);
        }

        #endregion

        #region Payment Methods

        /// <summary>
        /// 創建付款記錄
        /// </summary>
        /// <param name="reservationId">預約ID</param>
        /// <param name="transactionId">交易ID</param>
        /// <param name="amount">金額</param>
        /// <param name="type">付款類型</param>
        /// <returns>創建的付款記錄</returns>
        public async Task<Payment> CreatePaymentAsync(
            int reservationId, 
            string transactionId, 
            decimal amount, 
            PaymentType type = PaymentType.Deposit)
        {
            // 驗證輸入
            if (amount <= 0)
                throw new ArgumentOutOfRangeException(nameof(amount), "金額必須大於0");

            if (string.IsNullOrEmpty(transactionId))
                throw new ArgumentException("交易ID不能為空", nameof(transactionId));

            // 檢查預約是否存在
            var reservation = await ReservationsNew.FindAsync(reservationId);
            if (reservation == null)
                throw new KeyNotFoundException($"找不到ID為 {reservationId} 的預約");

            // 創建付款記錄
            var payment = new Payment
            {
                ReservationId = reservationId,
                TransactionId = transactionId,
                Amount = amount,
                Status = PaymentStatus.Pending,
                Type = type,
                CreatedAt = DateTime.UtcNow
            };

            // 保存變更
            Payments.Add(payment);
            await SaveChangesAsync();

            return payment;
        }

        /// <summary>
        /// 更新付款狀態
        /// </summary>
        /// <param name="transactionId">交易ID</param>
        /// <param name="status">新狀態</param>
        /// <param name="ecPayResponse">綠界回應（可選）</param>
        /// <returns>更新後的付款記錄</returns>
        public async Task<Payment> UpdatePaymentStatusAsync(
            string transactionId, 
            PaymentStatus status, 
            string ecPayResponse = null)
        {
            // 使用交易確保原子性
            using var transaction = await Database.BeginTransactionAsync(IsolationLevel.ReadCommitted);
            try
            {
                // 獲取付款記錄
                var payment = await Payments
                    .Include(p => p.Reservation)
                    .FirstOrDefaultAsync(p => p.TransactionId == transactionId);

                if (payment == null)
                    throw new KeyNotFoundException($"找不到交易ID為 {transactionId} 的付款記錄");

                // 更新付款狀態
                payment.Status = status;
                payment.UpdatedAt = DateTime.UtcNow;
                
                if (!string.IsNullOrEmpty(ecPayResponse))
                    payment.ECPayResponse = ecPayResponse;

                // 如果付款成功且是訂金，更新預約狀態為已確認
                if (status == PaymentStatus.Paid && payment.Type == PaymentType.Deposit)
                {
                    payment.Reservation.PaymentStatus = (int)ReservationStatus.Confirmed;
                    payment.Reservation.PaymentDate = DateTime.UtcNow;
                }

                // 保存變更
                await SaveChangesAsync();

                // 提交交易
                await transaction.CommitAsync();
                return payment;
            }
            catch
            {
                // 發生錯誤時回滾交易
                await transaction.RollbackAsync();
                throw;
            }
        }

        /// <summary>
        /// 獲取預約的付款記錄
        /// </summary>
        /// <param name="reservationId">預約ID</param>
        /// <returns>付款記錄列表</returns>
        public async Task<List<Payment>> GetReservationPaymentsAsync(int reservationId)
        {
            return await Payments
                .Where(p => p.ReservationId == reservationId)
                .OrderByDescending(p => p.CreatedAt)
                .AsNoTracking()
                .ToListAsync();
        }

        #endregion
    }
}