using System;
using System.Collections.Generic;

namespace EatMapBackend.Dtos.Admin
{
    public class AdminCommentWithPhotosDto
    {
        public int CommentId { get; set; }
        public int RestaurantId { get; set; }
        public string? RestaurantName { get; set; } // Added
        public int MemberId { get; set; }
        public string Title { get; set; }
        public string Content { get; set; }
        public int EnvironmentStar { get; set; } // Corrected spelling
        public int FoodStar { get; set; }
        public int ServiceStar { get; set; }
        public int MoneyRange { get; set; }
        public DateTime CommentDate { get; set; }
        public bool? State { get; set; } // 審核狀態：true=上架, false=下架, null=待審核
        public string StateReason { get; set; } = string.Empty; // 審核理由
        public List<AdminCommentPhotoDto> Photos { get; set; }
    }

    public class AdminCommentPhotoDto
    {
        public string PhotoURL { get; set; }
        public bool IsPrimary { get; set; }
    }
}