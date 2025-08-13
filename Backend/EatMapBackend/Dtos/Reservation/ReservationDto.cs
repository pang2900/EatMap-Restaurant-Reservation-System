using System;

namespace EatMapBackend.Dtos.Reservation
{
    public class ReservationDto
    {
        public int ReservationId { get; set; }
        public int MemberId { get; set; }
        public int RestaurantId { get; set; }
        public string? RestaurantName { get; set; }
        
        // 舊的日期時間欄位 (保持向後兼容)
        public DateOnly ReserveDate { get; set; }
        public TimeOnly ReserveTime { get; set; }
        
        // 新的日期時間欄位
        public DateOnly? ReservationDate { get; set; }
        public TimeOnly? ReservationTime { get; set; }
        
        public int ReserveNumber { get; set; }
        public string? ReserveNote { get; set; }
        public int? ReserveStatus { get; set; }
        public string? Phone { get; set; }
        public string? CancelReason { get; set; }
        public DateTime? CancelDate { get; set; }
        public bool IsConfirmed { get; set; }
        public DateTime? ConfirmedDate { get; set; }
        public string? ConfirmedBy { get; set; }
        public bool AdvancePay { get; set; }
        public int? AdvancePaymentId { get; set; }
        public string? PaymentOrderNo { get; set; }
        public int? PaymentStatus { get; set; }
        public DateTime? PaymentDate { get; set; }
        public string? PaymentResponse { get; set; }
        public int IsActive { get; set; }
        public DateTime CreatedDate { get; set; }
        public string? LastModifiedBy { get; set; }
        public DateTime UpdatedDate { get; set; }

        // 便利屬性 - 格式化的日期時間字串
        public string FormattedReservationDate => ReservationDate?.ToString("yyyy-MM-dd") ?? ReserveDate.ToString("yyyy-MM-dd");
        public string FormattedReservationTime => ReservationTime?.ToString("HH:mm") ?? ReserveTime.ToString("HH:mm");
        
        // 便利屬性 - 完整的日期時間字串
        public string FormattedDateTime => $"{FormattedReservationDate} {FormattedReservationTime}";
        
        // 便利屬性 - 狀態描述
        public string StatusDescription => ReserveStatus switch
        {
            0 => "已取消",
            1 => "待確認",
            2 => "已確認",
            3 => "已完成",
            4 => "未出席",
            _ => "未知狀態"
        };
        
        // 便利屬性 - 付款狀態描述
        public string PaymentStatusDescription => PaymentStatus switch
        {
            0 => "未付款",
            1 => "已付款",
            2 => "付款失敗",
            3 => "已退款",
            _ => "未知狀態"
        };
    }
}