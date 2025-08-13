using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using EatMapBackend.Dtos.Member;
using EatMapBackend.Services;

namespace EatMapBackend.Controllers.SystemArea
{
    [ApiController]
    [Route("api/test/image-analysis")]
    [Authorize(Roles = "admin")]
    public class ImageAnalysisTestController : ControllerBase
    {
        private readonly IImageAnalysisService _imageAnalysisService;
        private readonly ICommentAiAnalysisService _commentAiAnalysisService;
        private readonly ILogger<ImageAnalysisTestController> _logger;

        public ImageAnalysisTestController(
            IImageAnalysisService imageAnalysisService,
            ICommentAiAnalysisService commentAiAnalysisService,
            ILogger<ImageAnalysisTestController> logger)
        {
            _imageAnalysisService = imageAnalysisService;
            _commentAiAnalysisService = commentAiAnalysisService;
            _logger = logger;
        }

        // POST: api/test/image-analysis/analyze
        [HttpPost("analyze")]
        public async Task<ActionResult<ImageAnalysisDto>> TestAnalyzeImage(IFormFile file)
        {
            if (file == null || file.Length == 0)
            {
                return BadRequest("沒有選擇檔案");
            }

            try
            {
                // 驗證檔案類型
                var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".gif", ".bmp" };
                var fileExtension = Path.GetExtension(file.FileName).ToLowerInvariant();

                if (!allowedExtensions.Contains(fileExtension))
                {
                    return BadRequest("只允許上傳 JPG、JPEG、PNG、GIF 或 BMP 格式的圖片");
                }

                // 驗證檔案大小 (5MB)
                if (file.Length > 5 * 1024 * 1024)
                {
                    return BadRequest("檔案大小不能超過 5MB");
                }

                // 儲存檔案到暫存位置
                var tempFileName = $"{Guid.NewGuid()}{fileExtension}";
                var tempPath = Path.Combine(Path.GetTempPath(), tempFileName);

                using (var stream = new FileStream(tempPath, FileMode.Create))
                {
                    await file.CopyToAsync(stream);
                }

                // 分析圖片
                var analysisResult = await _imageAnalysisService.AnalyzeImageFromFileAsync(tempPath);

                // 清理暫存檔案
                if (System.IO.File.Exists(tempPath))
                {
                    System.IO.File.Delete(tempPath);
                }

                // 轉換為 DTO
                var dto = new ImageAnalysisDto
                {
                    IsRelated = analysisResult.IsRelated,
                    Description = analysisResult.Description,
                    ContentTags = analysisResult.ContentTags,
                    Confidence = analysisResult.Confidence,
                    ErrorMessage = analysisResult.ErrorMessage
                };

                _logger.LogInformation("測試圖片分析完成: {FileName}, 食物相關: {IsRelated}", 
                    file.FileName, analysisResult.IsRelated);

                return Ok(new
                {
                    success = true,
                    data = dto,
                    message = "圖片分析完成"
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "測試圖片分析失敗: {FileName}", file.FileName);
                return StatusCode(500, new
                {
                    success = false,
                    message = "圖片分析失敗",
                    error = ex.Message
                });
            }
        }

        // GET: api/test/image-analysis/statistics
        [HttpGet("statistics")]
        public async Task<ActionResult<object>> GetAnalysisStatistics()
        {
            try
            {
                var statistics = await _commentAiAnalysisService.GetAnalysisStatisticsAsync();
                
                return Ok(new
                {
                    success = true,
                    data = statistics,
                    message = "統計資料獲取成功"
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "獲取分析統計資料失敗");
                return StatusCode(500, new
                {
                    success = false,
                    message = "獲取統計資料失敗",
                    error = ex.Message
                });
            }
        }

        // GET: api/test/image-analysis/health
        [HttpGet("health")]
        public ActionResult<object> CheckServiceHealth()
        {
            return Ok(new
            {
                success = true,
                message = "圖片分析服務正常運作",
                timestamp = DateTime.UtcNow,
                services = new
                {
                    imageAnalysisService = "Available",
                    commentAiAnalysisService = "Available"
                }
            });
        }
    }
} 