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

namespace EatMapBackend.Controllers.Member
{
    [ApiController]
    [Route("api/member/image-analysis")]
    [Authorize(Roles = "member")]
    public class MemberImageAnalysisController : ControllerBase
    {
        private readonly IImageAnalysisService _imageAnalysisService;
        private readonly ILogger<MemberImageAnalysisController> _logger;

        public MemberImageAnalysisController(
            IImageAnalysisService imageAnalysisService,
            ILogger<MemberImageAnalysisController> logger)
        {
            _imageAnalysisService = imageAnalysisService;
            _logger = logger;
        }

        // POST: api/member/image-analysis/analyze-single
        [HttpPost("analyze-single")]
        public async Task<ActionResult<ImageAnalysisDto>> AnalyzeSingleImage(IFormFile file)
        {
            if (file == null || file.Length == 0)
            {
                return BadRequest("沒有選擇檔案");
            }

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

            try
            {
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

                _logger.LogInformation("圖片分析完成: {FileName}, 食物相關: {IsRelated}", 
                    file.FileName, analysisResult.IsRelated);

                return Ok(dto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "圖片分析失敗: {FileName}", file.FileName);
                return StatusCode(500, "圖片分析失敗");
            }
        }

        // POST: api/member/image-analysis/analyze-multiple
        [HttpPost("analyze-multiple")]
        public async Task<ActionResult<List<ImageAnalysisDto>>> AnalyzeMultipleImages(List<IFormFile> files)
        {
            if (files == null || !files.Any())
            {
                return BadRequest("沒有選擇檔案");
            }

            if (files.Count > 5)
            {
                return BadRequest("一次最多只能分析 5 張圖片");
            }

            var results = new List<ImageAnalysisDto>();

            foreach (var file in files)
            {
                if (file == null || file.Length == 0)
                {
                    results.Add(new ImageAnalysisDto { ErrorMessage = "檔案為空" });
                    continue;
                }

                // 驗證檔案類型
                var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".gif", ".bmp" };
                var fileExtension = Path.GetExtension(file.FileName).ToLowerInvariant();

                if (!allowedExtensions.Contains(fileExtension))
                {
                    results.Add(new ImageAnalysisDto { ErrorMessage = "不支援的檔案格式" });
                    continue;
                }

                // 驗證檔案大小
                if (file.Length > 5 * 1024 * 1024)
                {
                    results.Add(new ImageAnalysisDto { ErrorMessage = "檔案大小超過 5MB" });
                    continue;
                }

                try
                {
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

                    results.Add(dto);

                    _logger.LogInformation("圖片分析完成: {FileName}, 食物相關: {IsRelated}", 
                        file.FileName, analysisResult.IsRelated);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "圖片分析失敗: {FileName}", file.FileName);
                    results.Add(new ImageAnalysisDto { ErrorMessage = "圖片分析失敗" });
                }
            }

            return Ok(results);
        }

        // GET: api/member/image-analysis/test
        [HttpGet("test")]
        public ActionResult<string> TestConnection()
        {
            return Ok("圖片分析服務正常運作");
        }
    }
} 