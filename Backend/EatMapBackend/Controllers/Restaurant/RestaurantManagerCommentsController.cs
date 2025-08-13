using EatMapBackend.Dtos.Admin;
using EatMapBackend.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace EatMapBackend.Controllers.Restaurant
{
    /// <summary>
    /// 餐廳管理者評論控制器
    /// 提供餐廳管理者查看和管理自己餐廳評論的功能
    /// </summary>
    [Route("api/restaurantmanager/comments")]
    [ApiController]
    [Authorize(Roles = "restaurantowner,restaurantstaff,admin,SystemAdmin")]
    public class RestaurantManagerCommentsController : ControllerBase
    {
        private readonly EatMapV2Context _context;
        private readonly ILogger<RestaurantManagerCommentsController> _logger;

        public RestaurantManagerCommentsController(EatMapV2Context context, ILogger<RestaurantManagerCommentsController> logger)
        {
            _context = context;
            _logger = logger;
        }

        /// <summary>
        /// 獲取當前用戶的餐廳 ID
        /// </summary>
        /// <returns>餐廳 ID，如果失敗則返回 null</returns>
        private async Task<int?> GetCurrentUserRestaurantIdAsync()
        {
            var userIdClaim = User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier);
            if (userIdClaim == null || !int.TryParse(userIdClaim.Value, out var userId))
            {
                return null;
            }

            return await _context.GetManagerRestaurantIdAsync(userId);
        }

        /// <summary>
        /// 獲取當前用戶管理的餐廳的所有評論
        /// </summary>
        /// <returns>評論列表</returns>
        [HttpGet]
        public async Task<ActionResult> GetMyRestaurantComments()
        {
            try
            {
                var restaurantId = await GetCurrentUserRestaurantIdAsync();
                if (restaurantId == null)
                {
                    return Unauthorized("無效的用戶令牌或您沒有管理任何餐廳的權限");
                }

                // 獲取餐廳的所有評論
                var comments = await _context.Comments
                    .Include(c => c.Member)
                    .Include(c => c.Restaurant)
                    .Where(c => c.RestaurantId == restaurantId)
                    .OrderByDescending(c => c.CommentDate)
                    .ToListAsync();

                // 獲取照片
                var commentIds = comments.Select(c => c.CommentId).ToList();
                var photos = await _context.CommentPhotos
                    .Where(p => p.CommentId.HasValue && commentIds.Contains(p.CommentId.Value))
                    .ToListAsync();

                // 轉換為 DTO
                var result = comments.Select(comment => new AdminRestaurantCommentDto
                {
                    CommentId = comment.CommentId,
                    RestaurantId = comment.RestaurantId,
                    RestaurantName = comment.Restaurant?.Name,
                    MemberId = comment.MemberId,
                    MemberNickname = comment.Member?.Nickname,
                    Title = comment.Title,
                    Content = comment.Content,
                    EnvironmentStar = comment.EnvironmentStar,
                    FoodStar = comment.FoodStar,
                    ServiceStar = comment.ServiceStar,
                    AverageStar = comment.Star,
                    MoneyRange = comment.MoneyRange,
                    CommentDate = comment.CommentDate,
                    Good = comment.Good,
                    Photos = photos
                        .Where(p => p.CommentId == comment.CommentId)
                        .Select(p => new AdminRestaurantCommentPhotoDto
                        {
                            CommentPhotoId = p.CommentPhotoId,
                            PhotoUrl = p.PhotoUrl ?? string.Empty,
                            IsPrimary = p.IsPrimary ?? false,
                            UploadDate = p.UploadDate
                        }).ToList()
                }).ToList();

                _logger.LogInformation("Restaurant manager retrieved {Count} comments for restaurant {RestaurantId}", 
                    result.Count, restaurantId);

                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "獲取餐廳評論時發生錯誤");
                return StatusCode(500, new { message = "獲取評論時發生錯誤", details = ex.Message });
            }
        }


    }
} 