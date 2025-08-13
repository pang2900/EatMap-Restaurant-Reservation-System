using EatMapBackend.Models;

namespace EatMapBackend.Services.Interfaces
{
    /// <summary>
    /// 會話管理服務介面
    /// </summary>
    public interface ISessionService
    {
        /// <summary>
        /// 創建或更新會話
        /// </summary>
        Task<UserSession> CreateOrUpdateSessionAsync(int memberId, string token, string? deviceInfo = null, string? ipAddress = null);
        
        /// <summary>
        /// 更新會話活動時間
        /// </summary>
        Task UpdateSessionActivityAsync(string token);
        
        /// <summary>
        /// 獲取會話資訊
        /// </summary>
        Task<UserSession?> GetSessionAsync(string token);
        
        /// <summary>
        /// 登出會話
        /// </summary>
        Task LogoutSessionAsync(string token);
        
        /// <summary>
        /// 清理過期會話
        /// </summary>
        Task CleanupExpiredSessionsAsync();
        
        /// <summary>
        /// 獲取會員的所有活躍會話
        /// </summary>
        Task<List<UserSession>> GetMemberActiveSessionsAsync(int memberId);
        
        /// <summary>
        /// 強制登出會員的所有會話
        /// </summary>
        Task ForceLogoutMemberAsync(int memberId);
        
        /// <summary>
        /// 延長會話過期時間
        /// </summary>
        Task ExtendSessionAsync(int sessionId, int extendMinutes);
        
        /// <summary>
        /// 獲取會話詳細資訊（包含 Token 雜湊預覽）
        /// </summary>
        Task<UserSession?> GetSessionDetailAsync(int sessionId);
        
        /// <summary>
        /// 批量登出會話
        /// </summary>
        Task BatchLogoutSessionsAsync(List<int> sessionIds);
    }
}