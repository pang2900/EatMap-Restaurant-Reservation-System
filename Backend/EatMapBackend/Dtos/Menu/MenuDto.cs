namespace EatMapBackend.Dtos.Menu
{
    public class MenuDto
    {
        public int MenuId { get; set; }
        public string Name { get; set; }
        public int Price { get; set; }
        public string ImageUrl { get; set; }
        public string Description { get; set; }

        public bool IsAvailable { get; set; }
        public int? MenuCategoryId { get; set; }

        public List<OptionGroupDto> OptionGroups { get; set; }
    }
}