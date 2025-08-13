using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using EatMapBackend.Controllers.Base;
using EatMapBackend.Models;
using EatMapBackend.Services;
using System.Security.Claims;

namespace EatMapBackend.Controllers.Member
{
    [ApiController]
    [Route("api/member/avatar")]
    [Authorize]
    public class MemberAvatarController : BaseApiController
    {
        private readonly IFileUploadService _fileUploadService;

        public MemberAvatarController(
            EatMapV2Context context, 
            ILogger<MemberAvatarController> logger,
            IFileUploadService fileUploadService) 
            : base(context, logger)
        {
            _fileUploadService = fileUploadService;
        }

        [HttpPost("upload")]
        public async Task<IActionResult> UploadAvatar(IFormFile file)
        {
            try
            {
                // 檢查是否已認證
                if (!User.Identity.IsAuthenticated)
                {
                    _logger.LogWarning("用戶未認證");
                    return ErrorResponse("用戶未認證", statusCode: 401);
                }
                
                // 從 JWT Token 中獲取會員 ID (嘗試多個可能的 claim 名稱)
                var memberIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value ??
                                   User.FindFirst("MemberId")?.Value ?? 
                                   User.FindFirst("nameid")?.Value ?? 
                                   User.FindFirst("sub")?.Value;
                
                _logger.LogInformation("找到的會員 ID Claim: {MemberIdClaim}", memberIdClaim);
                
                if (string.IsNullOrEmpty(memberIdClaim))
                {
                    _logger.LogWarning("無法找到會員 ID claim");
                    return ErrorResponse("無法識別會員身份 - 缺少會員 ID", statusCode: 401);
                }
                
                if (!int.TryParse(memberIdClaim, out int memberId))
                {
                    _logger.LogWarning("無法解析會員 ID 為整數，Claim 值: {MemberIdClaim}", memberIdClaim);
                    return ErrorResponse("無法識別會員身份 - ID 格式錯誤", statusCode: 401);
                }

                // 驗證檔案
                if (file == null || file.Length == 0)
                {
                    return ErrorResponse("請選擇要上傳的檔案", statusCode: 400);
                }

                if (!_fileUploadService.ValidateImageFile(file))
                {
                    return ErrorResponse("檔案格式不正確，請選擇 JPG 或 PNG 格式的圖片，且大小不超過 2MB", statusCode: 400);
                }

                // 查找會員
                var member = await _context.Members.FindAsync(memberId);
                if (member == null)
                {
                    return ErrorResponse("會員不存在", statusCode: 404);
                }

                // 上傳檔案
                var fileName = await _fileUploadService.UploadAvatarAsync(file, memberId);
                
                // 更新會員頭像資訊
                member.Avatar = fileName;
                _context.Entry(member).State = EntityState.Modified;
                await _context.SaveChangesAsync();

                // 記錄操作日誌
                await LogMemberAction(memberId, "UploadAvatar", "會員頭像已更新", "Member", memberId);

                var result = new
                {
                    AvatarUrl = _fileUploadService.GetAvatarUrl(fileName),
                    FileName = fileName
                };

                return SuccessResponse("頭像上傳成功", result);
            }
            catch (ArgumentException ex)
            {
                _logger.LogWarning(ex, "頭像上傳驗證失敗");
                return ErrorResponse(ex.Message, statusCode: 400);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "頭像上傳時發生錯誤");
                return ErrorResponse("頭像上傳失敗，請稍後再試", statusCode: 500);
            }
        }

        [HttpDelete]
        public async Task<IActionResult> DeleteAvatar()
        {
            try
            {
                // 從 JWT Token 中獲取會員 ID (嘗試多個可能的 claim 名稱)
                var memberIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value ??
                                   User.FindFirst("MemberId")?.Value ?? 
                                   User.FindFirst("nameid")?.Value ?? 
                                   User.FindFirst("sub")?.Value;
                if (string.IsNullOrEmpty(memberIdClaim) || !int.TryParse(memberIdClaim, out int memberId))
                {
                    return ErrorResponse("無法識別會員身份", statusCode: 401);
                }

                // 查找會員
                var member = await _context.Members.FindAsync(memberId);
                if (member == null)
                {
                    return ErrorResponse("會員不存在", statusCode: 404);
                }

                // 刪除檔案
                if (!string.IsNullOrEmpty(member.Avatar))
                {
                    await _fileUploadService.DeleteAvatarAsync(member.Avatar);
                }

                // 更新會員頭像資訊
                member.Avatar = null;
                member.AvatarBorderColor = null;
                _context.Entry(member).State = EntityState.Modified;
                await _context.SaveChangesAsync();

                // 記錄操作日誌
                await LogMemberAction(memberId, "DeleteAvatar", "會員頭像已刪除", "Member", memberId);

                return SuccessResponse("頭像已刪除");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "刪除頭像時發生錯誤");
                return ErrorResponse("刪除頭像失敗，請稍後再試", statusCode: 500);
            }
        }



        [HttpGet("{memberId}")]
        [AllowAnonymous]
        public async Task<IActionResult> GetAvatar(int memberId)
        {
            try
            {
                var member = await _context.Members.FindAsync(memberId);
                if (member == null)
                {
                    return ErrorResponse("會員不存在", statusCode: 404);
                }

                var result = new
                {
                    AvatarUrl = string.IsNullOrEmpty(member.Avatar) ? null : _fileUploadService.GetAvatarUrl(member.Avatar),
                    AvatarBorderColor = member.AvatarBorderColor
                };

                return SuccessResponse("查詢成功", result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"查詢會員頭像時發生錯誤: {memberId}");
                return ErrorResponse("查詢失敗", statusCode: 500);
            }
        }
    }
}