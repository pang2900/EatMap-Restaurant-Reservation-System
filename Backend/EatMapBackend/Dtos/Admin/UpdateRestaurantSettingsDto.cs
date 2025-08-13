namespace EatMapBackend.Dtos.Admin
{
    public class UpdateRestaurantSettingsDto
    {
        public int RestaurantId { get; set; }
        public string Name { get; set; }
        public string Address { get; set; }
        public string Phone { get; set; }
        public string? ServiceMode { get; set; }
        public int? PriceRange { get; set; }
        public bool IsPublished { get; set; }
    }
} 