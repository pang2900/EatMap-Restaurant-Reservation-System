namespace EatMapBackend.Dtos
{
    public class MenuItemDto
    {
        public int MenuItemId { get; set; }
        public required string Name { get; set; }
        public required string Price { get; set; }
    }
}