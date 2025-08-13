using System.Collections.Generic;

namespace EatMapBackend.Dtos
{
    public class RestaurantDTO
    {
        public int RestaurantId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string OpeningHours { get; set; } = string.Empty; // Changed from PriceRange to OpeningHours
        public string AverageCost { get; set; } = string.Empty; // New field
        public double Star { get; set; } // New field
        public int CommentCount { get; set; } // New field
        public List<string> Categories { get; set; } = new List<string>();
        public string ImageUrl { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty; // New field
        public List<MenuItemDto> MenuItems { get; set; } = new List<MenuItemDto>(); // New field
        public List<CommentDetailDto> Comments { get; set; } = new List<CommentDetailDto>(); // New field
        public List<RestaurantDTO> NearbyRestaurants { get; set; } = new List<RestaurantDTO>(); // New field for nearby restaurants
        public string? ServiceMode { get; set; }
        public int? PriceRange { get; set; }
        public bool IsPublished { get; set; }
    }
}