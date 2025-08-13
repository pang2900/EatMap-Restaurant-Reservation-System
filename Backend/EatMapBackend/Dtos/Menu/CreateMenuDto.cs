
using System.Collections.Generic;

namespace EatMapBackend.Dtos.Menu
{
    public class CreateMenuDto
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public int Price { get; set; }
        public string ImageUrl { get; set; }
        public bool IsAvailable { get; set; }
        public int? MenuCategoryId { get; set; }
        public int RestaurantId { get; set; }
        public List<OptionGroupDto> OptionGroups { get; set; }
    }
}
