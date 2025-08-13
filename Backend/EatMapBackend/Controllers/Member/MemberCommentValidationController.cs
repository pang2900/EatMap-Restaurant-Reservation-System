using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using EatMapBackend.Dtos.Member;
using EatMapBackend.Services;

namespace EatMapBackend.Controllers.Member
{
    [ApiController]
    [Route("api/member/comment")]
    [Authorize(Roles = "member")]
    public class MemberCommentValidationController : ControllerBase
    {
        private readonly ITextAnalysisService _textAnalysisService;
        private readonly IImageAnalysisService _imageAnalysisService;
        private readonly ICommentAiAnalysisService _commentAiAnalysisService;
        private readonly ILogger<MemberCommentValidationController> _logger;

        public MemberCommentValidationController(
            ITextAnalysisService textAnalysisService,
            IImageAnalysisService imageAnalysisService,
            ICommentAiAnalysisService commentAiAnalysisService,
            ILogger<MemberCommentValidationController> logger)
        {
            _textAnalysisService = textAnalysisService;
            _imageAnalysisService = imageAnalysisService;
            _commentAiAnalysisService = commentAiAnalysisService;
            _logger = logger;
        }

        // POST: api/member/comment/pre-validate-text
        [HttpPost("pre-validate-text")]
        public async Task<ActionResult<TextValidationResult>> PreValidateText([FromBody] TextValidationRequest request)
        {
            try
            {
                if (string.IsNullOrEmpty(request.Title) && string.IsNullOrEmpty(request.Content))
                {
                    return BadRequest(new { success = false, message = "標題和內容不能同時為空" });
                }

                var fullText = $"{request.Title} {request.Content}".Trim();
                
                _logger.LogInformation("開始文字預審: 會員ID={MemberId}, 文字長度={TextLength}", 
                    GetCurrentMemberId(), fullText.Length);

                var textAnalysis = await _textAnalysisService.AnalyzeTextAsync(fullText);

                var result = new TextValidationResult
                {
                    IsValid = textAnalysis.MaxSeverity == 0,
                    RiskLevel = textAnalysis.MaxSeverity > 2 ? "High" : textAnalysis.MaxSeverity > 0 ? "Medium" : "Low",
                    ViolationTypes = textAnalysis.ViolationTypes,
                    CategorySeverities = textAnalysis.CategoriesAnalysis.ToDictionary(c => c.Category, c => c.Severity),
                    ErrorMessage = textAnalysis.ErrorMessage
                };

                if (!result.IsValid)
                {
                    result.Message = GenerateTextValidationMessage(result.ViolationTypes);
                    _logger.LogWarning("文字預審失敗: 會員ID={MemberId}, 違規類型={ViolationTypes}", 
                        GetCurrentMemberId(), string.Join(", ", result.ViolationTypes));
                }
                else
                {
                    result.Message = "文字內容通過審核";
                    _logger.LogInformation("文字預審通過: 會員ID={MemberId}", GetCurrentMemberId());
                }

                return Ok(new { success = true, data = result });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "文字預審失敗: 會員ID={MemberId}", GetCurrentMemberId());
                return StatusCode(500, new { success = false, message = "文字預審失敗，請稍後再試" });
            }
        }

        // POST: api/member/comment/pre-validate-images
        [HttpPost("pre-validate-images")]
        public async Task<ActionResult<ImageValidationResult>> PreValidateImages([FromForm] ImageValidationRequest request)
        {
            try
            {
                if (request.Files == null || !request.Files.Any())
                {
                    return BadRequest(new { success = false, message = "請選擇至少一張圖片" });
                }

                if (request.Files.Count > 5)
                {
                    return BadRequest(new { success = false, message = "最多只能上傳5張圖片" });
                }

                _logger.LogInformation("開始圖片預審: 會員ID={MemberId}, 圖片數量={ImageCount}", 
                    GetCurrentMemberId(), request.Files.Count);

                var results = new List<ImageAnalysisResult>();
                var tempFiles = new List<string>();

                try
                {
                    foreach (var file in request.Files)
                    {
                        // 驗證檔案
                        if (file.Length > 5 * 1024 * 1024)
                        {
                            return BadRequest(new { success = false, message = $"圖片 {file.FileName} 大小超過5MB" });
                        }

                        var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".gif", ".bmp" };
                        var fileExtension = Path.GetExtension(file.FileName).ToLowerInvariant();
                        if (!allowedExtensions.Contains(fileExtension))
                        {
                            return BadRequest(new { success = false, message = $"圖片 {file.FileName} 格式不支援" });
                        }

                        // 儲存到暫存檔案
                        var tempFileName = $"{Guid.NewGuid()}{fileExtension}";
                        var tempPath = Path.Combine(Path.GetTempPath(), tempFileName);
                        
                        using (var stream = new FileStream(tempPath, FileMode.Create))
                        {
                            await file.CopyToAsync(stream);
                        }
                        tempFiles.Add(tempPath);

                        // 分析圖片
                        var analysis = await _imageAnalysisService.AnalyzeImageFromFileAsync(tempPath);
                        results.Add(analysis);
                    }

                    // 檢查是否有圖片不適合
                    var invalidImages = results.Where(r => !r.IsRelated).ToList();
                    
                    var result = new ImageValidationResult
                    {
                        IsValid = !invalidImages.Any(),
                        ImageAnalyses = results,
                        InvalidImageCount = invalidImages.Count,
                        TotalImageCount = results.Count
                    };

                    if (!result.IsValid)
                    {
                        result.Message = GenerateImageValidationMessage(invalidImages);
                        _logger.LogWarning("圖片預審失敗: 會員ID={MemberId}, 無關圖片數量={InvalidCount}", 
                            GetCurrentMemberId(), invalidImages.Count);
                    }
                    else
                    {
                        result.Message = "所有圖片都與餐廳評論相關";
                        _logger.LogInformation("圖片預審通過: 會員ID={MemberId}", GetCurrentMemberId());
                    }

                    return Ok(new { success = true, data = result });
                }
                finally
                {
                    // 清理暫存檔案
                    foreach (var tempFile in tempFiles)
                    {
                        try
                        {
                            if (System.IO.File.Exists(tempFile))
                            {
                                System.IO.File.Delete(tempFile);
                            }
                        }
                        catch (Exception ex)
                        {
                            _logger.LogWarning(ex, "清理暫存檔案失敗: {TempFile}", tempFile);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "圖片預審失敗: 會員ID={MemberId}", GetCurrentMemberId());
                return StatusCode(500, new { success = false, message = "圖片預審失敗，請稍後再試" });
            }
        }

        private string GenerateTextValidationMessage(List<string> violationTypes)
        {
            if (violationTypes.Contains("Hate"))
                return "評論內容包含仇恨言論，請修改後重新提交";
            if (violationTypes.Contains("Sexual"))
                return "評論內容包含不當內容，請修改後重新提交";
            if (violationTypes.Contains("SelfHarm"))
                return "評論內容包含自殘相關內容，請修改後重新提交";
            if (violationTypes.Contains("Violence"))
                return "評論內容包含暴力內容，請修改後重新提交";
            
            return "評論內容不適當，請修改後重新提交";
        }

        private string GenerateImageValidationMessage(List<ImageAnalysisResult> invalidImages)
        {
            var invalidTags = invalidImages
                .SelectMany(r => r.ContentTags)
                .Distinct()
                .Take(3)
                .ToList();

            var tagDescription = string.Join(", ", invalidTags);
            return $"圖片內容與餐廳評論無關（檢測到：{tagDescription}），請上傳與餐廳、食物相關的圖片";
        }

        private int? GetCurrentMemberId()
        {
            var memberIdClaim = User.FindFirst("MemberId");
            return memberIdClaim != null ? int.Parse(memberIdClaim.Value) : null;
        }
    }

    // DTO 類別
    public class TextValidationRequest
    {
        public string? Title { get; set; }
        public string? Content { get; set; }
    }

    public class TextValidationResult
    {
        public bool IsValid { get; set; }
        public string RiskLevel { get; set; } = "";
        public List<string> ViolationTypes { get; set; } = new List<string>();
        public Dictionary<string, int> CategorySeverities { get; set; } = new Dictionary<string, int>();
        public string Message { get; set; } = "";
        public string? ErrorMessage { get; set; }
    }

    public class ImageValidationRequest
    {
        public List<IFormFile>? Files { get; set; }
    }

    public class ImageValidationResult
    {
        public bool IsValid { get; set; }
        public List<ImageAnalysisResult> ImageAnalyses { get; set; } = new List<ImageAnalysisResult>();
        public int InvalidImageCount { get; set; }
        public int TotalImageCount { get; set; }
        public string Message { get; set; } = "";
    }
} 