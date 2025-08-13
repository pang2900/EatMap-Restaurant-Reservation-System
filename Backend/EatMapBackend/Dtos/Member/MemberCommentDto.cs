using System;
using System.Collections.Generic;

namespace EatMapBackend.Dtos.Member
{
    public class MemberCommentDto
    {
        public int CommentId { get; set; }
        public int? RestaurantId { get; set; }
        public string? RestaurantName { get; set; }
        public int? MemberId { get; set; }
        public string? Title { get; set; }
        public string? Content { get; set; }
        public int? EnvironmentStar { get; set; }
        public int? FoodStar { get; set; }
        public int? ServiceStar { get; set; }
        public int? MoneyRange { get; set; }
        public DateTime? CommentDate { get; set; } // 評論日期（同時作為訪問日期和發布日期）
        public bool? State { get; set; }
        public string? StateReason { get; set; }
        public int? CommentPhotoId { get; set; }
        public int? ParentCommentId { get; set; }
        public int? Good { get; set; }

        public List<MemberCommentPhotoDto> Photos { get; set; } = new();
    }

    public class MemberCommentPhotoDto
    {
        public string PhotoUrl { get; set; } = string.Empty;
        public bool IsPrimary { get; set; }
    }
}
