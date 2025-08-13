using EatMapBackend.Dtos.Admin;
using EatMapBackend.Models;
using EatMapBackend.Services;
using Microsoft.AspNetCore.Authorization; // Added
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging; // Added
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Claims; // Added
using System.Threading.Tasks;

namespace EatMapBackend.Controllers
{
    [ApiController]
    [Route("api/admin/comments")]
    [Authorize(Roles = "admin,SystemAdmin")] // 只有Admin角色可以訪問此控制器
    public class AdminCommentsController : ControllerBase
    {
        // 管理員評論控制器 - 專注於評論審核功能
        // 管理員職責：查看評論、審核評論（通過/不通過）
        // 不提供：新增、修改、刪除評論功能
        private readonly EatMapV2Context _context;
        private readonly ILogger<AdminCommentsController> _logger; // Added
        private readonly INotificationService _notificationService;

        public AdminCommentsController(EatMapV2Context context, ILogger<AdminCommentsController> logger, INotificationService notificationService) // Modified
        {
            _context = context;
            _logger = logger; // Added
            _notificationService = notificationService;
        }

        // Helper to get MemberId from token
        private int GetCurrentMemberId()
        {
            var memberIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
            if (memberIdClaim != null && int.TryParse(memberIdClaim.Value, out int memberId))
            {
                return memberId;
            }
            throw new UnauthorizedAccessException("User is not authenticated or MemberId claim is missing.");
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<AdminCommentWithPhotosDto>>> GetComments()
        {
            _logger.LogInformation("Getting all comments with photos.");
            try
            {
                var comments = await _context.Comments
                                             .Include(c => c.Restaurant)
                                             .AsNoTracking()
                                             .ToListAsync();

                var commentIds = comments.Select(c => c.CommentId).ToList();

                var photos = await _context.CommentPhotos
                    .Where(p => p.CommentId != null && commentIds.Contains(p.CommentId.Value))
                    .AsNoTracking()
                    .ToListAsync();

                var result = comments.Select(c => new AdminCommentWithPhotosDto
                {
                    CommentId = c.CommentId,
                    RestaurantId = c.RestaurantId ?? 0,
                    RestaurantName = c.Restaurant?.Name,
                    MemberId = c.MemberId ?? 0,
                    Title = c.Title,
                    Content = c.Content,
                    EnvironmentStar = c.EnvironmentStar ?? 0,
                    FoodStar = c.FoodStar ?? 0,
                    ServiceStar = c.ServiceStar ?? 0,
                    MoneyRange = c.MoneyRange ?? 0,
                    CommentDate = c.CommentDate ?? DateTime.MinValue,
                    State = c.State,
                    StateReason = c.StateReason ?? string.Empty,
                    Photos = photos.Where(p => p.CommentId == c.CommentId).Select(p => new AdminCommentPhotoDto
                    {
                        PhotoURL = p.PhotoUrl,
                        IsPrimary = p.IsPrimary ?? false
                    }).ToList()
                }).ToList();

                return Ok(new { success = true, data = result });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while getting comments.");
                return StatusCode(500, new { success = false, message = "獲取評論時發生內部錯誤" });
            }
        }

        // GET: api/Comments/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Comment>> GetComment(int id)
        {
            var comment = await _context.Comments.AsNoTracking().FirstOrDefaultAsync(c => c.CommentId == id);

            if (comment == null)
            {
                return NotFound();
            }

            return Ok(comment); // Return Ok(comment) instead of just comment for consistency
        }

        // 移除修改評論功能 - 管理員只能審核，不能修改內容
        // PUT: api/Comments/5 已移除

        // 移除新增評論功能 - 管理員只能審核，不能新增評論
        // POST: api/Comments 已移除

        // 移除刪除評論功能 - 管理員只能審核，不能刪除內容
        // DELETE: api/Comments/5 已移除

        private bool CommentExists(int id)
        {
            return _context.Comments.Any(e => e.CommentId == id);
        }

        // 審核評論
        [HttpPost("review")]
        public async Task<IActionResult> ReviewComment([FromBody] AdminCommentReviewDto dto)
        {
            try
            {
                var comment = await _context.Comments.FindAsync(dto.CommentId);
                if (comment == null)
                {
                    _logger.LogWarning("ReviewComment failed: Comment with ID {CommentId} not found.", dto.CommentId);
                    return NotFound(new { success = false, message = "評論不存在" });
                }

                // 驗證：不通過審核時必須填寫理由
                if (dto.State == false && string.IsNullOrWhiteSpace(dto.StateReason))
                {
                    return BadRequest(new { success = false, message = "不通過審核時必須填寫審核理由" });
                }

                // 更新評論狀態
                comment.State = dto.State;
                comment.StateReason = dto.StateReason;

                _context.Entry(comment).State = EntityState.Modified;
                await _context.SaveChangesAsync();

                // 發送通知給評論作者
                try
                {
                    Console.WriteLine($"開始發送審核通知，評論ID: {dto.CommentId}, 評論作者ID: {comment.MemberId}");
                    
                    var notificationStatusText = dto.State == null ? "通過" : "未通過";
                    var notificationTitle = dto.State == null ? "評論審核通過" : "評論審核未通過";
                    var notificationContent = dto.State == null 
                        ? $"您的評論「{comment.Title}」已通過審核，現在可以在平台上正常顯示。"
                        : $"您的評論「{comment.Title}」未通過審核。原因：{dto.StateReason}";

                    Console.WriteLine($"通知標題: {notificationTitle}");
                    Console.WriteLine($"通知內容: {notificationContent}");

                    var result = await _notificationService.CreateNotificationAsync(
                        receiverMemberId: comment.MemberId.Value,
                        notificationType: "CommentReview",
                        title: notificationTitle,
                        content: notificationContent,
                        targetType: "Comment",
                        targetId: comment.CommentId,
                        senderMemberId: GetCurrentMemberId(),
                        senderType: "Admin"
                    );
                    
                    Console.WriteLine($"通知發送結果: {result}");
                }
                catch (Exception notificationEx)
                {
                    // 通知發送失敗不影響審核結果
                    Console.WriteLine($"發送審核通知失敗: {notificationEx.Message}");
                    Console.WriteLine($"詳細錯誤: {notificationEx.StackTrace}");
                    _logger.LogWarning(notificationEx, "Failed to send notification for comment review {CommentId}", dto.CommentId);
                }

                var statusText = dto.State == null ? "上架" : "下架";
                _logger.LogInformation("Comment {CommentId} reviewed by admin: {Status} with reason: {Reason}", 
                    dto.CommentId, statusText, dto.StateReason);

                return Ok(new { 
                    success = true, 
                    message = $"評論已成功{statusText}",
                    data = new { 
                        commentId = dto.CommentId, 
                        state = dto.State, 
                        stateReason = dto.StateReason 
                    }
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while reviewing comment {CommentId}.", dto.CommentId);
                return StatusCode(500, new { success = false, message = "審核評論時發生錯誤" });
            }
        }

        // 批量審核評論
        [HttpPost("batch-review")]
        public async Task<IActionResult> BatchReviewComments([FromBody] List<AdminCommentReviewDto> dtos)
        {
            try
            {
                var results = new List<object>();
                var commentIds = dtos.Select(d => d.CommentId).ToList();
                
                var comments = await _context.Comments
                    .Where(c => commentIds.Contains(c.CommentId))
                    .ToListAsync();

                foreach (var dto in dtos)
                {
                    var comment = comments.FirstOrDefault(c => c.CommentId == dto.CommentId);
                    if (comment != null)
                    {
                        comment.State = dto.State;
                        comment.StateReason = dto.StateReason;
                        
                        // 發送通知給評論作者
                        try
                        {
                            var notificationStatusText = dto.State == null ? "通過" : "未通過";
                            var notificationTitle = dto.State == null ? "評論審核通過" : "評論審核未通過";
                            var notificationContent = dto.State == null 
                                ? $"您的評論「{comment.Title}」已通過審核，現在可以在平台上正常顯示。"
                                : $"您的評論「{comment.Title}」未通過審核。原因：{dto.StateReason}";

                            await _notificationService.CreateNotificationAsync(
                                receiverMemberId: comment.MemberId.Value,
                                notificationType: "CommentReview",
                                title: notificationTitle,
                                content: notificationContent,
                                targetType: "Comment",
                                targetId: comment.CommentId,
                                senderMemberId: GetCurrentMemberId(),
                                senderType: "Admin"
                            );
                        }
                        catch (Exception notificationEx)
                        {
                            // 通知發送失敗不影響審核結果
                            _logger.LogWarning(notificationEx, "Failed to send notification for batch review comment {CommentId}", dto.CommentId);
                        }
                        
                        results.Add(new { 
                            commentId = dto.CommentId, 
                            success = true, 
                            message = "審核成功" 
                        });
                    }
                    else
                    {
                        results.Add(new { 
                            commentId = dto.CommentId, 
                            success = false, 
                            message = "評論不存在" 
                        });
                    }
                }

                await _context.SaveChangesAsync();
                _logger.LogInformation("Batch reviewed {Count} comments", dtos.Count);

                return Ok(new { 
                    success = true, 
                    message = "批量審核完成",
                    data = results
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred during batch review.");
                return StatusCode(500, new { success = false, message = "批量審核時發生錯誤" });
            }
        }

        // POST: api/Comments/upload-image
        [HttpPost("upload-image")]
        [Authorize] // Also secure this
        public async Task<ActionResult<string>> UploadCommentImage(IFormFile file)
        {
            if (file == null || file.Length == 0)
            {
                return BadRequest("沒有選擇檔案");
            }

            var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".gif" };
            var fileExtension = Path.GetExtension(file.FileName).ToLowerInvariant();

            if (!allowedExtensions.Contains(fileExtension))
            {
                return BadRequest("只允許上傳 JPG、JPEG、PNG 或 GIF 格式的圖片");
            }

            if (file.Length > 5 * 1024 * 1024)
            {
                return BadRequest("檔案大小不能超過 5MB");
            }

            try
            {
                var fileName = $"{Guid.NewGuid()}{fileExtension}";
                var uploadPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "images", "comments");

                if (!Directory.Exists(uploadPath))
                {
                    Directory.CreateDirectory(uploadPath);
                }

                var filePath = Path.Combine(uploadPath, fileName);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await file.CopyToAsync(stream);
                }

                var fileUrl = $"/images/comments/{fileName}";
                return Ok(new { success = true, photoUrl = fileUrl });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred during image upload.");
                return StatusCode(500, new { success = false, message = $"上傳失敗: {ex.Message}" });
            }
        }
    }
}