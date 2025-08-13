using System;

namespace EatMapBackend.Dtos.Comment
{
    public class CommentDto
    {
        public int CommentId { get; set; }
        public int? RestaurantId { get; set; }
        public string RestaurantName { get; set; } = string.Empty; // 新增的餐廳名稱
        public int? MemberId { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Content { get; set; } = string.Empty;
        public int? EnvironmentStar { get; set; }
        public int? FoodStar { get; set; }
        public int? ServiceStar { get; set; }
        public int? MoneyRange { get; set; }
        public DateTime? CommentDate { get; set; }
        public bool? State { get; set; }
        public string StateReason { get; set; } = string.Empty;
        public int? CommentPhotoId { get; set; }
        public int? ParentCommentId { get; set; }
        public int? Good { get; set; }
        public int? PointLogId { get; set; }
    }
}
