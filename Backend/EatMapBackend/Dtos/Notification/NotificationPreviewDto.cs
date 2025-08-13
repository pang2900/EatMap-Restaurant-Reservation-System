using System;

namespace EatMapBackend.Dtos.Notification
{
    /// <summary>
    /// 用於顯示通知列表的資料傳輸物件
    /// </summary>
    public class NotificationPreviewDto
    {
        public int NotificationId { get; set; }
        public string Title { get; set; }
        public string Content { get; set; }
        public DateTime CreatedDate { get; set; }
        public bool IsRead { get; set; }
        public string TargetType { get; set; }
        public int? TargetId { get; set; }
    }
}
