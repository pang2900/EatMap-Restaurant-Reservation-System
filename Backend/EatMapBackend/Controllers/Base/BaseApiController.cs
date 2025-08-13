using Microsoft.AspNetCore.Mvc;
using EatMapBackend.Models;
using EatMapBackend.Common;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace EatMapBackend.Controllers.Base
{
    public abstract class BaseApiController : ControllerBase
    {
        protected readonly EatMapV2Context _context;
        protected readonly ILogger _logger;

        protected BaseApiController(EatMapV2Context context, ILogger logger)
        {
            _context = context;
            _logger = logger;
        }

        #region Standard Response Methods

        protected IActionResult SuccessResponse(string message, object? data = null)
        {
            return Ok(ApiResponse<object>.CreateSuccess(data, message));
        }

        protected IActionResult SuccessResponseWithoutData(string message)
        {
            return Ok(ApiResponse.SuccessWithoutData(message));
        }

        protected IActionResult ErrorResponse(string message, object? data = null, int statusCode = 400)
        {
            var response = ApiResponse<object>.CreateFailure(message);
            response.Data = data;

            return statusCode switch
            {
                400 => BadRequest(response),
                401 => Unauthorized(response),
                403 => Forbid(),
                404 => NotFound(response),
                409 => Conflict(response),
                500 => StatusCode(500, response),
                _ => BadRequest(response)
            };
        }

        protected IActionResult ErrorResponseWithoutData(string message, int statusCode = 400)
        {
            var response = ApiResponse.Failure(message);

            return statusCode switch
            {
                400 => BadRequest(response),
                401 => Unauthorized(response),
                403 => Forbid(),
                404 => NotFound(response),
                409 => Conflict(response),
                500 => StatusCode(500, response),
                _ => BadRequest(response)
            };
        }

        protected IActionResult ValidationErrorResponse(string message = "輸入資料驗證失敗")
        {
            var errors = ModelState.Values
                .SelectMany(v => v.Errors)
                .Select(e => e.ErrorMessage)
                .ToList();

            return BadRequest(ApiResponse<object>.CreateFailure(message, errors));
        }

        #endregion

        #region Helper Methods

        protected int? GetMemberIdFromClaims()
        {
            // 嘗試多種可能的 claim 類型以確保兼容性
            var memberIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value ??
                               User.FindFirst("sub")?.Value ??
                               User.FindFirst(System.IdentityModel.Tokens.Jwt.JwtRegisteredClaimNames.Sub)?.Value;
            
            if (int.TryParse(memberIdClaim, out var memberId))
            {
                _logger.LogInformation("GetMemberIdFromClaims - 成功獲取會員ID: {MemberId}", memberId);
                return memberId;
            }
            
            _logger.LogWarning("GetMemberIdFromClaims - 無法獲取會員ID，Claims: {Claims}", 
                string.Join(", ", User.Claims.Select(c => $"{c.Type}={c.Value}")));
            return null;
        }

        protected static string NormalizePhone(string raw)
        {
            if (string.IsNullOrWhiteSpace(raw)) return raw;
            var p = raw.Trim();
            if (p.StartsWith("+886")) p = "0" + p.Substring(4);
            return p;
        }

        protected async Task<string> GenerateAndSaveVerificationCode(string target, string type)
        {
            var code = "000000"; // For testing purposes
            var verificationCode = new VerificationCode
            {
                Target = target,
                Code = code,
                Type = type,
                CreatedDate = DateTime.UtcNow,
                ExpireDate = DateTime.UtcNow.AddMinutes(10),
                IsUsed = false
            };

            _context.VerificationCodes.Add(verificationCode);
            await _context.SaveChangesAsync();
            return code;
        }

        protected async Task LogMemberAction(int? memberId, string action, string description, 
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