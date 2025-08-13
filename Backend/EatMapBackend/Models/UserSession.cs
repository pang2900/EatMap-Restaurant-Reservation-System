
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace EatMapBackend.Models
{
    /// <summary>
    /// 用戶會話管理表，用於追蹤登入狀態和自動登出
    /// </summary>
    [Table("UserSessions")]
    [Index(nameof(MemberId), Name = "IX_UserSessions_MemberId")]
    [Index(nameof(TokenHash), Name = "IX_UserSessions_TokenHash")]
    [Index(nameof(ExpiresAt), Name = "IX_UserSessions_ExpiresAt")]
    [Index(nameof(IsLoggedOut), Name = "IX_UserSessions_IsLoggedOut")]
    public class UserSession
    {
        /// <summary>
        /// 會話ID，主鍵
        /// </summary>
        [Key]
        [Column("SessionId")]
        public int SessionId { get; set; }

        /// <summary>
        /// 會員ID，外鍵關聯到Members表
        /// </summary>
        [Column("MemberId")]
        public int MemberId { get; set; }

        /// <summary>
        /// JWT Token的雜湊值，用於識別會話
        /// </summary>
        [Required]
        [StringLength(100)]
        [Column("TokenHash")]
        public string TokenHash { get; set; }

        /// <summary>
        /// 設備資訊（User-Agent等）
        /// </summary>
        [StringLength(500)]
        [Column("DeviceInfo")]
        public string? DeviceInfo { get; set; }

        /// <summary>
        /// IP地址
        /// </summary>
        [StringLength(45)]
        [Column("IpAddress")]
        public string? IpAddress { get; set; }

        /// <summary>
        /// 會話創建時間
        /// </summary>
        [Column("CreatedAt")]
        public DateTime CreatedAt { get; set; }

        /// <summary>
        /// 最後活動時間
        /// </summary>
        [Column("LastActivityAt")]
        public DateTime LastActivityAt { get; set; }

        /// <summary>
        /// 會話過期時間
        /// </summary>
        [Column("ExpiresAt")]
        public DateTime ExpiresAt { get; set; }

        /// <summary>
        /// 是否已登出
        /// </summary>
        [Column("IsLoggedOut")]
        public bool IsLoggedOut { get; set; } = false;

        /// <summary>
        /// 登出時間
        /// </summary>
        [Column("LoggedOutAt")]
        public DateTime? LoggedOutAt { get; set; }

        [ForeignKey(nameof(MemberId))]
        [InverseProperty("UserSessions")]
        public virtual Member Member { get; set; }
    }
}
