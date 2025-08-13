using System.Net;
using System.Text.Json;
using EatMapBackend.Common;
using Microsoft.EntityFrameworkCore;

namespace EatMapBackend.Middleware
{
    public class GlobalExceptionMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<GlobalExceptionMiddleware> _logger;

        public GlobalExceptionMiddleware(RequestDelegate next, ILogger<GlobalExceptionMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (Exception ex)
            {
                await HandleExceptionAsync(context, ex, _logger);
            }
        }

        private static async Task HandleExceptionAsync(HttpContext context, Exception exception, ILogger logger)
        {
            // 記錄詳細的錯誤資訊
            var errorId = Guid.NewGuid().ToString();
            var requestPath = context.Request.Path.Value ?? "Unknown";
            var requestMethod = context.Request.Method;
            var userAgent = context.Request.Headers["User-Agent"].ToString();
            var remoteIp = context.Connection.RemoteIpAddress?.ToString() ?? "Unknown";

            logger.LogError(exception, 
                "Global Exception Handler - ErrorId: {ErrorId}, Path: {Path}, Method: {Method}, IP: {IP}, UserAgent: {UserAgent}, Exception: {ExceptionType}, Message: {Message}",
                errorId, requestPath, requestMethod, remoteIp, userAgent, exception.GetType().Name, exception.Message);

            // 建立統一的錯誤回應格式
            var errorData = GetErrorData(exception, errorId, context.RequestServices.GetService<IWebHostEnvironment>());
            var response = ApiResponse<object>.CreateFailure(
                GetUserFriendlyMessage(exception), 
                new List<string> { exception.Message }
            );
            
            // 設定錯誤詳細資訊
            response.Data = errorData;

            context.Response.ContentType = "application/json";
            context.Response.StatusCode = GetStatusCode(exception);

            // 確保回應格式與現有系統一致
            var jsonResponse = JsonSerializer.Serialize(response, new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
                WriteIndented = false
            });

            await context.Response.WriteAsync(jsonResponse);
        }

        private static string GetUserFriendlyMessage(Exception exception)
        {
            return exception switch
            {
                ArgumentNullException => "必要參數不能為空",
                ArgumentException => "請求參數無效",
                UnauthorizedAccessException => "未授權的存取",
                KeyNotFoundException => "找不到請求的資源",
                InvalidOperationException => "操作無效",
                TimeoutException => "請求逾時",
                DbUpdateConcurrencyException => "資料已被其他使用者修改，請重新整理後再試",
                DbUpdateException => "資料更新失敗",
                FormatException => "資料格式錯誤",
                OverflowException => "數值超出範圍",
                NotSupportedException => "不支援的操作",
                FileNotFoundException => "找不到指定的檔案",
                DirectoryNotFoundException => "找不到指定的目錄",
                IOException => "檔案操作失敗",
                _ => "伺服器發生錯誤，請稍後再試"
            };
        }

        private static int GetStatusCode(Exception exception)
        {
            return exception switch
            {
                ArgumentNullException => (int)HttpStatusCode.BadRequest,
                ArgumentException => (int)HttpStatusCode.BadRequest,
                UnauthorizedAccessException => (int)HttpStatusCode.Unauthorized,
                KeyNotFoundException => (int)HttpStatusCode.NotFound,
                InvalidOperationException => (int)HttpStatusCode.BadRequest,
                TimeoutException => (int)HttpStatusCode.RequestTimeout,
                DbUpdateConcurrencyException => (int)HttpStatusCode.Conflict,
                DbUpdateException => (int)HttpStatusCode.BadRequest,
                FormatException => (int)HttpStatusCode.BadRequest,
                OverflowException => (int)HttpStatusCode.BadRequest,
                NotSupportedException => (int)HttpStatusCode.BadRequest,
                FileNotFoundException => (int)HttpStatusCode.NotFound,
                DirectoryNotFoundException => (int)HttpStatusCode.NotFound,
                IOException => (int)HttpStatusCode.InternalServerError,
                _ => (int)HttpStatusCode.InternalServerError
            };
        }

        private static object? GetErrorData(Exception exception, string errorId, IWebHostEnvironment? environment)
        {
            var errorData = new Dictionary<string, object>
            {
                ["errorId"] = errorId,
                ["timestamp"] = DateTime.UtcNow.ToString("yyyy-MM-ddTHH:mm:ss.fffZ")
            };

            // 在開發環境中提供更詳細的錯誤資訊
            if (environment?.IsDevelopment() == true)
            {
                errorData["exceptionType"] = exception.GetType().Name;
                errorData["stackTrace"] = exception.StackTrace ?? "No stack trace available";
                
                if (exception.InnerException != null)
                {
                    errorData["innerException"] = new
                    {
                        type = exception.InnerException.GetType().Name,
                        message = exception.InnerException.Message
                    };
                }
            }

            return errorData;
        }
    }

    public static class GlobalExceptionMiddlewareExtensions
    {
        public static IApplicationBuilder UseGlobalExceptionHandling(this IApplicationBuilder builder)
        {
            return builder.UseMiddleware<GlobalExceptionMiddleware>();
        }
    }
}