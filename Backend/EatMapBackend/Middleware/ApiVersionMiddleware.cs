using EatMapBackend.Common;
using Microsoft.AspNetCore.Mvc;

namespace EatMapBackend.Middleware
{
    /// <summary>
    /// API 版本控制中介軟體
    /// API Version Control Middleware
    /// </summary>
    public class ApiVersionMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<ApiVersionMiddleware> _logger;

        public ApiVersionMiddleware(RequestDelegate next, ILogger<ApiVersionMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            var path = context.Request.Path.Value;
            
            if (!string.IsNullOrEmpty(path) && path.StartsWith("/api/"))
            {
                // 獲取當前路徑對應的 API 版本
                var version = ApiVersionConfiguration.GetVersionByPath(path);
                
                // 設定版本資訊到 HttpContext
                context.Items["ApiVersion"] = version;
                
                // 檢查是否為棄用版本
                if (ApiVersionConfiguration.IsVersionDeprecated(version))
                {
                    var deprecationInfo = ApiVersionConfiguration.GetDeprecationInfo(version);
                    if (deprecationInfo != null)
                    {
                        // 添加棄用警告標頭
                        context.Response.Headers["X-API-Deprecated"] = "true";
                        context.Response.Headers["X-API-Deprecation-Date"] = deprecationInfo.DeprecationDate.ToString("yyyy-MM-dd");
                        context.Response.Headers["X-API-Sunset-Date"] = deprecationInfo.SunsetDate.ToString("yyyy-MM-dd");
                        context.Response.Headers["X-API-Replacement-Version"] = deprecationInfo.ReplacementVersion.ToString();
                        context.Response.Headers["X-API-Deprecation-Message"] = deprecationInfo.Message;
                        
                        _logger.LogWarning("Deprecated API accessed: {Path} (Version: {Version})", path, version);
                    }
                }

                // 添加當前版本資訊到回應標頭
                context.Response.Headers["X-API-Version"] = version.ToString();
                
                // 如果是舊版 API，添加新版 API 路徑建議
                if (path.StartsWith("/api/MemberAccount"))
                {
                    var httpMethod = context.Request.Method;
                    var mapping = ApiRouteMapping.GetNewControllerAction(httpMethod, path);
                    if (mapping.HasValue)
                    {
                        var newPath = ApiRouteMapping.GetNewApiPath(mapping.Value.Controller, mapping.Value.Action);
                        if (!string.IsNullOrEmpty(newPath))
                        {
                            context.Response.Headers["X-API-New-Path"] = newPath;
                        }
                    }
                }
            }

            await _next(context);
        }
    }

    /// <summary>
    /// API 版本中介軟體擴展方法
    /// API Version Middleware Extension Methods
    /// </summary>
    public static class ApiVersionMiddlewareExtensions
    {
        /// <summary>
        /// 使用 API 版本控制中介軟體
        /// Use API Version Control Middleware
        /// </summary>
        /// <param name="builder">應用程式建構器</param>
        /// <returns>應用程式建構器</returns>
        public static IApplicationBuilder UseCustomApiVersioning(this IApplicationBuilder builder)
        {
            return builder.UseMiddleware<ApiVersionMiddleware>();
        }
    }
}