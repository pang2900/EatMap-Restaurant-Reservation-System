using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System;
using System.Threading.Tasks;
using EatMapBackend.Services;

namespace EatMapBackend.Controllers.SystemArea
{
    [ApiController]
    [Route("api/test/comment-validation")]
    [Authorize(Roles = "admin")]
    public class CommentValidationTestController : ControllerBase
    {
        private readonly ITextAnalysisService _textAnalysisService;
        private readonly IImageAnalysisService _imageAnalysisService;
        private readonly ILogger<CommentValidationTestController> _logger;

        public CommentValidationTestController(
            ITextAnalysisService textAnalysisService,
            IImageAnalysisService imageAnalysisService,
            ILogger<CommentValidationTestController> logger)
        {
            _textAnalysisService = textAnalysisService;
            _imageAnalysisService = imageAnalysisService;
            _logger = logger;
        }

        // POST: api/test/comment-validation/test-text
        [HttpPost("test-text")]
        public async Task<ActionResult<object>> TestTextAnalysis([FromBody] TestTextRequest request)
        {
            try
            {
                _logger.LogInformation("測試文字審核: {Text}", request.Text);

                var result = await _textAnalysisService.AnalyzeTextAsync(request.Text);

                return Ok(new
                {
                    success = true,
                    data = new
                    {
                        Text = request.Text,
                        IsAppropriate = result.MaxSeverity == 0,
                        RiskLevel = result.MaxSeverity > 2 ? "High" : result.MaxSeverity > 0 ? "Medium" : "Low",
                        ViolationTypes = result.ViolationTypes,
                        CategorySeverities = result.CategoriesAnalysis.ToDictionary(c => c.Category, c => c.Severity),
                        ErrorMessage = result.ErrorMessage
                    },
                    message = "文字審核測試完成"
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "文字審核測試失敗");
                return StatusCode(500, new
                {
                    success = false,
                    message = "文字審核測試失敗",
                    error = ex.Message
                });
            }
        }

        // POST: api/test/comment-validation/test-image
        [HttpPost("test-image")]
        public async Task<ActionResult<object>> TestImageAnalysis(IFormFile file)
        {
            try
            {
                if (file == null || file.Length == 0)
                {
                    return BadRequest(new { success = false, message = "沒有選擇檔案" });
                }

                // 驗證檔案
                var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".gif", ".bmp" };
                var fileExtension = Path.GetExtension(file.FileName).ToLowerInvariant();

                if (!allowedExtensions.Contains(fileExtension))
                {
                    return BadRequest(new { success = false, message = "不支援的檔案格式" });
                }

                if (file.Length > 5 * 1024 * 1024)
                {
                    return BadRequest(new { success = false, message = "檔案大小超過5MB" });
                }

                // 儲存到暫存檔案
                var tempFileName = $"{Guid.NewGuid()}{fileExtension}";
                var tempPath = Path.Combine(Path.GetTempPath(), tempFileName);

                using (var stream = new FileStream(tempPath, FileMode.Create))
                {
                    await file.CopyToAsync(stream);
                }

                try
                {
                    _logger.LogInformation("測試圖片分析: {FileName}", file.FileName);

                    var result = await _imageAnalysisService.AnalyzeImageFromFileAsync(tempPath);

                    return Ok(new
                    {
                        success = true,
                        data = new
                        {
                            FileName = file.FileName,
                            IsRelated = result.IsRelated,
                            ContentTags = result.ContentTags,
                            Description = result.Description,
                            Confidence = result.Confidence,
                            ErrorMessage = result.ErrorMessage
                        },
                        message = "圖片分析測試完成"
                    });
                }
                finally
                {
                    // 清理暫存檔案
                    if (System.IO.File.Exists(tempPath))
                    {
                        System.IO.File.Delete(tempPath);
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "圖片分析測試失敗");
                return StatusCode(500, new
                {
                    success = false,
                    message = "圖片分析測試失敗",
                    error = ex.Message
                });
            }
        }

        // GET: api/test/comment-validation/health
        [HttpGet("health")]
        public ActionResult<object> CheckServiceHealth()
        {
            return Ok(new
            {
                success = true,
                message = "評論驗證服務正常運作",
                timestamp = DateTime.UtcNow,
                services = new
                {
                    textAnalysisService = "Available",
                    imageAnalysisService = "Available"
                }
            });
        }
    }

    public class TestTextRequest
    {
        public string Text { get; set; } = "";
    }
} 