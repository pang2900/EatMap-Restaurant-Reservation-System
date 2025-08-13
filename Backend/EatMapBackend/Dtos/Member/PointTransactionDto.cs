namespace EatMapBackend.Dtos.Member
{
    public class PointTransactionDto
    {
        public int MemberId { get; set; }
        public int Points { get; set; }
        public required string Type { get; set; } // e.g., "RegisterBonus", "Purchase", "AdminAdjustment"
        public required string Description { get; set; }
    }
}