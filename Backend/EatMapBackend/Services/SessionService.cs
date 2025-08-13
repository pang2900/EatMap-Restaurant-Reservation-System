using EatMapBackend.Models;
using EatMapBackend.Services.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Security.Cryptography;
using System.Text;

namespace EatMapBackend.Services
{
    /// <summary>
    /// 會話管理服務實作
    /// </summary>
    public class SessionService : ISessionService
    {
        private readonly EatMapV2Context _context;
        private readonly ILogger<SessionService> _logger;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private const int SessionTimeoutMinutes = 30; // 30分鐘無活動自動登出
        
        public SessionService(EatMapV2Context context, ILogger<SessionService> logger, IHttpContextAccessor httpContextAccessor)
        {
            _context = context;
            _logger = logger;
            _httpContextAccessor = httpContextAccessor;
        }
        
        /// <summary>
        /// 創建或更新會話
        /// </summary>
        public async Task<UserSession> CreateOrUpdateSessionAsync(int memberId, string token, string? deviceInfo = null, string? ipAddress = null)
        {
            try
            {
                var httpContext = _httpContextAccessor.HttpContext;
                var remoteIpAddress = httpContext?.Connection.RemoteIpAddress?.ToString();
                var userAgent = httpContext?.Request.Headers["User-Agent"].ToString();

                var tokenHash = GenerateTokenHash(token);
                var now = DateTime.UtcNow;
                
                // 檢查是否已存在相同的會話
                var existingSession = await _context.UserSessions
                    .FirstOrDefaultAsync(s => s.MemberId == memberId && s.TokenHash == tokenHash && !s.IsLoggedOut);
                
                if (existingSession != null)
                {
                    // 更新現有會話
                    existingSession.LastActivityAt = now;
                    existingSession.ExpiresAt = now.AddMinutes(SessionTimeoutMinutes);
                    existingSession.DeviceInfo = userAgent ?? existingSession.DeviceInfo;
                    existingSession.IpAddress = remoteIpAddress ?? existingSession.IpAddress;
                    
                    _context.Entry(existingSession).State = EntityState.Modified;
                    await _context.SaveChangesAsync();
                    
                    return existingSession;
                }
                
                // 創建新會話
                var session = new UserSession
                {
                    MemberId = memberId,
                    TokenHash = tokenHash,
                    DeviceInfo = userAgent,
                    IpAddress = remoteIpAddress,
                    CreatedAt = now,
                    LastActivityAt = now,
                    ExpiresAt = now.AddMinutes(SessionTimeoutMinutes),
                    IsLoggedOut = false
                };
                
                _context.UserSessions.Add(session);
                await _context.SaveChangesAsync();
                
                _logger.LogInformation("Created new session for member {MemberId}", memberId);
                return session;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating/updating session for member {MemberId}", memberId);
                throw;
            }
        }
        
        /// <summary>
        /// 更新會話活動時間
        /// </summary>
        public async Task UpdateSessionActivityAsync(string token)
        {
            try
            {
                var tokenHash = GenerateTokenHash(token);
                var session = await _context.UserSessions
                    .FirstOrDefaultAsync(s => s.TokenHash == tokenHash && !s.IsLoggedOut);
                
                if (session != null)
                {
                    var now = DateTime.UtcNow;
                    session.LastActivityAt = now;
                    session.ExpiresAt = now.AddMinutes(SessionTimeoutMinutes);
                    
                    _context.Entry(session).State = EntityState.Modified;
                    await _context.SaveChangesAsync();
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating session activity for token hash");
                // 不拋出異常，避免影響主要業務流程
            }
        }
        
        /// <summary>
        /// 獲取會話資訊
        /// </summary>
        public async Task<UserSession?> GetSessionAsync(string token)
        {
            try
            {
                var tokenHash = GenerateTokenHash(token);
                return await _context.UserSessions
                    .Include(s => s.Member)
                    .FirstOrDefaultAsync(s => s.TokenHash == tokenHash && !s.IsLoggedOut);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting session");
                return null;
            }
        }
        
        /// <summary>
        /// 登出會話
        /// </summary>
        public async Task LogoutSessionAsync(string token)
        {
            try
            {
                var tokenHash = GenerateTokenHash(token);
                var session = await _context.UserSessions
                    .FirstOrDefaultAsync(s => s.TokenHash == tokenHash && !s.IsLoggedOut);
                
                if (session != null)
                {
                    session.IsLoggedOut = true;
                    session.LoggedOutAt = DateTime.UtcNow;
                    
                    _context.Entry(session).State = EntityState.Modified;
                    await _context.SaveChangesAsync();
                    
                    _logger.LogInformation("Logged out session for member {MemberId}", session.MemberId);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error logging out session");
                throw;
            }
        }
        
        /// <summary>
        /// 清理過期會話
        /// </summary>
        public async Task CleanupExpiredSessionsAsync()
        {
            try
            {
                var now = DateTime.UtcNow;
                var expiredSessions = await _context.UserSessions
                    .Where(s => !s.IsLoggedOut && s.ExpiresAt < now)
                    .ToListAsync();
                
                foreach (var session in expiredSessions)
                {
                    session.IsLoggedOut = true;
                    session.LoggedOutAt = now;
                }
                
                if (expiredSessions.Any())
                {
                    await _context.SaveChangesAsync();
                    _logger.LogInformation("Cleaned up {Count} expired sessions", expiredSessions.Count);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error cleaning up expired sessions");
            }
        }
        
        /// <summary>
        /// 獲取會員的所有活躍會話
        /// </summary>
        public async Task<List<UserSession>> GetMemberActiveSessionsAsync(int memberId)
        {
            try
            {
                var now = DateTime.UtcNow;
                return await _context.UserSessions
                    .Where(s => s.MemberId == memberId && !s.IsLoggedOut && s.ExpiresAt > now)
                    .OrderByDescending(s => s.LastActivityAt)
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting member active sessions for {MemberId}", memberId);
                return new List<UserSession>();
            }
        }
        
        /// <summary>
        /// 強制登出會員的所有會話
        /// </summary>
        public async Task ForceLogoutMemberAsync(int memberId)
        {
            try
            {
                var activeSessions = await _context.UserSessions
                    .Where(s => s.MemberId == memberId && !s.IsLoggedOut)
                    .ToListAsync();
                
                var now = DateTime.UtcNow;
                foreach (var session in activeSessions)
                {
                    session.IsLoggedOut = true;
                    session.LoggedOutAt = now;
                }
                
                if (activeSessions.Any())
                {
                    await _context.SaveChangesAsync();
                    _logger.LogInformation("Force logged out {Count} sessions for member {MemberId}", 
                        activeSessions.Count, memberId);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error force logging out member {MemberId}", memberId);
                throw;
            }
        }
        
        /// <summary>
        /// 延長會話過期時間
        /// </summary>
        public async Task ExtendSessionAsync(int sessionId, int extendMinutes)
        {
            try
            {
                var session = await _context.UserSessions
                    .FirstOrDefaultAsync(s => s.SessionId == sessionId && !s.IsLoggedOut);
                
                if (session != null)
                {
                    session.ExpiresAt = session.ExpiresAt.AddMinutes(extendMinutes);
                    _context.Entry(session).State = EntityState.Modified;
                    await _context.SaveChangesAsync();
                    
                    _logger.LogInformation("Extended session {SessionId} by {Minutes} minutes", sessionId, extendMinutes);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error extending session {SessionId}", sessionId);
                throw;
            }
        }
        
        /// <summary>
        /// 獲取會話詳細資訊（包含 Token 雜湊預覽）
        /// </summary>
        public async Task<UserSession?> GetSessionDetailAsync(int sessionId)
        {
            try
            {
                return await _context.UserSessions
                    .Include(s => s.Member)
                    .FirstOrDefaultAsync(s => s.SessionId == sessionId);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting session detail for {SessionId}", sessionId);
                return null;
            }
        }
        
        /// <summary>
        /// 批量登出會話
        /// </summary>
        public async Task BatchLogoutSessionsAsync(List<int> sessionIds)
        {
            try
            {
                var sessions = await _context.UserSessions
                    .Where(s => sessionIds.Contains(s.SessionId) && !s.IsLoggedOut)
                    .ToListAsync();
                
                var now = DateTime.UtcNow;
                foreach (var session in sessions)
                {
                    session.IsLoggedOut = true;
                    session.LoggedOutAt = now;
                }
                
                if (sessions.Any())
                {
                    await _context.SaveChangesAsync();
                    _logger.LogInformation("Batch logged out {Count} sessions", sessions.Count);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error batch logging out sessions");
                throw;
            }
        }

        /// <summary>
        /// 生成 Token 雜湊值
        /// </summary>
        private static string GenerateTokenHash(string token)
        {
            if (string.IsNullOrWhiteSpace(token))
            {
                throw new ArgumentException("Token cannot be null or empty", nameof(token));
            }
            
            using var sha256 = SHA256.Create();
            var hashBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(token));
            return Convert.ToBase64String(hashBytes)[..32]; // 取前32個字符
        }
    }
}