using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using EatMapBackend.Models;
using EatMapBackend.Services;

namespace EatMapBackend.Controllers.Admin
{
    [ApiController]
    [Route("api/admin/comment-validation")]
    [Authorize(Roles = "admin")]
    public class AdminCommentValidationController : ControllerBase
    {
        private readonly EatMapV2Context _context;
        private readonly ILogger<AdminCommentValidationController> _logger;

        public AdminCommentValidationController(
            EatMapV2Context context,
            ILogger<AdminCommentValidationController> logger)
        {
            _context = context;
            _logger = logger;
        }

        // GET: api/admin/comment-validation/statistics
        [HttpGet("statistics")]
        public async Task<ActionResult<object>> GetValidationStatistics([FromQuery] DateTime? startDate, [FromQuery] DateTime? endDate)
        {
            try
            {
                var query = _context.CommentAiAnalyses.AsQueryable();

                if (startDate.HasValue)
                {
                    query = query.Where(a => a.AnalysisDate >= startDate.Value);
                }

                if (endDate.HasValue)
                {
                    query = query.Where(a => a.AnalysisDate <= endDate.Value);
                }

                var statistics = await query
                    .GroupBy(a => a.AnalysisDate.Date)
                    .Select(g => new
                    {
                        Date = g.Key,
                        TotalAnalyses = g.Count(),
                        FoodRelatedCount = g.Count(a => a.IsRelated == true),
                        UnrelatedCount = g.Count(a => a.IsRelated == false),
                        ErrorCount = g.Count(a => !string.IsNullOrEmpty(a.RejectionReason))
                    })
                    .OrderByDescending(s => s.Date)
                    .Take(30) // 最近30天
                    .ToListAsync();

                var summary = new
                {
                    TotalAnalyses = statistics.Sum(s => s.TotalAnalyses),
                    TotalFoodRelated = statistics.Sum(s => s.FoodRelatedCount),
                    TotalUnrelated = statistics.Sum(s => s.UnrelatedCount),
                    TotalErrors = statistics.Sum(s => s.ErrorCount),
                    DailyStatistics = statistics
                };

                return Ok(new { success = true, data = summary });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "獲取驗證統計資料失敗");
                return StatusCode(500, new { success = false, message = "獲取統計資料失敗" });
            }
        }

        // GET: api/admin/comment-validation/recent-failures
        [HttpGet("recent-failures")]
        public async Task<ActionResult<object>> GetRecentFailures([FromQuery] int page = 1, [FromQuery] int pageSize = 20)
        {
            try
            {
                var query = _context.CommentAiAnalyses
                    .Include(a => a.Comment)
                    .ThenInclude(c => c.Member)
                    .Where(a => a.IsRelated == false || !string.IsNullOrEmpty(a.RejectionReason))
                    .OrderByDescending(a => a.AnalysisDate);

                var totalCount = await query.CountAsync();
                var failures = await query
                    .Skip((page - 1) * pageSize)
                    .Take(pageSize)
                    .Select(a => new
                    {
                        AnalysisId = a.AnalysisId,
                        CommentId = a.CommentId,
                        MemberId = a.Comment.MemberId,
                        MemberName = a.Comment.Member.Nickname,
                        CommentTitle = a.Comment.Title,
                        AnalysisDate = a.AnalysisDate,
                        IsRelated = a.IsRelated,
                        TextAnalysisResult = a.TextAnalysisResult,
                        RejectionReason = a.RejectionReason
                    })
                    .ToListAsync();

                return Ok(new
                {
                    success = true,
                    data = new
                    {
                        Failures = failures,
                        Pagination = new
                        {
                            Page = page,
                            PageSize = pageSize,
                            TotalCount = totalCount,
                            TotalPages = (int)Math.Ceiling((double)totalCount / pageSize)
                        }
                    }
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "獲取最近失敗記錄失敗");
                return StatusCode(500, new { success = false, message = "獲取失敗記錄失敗" });
            }
        }

        // GET: api/admin/comment-validation/analysis-detail/{analysisId}
        [HttpGet("analysis-detail/{analysisId}")]
        public async Task<ActionResult<object>> GetAnalysisDetail(int analysisId)
        {
            try
            {
                var analysis = await _context.CommentAiAnalyses
                    .Include(a => a.Comment)
                    .ThenInclude(c => c.Member)
                    .Include(a => a.Comment)
                    .ThenInclude(c => c.Restaurant)
                    .FirstOrDefaultAsync(a => a.AnalysisId == analysisId);

                if (analysis == null)
                {
                    return NotFound(new { success = false, message = "找不到指定的分析記錄" });
                }

                var detail = new
                {
                    AnalysisId = analysis.AnalysisId,
                    CommentId = analysis.CommentId,
                    MemberId = analysis.Comment.MemberId,
                    MemberName = analysis.Comment.Member.Nickname,
                    RestaurantId = analysis.Comment.RestaurantId,
                    RestaurantName = analysis.Comment.Restaurant.Name,
                    CommentTitle = analysis.Comment.Title,
                    CommentContent = analysis.Comment.Content,
                    AnalysisDate = analysis.AnalysisDate,
                    IsRelated = analysis.IsRelated,
                    TextAnalysisResult = analysis.TextAnalysisResult,
                    IsApproved = analysis.IsApproved,
                    RejectionReason = analysis.RejectionReason
                };

                return Ok(new { success = true, data = detail });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "獲取分析詳情失敗: AnalysisId={AnalysisId}", analysisId);
                return StatusCode(500, new { success = false, message = "獲取分析詳情失敗" });
            }
        }

        // GET: api/admin/comment-validation/search
        [HttpGet("search")]
        public async Task<ActionResult<object>> SearchValidations(
            [FromQuery] string? keyword,
            [FromQuery] bool? isRelated,
            [FromQuery] DateTime? startDate,
            [FromQuery] DateTime? endDate,
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 20)
        {
            try
            {
                var query = _context.CommentAiAnalyses
                    .Include(a => a.Comment)
                    .ThenInclude(c => c.Member)
                    .Include(a => a.Comment)
                    .ThenInclude(c => c.Restaurant)
                    .AsQueryable();

                // 關鍵字搜尋
                if (!string.IsNullOrEmpty(keyword))
                {
                    query = query.Where(a => 
                        a.Comment.Title.Contains(keyword) ||
                        a.Comment.Content.Contains(keyword) ||
                        a.TextAnalysisResult.Contains(keyword) ||
                        a.Comment.Member.Nickname.Contains(keyword) ||
                        a.Comment.Restaurant.Name.Contains(keyword));
                }

                // 食物相關性篩選
                if (isRelated.HasValue)
                {
                    query = query.Where(a => a.IsRelated == isRelated.Value);
                }

                // 日期範圍篩選
                if (startDate.HasValue)
                {
                    query = query.Where(a => a.AnalysisDate >= startDate.Value);
                }

                if (endDate.HasValue)
                {
                    query = query.Where(a => a.AnalysisDate <= endDate.Value);
                }

                var totalCount = await query.CountAsync();
                var results = await query
                    .OrderByDescending(a => a.AnalysisDate)
                    .Skip((page - 1) * pageSize)
                    .Take(pageSize)
                    .Select(a => new
                    {
                        AnalysisId = a.AnalysisId,
                        CommentId = a.CommentId,
                        MemberName = a.Comment.Member.Nickname,
                        RestaurantName = a.Comment.Restaurant.Name,
                        CommentTitle = a.Comment.Title,
                        AnalysisDate = a.AnalysisDate,
                        IsRelated = a.IsRelated,
                        TextAnalysisResult = a.TextAnalysisResult,
                        IsApproved = a.IsApproved,
                        RejectionReason = a.RejectionReason
                    })
                    .ToListAsync();

                return Ok(new
                {
                    success = true,
                    data = new
                    {
                        Results = results,
                        Pagination = new
                        {
                            Page = page,
                            PageSize = pageSize,
                            TotalCount = totalCount,
                            TotalPages = (int)Math.Ceiling((double)totalCount / pageSize)
                        }
                    }
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "搜尋驗證記錄失敗");
                return StatusCode(500, new { success = false, message = "搜尋失敗" });
            }
        }
    }
} 