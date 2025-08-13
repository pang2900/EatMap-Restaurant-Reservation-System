using EatMapBackend.Models;
using EatMapBackend.Dtos.Member;
using EatMapBackend.Services;
using EatMapBackend.Utilities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.IO;
using Microsoft.Extensions.Logging;

namespace EatMapBackend.Controllers.Member
{
  [ApiController]
  [Route("api/member/comments")]
  [Authorize(Roles = "member")]
  public class MemberCommentsController : ControllerBase
  {
      private readonly EatMapV2Context _context;
      private readonly WeatherArchiveService _weatherArchiveService;
      private readonly INotificationService _notificationService;
      private readonly ITextAnalysisService _textAnalysisService;
      private readonly IImageAnalysisService _imageAnalysisService;
      private readonly ICommentAiAnalysisService _commentAiAnalysisService;
      private readonly ILogger<MemberCommentsController> _logger;

        public MemberCommentsController(
            EatMapV2Context context, 
            WeatherArchiveService weatherArchiveService, 
            INotificationService notificationService,
            ITextAnalysisService textAnalysisService,
            IImageAnalysisService imageAnalysisService,
            ICommentAiAnalysisService commentAiAnalysisService,
            ILogger<MemberCommentsController> logger)
        {
            _context = context;
            _weatherArchiveService = weatherArchiveService;
            _notificationService = notificationService;
            _textAnalysisService = textAnalysisService;
            _imageAnalysisService = imageAnalysisService;
            _commentAiAnalysisService = commentAiAnalysisService;
            _logger = logger;
        }

      // 新增評論
        [HttpPost]
        [Authorize(Roles = "member")]
        public async Task<IActionResult> CreateComment([FromBody] CreateCommentDto createCommentDto)
        {
            try
            {
                var memberId = GetCurrentMemberId();
                if (memberId == null)
                {
                    return Unauthorized("使用者未登入");
                }

                // 驗證餐廳是否存在
                
                // 檢查資料庫中所有餐廳
                var allRestaurants = await _context.Restaurants.ToListAsync();
                
                var restaurant = await _context.Restaurants.FindAsync(createCommentDto.RestaurantId);
                if (restaurant == null)
                {
                    _logger.LogWarning("找不到餐廳，ID: {RestaurantId}", createCommentDto.RestaurantId);
                    return BadRequest("餐廳不存在");
                }

                // 驗證使用者是否已評論過此餐廳（暫時註解掉，測試用）
                /*
                var existingComment = await _context.Comments
                    .FirstOrDefaultAsync(c => c.MemberId == memberId && c.RestaurantId == createCommentDto.RestaurantId);
                if (existingComment != null)
                {
                    return BadRequest("您已經評論過此餐廳");
                }
                */

                // 處理圖片 URL（從預先上傳的圖片中取得）
                var imageUrls = new List<string>();
                if (createCommentDto.Photos != null && createCommentDto.Photos.Any())
                {
                    imageUrls = createCommentDto.Photos.Select(p => p.PhotoUrl).ToList();
                }

                // 建立評論
                var comment = new Comment
                {
                    RestaurantId = createCommentDto.RestaurantId,
                    MemberId = memberId,
                    Title = createCommentDto.Title,
                    Content = createCommentDto.Content,
                    EnvironmentStar = createCommentDto.EnvironmentStar,
                    FoodStar = createCommentDto.FoodStar,
                    ServiceStar = createCommentDto.ServiceStar,
                    MoneyRange = createCommentDto.MoneyRange,
                    CommentDate = createCommentDto.VisitDate ?? DateTime.Now,
                    State = true, // 預設為待審核
                    StateReason = ""
                };

                              // 先儲存評論以取得 CommentId
                _context.Comments.Add(comment);
                await _context.SaveChangesAsync();

                // 處理照片記錄（使用原本的 Photos 資料）
                if (createCommentDto.Photos != null && createCommentDto.Photos.Any())
                {
                    foreach (var photo in createCommentDto.Photos)
                    {
                        var commentPhoto = new CommentPhoto
                        {
                            CommentId = comment.CommentId,
                            PhotoUrl = photo.PhotoUrl,
                            IsPrimary = photo.IsPrimary,
                            UploadDate = DateTime.UtcNow
                        };
                        _context.CommentPhotos.Add(commentPhoto);
                    }
                    await _context.SaveChangesAsync();
                }

                // 執行 AI 分析
                var imageResult = new ImageAnalysisResult { IsRelated = true, Confidence = 1.0 }; // 預設值
                var textResult = new TextAnalysisResult { MaxSeverity = 0 }; // 預設值

                // 如果有圖片，進行圖片分析
                if (imageUrls.Any())
                {
                    try
                    {
                        var firstImageUrl = imageUrls.First();
                        // 將 URL 轉換為檔案路徑
                        var fileName = firstImageUrl.Replace("/images/comments/", "");
                        var filePath = Path.Combine("wwwroot", "images", "comments", fileName);
                        
                        if (System.IO.File.Exists(filePath))
                        {
                            imageResult = await _imageAnalysisService.AnalyzeImageFromFileAsync(filePath);
                        }
                        else
                        {
                            _logger.LogWarning("圖片檔案不存在: {FilePath}", filePath);
                            imageResult.ErrorMessage = "圖片檔案不存在";
                        }
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex, "圖片分析失敗");
                        imageResult.ErrorMessage = "圖片分析失敗";
                    }
                }

              // 如果有文字內容，進行文字分析
              if (!string.IsNullOrEmpty(createCommentDto.Content))
              {
                  try
                  {
                      textResult = await _textAnalysisService.AnalyzeTextAsync(createCommentDto.Content);
                  }
                  catch (Exception ex)
                  {
                      _logger.LogError(ex, "文字分析失敗");
                      textResult.ErrorMessage = "文字分析失敗";
                  }
              }

              // 儲存 AI 分析結果
              var aiAnalysis = await _commentAiAnalysisService.SaveAnalysisResultAsync(comment.CommentId, imageResult, textResult);

              // 根據 AI 分析結果設定評論狀態
              if (aiAnalysis.IsApproved == true)
              {
                  comment.State = null; // 通過審核
              }
              else
              {
                  comment.State = false; // AI 拒絕
                  comment.StateReason = aiAnalysis.RejectionReason;
              }

              await _context.SaveChangesAsync();

              return Ok(new { 
                  message = aiAnalysis.IsApproved == true ? "評論已提交，等待管理員審核" : "評論因內容不當被拒絕",
                  commentId = comment.CommentId,
                  state = comment.State,
                  stateReason = comment.StateReason
              });
          }
          catch (Exception ex)
          {
              _logger.LogError(ex, "建立評論失敗");
              return StatusCode(500, "建立評論失敗");
          }
      }

      // 取得自己的所有評論
      [HttpGet]
      public async Task<ActionResult<IEnumerable<MemberCommentDto>>> GetMyComments()
      {
          var memberId = GetCurrentMemberId();
          if (memberId == null)
              return Unauthorized("無效的會員身分");

          var comments = await _context.Comments
              .Include(c => c.Restaurant)
              .Where(c => c.MemberId == memberId)
              .OrderByDescending(c => c.CommentDate)
              .ToListAsync();

          var commentIds = comments.Select(c => c.CommentId).ToList();
          var photos = await _context.CommentPhotos
              .Where(p => p.CommentId.HasValue && commentIds.Contains(p.CommentId.Value))
              .ToListAsync();

          var result = comments.Select(c => new MemberCommentDto
          {
              CommentId = c.CommentId,
              RestaurantId = c.RestaurantId,
              RestaurantName = c.Restaurant != null ? c.Restaurant.Name : "",
              MemberId = c.MemberId,
              Title = c.Title,
              Content = c.Content,
              EnvironmentStar = c.EnvironmentStar,
              FoodStar = c.FoodStar,
              ServiceStar = c.ServiceStar,
              MoneyRange = c.MoneyRange,
              CommentDate = c.CommentDate, // 評論日期（同時作為訪問日期和發布日期）
              State = c.State,
              StateReason = c.StateReason,
              CommentPhotoId = c.CommentPhotoId,
              ParentCommentId = c.ParentCommentId,
              Good = c.Good,
              Photos = photos
                  .Where(p => p.CommentId == c.CommentId)
                  .Select(p => new MemberCommentPhotoDto
                  {
                      PhotoUrl = p.PhotoUrl,
                      IsPrimary = p.IsPrimary ?? false
                  }).ToList()
          }).ToList();

          return Ok(result);
      }

      // 刪除自己的評論
      [HttpDelete("{id}")]
      public async Task<IActionResult> DeleteMyComment(int id)
      {
          var memberId = GetCurrentMemberId();
          if (memberId == null)
              return Unauthorized("無效的會員身分");

          var comment = await _context.Comments.FirstOrDefaultAsync(c => c.CommentId == id && c.MemberId == memberId);
          if (comment == null)
              return NotFound("找不到該評論或無權限刪除");

          _context.Comments.Remove(comment);
          await _context.SaveChangesAsync();

          return NoContent();
      }

      // 編輯自己的評論
      [HttpPut("{id}")]
      public async Task<IActionResult> UpdateMyComment(int id, [FromBody] MemberCommentDto dto)
      {
          var memberId = GetCurrentMemberId();
          if (memberId == null)
              return Unauthorized("無效的會員身分");

          var comment = await _context.Comments.FirstOrDefaultAsync(c => c.CommentId == id && c.MemberId == memberId);
          if (comment == null)
          {
              _logger.LogWarning("Comment not found - ID: {CommentId}, MemberId: {MemberId}", id, memberId);
              return NotFound("找不到該評論或無權限編輯");
          }

          // 記錄原始狀態
          var originalState = comment.State;
          _logger.LogInformation("Comment {CommentId} original state: {OriginalState}", id, originalState);

          // 更新欄位
          comment.Title = dto.Title;
          comment.Content = dto.Content;
          comment.EnvironmentStar = dto.EnvironmentStar;
          comment.FoodStar = dto.FoodStar;
          comment.ServiceStar = dto.ServiceStar;
          comment.CommentDate = DateTime.Now;

          // 狀態邏輯：根據原始狀態決定新的狀態
          if (originalState == false)
          {
              // 如果原本是被拒絕狀態，重新提交給管理員審核
              comment.State = true; // 重置為待審核
              _logger.LogInformation("Comment {CommentId} state changed from false to true (re-submit for admin review)");
              // StateReason 保持不變，讓管理員知道之前拒絕的原因
          }
          else if (originalState == true)
          {
              // 如果原本是待審核狀態，保持不變
              comment.State = true;
              _logger.LogInformation("Comment {CommentId} state remains true (pending admin review)");
          }
          else if (originalState == null)
          {
              // 如果原本是已通過狀態，改為待審核
              comment.State = true;
              _logger.LogInformation("Comment {CommentId} state changed from null to true (pending admin review)");
          }

          await _context.SaveChangesAsync();

          // 處理照片更新
          if (dto.Photos != null)
          {
              // 刪除現有的照片記錄
              var existingPhotos = await _context.CommentPhotos
                  .Where(p => p.CommentId == comment.CommentId)
                  .ToListAsync();
              
              _context.CommentPhotos.RemoveRange(existingPhotos);
              await _context.SaveChangesAsync();

              // 新增新的照片記錄
              foreach (var photo in dto.Photos)
              {
                  var commentPhoto = new CommentPhoto
                  {
                      CommentId = comment.CommentId,
                      PhotoUrl = photo.PhotoUrl,
                      IsPrimary = photo.IsPrimary,
                      UploadDate = DateTime.UtcNow
                  };
                  _context.CommentPhotos.Add(commentPhoto);
              }
              await _context.SaveChangesAsync();
          }

          return Ok(new { 
              message = "評論已更新，等待管理員重新審核",
              commentId = comment.CommentId,
              state = comment.State,
              stateReason = comment.StateReason
          });
      }

      // 上傳評論照片
      [HttpPost("upload-photo")]
      public async Task<IActionResult> UploadPhoto(IFormFile file)
      {
          Console.WriteLine($"UploadPhoto called - File: {file?.FileName}, Size: {file?.Length}");
          
          var memberId = GetCurrentMemberId();
          if (memberId == null)
              return Unauthorized("無效的會員身分");

          if (file == null || file.Length == 0)
              return BadRequest("沒有選擇檔案");

          // 檢查檔案類型
          var allowedTypes = new[] { "image/jpeg", "image/jpg", "image/png", "image/gif" };
          if (!allowedTypes.Contains(file.ContentType.ToLower()))
              return BadRequest("只允許上傳圖片檔案");

          // 檢查檔案大小 (5MB)
          if (file.Length > 5 * 1024 * 1024)
              return BadRequest("檔案大小不能超過 5MB");

          try
          {
              // 生成唯一檔名
              var fileName = $"{Guid.NewGuid()}_{file.FileName}";
              var uploadPath = Path.Combine("wwwroot", "images", "comments");
              
              // 確保目錄存在
              if (!Directory.Exists(uploadPath))
                  Directory.CreateDirectory(uploadPath);

              var filePath = Path.Combine(uploadPath, fileName);

              // 儲存檔案
              using (var stream = new FileStream(filePath, FileMode.Create))
              {
                  await file.CopyToAsync(stream);
              }

              // 回傳檔案 URL
              var photoUrl = $"/images/comments/{fileName}";

              return Ok(new { 
                  success = true, 
                  data = new { photoUrl = photoUrl },
                  message = "照片上傳成功" 
              });
          }
          catch (Exception ex)
          {
              return StatusCode(500, new { 
                  success = false, 
                  message = "照片上傳失敗", 
                  details = ex.Message 
              });
          }
      }

      // 取得目前登入會員ID
      private int? GetCurrentMemberId()
      {
          var id = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
          return int.TryParse(id, out var memberId) ? memberId : (int?)null;
      }
  }
} 