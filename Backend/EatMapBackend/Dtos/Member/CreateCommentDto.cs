using System;
using System.Collections.Generic;
using Microsoft.AspNetCore.Http;

namespace EatMapBackend.Dtos.Member
{
    public class CreateCommentDto
    {
        public int RestaurantId { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Content { get; set; } = string.Empty;
        public int EnvironmentStar { get; set; }
        public int FoodStar { get; set; }
        public int ServiceStar { get; set; }
        public int MoneyRange { get; set; }
        public DateTime? VisitDate { get; set; } // 訪問餐廳的日期
        public List<AddCommentPhotoDto>? Photos { get; set; }
    }

    public class AddCommentPhotoDto
    {
        public string PhotoUrl { get; set; } = string.Empty;
        public bool IsPrimary { get; set; } = false;
    }
} 