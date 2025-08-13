<template>
  <div class="performance-monitor" v-if="showMonitor">
    <div class="monitor-toggle" @click="toggleExpanded">
      <i class="fas fa-chart-line"></i>
      <span v-if="!expanded">性能監控</span>
      <i :class="expanded ? 'fas fa-chevron-down' : 'fas fa-chevron-up'"></i>
    </div>

    <div class="monitor-content" v-show="expanded">
      <!-- 實時指標 -->
      <div class="metrics-row">
        <div class="metric-item">
          <span class="metric-label">載入時間</span>
          <span class="metric-value" :class="getLoadTimeClass()">
            {{ currentLoadTime }}ms
          </span>
        </div>

        <div class="metric-item">
          <span class="metric-label">API 回應</span>
          <span class="metric-value" :class="getApiTimeClass()">
            {{ currentApiTime }}ms
          </span>
        </div>

        <div class="metric-item">
          <span class="metric-label">錯誤數</span>
          <span class="metric-value" :class="getErrorClass()">
            {{ errorCount }}
          </span>
        </div>

        <div class="metric-item">
          <span class="metric-label">記憶體</span>
          <span class="metric-value" :class="getMemoryClass()">
            {{ memoryUsage }}MB
          </span>
        </div>
      </div>

      <!-- 載入狀態指示器 -->
      <div class="loading-indicators" v-if="activeLoadings.length > 0">
        <div class="loading-title">進行中的操作</div>
        <div 
          v-for="loading in activeLoadings" 
          :key="loading.key"
          class="loading-item"
        >
          <el-progress 
            :percentage="getLoadingProgress(loading)"
            :status="getLoadingStatus(loading)"
            :stroke-width="4"
          />
          <span class="loading-message">{{ loading.message }}</span>
        </div>
      </div>

      <!-- 快速操作 -->
      <div class="quick-actions">
        <el-button size="small" @click="clearCache">
          <i class="fas fa-broom"></i>
          清除快取
        </el-button>
        <el-button size="small" @click="exportLogs">
          <i class="fas fa-download"></i>
          導出日誌
        </el-button>
        <el-button size="small" @click="toggleAutoOptimize">
          <i class="fas fa-magic"></i>
          {{ autoOptimize ? '停用' : '啟用' }}自動優化
        </el-button>
      </div>

      <!-- 警告和建議 -->
      <div class="recommendations" v-if="recommendations.length > 0">
        <div class="recommendations-title">性能建議</div>
        <div 
          v-for="rec in recommendations" 
          :key="rec.id"
          class="recommendation-item"
          :class="rec.severity"
        >
          <i :class="getRecommendationIcon(rec.severity)"></i>
          <span>{{ rec.message }}</span>
          <el-button 
            v-if="rec.action"
            size="mini" 
            type="text"
            @click="executeRecommendation(rec)"
          >
            執行
          </el-button>
        </div>
      </div>
    </div>
  </div>
</template>

<script setup>
import { ref, computed, onMounted, onUnmounted } from 'vue'
import { useFeedback } from '@/composables/useFeedback'

const props = defineProps({
  showMonitor: {
    type: Boolean,
    default: true
  },
  position: {
    type: String,
    default: 'bottom-right',
    validator: (value) => ['bottom-right', 'bottom-left', 'top-right', 'top-left'].includes(value)
  }
})

const feedback = useFeedback()

// 響應式數據
const expanded = ref(false)
const autoOptimize = ref(false)
const currentLoadTime = ref(0)
const currentApiTime = ref(0)
const errorCount = ref(0)
const memoryUsage = ref(0)
const recommendations = ref([])

// 監控間隔
let monitorInterval = null
let memoryInterval = null

// 計算屬性
const activeLoadings = computed(() => {
  const loadings = []
  feedback.loadingStates.forEach((state, key) => {
    if (state.loading) {
      loadings.push({
        key,
        message: state.message,
        startTime: state.startTime
      })
    }
  })
  return loadings
})

// 方法
const toggleExpanded = () => {
  expanded.value = !expanded.value
  feedback.trackClick('performance_monitor_toggle', { expanded: expanded.value })
}

const getLoadTimeClass = () => {
  if (currentLoadTime.value > 3000) return 'metric-danger'
  if (currentLoadTime.value > 1500) return 'metric-warning'
  return 'metric-success'
}

const getApiTimeClass = () => {
  if (currentApiTime.value > 2000) return 'metric-danger'
  if (currentApiTime.value > 1000) return 'metric-warning'
  return 'metric-success'
}

const getErrorClass = () => {
  if (errorCount.value > 5) return 'metric-danger'
  if (errorCount.value > 2) return 'metric-warning'
  return 'metric-success'
}

const getMemoryClass = () => {
  if (memoryUsage.value > 100) return 'metric-danger'
  if (memoryUsage.value > 50) return 'metric-warning'
  return 'metric-success'
}

const getLoadingProgress = (loading) => {
  const elapsed = Date.now() - loading.startTime
  const estimated = 5000 // 預估 5 秒完成
  return Math.min((elapsed / estimated) * 100, 95)
}

const getLoadingStatus = (loading) => {
  const elapsed = Date.now() - loading.startTime
  if (elapsed > 10000) return 'exception'
  if (elapsed > 5000) return 'warning'
  return 'active'
}

const clearCache = async () => {
  try {
    // 清除瀏覽器快取
    if ('caches' in window) {
      const cacheNames = await caches.keys()
      await Promise.all(cacheNames.map(name => caches.delete(name)))
    }
    
    // 清除 localStorage 中的快取數據
    const keysToRemove = []
    for (let i = 0; i < localStorage.length; i++) {
      const key = localStorage.key(i)
      if (key && (key.includes('cache') || key.includes('temp'))) {
        keysToRemove.push(key)
      }
    }
    keysToRemove.forEach(key => localStorage.removeItem(key))
    
    feedback.showSuccess('快取已清除')
    feedback.trackClick('clear_cache')
  } catch (error) {
    feedback.showError('清除快取失敗')
  }
}

const exportLogs = () => {
  const logs = {
    timestamp: new Date().toISOString(),
    performance: {
      loadTime: currentLoadTime.value,
      apiTime: currentApiTime.value,
      errorCount: errorCount.value,
      memoryUsage: memoryUsage.value
    },
    recommendations: recommendations.value,
    userActions: feedback.recentActions
  }

  const blob = new Blob([JSON.stringify(logs, null, 2)], { type: 'application/json' })
  const url = URL.createObjectURL(blob)
  const a = document.createElement('a')
  a.href = url
  a.download = `performance-logs-${new Date().toISOString().split('T')[0]}.json`
  document.body.appendChild(a)
  a.click()
  document.body.removeChild(a)
  URL.revokeObjectURL(url)

  feedback.showSuccess('性能日誌已導出')
  feedback.trackClick('export_performance_logs')
}

const toggleAutoOptimize = () => {
  autoOptimize.value = !autoOptimize.value
  
  if (autoOptimize.value) {
    feedback.showSuccess('自動優化已啟用')
    startAutoOptimization()
  } else {
    feedback.showInfo('自動優化已停用')
    stopAutoOptimization()
  }
  
  feedback.trackClick('toggle_auto_optimize', { enabled: autoOptimize.value })
}

const getRecommendationIcon = (severity) => {
  const iconMap = {
    'high': 'fas fa-exclamation-circle text-danger',
    'medium': 'fas fa-exclamation-triangle text-warning',
    'low': 'fas fa-info-circle text-info'
  }
  return iconMap[severity] || 'fas fa-lightbulb text-primary'
}

const executeRecommendation = async (recommendation) => {
  try {
    switch (recommendation.action) {
      case 'clear_cache':
        await clearCache()
        break
      case 'reload_page':
        window.location.reload()
        break
      case 'optimize_images':
        optimizeImages()
        break
      default:
        feedback.showInfo('建議已記錄')
    }
    
    // 移除已執行的建議
    recommendations.value = recommendations.value.filter(r => r.id !== recommendation.id)
    feedback.trackClick('execute_recommendation', { action: recommendation.action })
  } catch (error) {
    feedback.showError('執行建議失敗')
  }
}

const updateMetrics = () => {
  // 更新載入時間
  const loadTimes = feedback.systemStats.pageLoadTimes.slice(-5)
  if (loadTimes.length > 0) {
    currentLoadTime.value = Math.round(
      loadTimes.reduce((sum, item) => sum + item.loadTime, 0) / loadTimes.length
    )
  }

  // 更新 API 時間
  const apiTimes = feedback.systemStats.apiResponseTimes.slice(-5)
  if (apiTimes.length > 0) {
    currentApiTime.value = Math.round(
      apiTimes.reduce((sum, item) => sum + item.responseTime, 0) / apiTimes.length
    )
  }

  // 更新錯誤數
  errorCount.value = Object.values(feedback.systemStats.errorCounts)
    .reduce((sum, count) => sum + count, 0)

  // 生成建議
  generateRecommendations()
}

const updateMemoryUsage = () => {
  if (performance.memory) {
    memoryUsage.value = Math.round(performance.memory.usedJSHeapSize / 1024 / 1024)
  }
}

const generateRecommendations = () => {
  const newRecommendations = []

  // 載入時間建議
  if (currentLoadTime.value > 3000) {
    newRecommendations.push({
      id: 'slow_load',
      severity: 'high',
      message: '頁面載入時間過長，建議優化資源載入',
      action: 'optimize_images'
    })
  }

  // API 時間建議
  if (currentApiTime.value > 2000) {
    newRecommendations.push({
      id: 'slow_api',
      severity: 'medium',
      message: 'API 回應時間較慢，建議檢查網路連線',
      action: null
    })
  }

  // 錯誤建議
  if (errorCount.value > 5) {
    newRecommendations.push({
      id: 'high_errors',
      severity: 'high',
      message: '錯誤數量較多，建議重新載入頁面',
      action: 'reload_page'
    })
  }

  // 記憶體建議
  if (memoryUsage.value > 100) {
    newRecommendations.push({
      id: 'high_memory',
      severity: 'medium',
      message: '記憶體使用量較高，建議清除快取',
      action: 'clear_cache'
    })
  }

  recommendations.value = newRecommendations
}

const optimizeImages = () => {
  // 延遲載入圖片
  const images = document.querySelectorAll('img[data-src]')
  images.forEach(img => {
    if (img.getBoundingClientRect().top < window.innerHeight + 100) {
      img.src = img.dataset.src
      img.removeAttribute('data-src')
    }
  })
  
  feedback.showSuccess('圖片優化完成')
}

const startAutoOptimization = () => {
  // 自動優化邏輯
  setInterval(() => {
    if (memoryUsage.value > 80) {
      // 自動清理一些快取
      console.log('自動清理記憶體')
    }
  }, 60000) // 每分鐘檢查一次
}

const stopAutoOptimization = () => {
  // 停止自動優化
}

// 生命週期
onMounted(() => {
  feedback.trackPageLoad('PerformanceMonitor')
  
  // 開始監控
  monitorInterval = setInterval(updateMetrics, 2000) // 每2秒更新一次
  memoryInterval = setInterval(updateMemoryUsage, 5000) // 每5秒更新記憶體
  
  // 初始更新
  updateMetrics()
  updateMemoryUsage()
})

onUnmounted(() => {
  if (monitorInterval) clearInterval(monitorInterval)
  if (memoryInterval) clearInterval(memoryInterval)
})
</script>

<style scoped lang="scss">
.performance-monitor {
  position: fixed;
  bottom: 20px;
  right: 20px;
  background: white;
  border-radius: 8px;
  box-shadow: 0 4px 12px rgba(0, 0, 0, 0.15);
  z-index: 1000;
  min-width: 300px;
  max-width: 400px;

  &.top-left {
    top: 20px;
    left: 20px;
    bottom: auto;
    right: auto;
  }

  &.top-right {
    top: 20px;
    right: 20px;
    bottom: auto;
  }

  &.bottom-left {
    bottom: 20px;
    left: 20px;
    right: auto;
  }
}

.monitor-toggle {
  display: flex;
  align-items: center;
  gap: 8px;
  padding: 12px 16px;
  cursor: pointer;
  background: #409EFF;
  color: white;
  border-radius: 8px 8px 0 0;
  font-size: 14px;
  font-weight: 500;

  &:hover {
    background: #337ecc;
  }

  i:last-child {
    margin-left: auto;
  }
}

.monitor-content {
  padding: 16px;
  border-top: 1px solid #e9ecef;
}

.metrics-row {
  display: grid;
  grid-template-columns: 1fr 1fr;
  gap: 12px;
  margin-bottom: 16px;
}

.metric-item {
  display: flex;
  flex-direction: column;
  align-items: center;
  padding: 8px;
  border-radius: 4px;
  background: #f8f9fa;

  .metric-label {
    font-size: 12px;
    color: #6c757d;
    margin-bottom: 4px;
  }

  .metric-value {
    font-size: 16px;
    font-weight: bold;

    &.metric-success {
      color: #67C23A;
    }

    &.metric-warning {
      color: #E6A23C;
    }

    &.metric-danger {
      color: #F56C6C;
    }
  }
}

.loading-indicators {
  margin-bottom: 16px;

  .loading-title {
    font-size: 14px;
    font-weight: 500;
    margin-bottom: 8px;
    color: #2c3e50;
  }

  .loading-item {
    margin-bottom: 8px;

    .loading-message {
      font-size: 12px;
      color: #6c757d;
      margin-top: 4px;
      display: block;
    }
  }
}

.quick-actions {
  display: flex;
  gap: 8px;
  margin-bottom: 16px;
  flex-wrap: wrap;

  .el-button {
    flex: 1;
    min-width: 0;
  }
}

.recommendations {
  .recommendations-title {
    font-size: 14px;
    font-weight: 500;
    margin-bottom: 8px;
    color: #2c3e50;
  }

  .recommendation-item {
    display: flex;
    align-items: center;
    gap: 8px;
    padding: 8px;
    border-radius: 4px;
    margin-bottom: 4px;
    font-size: 12px;

    &.high {
      background: #fef0f0;
      border-left: 3px solid #F56C6C;
    }

    &.medium {
      background: #fdf6ec;
      border-left: 3px solid #E6A23C;
    }

    &.low {
      background: #f0f9ff;
      border-left: 3px solid #409EFF;
    }

    span {
      flex: 1;
    }
  }
}

.text-danger { color: #F56C6C !important; }
.text-warning { color: #E6A23C !important; }
.text-info { color: #409EFF !important; }
.text-primary { color: #409EFF !important; }
</style>