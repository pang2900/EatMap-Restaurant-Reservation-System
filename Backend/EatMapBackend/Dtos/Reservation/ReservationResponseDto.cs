using System;
using System.Collections.Generic;
using EatMapBackend.Dtos.Payment;
using EatMapBackend.Models;

namespace EatMapBackend.Dtos.Reservation
{
    public class ReservationResponseDto
    {
        public int Id { get; set; }
        public int MemberId { get; set; }
        public int RestaurantId { get; set; }
        public string RestaurantName { get; set; }
        public DateTime ReservationTime { get; set; }
        public int PartySize { get; set; }
        public Models.ReservationStatus Status { get; set; }
        public string? SpecialRequests { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public DateTime? CancelledAt { get; set; }
        public string? CancelReason { get; set; }
        public List<PaymentResponseDto> Payments { get; set; } = new List<PaymentResponseDto>();

        // 新增的日期時間欄位
        public DateOnly? ReservationDate { get; set; }
        public TimeOnly? ReservationTimeOnly { get; set; }

        // 便利屬性 - 格式化的日期時間字串
        public string FormattedReservationDate => ReservationDate?.ToString("yyyy-MM-dd") ?? "未設定";
        public string FormattedReservationTime => ReservationTimeOnly?.ToString("HH:mm") ?? "未設定";
    }
}