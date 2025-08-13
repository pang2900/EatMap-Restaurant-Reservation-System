namespace EatMapBackend.Dtos.Member
{
    public class AddBlacklistDto
    {
        public int MemberId { get; set; }
        public required string Reason { get; set; }
        public DateTime? ExpireDate { get; set; }
        public required string Status { get; set; }
        public required string Notes { get; set; }
    }
}