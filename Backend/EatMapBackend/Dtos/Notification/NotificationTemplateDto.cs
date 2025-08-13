using System.ComponentModel.DataAnnotations;

namespace EatMapBackend.Dtos.Notification
{
    /// <summary>
    /// 通知模板 DTO
    /// </summary>
    public class NotificationTemplateDto
    {
        public int? TemplateId { get; set; }

        [Required]
        [StringLength(100, ErrorMessage = "模板名稱長度不能超過 100 個字元")]
        public string TemplateName { get; set; } = string.Empty;

        [Required]
        [StringLength(50, ErrorMessage = "通知類型長度不能超過 50 個字元")]
        public string NotificationType { get; set; } = string.Empty;

        [Required]
        [StringLength(200, ErrorMessage = "標題長度不能超過 200 個字元")]
        public string Title { get; set; } = string.Empty;

        [Required]
        [StringLength(2000, ErrorMessage = "內容長度不能超過 2000 個字元")]
        public string Content { get; set; } = string.Empty;

        public bool IsPush { get; set; } = true;

        public bool IsEmail { get; set; } = false;

        public bool IsSms { get; set; } = false;

        [Range(1, 5, ErrorMessage = "優先級必須在 1-5 之間")]
        public int Priority { get; set; } = 3;

        public bool IsActive { get; set; } = true;

        [StringLength(500, ErrorMessage = "描述長度不能超過 500 個字元")]
        public string? Description { get; set; }

        public List<string> Variables { get; set; } = new();

        public DateTime? CreatedAt { get; set; }

        public DateTime? UpdatedAt { get; set; }
    }

    /// <summary>
    /// 通知模板預覽 DTO
    /// </summary>
    public class NotificationTemplatePreviewDto
    {
        public string Title { get; set; } = string.Empty;
        public string Content { get; set; } = string.Empty;
        public string OriginalTitle { get; set; } = string.Empty;
        public string OriginalContent { get; set; } = string.Empty;
        public List<string> Variables { get; set; } = new();
        public Dictionary<string, string> ProvidedVariables { get; set; } = new();
    }

    /// <summary>
    /// 通知類型 DTO
    /// </summary>
    public class NotificationTypeDto
    {
        public string Value { get; set; } = string.Empty;
        public string Label { get; set; } = string.Empty;
        public string? Description { get; set; }
        public List<string> CommonVariables { get; set; } = new();
    }

    /// <summary>
    /// 批量發送通知 DTO
    /// </summary>
    public class BatchSendNotificationDto
    {
        [Required]
        public int TemplateId { get; set; }

        [Required]
        public List<int> ReceiverIds { get; set; } = new();

        public Dictionary<string, string> Variables { get; set; } = new();

        public DateTime? ScheduledTime { get; set; }

        public bool IsPush { get; set; } = true;

        public bool IsEmail { get; set; } = false;

        public bool IsSms { get; set; } = false;
    }
}