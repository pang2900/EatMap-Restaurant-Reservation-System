<template>
  <div class="floating-weather-widget">
    <!-- 浮動小圖示 -->
    <div 
      class="weather-icon" 
      @click="toggleExpanded"
      :class="{ 'expanded': isExpanded }"
    >
      <div v-if="loading" class="loading-icon">
        <el-icon class="is-loading"><Loading /></el-icon>
      </div>
      <div v-else-if="currentWeather" class="weather-content">
        <div class="temperature">{{ currentWeather.temperature }}°</div>
        <div class="weather-desc">{{ getWeatherIcon(currentWeather.weather) }}</div>
      </div>
      <div v-else class="error-icon">
        <el-icon><Warning /></el-icon>
      </div>
    </div>

    <!-- 展開的天氣詳情 -->
    <transition name="slide-up">
      <div v-if="isExpanded" class="weather-details">
        <div class="details-header">
          <h3>高雄市天氣</h3>
          <el-button 
            link
            @click="toggleExpanded"
            class="close-btn"
          >
            <el-icon><Close /></el-icon>
          </el-button>
        </div>

        <!-- 地區選擇 -->
        <div class="location-selector">
          <el-select 
            v-model="selectedDistrict" 
            @change="onDistrictChange"
            placeholder="選擇地區"
            size="small"
            style="width: 100%; margin-bottom: 10px;"
          >
            <el-option
              v-for="district in districts"
              :key="district"
              :label="district"
              :value="district"
            />
          </el-select>
        </div>

        <!-- 日期按鈕選擇 -->
        <div class="date-buttons">
          <el-button
            v-for="dateOption in dateOptions"
            :key="dateOption.value"
            :type="selectedDate.toDateString() === dateOption.value.toDateString() ? 'primary' : 'default'"
            size="small"
            @click="onDateButtonClick(dateOption.value)"
            class="date-button"
          >
            {{ dateOption.label }}
          </el-button>
        </div>

        <div v-if="loading" class="loading-details">
          <el-icon class="is-loading"><Loading /></el-icon>
          載入中...
        </div>

        <div v-else-if="currentWeather" class="weather-info">
          <!-- 當前天氣 -->
          <div class="current-weather">
            <div class="main-info">
              <div class="temp-display">
                <span class="temp-value">{{ currentWeather.temperature }}°C</span>
                <span class="comfort">{{ currentWeather.comfort }}</span>
              </div>
              <div class="weather-main">
                <span class="weather-text">{{ currentWeather.weather }}</span>
                <span class="rain-prob" v-if="currentWeather.rainProbability">
                  降雨機率 {{ currentWeather.rainProbability }}%
                  <span v-if="currentWeather.humidity"> | 濕度 {{ currentWeather.humidity.min }}%</span>
                </span>
              </div>
            </div>
          </div>



          <!-- 指定日期預報 -->
          <div v-if="getUpcomingForecast().length > 0" class="forecast-section">
            <h4>{{ selectedDate.toLocaleDateString() }} 預報</h4>
            <div class="forecast-list">
              <div 
                v-for="(forecast, index) in getUpcomingForecast()" 
                :key="index"
                class="forecast-item"
              >
                <div class="forecast-time">{{ formatTime(forecast.startTime) }}</div>
                <div class="forecast-weather">{{ getWeatherIcon(forecast.weather) }}</div>
                <div class="forecast-temp">{{ forecast.temperature || 'N/A' }}°</div>
                <div class="forecast-rain" v-if="forecast.rainProbability">
                  {{ forecast.rainProbability }}%
                </div>
              </div>
            </div>
          </div>

          <!-- 更新時間 -->
          <div class="update-time">
            最後更新: {{ formatUpdateTime() }}
          </div>
        </div>

        <div v-else class="error-details">
          <el-alert
            title="無法載入天氣資料"
            type="error"
            show-icon
            :closable="false"
          />
          <el-button @click="loadWeatherData" type="primary" size="small">
            重新載入
          </el-button>
        </div>
      </div>
    </transition>
  </div>
</template>

<script>
import { ref, computed, onMounted, onUnmounted } from 'vue'
import { ElMessage } from 'element-plus'
import { Loading, Warning, Close } from '@element-plus/icons-vue'
import { 
  getKaohsiungWeather, 
  getCurrentWeatherInfo, 
  getHourlyForecast,
  parseWeatherDescription
} from '@/api/weather'

// 模組級別的防重複標記（所有組件實例共享）
let globalApiCallInProgress = false

export default {
  name: 'FloatingWeatherWidget',
  components: {
    Loading,
    Warning,
    Close
  },
  setup() {
    const isExpanded = ref(false)
    const loading = ref(false)
    const weatherData = ref(null)
    const currentWeather = ref(null)
    const hourlyForecast = ref([])
    const lastUpdate = ref(null)
    const refreshInterval = ref(null)
    const selectedDistrict = ref('前金區')
    const selectedDate = ref(new Date())
    
    const districts = [
      '三民區', '鼓山區', '左營區', '鳳山區', '新興區', 
      '苓雅區', '鹽埕區', '前金區', '前鎮區'
    ]

    // 日期選項（今天、明天、後天）
    const dateOptions = computed(() => {
      const today = new Date()
      const tomorrow = new Date(today)
      tomorrow.setDate(today.getDate() + 1)
      const dayAfterTomorrow = new Date(today)
      dayAfterTomorrow.setDate(today.getDate() + 2)
      
      return [
        {
          label: today.toLocaleDateString('zh-TW', { month: 'numeric', day: 'numeric' }),
          value: today
        },
        {
          label: tomorrow.toLocaleDateString('zh-TW', { month: 'numeric', day: 'numeric' }),
          value: tomorrow
        },
        {
          label: dayAfterTomorrow.toLocaleDateString('zh-TW', { month: 'numeric', day: 'numeric' }),
          value: dayAfterTomorrow
        }
      ]
    })

    // 防重複呼叫的標記（組件級別）
    let isLoading = false

    // 載入天氣資料
    const loadWeatherData = async () => {
      // 防止重複呼叫（組件級別）
      if (isLoading) {
        console.log('天氣資料正在載入中，跳過重複呼叫')
        return
      }
      
      // 防止重複呼叫（全域級別）
      if (globalApiCallInProgress) {
        console.log('天氣 API 正在呼叫中，跳過重複呼叫')
        return
      }
      
      isLoading = true
      globalApiCallInProgress = true
      loading.value = true
      
      try {
        console.log('開始載入天氣資料...')
        const result = await getKaohsiungWeather()
        console.log('天氣 API 回應:', result) // 除錯用
        
        if (result.success && result.data) {
          console.log('天氣資料載入成功，資料結構:', result.data)
          weatherData.value = result.data
          // 根據選擇的地區更新天氣資訊
          updateWeatherForDistrict(selectedDistrict.value)
          lastUpdate.value = new Date()
          
          // 儲存到 localStorage
          localStorage.setItem('weatherData', JSON.stringify({
            data: result.data,
            timestamp: new Date().getTime(),
            location: '高雄市'
          }))
          
          ElMessage.success('天氣資料已更新')
        } else {
          console.error('天氣資料載入失敗:', result)
          console.error('失敗原因:', result.error)
          ElMessage.error(result.error || '載入天氣資料失敗')
        }
      } catch (error) {
        console.error('載入天氣資料失敗:', error)
        ElMessage.error('載入天氣資料失敗')
      } finally {
        loading.value = false
        isLoading = false
        globalApiCallInProgress = false
      }
    }

    // 從 localStorage 載入快取的天氣資料
    const loadCachedWeatherData = () => {
      try {
        const cached = localStorage.getItem('weatherData')
        if (cached) {
          const parsed = JSON.parse(cached)
          const cacheAge = new Date().getTime() - parsed.timestamp
          const maxAge = 30 * 60 * 1000 // 30 分鐘
          
          if (cacheAge < maxAge) {
            console.log('使用快取的天氣資料')
            weatherData.value = parsed.data
            updateWeatherForDistrict(selectedDistrict.value)
            lastUpdate.value = new Date(parsed.timestamp)
            return true
          } else {
            console.log('快取資料已過期，重新載入')
            localStorage.removeItem('weatherData')
          }
        }
      } catch (error) {
        console.error('載入快取資料失敗:', error)
        localStorage.removeItem('weatherData')
      }
      return false
    }

    // 根據地區和日期更新天氣資訊
    const updateWeatherForDistrict = (district) => {
      console.log('更新地區天氣:', district)
      console.log('天氣資料:', weatherData.value)
      
      if (!weatherData.value?.records?.Locations?.[0]?.Location) {
        console.error('天氣資料結構不正確')
        return
      }
      
      // 找到對應地區的資料
      const locationData = weatherData.value.records.Locations[0].Location.find(
        loc => loc.LocationName === district
      )
      
      console.log('找到的地區資料:', locationData)
      
      if (locationData) {
        const mockData = { records: { Locations: [{ Location: [locationData] }] } }
        // 根據選中的日期更新當前天氣資訊
        currentWeather.value = getWeatherInfoForDate(mockData, selectedDate.value)
        hourlyForecast.value = getHourlyForecast(mockData, 24)
        console.log('解析後的天氣資訊:', currentWeather.value)
      } else {
        console.error('找不到地區資料:', district)
      }
    }

    // 根據指定日期取得天氣資訊
    const getWeatherInfoForDate = (weatherData, targetDate) => {
      try {
        if (!weatherData?.records?.Locations?.[0]?.Location?.[0]?.WeatherElement?.[0]?.Time) {
          return null;
        }

        const timeSlots = weatherData.records.Locations[0].Location[0].WeatherElement[0].Time;
        
        // 找到指定日期的第一個時段
        const targetDateString = targetDate.toDateString();
        const dateSlot = timeSlots.find(slot => {
          const slotDate = new Date(slot.StartTime);
          return slotDate.toDateString() === targetDateString;
        });

        if (dateSlot) {
          const description = dateSlot.ElementValue[0].WeatherDescription;
          return parseWeatherDescription(description);
        }

        // 如果找不到指定日期的時段，返回第一個時段
        if (timeSlots.length > 0) {
          const description = timeSlots[0].ElementValue[0].WeatherDescription;
          return parseWeatherDescription(description);
        }

        return null;
      } catch (error) {
        console.error('取得指定日期天氣資訊失敗:', error);
        return null;
      }
    }

    // 地區變更處理
    const onDistrictChange = (district) => {
      selectedDistrict.value = district
      updateWeatherForDistrict(district)
    }

    // 日期按鈕點擊處理
    const onDateButtonClick = (date) => {
      selectedDate.value = date
      // 日期變更時更新天氣描述
      if (weatherData.value) {
        updateWeatherForDistrict(selectedDistrict.value)
      }
    }

    // 切換展開狀態
    const toggleExpanded = () => {
      isExpanded.value = !isExpanded.value
      if (isExpanded.value && !weatherData.value) {
        loadWeatherData()
      }
    }

    // 取得天氣圖示
    const getWeatherIcon = (weather) => {
      if (!weather) return '🌤️'
      
      if (weather.includes('陣雨') || weather.includes('雷雨')) return '⛈️'
      if (weather.includes('雨')) return '🌧️'
      if (weather.includes('陰')) return '☁️'
      if (weather.includes('晴')) return '☀️'
      if (weather.includes('多雲')) return '⛅'
      
      return '🌤️'
    }

    // 格式化時間
    const formatTime = (timeString) => {
      const date = new Date(timeString)
      return date.toLocaleTimeString('zh-TW', { 
        hour: '2-digit', 
        minute: '2-digit',
        hour12: false
      })
    }

    // 格式化更新時間
    const formatUpdateTime = () => {
      if (!lastUpdate.value) return ''
      return lastUpdate.value.toLocaleTimeString('zh-TW', {
        hour: '2-digit',
        minute: '2-digit',
        hour12: false
      })
    }

    // 取得指定日期的預報（最多8個時段）
    const getUpcomingForecast = () => {
      if (!hourlyForecast.value || hourlyForecast.value.length === 0) {
        return []
      }

      const targetDate = selectedDate.value
      console.log('選擇的日期:', targetDate.toLocaleDateString())
      
      // 篩選出指定日期的所有預報
      const dateForecasts = hourlyForecast.value.filter(forecast => {
        const forecastTime = new Date(forecast.startTime)
        return forecastTime.toDateString() === targetDate.toDateString()
      })
      
      console.log('該日期的預報數量:', dateForecasts.length)
      
      // 返回該日期的所有預報（最多8個）
      return dateForecasts.slice(0, 8)
    }

    // 自動重新整理
    const startAutoRefresh = () => {
      refreshInterval.value = setInterval(() => {
        if (isExpanded.value) {
          loadWeatherData()
        }
      }, 30 * 60 * 1000) // 每30分鐘更新一次
    }

    const stopAutoRefresh = () => {
      if (refreshInterval.value) {
        clearInterval(refreshInterval.value)
        refreshInterval.value = null
      }
    }

    onMounted(() => {
      // 清除舊的天氣資料，避免誤認為是新的載入
      localStorage.removeItem('weatherData')
      console.log('已清除舊的天氣資料，等待用戶主動載入')
      
      // 不啟動自動重新整理，避免不必要的 API 呼叫
      // startAutoRefresh()
    })

    onUnmounted(() => {
      stopAutoRefresh()
    })

    return {
      isExpanded,
      loading,
      currentWeather,
      hourlyForecast,
      selectedDistrict,
      selectedDate,
      districts,
      dateOptions,
      loadWeatherData,
      loadCachedWeatherData,
      toggleExpanded,
      onDistrictChange,
      onDateButtonClick,
      getWeatherIcon,
      formatTime,
      formatUpdateTime,
      getUpcomingForecast
    }
  }
}
</script>

<style scoped>
.floating-weather-widget {
  position: fixed;
  bottom: 80px;
  left: 20px;
  z-index: 1000;
  font-family: -apple-system, BlinkMacSystemFont, 'Segoe UI', Roboto, sans-serif;
}

.weather-icon {
  width: 60px;
  height: 60px;
  background: white;
  border-radius: 50%;
  display: flex;
  align-items: center;
  justify-content: center;
  cursor: pointer;
  box-shadow: 0 4px 20px rgba(0, 0, 0, 0.2);
  transition: all 0.3s ease;
  color: #409eff;
  font-weight: bold;
  border: 2px solid #e4e7ed;
}

.weather-icon:hover {
  transform: scale(1.1);
  box-shadow: 0 6px 25px rgba(0, 0, 0, 0.4);
}

.weather-icon.expanded {
  background: #333;
  color: white;
}

.weather-icon:hover {
  transform: scale(1.05);
  box-shadow: 0 6px 25px rgba(0, 0, 0, 0.3);
}

.loading-icon {
  font-size: 20px;
  color: #409eff;
  position: relative;
  z-index: 2;
}

.weather-content {
  text-align: center;
  line-height: 1;
  position: relative;
  z-index: 2;
}

.temperature {
  font-size: 16px;
  font-weight: bold;
  margin-bottom: 2px;
}

.weather-desc {
  font-size: 18px;
}

.error-icon {
  font-size: 20px;
  color: #ff6b6b;
  position: relative;
  z-index: 2;
}

.weather-details {
  position: absolute;
  bottom: 70px;
  left: 0;
  width: 320px;
  background: white;
  border-radius: 12px;
  box-shadow: 0 8px 32px rgba(0, 0, 0, 0.2);
  padding: 20px;
  margin-bottom: 10px;
}

.details-header {
  display: flex;
  justify-content: space-between;
  align-items: center;
  margin-bottom: 20px;
  padding-bottom: 10px;
  border-bottom: 1px solid #f0f0f0;
}

.details-header h3 {
  margin: 0;
  color: #333;
  font-size: 18px;
  font-weight: 600;
}

.close-btn {
  padding: 4px;
  color: #999;
}

.close-btn:hover {
  color: #333;
}

.loading-details {
  text-align: center;
  padding: 40px 20px;
  color: #666;
}

.current-weather {
  margin-bottom: 20px;
}

.main-info {
  display: flex;
  align-items: center;
  gap: 15px;
}

.temp-display {
  text-align: center;
}

.temp-value {
  font-size: 32px;
  font-weight: bold;
  color: #333;
  display: block;
}

.comfort {
  font-size: 12px;
  color: #666;
  background: #f5f5f5;
  padding: 2px 8px;
  border-radius: 10px;
  margin-top: 4px;
  display: inline-block;
}

.weather-main {
  flex: 1;
}

.weather-text {
  font-size: 16px;
  color: #333;
  display: block;
  margin-bottom: 4px;
}

.rain-prob {
  font-size: 12px;
  color: #409eff;
  background: #ecf5ff;
  padding: 2px 6px;
  border-radius: 8px;
}



.forecast-section {
  margin-bottom: 15px;
}

.forecast-section h4 {
  margin: 0 0 10px 0;
  font-size: 14px;
  color: #333;
  font-weight: 600;
}

.forecast-list {
  display: grid;
  grid-template-columns: repeat(4, 1fr);
  grid-template-rows: repeat(2, 1fr);
  gap: 8px;
}

.forecast-item {
  text-align: center;
  padding: 8px;
  background: #f8f9fa;
  border-radius: 6px;
  font-size: 12px;
}

.forecast-time {
  color: #666;
  margin-bottom: 4px;
}

.forecast-weather {
  font-size: 16px;
  margin-bottom: 2px;
}

.forecast-temp {
  color: #333;
  font-weight: 500;
}

.forecast-rain {
  color: #409eff;
  font-size: 10px;
}

.update-time {
  text-align: center;
  font-size: 11px;
  color: #999;
  padding-top: 10px;
  border-top: 1px solid #f0f0f0;
}

.location-selector {
  margin-bottom: 15px;
}

.date-buttons {
  display: flex;
  gap: 8px;
  margin-bottom: 20px;
}

.date-button {
  flex: 1;
  font-size: 12px;
  padding: 6px 8px;
}

.error-details {
  text-align: center;
  padding: 20px;
}

.error-details .el-button {
  margin-top: 15px;
}

/* 動畫效果 */
.slide-up-enter-active,
.slide-up-leave-active {
  transition: all 0.3s ease;
}

.slide-up-enter-from {
  opacity: 0;
  transform: translateY(20px);
}

.slide-up-leave-to {
  opacity: 0;
  transform: translateY(20px);
}

/* 響應式設計 */
@media (max-width: 768px) {
  .weather-details {
    width: 280px;
    left: -10px;
  }
  
  .detail-grid {
    grid-template-columns: repeat(2, 1fr);
  }
  
  .forecast-list {
    grid-template-columns: repeat(2, 1fr);
  }
}
</style> 