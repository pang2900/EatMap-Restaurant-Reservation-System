using EatMapBackend.Services.Interfaces;
using System.IdentityModel.Tokens.Jwt;

namespace EatMapBackend.Middleware
{
    /// <summary>
    /// 會話管理中介軟體
    /// </summary>
    public class SessionMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<SessionMiddleware> _logger;

        public SessionMiddleware(RequestDelegate next, ILogger<SessionMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context, ISessionService sessionService)
        {
            // 檢查是否有 Authorization header
            var authHeader = context.Request.Headers["Authorization"].FirstOrDefault();
            if (authHeader != null && authHeader.StartsWith("Bearer "))
            {
                var token = authHeader.Substring("Bearer ".Length).Trim();
                
                try
                {
                    // 解析 JWT token 獲取會員ID
                    var handler = new JwtSecurityTokenHandler();
                    var jsonToken = handler.ReadJwtToken(token);
                    var memberIdClaim = jsonToken.Claims.FirstOrDefault(x => x.Type == "sub");
                    
                    if (memberIdClaim != null && int.TryParse(memberIdClaim.Value, out int memberId))
                    {
                        // 檢查會話是否存在且有效
                        var session = await sessionService.GetSessionAsync(token);
                        
                        if (session != null && !session.IsLoggedOut && session.ExpiresAt > DateTime.UtcNow)
                        {
                            // 更新會話活動時間
                            await sessionService.UpdateSessionActivityAsync(token);
                        }
                        else if (session != null && session.ExpiresAt <= DateTime.UtcNow)
                        {
                            // 會話已過期，自動登出
                            await sessionService.LogoutSessionAsync(token);
                            context.Response.StatusCode = 401;
                            await context.Response.WriteAsync("Session expired");
                            return;
                        }
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogWarning(ex, "Error processing session for token");
                    // 繼續處理請求，讓 JWT 驗證處理無效 token
                }
            }

            await _next(context);
        }
    }
}