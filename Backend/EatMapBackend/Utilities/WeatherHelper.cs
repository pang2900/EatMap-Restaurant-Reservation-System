using System;

namespace EatMapBackend.Utilities
{
    public static class WeatherHelper
    {
        /// <summary>
        /// 從餐廳地址中提取地區資訊
        /// </summary>
        /// <param name="address">餐廳地址</param>
        /// <returns>地區名稱，如果無法提取則返回 null</returns>
        public static string ExtractDistrictFromAddress(string address)
        {
            if (string.IsNullOrEmpty(address))
                return null;

            // 高雄市的區
            var kaohsiungDistricts = new[] { 
                "前金區", "三民區", "鼓山區", "左營區", "鳳山區", 
                "新興區", "苓雅區", "鹽埕區", "前鎮區", "楠梓區" 
            };

            // 檢查是否包含高雄市的區
            foreach (var district in kaohsiungDistricts)
            {
                if (address.Contains(district))
                {
                    return district;
                }
            }

            // 特殊處理
            if (address.Contains("屏東縣屏東市"))
            {
                return "屏東市"; // 或者返回 null，因為我們主要處理高雄市
            }

            // 其他情況（如「你家」）
            return null;
        }

        /// <summary>
        /// 格式化天氣資訊顯示
        /// </summary>
        /// <param name="district">地區</param>
        /// <param name="date">日期</param>
        /// <param name="description">天氣描述</param>
        /// <param name="temperature">溫度</param>
        /// <returns>格式化的天氣資訊字串</returns>
        public static string FormatWeatherInfo(string district, DateTime date, string description, string temperature)
        {
            if (string.IsNullOrEmpty(district) || string.IsNullOrEmpty(description) || string.IsNullOrEmpty(temperature))
                return null;

            // 解析天氣描述，提取各項資訊
            var parts = description.Split('。');
            var mainWeather = parts[0]; // 主要天氣狀況
            
            // 提取降雨機率
            var rainProbability = "";
            var rainMatch = System.Text.RegularExpressions.Regex.Match(description, @"降雨機率(\d+)%");
            if (rainMatch.Success)
            {
                rainProbability = rainMatch.Groups[1].Value;
            }
            
            // 提取濕度
            var humidity = "";
            var humidityMatch = System.Text.RegularExpressions.Regex.Match(description, @"相對濕度(\d+)至(\d+)%");
            if (humidityMatch.Success)
            {
                humidity = humidityMatch.Groups[1].Value;
            }
            else
            {
                var singleHumidityMatch = System.Text.RegularExpressions.Regex.Match(description, @"相對濕度(\d+)%");
                if (singleHumidityMatch.Success)
                {
                    humidity = singleHumidityMatch.Groups[1].Value;
                }
            }
            
            // 提取舒適度
            var comfort = "";
            var comfortMatch = System.Text.RegularExpressions.Regex.Match(description, @"(舒適|悶熱|寒冷|涼爽)");
            if (comfortMatch.Success)
            {
                comfort = comfortMatch.Groups[1].Value;
            }
            
            // 組合顯示格式：溫度 天氣狀況 舒適度 | 降雨機率 濕度
            var result = $"{temperature} {mainWeather}";
            if (!string.IsNullOrEmpty(comfort))
            {
                result += $" {comfort}";
            }
            if (!string.IsNullOrEmpty(rainProbability) || !string.IsNullOrEmpty(humidity))
            {
                result += $" | ☔ {rainProbability}% 💧 {humidity}%";
            }
            
            return result;
        }
    }
} 