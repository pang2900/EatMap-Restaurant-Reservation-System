using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;
using EatMapBackend.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace EatMapBackend.Services
{
    public interface ICommentAiAnalysisService
    {
        Task<CommentAiAnalysis> SaveAnalysisResultAsync(int commentId, ImageAnalysisResult imageResult, TextAnalysisResult textResult);
        Task<CommentAiAnalysis?> GetLatestAnalysisAsync(int commentId);
        Task<List<CommentAiAnalysis>> GetAnalysisStatisticsAsync();
    }

    public class CommentAiAnalysisService : ICommentAiAnalysisService
    {
        private readonly EatMapV2Context _context;
        private readonly ILogger<CommentAiAnalysisService> _logger;

        public CommentAiAnalysisService(EatMapV2Context context, ILogger<CommentAiAnalysisService> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<CommentAiAnalysis> SaveAnalysisResultAsync(int commentId, ImageAnalysisResult imageResult, TextAnalysisResult textResult)
        {
            try
            {
                // 判斷是否通過 AI 審核
                var isApproved = DetermineApprovalStatus(imageResult, textResult);
                var rejectionReason = isApproved ? null : GenerateRejectionReason(imageResult, textResult);

                var analysis = new CommentAiAnalysis
                {
                    CommentId = commentId,
                    IsRelated = imageResult.IsRelated,
                    TextAnalysisResult = JsonSerializer.Serialize(textResult),
                    IsApproved = isApproved,
                    RejectionReason = rejectionReason,
                    AnalysisDate = DateTime.UtcNow
                };

                _context.CommentAiAnalyses.Add(analysis);
                await _context.SaveChangesAsync();

                _logger.LogInformation("AI 分析結果已儲存: CommentId={CommentId}, IsApproved={IsApproved}", 
                    commentId, isApproved);

                return analysis;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "儲存 AI 分析結果失敗: CommentId={CommentId}", commentId);
                throw;
            }
        }

        public async Task<CommentAiAnalysis?> GetLatestAnalysisAsync(int commentId)
        {
            return await _context.CommentAiAnalyses
                .Where(a => a.CommentId == commentId)
                .OrderByDescending(a => a.AnalysisDate)
                .FirstOrDefaultAsync();
        }

        public async Task<List<CommentAiAnalysis>> GetAnalysisStatisticsAsync()
        {
            return await _context.CommentAiAnalyses
                .OrderByDescending(a => a.AnalysisDate)
                .Take(100)
                .ToListAsync();
        }

        private bool DetermineApprovalStatus(ImageAnalysisResult imageResult, TextAnalysisResult textResult)
        {
            // 圖片必須是食物相關
            if (!imageResult.IsRelated)
            {
                return false;
            }

            // 文字審核：所有類別的嚴重程度都必須是 0
            if (textResult.CategoriesAnalysis.Any(c => c.Severity > 0))
            {
                return false;
            }

            return true;
        }

        private string GenerateRejectionReason(ImageAnalysisResult imageResult, TextAnalysisResult textResult)
        {
            var reasons = new List<string>();

            if (!imageResult.IsRelated)
            {
                reasons.Add("圖片內容與食物無關");
            }

            var problematicCategories = textResult.CategoriesAnalysis
                .Where(c => c.Severity > 0)
                .Select(c => $"{GetCategoryChineseName(c.Category)}（嚴重程度：{GetSeverityLevel(c.Severity)}）")
                .ToList();

            if (problematicCategories.Any())
            {
                reasons.Add($"文字內容包含不當內容: {string.Join(", ", problematicCategories)}");
            }

            return string.Join("; ", reasons);
        }

        private string GetCategoryChineseName(string englishCategory)
        {
            return englishCategory switch
            {
                "Hate" => "仇恨言論",
                "SelfHarm" => "自殘內容",
                "Sexual" => "色情內容",
                "Violence" => "暴力內容",
                _ => englishCategory // 如果沒有對應的中文，就使用英文
            };
        }

        private string GetSeverityLevel(int severity)
        {
            return severity switch
            {
                0 => "低",
                2 => "中",
                4 => "高",
                6 => "超高",
                _ => severity.ToString() // 如果沒有對應的等級，就使用數字
            };
        }
    }
} 