using System;

namespace EatMapBackend.Dtos.Admin
{
    public class AdminCommentReviewDto
    {
        public int CommentId { get; set; }
        public bool? State { get; set; } // null = 已通過, true = 待審核, false = 已下架
        public string StateReason { get; set; } = string.Empty; // 審核理由
    }
}

