namespace EatMapBackend.Dtos.Customer {
    public class MapRestaurantDTO {
        public int RestaurantId { get; set; }
        public string Name { get; set; }
        public string Address { get; set; }
        public double Latitude { get; set; } // 緯度
        public double Longitude { get; set; } // 經度
        public string Phone { get; set; }
        public List<string> Categories { get; set; }
        public string AverageCost { get; set; }
        public double? SumOfRatings { get; set; }
        public int DistanceMeters { get; set; }
        public string ServiceMode { get; set; }
        public string ImageUrl { get; set; }
        public Dictionary<string, List<HourSlotDto>> OpenHours { get; set; } // 存 WeekDay : "1", OpenTime : "10:00", CloseTime : "22:00" 的字典   
        public string Description { get; set; }
        public List<RestaurantPolicyDto> Policies { get; set; } // 餐廳政策列表
    }
}
