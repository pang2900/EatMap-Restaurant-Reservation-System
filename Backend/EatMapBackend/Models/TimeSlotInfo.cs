namespace EatMapBackend.Models
{
    /// <summary>
    /// 時間槽資訊類別，用於傳遞時間槽的詳細資訊
    /// </summary>
    public class TimeSlotInfo
    {
        /// <summary>
        /// 開始時間
        /// </summary>
        public DateTime StartTime { get; set; }

        /// <summary>
        /// 可用座位數
        /// </summary>
        public int AvailableSeats { get; set; }

        /// <summary>
        /// 已預訂座位數
        /// </summary>
        public int BookedSeats { get; set; }

        /// <summary>
        /// 是否啟用
        /// </summary>
        public bool IsActive { get; set; }

        /// <summary>
        /// 預約時段長度（分鐘）
        /// </summary>
        public int ReservePeriod { get; set; }

        /// <summary>
        /// 最大容納人數
        /// </summary>
        public int MaxGuests { get; set; }
    }
}