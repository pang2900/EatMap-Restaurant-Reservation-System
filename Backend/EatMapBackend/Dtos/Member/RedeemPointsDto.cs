namespace EatMapBackend.Dtos.Member
{
    public class RedeemPointsDto
    {
        public int PointsToRedeem { get; set; }
        public int? RedeemItemId { get; set; } // Optional: if redeeming for a specific item
    }
}