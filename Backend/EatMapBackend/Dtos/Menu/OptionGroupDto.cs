namespace EatMapBackend.Dtos.Menu
{
    public class OptionGroupDto
    {
        public int OptionGroupId { get; set; }
        public string GroupName { get; set; }
        public string SelectionType { get; set; }
        public List<ItemOptionDto> Options { get; set; }
    }
}