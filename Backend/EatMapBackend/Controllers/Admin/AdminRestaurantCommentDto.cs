using System;
using System.Collections.Generic;

namespace EatMapBackend.Dtos.Admin
{
    /// <summary>
    /// 餐廳管理者評論資料傳輸物件
    /// 用於餐廳管理者在後台查看自己餐廳的評論資料
    /// </summary>
    public class AdminRestaurantCommentDto
    {
        // 基本評論資訊
        public int CommentId { get; set; }
        public int? RestaurantId { get; set; }
        public string? RestaurantName { get; set; }
        public int? MemberId { get; set; }
        
        // 會員資訊
        public string? MemberNickname { get; set; }
        
        // 評論內容
        public string Title { get; set; } = string.Empty;
        public string Content { get; set; } = string.Empty;
        
        // 評分資訊
        public int? EnvironmentStar { get; set; }
        public int? FoodStar { get; set; }
        public int? ServiceStar { get; set; }
        public double AverageStar { get; set; } // 平均星級
        public int? MoneyRange { get; set; }
        
        // 時間資訊
        public DateTime? CommentDate { get; set; }
        
        
        // 互動資訊
        public int? Good { get; set; } 
        
        // 照片資訊
        public List<AdminRestaurantCommentPhotoDto> Photos { get; set; } = new List<AdminRestaurantCommentPhotoDto>();
        
    }

    /// <summary>
    /// 餐廳管理者評論照片資料傳輸物件
    /// </summary>
    public class AdminRestaurantCommentPhotoDto
    {
        public int CommentPhotoId { get; set; }
        public string PhotoUrl { get; set; } = string.Empty;
        public bool IsPrimary { get; set; }
        public DateTime? UploadDate { get; set; }
    }
}
