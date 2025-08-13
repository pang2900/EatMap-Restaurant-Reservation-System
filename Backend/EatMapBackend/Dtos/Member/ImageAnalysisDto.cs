using System.Collections.Generic;

namespace EatMapBackend.Dtos.Member
{
    public class ImageAnalysisDto
    {
        public bool IsRelated { get; set; }
        public string? Description { get; set; }
        public List<string>? ContentTags { get; set; }
        public double Confidence { get; set; }
        public string? ErrorMessage { get; set; }
    }

    public class CommentAnalysisResultDto
    {
        public int CommentId { get; set; }
        public List<ImageAnalysisDto> ImageAnalyses { get; set; } = new List<ImageAnalysisDto>();
        public string OverallRecommendation { get; set; } = string.Empty;
        public bool HasInappropriateContent { get; set; }
        public bool HasUnrelatedContent { get; set; }
    }
} 