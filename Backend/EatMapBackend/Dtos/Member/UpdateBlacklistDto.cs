namespace EatMapBackend.Dtos.Member
{
    public class UpdateBlacklistDto
    {
        public required string Reason { get; set; }
        public DateTime? ExpireDate { get; set; }
        public required string Status { get; set; }
        public required string Notes { get; set; }
    }
}