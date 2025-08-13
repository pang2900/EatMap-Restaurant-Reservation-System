<template>
  <div class="feedback-dashboard">
    <div class="dashboard-header">
      <h2>系統使用統計與反饋</h2>
      <div class="header-actions">
        <el-button @click="refreshStats" :loading="refreshing">
          <i class="fas fa-sync-alt"></i>
          刷新
        </el-button>
        <el-button @click="exportStats">
          <i class="fas fa-download"></i>
          導出數據
        </el-button>
        <el-button @click="clearStats" type="danger" plain>
          <i class="fas fa-trash"></i>
          清除數據
        </el-button>
      </div>
    </div>

    <!-- 性能指標卡片 -->
    <div class="metrics-grid">
      <div class="metric-card">
        <div class="metric-icon">
          <i class="fas fa-clock text-primary"></i>
        </div>
        <div class="metric-content">
          <div class="metric-value">{{ performanceMetrics.averageLoadTime }}ms</div>
          <div class="metric-label">平均載入時間</div>
        </div>
      </div>

      <div class="metric-card">
        <div class="metric-icon">
          <i class="fas fa-server text-success"></i>
        </div>
        <div class="metric-content">
          <div class="metric-value">{{ performanceMetrics.averageApiTime }}ms</div>
          <div class="metric-label">平均 API 回應</div>
        </div>
      </div>

      <div class="metric-card">
        <div class="metric-icon">
          <i class="fas fa-exclamation-triangle text-warning"></i>
        </div>
        <div class="metric-content">
          <div class="metric-value">{{ performanceMetrics.errorRate }}%</div>
          <div class="metric-label">錯誤率</div>
        </div>
      </div>

      <div class="metric-card">
        <div class="metric-icon">
          <i class="fas fa-mouse-pointer text-info"></i>
        </div>
        <div class="metric-content">
          <div class="metric-value">{{ performanceMetrics.totalInteractions }}</div>
          <div class="metric-label">總互動次數</div>
        </div>
      </div>
    </div>

    <!-- 圖表區域 -->
    <div class="charts-section">
      <el-row :gutter="24">
        <el-col :span="12">
          <el-card class="chart-card">
            <template #header>
              <span>頁面載入時間趨勢</span>
            </template>
            <div class="chart-container">
              <canvas ref="loadTimeChart"></canvas>
            </div>
          </el-card>
        </el-col>

        <el-col :span="12">
          <el-card class="chart-card">
            <template #header>
              <span>API 回應時間分布</span>
            </template>
            <div class="chart-container">
              <canvas ref="apiTimeChart"></canvas>
            </div>
          </el-card>
        </el-col>
      </el-row>

      <el-row :gutter="24" style="margin-top: 24px;">
        <el-col :span="12">
          <el-card class="chart-card">
            <template #header>
              <span>錯誤類型統計</span>
            </template>
            <div class="chart-container">
              <canvas ref="errorChart"></canvas>
            </div>
          </el-card>
        </el-col>

        <el-col :span="12">
          <el-card class="chart-card">
            <template #header>
              <span>用戶行為分析</span>
            </template>
            <div class="chart-container">
              <canvas ref="behaviorChart"></canvas>
            </div>
          </el-card>
        </el-col>
      </el-row>
    </div>

    <!-- 最近活動 -->
    <el-card class="recent-activities">
      <template #header>
        <div class="card-header">
          <span>最近用戶活動</span>
          <el-switch
            v-model="autoRefresh"
            active-text="自動刷新"
            @change="toggleAutoRefresh"
          />
        </div>
      </template>

      <div class="activities-list">
        <div
          v-for="action in recentActions"
          :key="action.id"
          class="activity-item"
        >
          <div class="activity-icon">
            <i :class="getActionIcon(action.action)"></i>
          </div>
          <div class="activity-content">
            <div class="activity-title">{{ getActionTitle(action.action) }}</div>
            <div class="activity-details">{{ formatActionDetails(action) }}</div>
            <div class="activity-time">{{ formatTime(action.timestamp) }}</div>
          </div>
        </div>
      </div>
    </el-card>

    <!-- 通知列表 -->
    <el-card class="notifications-section">
      <template #header>
        <div class="card-header">
          <span>系統通知 ({{ unreadNotifications.length }} 未讀)</span>
          <el-button @click="clearAllNotifications" size="small" type="danger" plain>
            清除所有
          </el-button>
        </div>
      </template>

      <div class="notifications-list">
        <div
          v-for="notification in notifications.slice(0, 10)"
          :key="notification.id"
          class="notification-item"
          :class="{ 'unread': !notification.read }"
          @click="markNotificationRead(notification.id)"
        >
          <div class="notification-icon">
            <i :class="getNotificationIcon(notification.type)"></i>
          </div>
          <div class="notification-content">
            <div class="notification-title">{{ notification.title }}</div>
            <div class="notification-message">{{ notification.message }}</div>
            <div class="notification-time">{{ formatTime(notification.timestamp) }}</div>
          </div>
        </div>
      </div>
    </el-card>
  </div>
</template>

<script setup>
import { ref, onMounted, onUnmounted, computed } from 'vue'
import { useFeedback } from '@/composables/useFeedback'
import Chart from 'chart.js/auto'

const feedback = useFeedback()

// 響應式數據
const refreshing = ref(false)
const autoRefresh = ref(false)
const refreshInterval = ref(null)

// 圖表引用
const loadTimeChart = ref(null)
const apiTimeChart = ref(null)
const errorChart = ref(null)
const behaviorChart = ref(null)

// 圖表實例
let loadTimeChartInstance = null
let apiTimeChartInstance = null
let errorChartInstance = null
let behaviorChartInstance = null

// 計算屬性
const performanceMetrics = computed(() => feedback.performanceMetrics)
const recentActions = computed(() => feedback.recentActions)
const notifications = computed(() => feedback.notifications)
const unreadNotifications = computed(() => feedback.unreadNotifications)

// 方法
const refreshStats = async () => {
  refreshing.value = true
  try {
    feedback.updatePerformanceMetrics()
    updateCharts()
    feedback.showSuccess('統計數據已刷新')
  } catch (error) {
    feedback.showError('刷新統計數據失敗')
  } finally {
    refreshing.value = false
  }
}

const exportStats = () => {
  feedback.exportStats()
}

const clearStats = () => {
  feedback.clearStats()
  updateCharts()
}

const toggleAutoRefresh = (enabled) => {
  if (enabled) {
    refreshInterval.value = setInterval(refreshStats, 30000) // 每30秒刷新
  } else {
    if (refreshInterval.value) {
      clearInterval(refreshInterval.value)
      refreshInterval.value = null
    }
  }
}

// 格式化方法
const getActionIcon = (action) => {
  const iconMap = {
    'click': 'fas fa-mouse-pointer text-primary',
    'form_submit': 'fas fa-paper-plane text-success',
    'navigation': 'fas fa-route text-info',
    'page_load': 'fas fa-clock text-warning',
    'api_call': 'fas fa-server text-primary',
    'error_feedback': 'fas fa-exclamation-circle text-danger',
    'success_feedback': 'fas fa-check-circle text-success'
  }
  return iconMap[action] || 'fas fa-circle text-secondary'
}

const getActionTitle = (action) => {
  const titleMap = {
    'click': '點擊操作',
    'form_submit': '表單提交',
    'navigation': '頁面導航',
    'page_load': '頁面載入',
    'api_call': 'API 調用',
    'error_feedback': '錯誤反饋',
    'success_feedback': '成功反饋'
  }
  return titleMap[action] || action
}

const formatActionDetails = (action) => {
  if (action.data) {
    if (action.data.element) return `元素: ${action.data.element}`
    if (action.data.form) return `表單: ${action.data.form}`
    if (action.data.endpoint) return `端點: ${action.data.endpoint}`
    if (action.data.page) return `頁面: ${action.data.page}`
    if (action.data.message) return action.data.message
  }
  return action.url || '無詳細資訊'
}

const getNotificationIcon = (type) => {
  const iconMap = {
    'success': 'fas fa-check-circle text-success',
    'error': 'fas fa-exclamation-circle text-danger',
    'warning': 'fas fa-exclamation-triangle text-warning',
    'info': 'fas fa-info-circle text-info'
  }
  return iconMap[type] || 'fas fa-bell text-secondary'
}

const formatTime = (timestamp) => {
  return new Date(timestamp).toLocaleString('zh-TW')
}

// 圖表更新
const updateCharts = () => {
  updateLoadTimeChart()
  updateApiTimeChart()
  updateErrorChart()
  updateBehaviorChart()
}

const updateLoadTimeChart = () => {
  if (!loadTimeChartInstance) return

  const data = feedback.systemStats.pageLoadTimes.slice(-20)
  loadTimeChartInstance.data.labels = data.map((_, index) => `載入 ${index + 1}`)
  loadTimeChartInstance.data.datasets[0].data = data.map(item => item.loadTime)
  loadTimeChartInstance.update()
}

const updateApiTimeChart = () => {
  if (!apiTimeChartInstance) return

  const data = feedback.systemStats.apiResponseTimes.slice(-20)
  apiTimeChartInstance.data.labels = data.map(item => item.endpoint.split('/').pop())
  apiTimeChartInstance.data.datasets[0].data = data.map(item => item.responseTime)
  apiTimeChartInstance.update()
}

const updateErrorChart = () => {
  if (!errorChartInstance) return

  const errorCounts = feedback.systemStats.errorCounts
  const labels = Object.keys(errorCounts)
  const data = Object.values(errorCounts)

  errorChartInstance.data.labels = labels
  errorChartInstance.data.datasets[0].data = data
  errorChartInstance.update()
}

const updateBehaviorChart = () => {
  if (!behaviorChartInstance) return

  const actions = feedback.userActions.slice(-100)
  const actionCounts = {}
  
  actions.forEach(action => {
    actionCounts[action.action] = (actionCounts[action.action] || 0) + 1
  })

  behaviorChartInstance.data.labels = Object.keys(actionCounts)
  behaviorChartInstance.data.datasets[0].data = Object.values(actionCounts)
  behaviorChartInstance.update()
}

// 初始化圖表
const initCharts = () => {
  // 載入時間圖表
  if (loadTimeChart.value) {
    loadTimeChartInstance = new Chart(loadTimeChart.value, {
      type: 'line',
      data: {
        labels: [],
        datasets: [{
          label: '載入時間 (ms)',
          data: [],
          borderColor: '#409EFF',
          backgroundColor: 'rgba(64, 158, 255, 0.1)',
          tension: 0.4
        }]
      },
      options: {
        responsive: true,
        maintainAspectRatio: false,
        scales: {
          y: {
            beginAtZero: true
          }
        }
      }
    })
  }

  // API 時間圖表
  if (apiTimeChart.value) {
    apiTimeChartInstance = new Chart(apiTimeChart.value, {
      type: 'bar',
      data: {
        labels: [],
        datasets: [{
          label: 'API 回應時間 (ms)',
          data: [],
          backgroundColor: '#67C23A'
        }]
      },
      options: {
        responsive: true,
        maintainAspectRatio: false,
        scales: {
          y: {
            beginAtZero: true
          }
        }
      }
    })
  }

  // 錯誤統計圖表
  if (errorChart.value) {
    errorChartInstance = new Chart(errorChart.value, {
      type: 'doughnut',
      data: {
        labels: [],
        datasets: [{
          data: [],
          backgroundColor: [
            '#F56C6C',
            '#E6A23C',
            '#909399',
            '#409EFF',
            '#67C23A'
          ]
        }]
      },
      options: {
        responsive: true,
        maintainAspectRatio: false
      }
    })
  }

  // 行為分析圖表
  if (behaviorChart.value) {
    behaviorChartInstance = new Chart(behaviorChart.value, {
      type: 'pie',
      data: {
        labels: [],
        datasets: [{
          data: [],
          backgroundColor: [
            '#409EFF',
            '#67C23A',
            '#E6A23C',
            '#F56C6C',
            '#909399'
          ]
        }]
      },
      options: {
        responsive: true,
        maintainAspectRatio: false
      }
    })
  }

  updateCharts()
}

// 生命週期
onMounted(() => {
  feedback.trackPageLoad('FeedbackDashboard')
  feedback.monitorPerformance()
  
  setTimeout(() => {
    initCharts()
  }, 100)
})

onUnmounted(() => {
  if (refreshInterval.value) {
    clearInterval(refreshInterval.value)
  }
  
  // 清理圖表實例
  if (loadTimeChartInstance) loadTimeChartInstance.destroy()
  if (apiTimeChartInstance) apiTimeChartInstance.destroy()
  if (errorChartInstance) errorChartInstance.destroy()
  if (behaviorChartInstance) behaviorChartInstance.destroy()
})
</script>

<style scoped lang="scss">
.feedback-dashboard {
  padding: 24px;
}

.dashboard-header {
  display: flex;
  justify-content: space-between;
  align-items: center;
  margin-bottom: 24px;

  h2 {
    margin: 0;
    color: #2c3e50;
  }

  .header-actions {
    display: flex;
    gap: 12px;
  }
}

.metrics-grid {
  display: grid;
  grid-template-columns: repeat(auto-fit, minmax(250px, 1fr));
  gap: 20px;
  margin-bottom: 24px;
}

.metric-card {
  background: white;
  border-radius: 8px;
  padding: 24px;
  box-shadow: 0 2px 8px rgba(0, 0, 0, 0.1);
  display: flex;
  align-items: center;
  gap: 16px;

  .metric-icon {
    font-size: 32px;
    width: 60px;
    height: 60px;
    display: flex;
    align-items: center;
    justify-content: center;
    border-radius: 50%;
    background: #f8f9fa;
  }

  .metric-content {
    flex: 1;

    .metric-value {
      font-size: 28px;
      font-weight: bold;
      color: #2c3e50;
      margin-bottom: 4px;
    }

    .metric-label {
      font-size: 14px;
      color: #6c757d;
    }
  }
}

.charts-section {
  margin-bottom: 24px;
}

.chart-card {
  .chart-container {
    height: 300px;
    position: relative;
  }
}

.recent-activities,
.notifications-section {
  .card-header {
    display: flex;
    justify-content: space-between;
    align-items: center;
  }
}

.activities-list,
.notifications-list {
  max-height: 400px;
  overflow-y: auto;
}

.activity-item,
.notification-item {
  display: flex;
  align-items: flex-start;
  gap: 12px;
  padding: 12px 0;
  border-bottom: 1px solid #f0f0f0;
  cursor: pointer;
  transition: background-color 0.2s;

  &:hover {
    background-color: #f8f9fa;
  }

  &:last-child {
    border-bottom: none;
  }

  .activity-icon,
  .notification-icon {
    width: 32px;
    height: 32px;
    display: flex;
    align-items: center;
    justify-content: center;
    border-radius: 50%;
    background: #f8f9fa;
    font-size: 14px;
  }

  .activity-content,
  .notification-content {
    flex: 1;

    .activity-title,
    .notification-title {
      font-weight: 600;
      color: #2c3e50;
      margin-bottom: 4px;
    }

    .activity-details,
    .notification-message {
      font-size: 14px;
      color: #6c757d;
      margin-bottom: 4px;
    }

    .activity-time,
    .notification-time {
      font-size: 12px;
      color: #adb5bd;
    }
  }
}

.notification-item.unread {
  background-color: #e3f2fd;
  
  .notification-title {
    color: #1976d2;
  }
}

.text-primary { color: #409EFF !important; }
.text-success { color: #67C23A !important; }
.text-warning { color: #E6A23C !important; }
.text-danger { color: #F56C6C !important; }
.text-info { color: #909399 !important; }
.text-secondary { color: #6c757d !important; }
</style>