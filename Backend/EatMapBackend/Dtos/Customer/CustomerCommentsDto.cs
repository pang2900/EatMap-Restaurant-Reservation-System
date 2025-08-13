using EatMapBackend.Models;

namespace EatMapBackend.Dtos.Customer
{
    public class CustomerCommentsDto
    {
        public int CommentId { get; set; }

        public int? RestaurantId { get; set; }

        public int? MemberId { get; set; }

        public required string Title { get; set; }

        public required string Content { get; set; }

        public int? EnvironmentStar { get; set; }

        public int? FoodStar { get; set; }

        public int? ServiceStar { get; set; }

        public int? MoneyRange { get; set; }

        public DateTime? CommentDate { get; set; }

        public int? Good { get; set; }
        public bool IsDeleted { get; set; } = false; // 標記評論是否已被刪除
        public bool IsPending { get; set; } = false; // 標記評論是否待審核

        // 天氣資訊（動態查詢）
        public string? WeatherInfo { get; set; }

        public List<CustomerCommentPhotoDto> Photos { get; set; }

        public class CustomerCommentPhotoDto
        {
            public string PhotoUrl { get; set; }
            public bool IsPrimary { get; set; }
        }

    }
}