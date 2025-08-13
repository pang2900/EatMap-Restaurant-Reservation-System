using System.ComponentModel.DataAnnotations;

namespace EatMapBackend.Dtos.Admin
{
    /// <summary>
    /// 會話查詢參數 DTO
    /// </summary>
    public class SessionQueryDto
    {
        /// <summary>
        /// 會員ID篩選（可選）
        /// </summary>
        public int? MemberId { get; set; }

        /// <summary>
        /// 頁碼（預設為1）
        /// </summary>
        [Range(1, int.MaxValue, ErrorMessage = "頁碼必須大於0")]
        public int Page { get; set; } = 1;

        /// <summary>
        /// 每頁大小（預設為20，最大100）
        /// </summary>
        [Range(1, 100, ErrorMessage = "每頁大小必須在1-100之間")]
        public int PageSize { get; set; } = 20;

        /// <summary>
        /// 是否只顯示活躍會話
        /// </summary>
        public bool ActiveOnly { get; set; } = true;

        /// <summary>
        /// 開始日期篩選（可選）
        /// </summary>
        public DateTime? StartDate { get; set; }

        /// <summary>
        /// 結束日期篩選（可選）
        /// </summary>
        public DateTime? EndDate { get; set; }

        /// <summary>
        /// IP地址篩選（可選）
        /// </summary>
        public string? IpAddress { get; set; }

        /// <summary>
        /// 設備資訊篩選（可選）
        /// </summary>
        public string? DeviceInfo { get; set; }
    }

    /// <summary>
    /// 會話資訊回應 DTO
    /// </summary>
    public class SessionInfoDto
    {
        /// <summary>
        /// 會話ID
        /// </summary>
        public int SessionId { get; set; }

        /// <summary>
        /// 會員ID
        /// </summary>
        public int MemberId { get; set; }

        /// <summary>
        /// 會員暱稱
        /// </summary>
        public string MemberName { get; set; } = string.Empty;

        /// <summary>
        /// 會員手機
        /// </summary>
        public string? MemberPhone { get; set; }

        /// <summary>
        /// 設備資訊
        /// </summary>
        public string? DeviceInfo { get; set; }

        /// <summary>
        /// IP地址
        /// </summary>
        public string? IpAddress { get; set; }

        /// <summary>
        /// 會話創建時間
        /// </summary>
        public DateTime CreatedAt { get; set; }

        /// <summary>
        /// 最後活動時間
        /// </summary>
        public DateTime LastActivityAt { get; set; }

        /// <summary>
        /// 會話過期時間
        /// </summary>
        public DateTime ExpiresAt { get; set; }

        /// <summary>
        /// 是否已登出
        /// </summary>
        public bool IsLoggedOut { get; set; }

        /// <summary>
        /// 登出時間
        /// </summary>
        public DateTime? LoggedOutAt { get; set; }

        /// <summary>
        /// 會話狀態
        /// </summary>
        public string Status { get; set; } = string.Empty;

        /// <summary>
        /// 是否即將過期（5分鐘內）
        /// </summary>
        public bool IsExpiringSoon { get; set; }

        /// <summary>
        /// 會話持續時間
        /// </summary>
        public TimeSpan Duration { get; set; }
    }

    /// <summary>
    /// 會話統計資訊 DTO
    /// </summary>
    public class SessionStatisticsDto
    {
        /// <summary>
        /// 活躍會話統計
        /// </summary>
        public ActiveSessionStatsDto ActiveSessions { get; set; } = new();

        /// <summary>
        /// 登入統計
        /// </summary>
        public LoginStatsDto LoginStats { get; set; } = new();

        /// <summary>
        /// 設備統計
        /// </summary>
        public Dictionary<string, int> DeviceStats { get; set; } = new();

        /// <summary>
        /// 最後更新時間
        /// </summary>
        public DateTime LastUpdated { get; set; }
    }

    /// <summary>
    /// 活躍會話統計 DTO
    /// </summary>
    public class ActiveSessionStatsDto
    {
        /// <summary>
        /// 總活躍會話數
        /// </summary>
        public int Total { get; set; }

        /// <summary>
        /// 即將過期的會話數
        /// </summary>
        public int ExpiringSoon { get; set; }
    }

    /// <summary>
    /// 登入統計 DTO
    /// </summary>
    public class LoginStatsDto
    {
        /// <summary>
        /// 今日登入數
        /// </summary>
        public int Today { get; set; }

        /// <summary>
        /// 昨日登入數
        /// </summary>
        public int Yesterday { get; set; }

        /// <summary>
        /// 本週登入數
        /// </summary>
        public int ThisWeek { get; set; }

        /// <summary>
        /// 本月登入數
        /// </summary>
        public int ThisMonth { get; set; }

        /// <summary>
        /// 每日登入趨勢（最近7天）
        /// </summary>
        public Dictionary<string, int> DailyTrend { get; set; } = new();
    }

    /// <summary>
    /// 強制登出請求 DTO
    /// </summary>
    public class ForceLogoutRequestDto
    {
        /// <summary>
        /// 登出原因
        /// </summary>
        [StringLength(500, ErrorMessage = "登出原因不能超過500個字符")]
        public string? Reason { get; set; }

        /// <summary>
        /// 是否通知用戶
        /// </summary>
        public bool NotifyUser { get; set; } = false;
    }

    /// <summary>
    /// 批量會話操作請求 DTO
    /// </summary>
    public class BatchSessionOperationDto
    {
        /// <summary>
        /// 會話ID列表
        /// </summary>
        [Required(ErrorMessage = "會話ID列表不能為空")]
        [MinLength(1, ErrorMessage = "至少需要選擇一個會話")]
        public List<int> SessionIds { get; set; } = new();

        /// <summary>
        /// 操作類型（logout, extend）
        /// </summary>
        [Required(ErrorMessage = "操作類型不能為空")]
        [RegularExpression("^(logout|extend)$", ErrorMessage = "操作類型只能是 logout 或 extend")]
        public string Operation { get; set; } = string.Empty;

        /// <summary>
        /// 操作原因
        /// </summary>
        [StringLength(500, ErrorMessage = "操作原因不能超過500個字符")]
        public string? Reason { get; set; }

        /// <summary>
        /// 延長時間（分鐘，僅當操作類型為extend時使用）
        /// </summary>
        [Range(1, 1440, ErrorMessage = "延長時間必須在1-1440分鐘之間")]
        public int? ExtendMinutes { get; set; }
    }

    /// <summary>
    /// 會話詳細資訊 DTO
    /// </summary>
    public class SessionDetailDto : SessionInfoDto
    {
        /// <summary>
        /// 會員詳細資訊
        /// </summary>
        public MemberBasicInfoDto Member { get; set; } = new();

        /// <summary>
        /// Token 雜湊值（部分顯示）
        /// </summary>
        public string? TokenHashPreview { get; set; }

        /// <summary>
        /// 相關操作日誌數量
        /// </summary>
        public int RelatedLogCount { get; set; }
    }

    /// <summary>
    /// 會員基本資訊 DTO
    /// </summary>
    public class MemberBasicInfoDto
    {
        /// <summary>
        /// 會員ID
        /// </summary>
        public int MemberId { get; set; }

        /// <summary>
        /// 暱稱
        /// </summary>
        public string Nickname { get; set; } = string.Empty;

        /// <summary>
        /// 手機號碼
        /// </summary>
        public string? Phone { get; set; }

        /// <summary>
        /// 註冊日期
        /// </summary>
        public DateTime RegisterDate { get; set; }

        /// <summary>
        /// 最後登入日期
        /// </summary>
        public DateTime? LastLoginDate { get; set; }

        /// <summary>
        /// 是否為臨時會員
        /// </summary>
        public bool IsTemp { get; set; }

        /// <summary>
        /// 會員狀態
        /// </summary>
        public int StatusId { get; set; }
    }
}