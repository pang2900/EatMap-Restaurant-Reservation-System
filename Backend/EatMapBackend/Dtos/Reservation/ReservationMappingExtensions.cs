using EatMapBackend.Models;

namespace EatMapBackend.Dtos.Reservation
{
    public static class ReservationMappingExtensions
    {
        /// <summary>
        /// 將 Reservation 模型轉換為 ReservationDto
        /// </summary>
        public static ReservationDto ToDto(this Models.Reservation reservation)
        {
            return new ReservationDto
            {
                ReservationId = reservation.ReservationId,
                MemberId = reservation.MemberId,
                RestaurantId = reservation.RestaurantId,
                ReserveDate = reservation.ReserveDate,
                ReserveTime = reservation.ReserveTime,
                ReservationDate = reservation.ReservationDate,
                ReservationTime = reservation.ReservationTime,
                ReserveNumber = reservation.ReserveNumber,
                ReserveNote = reservation.ReserveNote,
                ReserveStatus = reservation.ReserveStatus,
                Phone = reservation.Phone,
                CancelReason = reservation.CancelReason,
                CancelDate = reservation.CancelDate,
                IsConfirmed = reservation.IsConfirmed,
                ConfirmedDate = reservation.ConfirmedDate,
                ConfirmedBy = reservation.ConfirmedBy,
                AdvancePay = reservation.AdvancePay,
                AdvancePaymentId = reservation.AdvancePaymentId,
                PaymentOrderNo = reservation.PaymentOrderNo,
                PaymentStatus = reservation.PaymentStatus,
                PaymentDate = reservation.PaymentDate,
                PaymentResponse = reservation.PaymentResponse,
                IsActive = reservation.IsActive,
                CreatedDate = reservation.CreatedDate,
                LastModifiedBy = reservation.LastModifiedBy,
                UpdatedDate = reservation.UpdatedDate
            };
        }

        /// <summary>
        /// 將 Reservation 模型轉換為 ReservationResponseDto
        /// </summary>
        public static ReservationResponseDto ToResponseDto(this Models.Reservation reservation, string? restaurantName = null)
        {
            return new ReservationResponseDto
            {
                Id = reservation.ReservationId,
                MemberId = reservation.MemberId,
                RestaurantId = reservation.RestaurantId,
                RestaurantName = restaurantName ?? "未知餐廳",
                ReservationTime = reservation.ReserveDate.ToDateTime(reservation.ReserveTime),
                PartySize = reservation.ReserveNumber,
                Status = (Models.ReservationStatus)(reservation.ReserveStatus ?? 1),
                SpecialRequests = reservation.ReserveNote,
                CreatedAt = reservation.CreatedDate,
                UpdatedAt = reservation.UpdatedDate,
                CancelledAt = reservation.CancelDate,
                CancelReason = reservation.CancelReason,
                ReservationDate = reservation.ReservationDate,
                ReservationTimeOnly = reservation.ReservationTime,
                Payments = new List<EatMapBackend.Dtos.Payment.PaymentResponseDto>()
            };
        }

        /// <summary>
        /// 從 CreateReservationDto 更新 Reservation 模型
        /// </summary>
        public static void UpdateFromCreateDto(this Models.Reservation reservation, CreateReservationDto dto)
        {
            reservation.RestaurantId = dto.RestaurantId;
            reservation.ReserveNumber = dto.PartySize;
            reservation.ReserveNote = dto.SpecialRequests;
            reservation.Phone = dto.ContactPhone;

            // 處理新的日期時間欄位
            if (DateOnly.TryParse(dto.ReservationDate, out var reservationDate))
            {
                reservation.ReservationDate = reservationDate;
                reservation.ReserveDate = reservationDate; // 同時更新舊欄位以保持兼容性
            }

            if (TimeOnly.TryParse(dto.ReservationTimeString, out var reservationTime))
            {
                reservation.ReservationTime = reservationTime;
                reservation.ReserveTime = reservationTime; // 同時更新舊欄位以保持兼容性
            }
        }

        /// <summary>
        /// 從 UpdateReservationDto 更新 Reservation 模型
        /// </summary>
        public static void UpdateFromUpdateDto(this Models.Reservation reservation, UpdateReservationDto dto)
        {
            if (dto.PartySize.HasValue)
            {
                reservation.ReserveNumber = dto.PartySize.Value;
            }

            if (!string.IsNullOrWhiteSpace(dto.SpecialRequests))
            {
                reservation.ReserveNote = dto.SpecialRequests;
            }

            if (!string.IsNullOrWhiteSpace(dto.ContactPhone))
            {
                reservation.Phone = dto.ContactPhone;
            }

            // 處理新的日期時間欄位
            if (!string.IsNullOrWhiteSpace(dto.ReservationDate) && 
                DateOnly.TryParse(dto.ReservationDate, out var reservationDate))
            {
                reservation.ReservationDate = reservationDate;
                reservation.ReserveDate = reservationDate; // 同時更新舊欄位以保持兼容性
            }

            if (!string.IsNullOrWhiteSpace(dto.ReservationTimeString) && 
                TimeOnly.TryParse(dto.ReservationTimeString, out var reservationTime))
            {
                reservation.ReservationTime = reservationTime;
                reservation.ReserveTime = reservationTime; // 同時更新舊欄位以保持兼容性
            }

            // 更新修改時間
            reservation.UpdatedDate = DateTime.UtcNow;
        }
    }

    /// <summary>
    /// 預約狀態枚舉 (DTO 版本)
    /// </summary>
    public enum ReservationStatusDto
    {
        Cancelled = 0,    // 已取消
        Pending = 1,      // 待確認
        Confirmed = 2,    // 已確認
        Completed = 3,    // 已完成
        NoShow = 4        // 未出席
    }
}