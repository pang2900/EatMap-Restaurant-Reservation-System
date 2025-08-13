using EatMapBackend.Dtos.Customer;

namespace EatMapBackend.Dtos {
    public class OpenHourDayDto {
        public int WeekDay { get; set; } // 1 = 星期一, 7 = 星期日
        public string DayName { get; set; } // "星期一"
        public List<HourSlotDto> Slots { get; set; }
    }
}
