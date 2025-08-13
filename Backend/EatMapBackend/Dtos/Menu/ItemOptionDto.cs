namespace EatMapBackend.Dtos.Menu
{
    public class ItemOptionDto
    {
        public int ItemOptionId { get; set; }
        public string OptionName { get; set; }
        public int Price { get; set; }
        public bool IsDefault { get; set; }
    }
}