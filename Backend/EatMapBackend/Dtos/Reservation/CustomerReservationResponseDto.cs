namespace EatMapBackend.Dtos.Reservation
{
    /// <summary>
    /// Customer預約回應資料傳輸物件
    /// </summary>
    public class CustomerReservationResponseDto
    {
        /// <summary>
        /// 預約ID
        /// </summary>
        public int ReservationId { get; set; }
        
        /// <summary>
        /// 餐廳ID
        /// </summary>
        public int RestaurantId { get; set; }
        
        /// <summary>
        /// 餐廳名稱
        /// </summary>
        public string RestaurantName { get; set; } = string.Empty;
        
        /// <summary>
        /// 預約日期 (YYYY-MM-DD)
        /// </summary>
        public string ReservationDate { get; set; } = string.Empty;
        
        /// <summary>
        /// 預約時間 (HH:mm)
        /// </summary>
        public string ReservationTime { get; set; } = string.Empty;
        
        /// <summary>
        /// 用餐人數
        /// </summary>
        public int PartySize { get; set; }
        
        /// <summary>
        /// 手機號碼
        /// </summary>
        public string PhoneNumber { get; set; } = string.Empty;
        
        /// <summary>
        /// 暱稱
        /// </summary>
        public string Nickname { get; set; } = string.Empty;
        
        /// <summary>
        /// 特殊要求
        /// </summary>
        public string? SpecialRequests { get; set; }
        
        /// <summary>
        /// 預約狀態
        /// </summary>
        public string Status { get; set; } = string.Empty;
        
        /// <summary>
        /// 建立時間
        /// </summary>
        public DateTime CreatedDate { get; set; }
        
        /// <summary>
        /// 臨時會員Token (用於查看預約詳情)
        /// </summary>
        public string TempToken { get; set; } = string.Empty;
        
        /// <summary>
        /// 預約查詢連結
        /// </summary>
        public string ReservationLink { get; set; } = string.Empty;
        
        /// <summary>
        /// 通知預覽訊息
        /// </summary>
        public string NotificationPreview { get; set; } = string.Empty;
        
        /// <summary>
        /// 會員ID (自動建立的臨時會員)
        /// </summary>
        public int MemberId { get; set; }
        
        /// <summary>
        /// 是否為新建立的會員
        /// </summary>
        public bool IsNewMember { get; set; }
    }
}