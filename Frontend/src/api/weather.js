// src/api/weather.js
import api from './api'

// 使用後端 API 呼叫



/**
 * 取得高雄市天氣預報
 * @returns {Promise} 高雄市天氣預報資料
 */
export const getKaohsiungWeather = async () => {
  try {
    const response = await api.get('/weather/kaohsiung');
    console.log('後端 API 回應:', response.data); // 除錯用
    
    // 檢查回應格式
    if (!response.data || !response.data.success) {
      console.error('後端 API 回應格式錯誤:', response.data);
      return {
        success: false,
        error: response.data?.message || '後端回應格式錯誤',
        location: '高雄市'
      };
    }
    
    // 檢查是否有資料
    if (!response.data.data) {
      console.error('後端 API 回應中沒有天氣資料');
      return {
        success: false,
        error: '後端回應中沒有天氣資料',
        location: '高雄市'
      };
    }
    
    return {
      success: true,
      data: response.data.data, // 後端回傳的資料在 data 欄位中
      location: '高雄市'
    };
  } catch (error) {
    console.error('取得高雄市天氣預報失敗:', error);
    return {
      success: false,
      error: error.response?.data?.message || error.message,
      location: '高雄市'
    };
  }
};

/**
 * 解析天氣描述文字，提取關鍵資訊
 * @param {string} description - 天氣描述文字
 * @returns {object} 解析後的天氣資訊
 */
export const parseWeatherDescription = (description) => {
  const result = {
    temperature: null,
    rainProbability: null,
    weather: null,
    comfort: null,
    wind: null,
    humidity: null
  };

  try {
    // 提取溫度 - 支援多種格式
    // 1. 範圍溫度 (如: 27至28度)
    const tempRangeMatch = description.match(/溫度攝氏(\d+)至(\d+)度/);
    if (tempRangeMatch) {
      const min = parseInt(tempRangeMatch[1]);
      const max = parseInt(tempRangeMatch[2]);
      result.temperature = Math.round((min + max) / 2);
    } else {
      // 2. 單一溫度 (如: 30度)
      const tempMatch = description.match(/溫度攝氏(\d+)度/);
      if (tempMatch) {
        result.temperature = parseInt(tempMatch[1]);
      } else {
        // 3. 簡化格式 (如: 攝氏30度)
        const simpleTempMatch = description.match(/攝氏(\d+)度/);
        if (simpleTempMatch) {
          result.temperature = parseInt(simpleTempMatch[1]);
        }
      }
    }

    // 提取降雨機率
    const rainMatch = description.match(/降雨機率(\d+)%/);
    if (rainMatch) {
      result.rainProbability = parseInt(rainMatch[1]);
    }

    // 提取天氣狀況
    const weatherMatch = description.match(/^([^。]+)/);
    if (weatherMatch) {
      result.weather = weatherMatch[1];
    }

    // 提取舒適度
    const comfortMatch = description.match(/(舒適|悶熱|寒冷|涼爽)/);
    if (comfortMatch) {
      result.comfort = comfortMatch[1];
    }

    // 提取風向和風速
    const windMatch = description.match(/([東西南北偏]+風)\s+平均風速([^。]+)/);
    if (windMatch) {
      result.wind = {
        direction: windMatch[1],
        speed: windMatch[2]
      };
    }

    // 提取濕度
    const humidityMatch = description.match(/相對濕度(\d+)至(\d+)%/);
    if (humidityMatch) {
      result.humidity = {
        min: parseInt(humidityMatch[1]),
        max: parseInt(humidityMatch[2])
      };
    } else {
      const singleHumidityMatch = description.match(/相對濕度(\d+)%/);
      if (singleHumidityMatch) {
        result.humidity = {
          min: parseInt(singleHumidityMatch[1]),
          max: parseInt(singleHumidityMatch[1])
        };
      }
    }
  } catch (error) {
    console.error('解析天氣描述失敗:', error);
  }

  return result;
};

/**
 * 取得當前時段的天氣資訊
 * @param {object} weatherData - 天氣資料
 * @returns {object} 當前天氣資訊
 */
export const getCurrentWeatherInfo = (weatherData) => {
  try {
    if (!weatherData?.records?.Locations?.[0]?.Location?.[0]?.WeatherElement?.[0]?.Time) {
      return null;
    }

    const timeSlots = weatherData.records.Locations[0].Location[0].WeatherElement[0].Time;
    const now = new Date();
    
    // 找到當前時段
    const currentSlot = timeSlots.find(slot => {
      const startTime = new Date(slot.StartTime);
      const endTime = new Date(slot.EndTime);
      return now >= startTime && now < endTime;
    });

    if (currentSlot) {
      const description = currentSlot.ElementValue[0].WeatherDescription;
      return parseWeatherDescription(description);
    }

    // 如果找不到當前時段，返回第一個時段
    if (timeSlots.length > 0) {
      const description = timeSlots[0].ElementValue[0].WeatherDescription;
      return parseWeatherDescription(description);
    }

    return null;
  } catch (error) {
    console.error('取得當前天氣資訊失敗:', error);
    return null;
  }
};

/**
 * 取得未來幾小時的天氣預報
 * @param {object} weatherData - 天氣資料
 * @param {number} hours - 小時數 (預設 24)
 * @returns {array} 未來天氣預報陣列
 */
export const getHourlyForecast = (weatherData, hours = 24) => {
  try {
    if (!weatherData?.records?.Locations?.[0]?.Location?.[0]?.WeatherElement?.[0]?.Time) {
      return [];
    }

    const timeSlots = weatherData.records.Locations[0].Location[0].WeatherElement[0].Time;
    const now = new Date();
    
    // 過濾未來時段
    const futureSlots = timeSlots.filter(slot => {
      const startTime = new Date(slot.StartTime);
      return startTime > now;
    });

    console.log('所有時段數量:', timeSlots.length);
    console.log('未來時段數量:', futureSlots.length);
    
    // 返回所有未來時段，不限制數量
    return futureSlots.map(slot => {
      const description = slot.ElementValue[0].WeatherDescription;
      const parsed = parseWeatherDescription(description);
      return {
        ...parsed,
        startTime: slot.StartTime,
        endTime: slot.EndTime
      };
    });
  } catch (error) {
    console.error('取得小時預報失敗:', error);
    return [];
  }
};

export default {
  getKaohsiungWeather,
  parseWeatherDescription,
  getCurrentWeatherInfo,
  getHourlyForecast
}; 