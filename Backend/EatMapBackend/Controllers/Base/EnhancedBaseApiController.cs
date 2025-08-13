using Microsoft.AspNetCore.Mvc;
using EatMapBackend.Models;
using EatMapBackend.Common;
using System.Security.Claims;
using Microsoft.EntityFrameworkCore;

namespace EatMapBackend.Controllers.Base
{
    /// <summary>
    /// 增強版 API 控制器基礎類別，提供統一的回應處理和工具方法
    /// </summary>
    [ApiController]
    public abstract class EnhancedBaseApiController : ControllerBase
    {
        protected readonly EatMapV2Context _context;
        protected readonly ILogger _logger;
        
        protected EnhancedBaseApiController(EatMapV2Context context, ILogger logger)
        {
            _context = context;
            _logger = logger;
        }
        
        #region 成功回應方法
        
        /// <summary>
        /// 返回成功回應
        /// </summary>
        protected IActionResult SuccessResponse<T>(T data, string message = "操作成功")
        {
            return Ok(EnhancedApiResponse<T>.CreateSuccess(data, message));
        }
        
        /// <summary>
        /// 返回成功回應 (無資料)
        /// </summary>
        protected IActionResult SuccessResponse(string message = "操作成功")
        {
            return Ok(EnhancedApiResponse<object>.CreateSuccess(null, message));
        }
        
        /// <summary>
        /// 返回分頁成功回應
        /// </summary>
        protected IActionResult PagedSuccessResponse<T>(EnhancedPagedResult<T> pagedResult, string message = "查詢成功")
        {
            return Ok(EnhancedApiResponse<EnhancedPagedResult<T>>.CreateSuccess(pagedResult, message));
        }
        
        #endregion
        
        #region 錯誤回應方法
        
        /// <summary>
        /// 返回錯誤回應
        /// </summary>
        protected IActionResult ErrorResponse(string message, int statusCode = 400, object? errors = null)
        {
            var response = EnhancedApiResponse<object>.CreateFailure(message, errors);
            
            return statusCode switch
            {
                400 => BadRequest(response),
                401 => Unauthorized(response),
                403 => StatusCode(403, response),
                404 => NotFound(response),
                409 => Conflict(response),
                422 => UnprocessableEntity(response),
                500 => StatusCode(500, response),
                _ => BadRequest(response)
            };
        }
        
        /// <summary>
        /// 返回驗證錯誤回應
        /// </summary>
        protected IActionResult ValidationErrorResponse(string message = "輸入資料驗證失敗")
        {
            var errors = ModelState.Values
                .SelectMany(v => v.Errors)
                .Select(e => e.ErrorMessage)
                .ToList();
            
            return ErrorResponse(message, 400, errors);
        }
        
        /// <summary>
        /// 返回未找到錯誤回應
        /// </summary>
        protected IActionResult NotFoundErrorResponse(string entityName = "資源")
        {
            return ErrorResponse($"{entityName}不存在", 404);
        }
        
        /// <summary>
        /// 返回未授權錯誤回應
        /// </summary>
        protected IActionResult UnauthorizedErrorResponse(string message = "未授權的存取")
        {
            return ErrorResponse(message, 401);
        }
        
        #endregion
        
        #region 權限檢查方法
        
        /// <summary>
        /// 從 Claims 中獲取會員 ID
        /// </summary>
        protected int? GetMemberIdFromClaims()
        {
            var memberIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            return int.TryParse(memberIdClaim, out var memberId) ? memberId : null;
        }
        
        /// <summary>
        /// 要求會員 ID，如果無效則返回錯誤回應
        /// </summary>
        protected IActionResult? RequireMemberId(out int memberId)
        {
            var memberIdNullable = GetMemberIdFromClaims();
            if (memberIdNullable.HasValue)
            {
                memberId = memberIdNullable.Value;
                return null; // 表示成功
            }
            
            memberId = 0;
            return UnauthorizedErrorResponse("無效的會員ID");
        }
        
        /// <summary>
        /// 使用會員 ID 執行操作
        /// </summary>
        protected async Task<IActionResult> WithMemberIdAsync(Func<int, Task<IActionResult>> action)
        {
            var unauthorizedResult = RequireMemberId(out int memberId);
            if (unauthorizedResult != null)
                return unauthorizedResult;
            
            return await action(memberId);
        }
        
        /// <summary>
        /// 檢查是否為系統管理員
        /// </summary>
        protected bool IsSystemAdmin()
        {
            return User.IsInRole("admin") || User.IsInRole("SystemAdmin");
        }
        
        #endregion
        
        #region 異常處理方法
        
        /// <summary>
        /// 處理異常並返回適當的錯誤回應
        /// </summary>
        protected IActionResult HandleException(Exception ex, string defaultMessage = "操作失敗")
        {
            _logger.LogError(ex, "API 操作發生異常: {Message}", ex.Message);
            
            return ex switch
            {
                ArgumentException => ErrorResponse(ex.Message, 400),
                UnauthorizedAccessException => ErrorResponse(ex.Message, 401),
                KeyNotFoundException => ErrorResponse(ex.Message, 404),
                InvalidOperationException => ErrorResponse(ex.Message, 409),
                _ => ErrorResponse(defaultMessage, 500)
            };
        }
        
        #endregion
        
        #region 分頁處理方法
        
        /// <summary>
        /// 處理分頁請求
        /// </summary>
        protected async Task<IActionResult> HandlePagedRequestAsync<T>(
            Func<Task<EnhancedPagedResult<T>>> operation,
            string successMessage = "查詢成功")
        {
            try
            {
                var result = await operation();
                return PagedSuccessResponse(result, successMessage);
            }
            catch (Exception ex)
            {
                return HandleException(ex, "分頁查詢失敗");
            }
        }
        
        /// <summary>
        /// 建立分頁結果的通用方法
        /// </summary>
        protected async Task<EnhancedPagedResult<T>> CreatePagedResultAsync<T>(
            IQueryable<T> query, 
            int pageNumber, 
            int pageSize)
        {
            var totalCount = await query.CountAsync();
            var items = await query
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();
            
            return new EnhancedPagedResult<T>(items, totalCount, pageNumber, pageSize);
        }
        
        #endregion
        
        #region 輔助方法
        
        /// <summary>
        /// 標準化手機號碼
        /// </summary>
        protected static string NormalizePhone(string raw)
        {
            if (string.IsNullOrWhiteSpace(raw)) return raw;
            var p = raw.Trim();
            if (p.StartsWith("+886")) p = "0" + p.Substring(4);
            return p;
        }
        
        /// <summary>
        /// 記錄會員操作日誌
        /// </summary>
        protected async Task LogMemberActionAsync(int? memberId, string action, string description, 
            string entityType = "Member", int? entityId = null, string status = "Success")
        {
            try
            {
                var log = new MemberActionLog
                {
                    MemberId = memberId,
                    Action = action,
                    Description = description,
                    TargetType = entityType,
                    TargetId = entityId,
                    Status = status,
                    CreatedDate = DateTime.UtcNow,
                    Ip = HttpContext?.Connection?.RemoteIpAddress?.ToString() ?? "Unknown",
                    UserAgent = HttpContext?.Request?.Headers["User-Agent"].ToString() ?? "Unknown"
                };

                _context.MemberActionLogs.Add(log);
                await _context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to log member action: {Action} for member {MemberId}", action, memberId);
                // Don't throw here to avoid breaking the main operation
            }
        }
        
        #endregion
    }
}