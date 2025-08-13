using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EatMapBackend.Models
{
    public class CommentAiAnalysis
    {
        [Key]
        public int AnalysisId { get; set; }
        
        [Required]
        public int CommentId { get; set; }
        
        // 圖片判斷
        public bool? IsRelated { get; set; }
        
        // 文字審核詳細結果（JSON格式）
        public string? TextAnalysisResult { get; set; }
        
        // 綜合判斷
        public bool? IsApproved { get; set; }
        public string? RejectionReason { get; set; }
        
        // 系統欄位
        public DateTime AnalysisDate { get; set; } = DateTime.UtcNow;
        
        // 導航屬性
        public virtual Comment? Comment { get; set; }
    }
} 