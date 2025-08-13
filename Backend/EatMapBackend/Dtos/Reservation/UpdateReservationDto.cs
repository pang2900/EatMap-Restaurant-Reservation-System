using System;

namespace EatMapBackend.Dtos.Reservation
{
    public class UpdateReservationDto
    {
        public DateTime? ReservationTime { get; set; }
        public int? PartySize { get; set; }
        public string? SpecialRequests { get; set; }

        // 新增的日期時間欄位 - 支援字串格式輸入
        public string? ReservationDate { get; set; } // YYYY-MM-DD 格式
        public string? ReservationTimeString { get; set; } // HH:mm 格式
        public string? ContactPhone { get; set; }
    }
}