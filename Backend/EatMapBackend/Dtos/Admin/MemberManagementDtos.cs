using System.ComponentModel.DataAnnotations;

namespace EatMapBackend.Dtos.Admin
{
    /// <summary>
    /// 創建會員 DTO
    /// </summary>
    public class CreateMemberDto
    {
        [Required(ErrorMessage = "暱稱為必填欄位")]
        [StringLength(50, MinimumLength = 1, ErrorMessage = "暱稱長度必須在1-50字元之間")]
        public string Nickname { get; set; } = string.Empty;
        
        [Required(ErrorMessage = "手機號碼為必填欄位")]
        [Phone(ErrorMessage = "請輸入有效的手機號碼")]
        [RegularExpression(@"^09\d{8}$", ErrorMessage = "請輸入有效的台灣手機號碼 (09xxxxxxxx)")]
        public string PhoneNumber { get; set; } = string.Empty;
        
        // 注意：Member 模型目前沒有 Email 屬性，此欄位保留供未來使用
        [EmailAddress(ErrorMessage = "請輸入有效的電子郵件格式")]
        public string? Email { get; set; }
        
        public DateTime? BirthDate { get; set; }
        
        [StringLength(500, ErrorMessage = "備註長度不能超過 500 個字元")]
        public string? Note { get; set; }
        
        [Range(1, int.MaxValue, ErrorMessage = "等級必須大於 0")]
        public int Level { get; set; } = 1;
        
        public int StatusId { get; set; } = 1;
    }

    /// <summary>
    /// 更新會員狀態 DTO
    /// </summary>
    public class UpdateMemberStatusDto
    {
        [Required]
        public int StatusId { get; set; }
        
        public string? Reason { get; set; }
    }

    /// <summary>
    /// 更新會員等級 DTO
    /// </summary>
    public class UpdateMemberLevelDto
    {
        [Required]
        [Range(1, int.MaxValue, ErrorMessage = "等級必須大於 0")]
        public int Level { get; set; }
        
        public string? Reason { get; set; }
    }

    /// <summary>
    /// 更新會員基本資料 DTO
    /// </summary>
    public class UpdateMemberProfileDto
    {
        [StringLength(50, ErrorMessage = "暱稱長度不能超過 50 個字元")]
        public string? Nickname { get; set; }
        
        [Url(ErrorMessage = "頭像必須是有效的 URL")]
        public string? Avatar { get; set; }
        
        [RegularExpression(@"^#([A-Fa-f0-9]{6}|[A-Fa-f0-9]{3})$", ErrorMessage = "頭像邊框顏色必須是有效的十六進制顏色代碼")]
        public string? AvatarBorderColor { get; set; }
        
        public DateTime? BirthDate { get; set; }
        
        [StringLength(500, ErrorMessage = "備註長度不能超過 500 個字元")]
        public string? Note { get; set; }
    }

    /// <summary>
    /// 轉換臨時會員 DTO
    /// </summary>
    public class ConvertTempMemberDto
    {
        [StringLength(50, ErrorMessage = "暱稱長度不能超過 50 個字元")]
        public string? Nickname { get; set; }
        
        [Phone(ErrorMessage = "請輸入有效的電話號碼")]
        [StringLength(20, ErrorMessage = "電話號碼長度不能超過 20 個字元")]
        public string? Phone { get; set; }
        
        public int? StatusId { get; set; }
        
        public string? Note { get; set; }
    }

    /// <summary>
    /// 會員統計 DTO
    /// </summary>
    public class MemberStatisticsDto
    {
        public int TotalMembers { get; set; }
        public int ActiveMembers { get; set; }
        public int InactiveMembers { get; set; }
        public int TempMembers { get; set; }
        public int BlacklistedMembers { get; set; }
        public int NewMembersThisMonth { get; set; }
        public Dictionary<string, int> MembersByLevel { get; set; } = new();
        public Dictionary<string, int> MembersByStatus { get; set; } = new();
        public List<MemberRegistrationTrendDto> RegistrationTrend { get; set; } = new();
    }

    /// <summary>
    /// 會員註冊趨勢 DTO
    /// </summary>
    public class MemberRegistrationTrendDto
    {
        public string Date { get; set; } = string.Empty;
        public int Count { get; set; }
        public int TempCount { get; set; }
        public int RegularCount { get; set; }
    }

    /// <summary>
    /// 會員詳細資料 DTO（包含登入資訊和操作日誌）
    /// </summary>
    public class MemberDetailDto
    {
        public int MemberId { get; set; }
        public string Nickname { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string? Avatar { get; set; }
        public string? AvatarBorderColor { get; set; }
        public DateTime RegisterDate { get; set; }
        public DateTime? BirthDate { get; set; }
        public int Points { get; set; }
        public int Level { get; set; }
        public DateTime? LastLoginDate { get; set; }
        public int StatusId { get; set; }
        public bool IsTemp { get; set; }
        public string? Note { get; set; }
        
        // 登入資訊
        public List<MemberLoginDto> LoginMethods { get; set; } = new();
        
        // 最近操作日誌
        public List<MemberActionLogDto> RecentActions { get; set; } = new();
        
        // 統計資訊
        public MemberStatsSummaryDto Stats { get; set; } = new();
    }

    /// <summary>
    /// 會員登入方式 DTO
    /// </summary>
    public class MemberLoginDto
    {
        public int MemberLoginId { get; set; }
        public string LoginProvider { get; set; } = string.Empty;
        public string ProviderKey { get; set; } = string.Empty;
        public bool Verified { get; set; }
        public DateTime BindDate { get; set; }
        public string? BiometricType { get; set; }
        public string? DeviceId { get; set; }
        public bool IsLocked { get; set; }
        public DateTime? LockoutEnd { get; set; }
        public int FailedLoginAttempts { get; set; }
    }

    /// <summary>
    /// 會員操作日誌 DTO
    /// </summary>
    public class MemberActionLogDto
    {
        public int LogId { get; set; }
        public string Action { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string TargetType { get; set; } = string.Empty;
        public int? TargetId { get; set; }
        public string Ip { get; set; } = string.Empty;
        public string UserAgent { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public DateTime CreatedDate { get; set; }
    }

    /// <summary>
    /// 會員統計摘要 DTO
    /// </summary>
    public class MemberStatsSummaryDto
    {
        public int TotalLogins { get; set; }
        public int TotalActions { get; set; }
        public DateTime? LastLoginDate { get; set; }
        public DateTime? LastActionDate { get; set; }
        public int LoginMethodsCount { get; set; }
        public bool HasFailedLogins { get; set; }
        public int DaysSinceRegistration { get; set; }
    }

    /// <summary>
    /// 會員操作日誌查詢參數 DTO
    /// </summary>
    public class MemberActionLogQueryDto
    {
        public int? MemberId { get; set; }
        public string? Action { get; set; }
        public string? Status { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 20;
    }

    /// <summary>
    /// 重置會員登入狀態 DTO
    /// </summary>
    public class ResetMemberLoginDto
    {
        [Required(ErrorMessage = "必須指定登入方式ID")]
        public int MemberLoginId { get; set; }
        
        public string? Reason { get; set; }
    }

    /// <summary>
    /// 會員安全資訊 DTO
    /// </summary>
    public class MemberSecurityInfoDto
    {
        public int MemberId { get; set; }
        public string Nickname { get; set; } = string.Empty;
        public List<MemberLoginDto> LoginMethods { get; set; } = new();
        public List<SecurityEventDto> RecentSecurityEvents { get; set; } = new();
        public bool HasSuspiciousActivity { get; set; }
        public int FailedLoginCount { get; set; }
        public DateTime? LastSuccessfulLogin { get; set; }
    }

    /// <summary>
    /// 安全事件 DTO
    /// </summary>
    public class SecurityEventDto
    {
        public DateTime EventTime { get; set; }
        public string EventType { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string IpAddress { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
    }
}