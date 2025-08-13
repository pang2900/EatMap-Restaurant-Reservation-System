namespace EatMapBackend.Dtos.Reservation
{
    /// <summary>
    /// 時間槽資料傳輸物件
    /// </summary>
    public class TimeSlotDto
    {
        /// <summary>
        /// 開始時間
        /// </summary>
        public DateTime StartTime { get; set; }

        /// <summary>
        /// 結束時間
        /// </summary>
        public DateTime EndTime { get; set; }

        /// <summary>
        /// 剩餘可用座位數
        /// </summary>
        public int AvailableSeats { get; set; }

        /// <summary>
        /// 最大容納人數
        /// </summary>
        public int MaxGuests { get; set; }

        /// <summary>
        /// 是否可預約
        /// </summary>
        public bool IsAvailable { get; set; }

        /// <summary>
        /// 預約時段長度（分鐘）
        /// </summary>
        public int ReservePeriod { get; set; }

        /// <summary>
        /// 已預訂座位數
        /// </summary>
        public int BookedSeats { get; set; }

        /// <summary>
        /// 時間槽顯示文字（例如：18:00-19:00）
        /// </summary>
        public string TimeSlotText { get; set; } = string.Empty;

        /// <summary>
        /// 可用性狀態描述
        /// </summary>
        public string AvailabilityStatus { get; set; } = string.Empty;
    }
}