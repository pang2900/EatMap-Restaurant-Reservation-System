using EatMapBackend.Services;
using EatMapBackend.Services.Interfaces;
using EatMapBackend.Middleware;

namespace EatMapBackend.Extensions
{
    /// <summary>
    /// 會話服務擴展方法
    /// </summary>
    public static class SessionServiceExtensions
    {
        /// <summary>
        /// 註冊會話相關服務
        /// </summary>
        public static IServiceCollection AddSessionServices(this IServiceCollection services)
        {
            // 註冊會話服務
            services.AddScoped<ISessionService, SessionService>();
            
            // 註冊背景清理服務
            services.AddHostedService<SessionCleanupService>();
            
            return services;
        }
        
        /// <summary>
        /// 使用會話中介軟體
        /// </summary>
        public static IApplicationBuilder UseSessionManagement(this IApplicationBuilder app)
        {
            return app.UseMiddleware<SessionMiddleware>();
        }
    }
}