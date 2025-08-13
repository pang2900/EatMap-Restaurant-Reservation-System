using EatMapBackend.Dtos.Customer;
using EatMapBackend.Dtos.RestaurantAdmin;

namespace EatMapBackend.Dtos {
    public class MyRestaurantDTO {
        public int RestaurantId { get; set; }
        public string OwnerName { get; set; }
        public string Name { get; set; }
        public string Address { get; set; }
        public string Phone { get; set; }
        public List<CategoriesDto> Categories { get; set; }
        public string AverageCost { get; set; }
        public double? SumOfRatings { get; set; }
        public int? CommentCount { get; set; }
        public string ServiceMode { get; set; }
        public string PrimaryImageUrl { get; set; }
        public List<OtherImageDto> OtherImageUrl { get; set; }
        public List<OpenHourDayDto> OpenHours { get; set; }
        public string IsActive { get; set; }
        public string Description { get; set; }
        public List<RestaurantPolicyDto> Policies { get; set; }
        public List<MenuItemDto> MenuItems { get; set; } = new List<MenuItemDto>(); // New field
        public List<CommentDetailDto> Comments { get; set; } = new List<CommentDetailDto>(); // New field
    }
}
