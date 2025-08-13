namespace EatMapBackend.Dtos.Customer {
    public class CustomerRestaurantDTO {
        public int RestaurantId { get; set; }
        public string Name { get; set; }
        public string Address { get; set; }
        public string Phone { get; set; }
        public List<string> Categories { get; set; }
        public string AverageCost { get; set; }
        public double? SumOfRatings { get; set; }
        public int? CommentCount { get; set; }
        public string ServiceMode { get; set; }
        public string ImageUrl { get; set; }
        public List<string> OtherImageUrls { get; set; } = new List<string>();
        public Dictionary<string, List<HourSlotDto>> OpenHours { get; set; }
        public string Description { get; set; }
        public List<RestaurantPolicyDto> Policies { get; set; }
    }
}