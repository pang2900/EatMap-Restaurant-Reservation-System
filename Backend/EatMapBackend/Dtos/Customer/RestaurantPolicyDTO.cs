namespace EatMapBackend.Dtos.Customer {
    public class RestaurantPolicyDto {
        public int PolicyId { get; set; }
        public string PolicyName { get; set; } = string.Empty;
        public string PolicyDescription { get; set; } = string.Empty;
        public string? PolicyPhoto { get; set; }
    }
}