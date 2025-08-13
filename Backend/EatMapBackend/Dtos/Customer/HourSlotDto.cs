namespace EatMapBackend.Dtos.Customer
{
    public class HourSlotDto {
        public string OpenTime { get; set; } = string.Empty;
        public string CloseTime { get; set; } = string.Empty;
        public string? Note { get; set; }
    }
}
