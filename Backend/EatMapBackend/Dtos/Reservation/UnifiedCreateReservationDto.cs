using System.ComponentModel.DataAnnotations;

namespace EatMapBackend.Dtos.Reservation
{
    /// <summary>
    /// 統一預約建立資料傳輸物件 - 支援會員和非會員
    /// </summary>
    public class UnifiedCreateReservationDto
    {
        [Required(ErrorMessage = "餐廳ID為必填欄位")]
        public int RestaurantId { get; set; }
        
        [Required(ErrorMessage = "預約日期為必填欄位")]
        [RegularExpression(@"^\d{4}-\d{2}-\d{2}$", ErrorMessage = "預約日期格式必須為 YYYY-MM-DD")]
        public string ReservationDate { get; set; } = string.Empty;
        
        [Required(ErrorMessage = "預約時間為必填欄位")]
        [RegularExpression(@"^([01]?[0-9]|2[0-3]):[0-5][0-9]$", ErrorMessage = "預約時間格式必須為 HH:mm")]
        public string ReservationTime { get; set; } = string.Empty;
        
        [Required(ErrorMessage = "用餐人數為必填欄位")]
        [Range(1, 20, ErrorMessage = "用餐人數必須在1-20人之間")]
        public int PartySize { get; set; }
        
        [StringLength(500, ErrorMessage = "特殊要求不能超過500字元")]
        public string? SpecialRequests { get; set; }

        // 會員模式使用的欄位
        [RegularExpression(@"^[0-9]{8,10}$", ErrorMessage = "請輸入有效的電話號碼")]
        public string? ContactPhone { get; set; }

        // 非會員模式使用的欄位
        [RegularExpression(@"^09\d{8}$", ErrorMessage = "請輸入有效的手機號碼格式 (09xxxxxxxx)")]
        public string? PhoneNumber { get; set; }
        
        [StringLength(50, MinimumLength = 1, ErrorMessage = "暱稱長度必須在1-50字元之間")]
        public string? Nickname { get; set; }
    }
}