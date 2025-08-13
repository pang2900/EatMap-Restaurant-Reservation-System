using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EatMapBackend.Models
{
    /// <summary>
    /// 通知模板資料模型
    /// 注意：這是新增的模型，需要在不變動現有資料庫的前提下使用
    /// 可以考慮將模板資料存儲在設定檔或快取中
    /// </summary>
    public class NotificationTemplate
    {
        [Key]
        public int TemplateId { get; set; }
        
        [Required]
        [StringLength(50)]
        public required string TemplateName { get; set; }
        
        [Required]
        [StringLength(20)]
        public required string NotificationType { get; set; }
        
        [Required]
        [StringLength(100)]
        public required string Title { get; set; }
        
        [Required]
        [StringLength(1000)]
        public required string Content { get; set; }
        
        public bool IsPush { get; set; } = true;
        public bool IsEmail { get; set; } = false;
        public bool IsSms { get; set; } = false;
        
        [Range(1, 5)]
        public int Priority { get; set; } = 3;
        
        public bool IsActive { get; set; } = true;
        
        [StringLength(500)]
        public string? Description { get; set; }
        
        [StringLength(1000)]
        public string? Variables { get; set; } // JSON 格式存儲變數列表
        
        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedDate { get; set; }
        
        [StringLength(50)]
        public string? CreatedBy { get; set; }
        
        [StringLength(50)]
        public string? UpdatedBy { get; set; }
    }
}