namespace EatMapBackend.Dtos.Member
{
    public class UpdateAppealDto
    {
        public required string Status { get; set; }
        public required string AdminResponse { get; set; }
        public int? ProcessedBy { get; set; }
    }
}