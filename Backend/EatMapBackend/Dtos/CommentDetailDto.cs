namespace EatMapBackend.Dtos
{
    public class CommentDetailDto
    {
        public int CommentId { get; set; }
        public int UserId { get; set; }
        public required string UserName { get; set; }
        public required string Avatar { get; set; }
        public int? EnviromentStar { get; set; }
        public int? FoodStar { get; set; }
        public int? ServiceStar { get; set; }
        public double Star { get; set; }
        public required string Title { get; set; }
        public required string Content { get; set; }
        public required string Date { get; set; }
        public int Good { get; set; }
    }
}