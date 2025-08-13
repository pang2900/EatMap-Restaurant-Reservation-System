<template>
  <div class="system-reports">
    <div class="page-header">
      <div class="d-flex justify-content-between align-items-center">
        <div>
          <h1>系統報表</h1>
          <p class="text-muted">系統運行狀況和效能分析</p>
        </div>
        <div>
          <button class="btn btn-outline-primary" @click="loadSystemReports">
            <i class="fas fa-sync-alt me-1"></i>
            手動刷新
          </button>
          <small class="text-muted ms-2">避免自動刷新影響系統性能</small>
        </div>
      </div>
    </div>

    <div class="reports-dashboard">
      <!-- 系統概覽 -->
      <div class="overview-section">
        <div class="row">
          <div class="col-md-3">
            <div class="stat-card">
              <div class="card">
                <div class="card-body text-center">
                  <i class="fas fa-server fa-2x text-primary mb-2"></i>
                  <h3>{{ systemStats.uptime }}</h3>
                  <p class="text-muted">系統運行時間</p>
                </div>
              </div>
            </div>
          </div>
          <div class="col-md-3">
            <div class="stat-card">
              <div class="card">
                <div class="card-body text-center">
                  <i class="fas fa-users fa-2x text-success mb-2"></i>
                  <h3>{{ systemStats.activeUsers }}</h3>
                  <p class="text-muted">線上用戶</p>
                </div>
              </div>
            </div>
          </div>
          <div class="col-md-3">
            <div class="stat-card">
              <div class="card">
                <div class="card-body text-center">
                  <i class="fas fa-database fa-2x text-info mb-2"></i>
                  <h3>{{ systemStats.dbSize }}</h3>
                  <p class="text-muted">資料庫大小</p>
                </div>
              </div>
            </div>
          </div>
          <div class="col-md-3">
            <div class="stat-card">
              <div class="card">
                <div class="card-body text-center">
                  <i class="fas fa-exclamation-triangle fa-2x text-warning mb-2"></i>
                  <h3>{{ systemStats.errorCount }}</h3>
                  <p class="text-muted">今日錯誤數</p>
                </div>
              </div>
            </div>
          </div>
        </div>
      </div>

      <!-- 效能圖表 -->
      <div class="performance-section">
        <div class="row">
          <div class="col-md-6">
            <div class="chart-card">
              <div class="card">
                <div class="card-header">
                  <h4>CPU 使用率</h4>
                </div>
                <div class="card-body">
                  <div ref="cpuChart" class="chart-container"></div>
                </div>
              </div>
            </div>
          </div>
          <div class="col-md-6">
            <div class="chart-card">
              <div class="card">
                <div class="card-header">
                  <h4>記憶體使用率</h4>
                </div>
                <div class="card-body">
                  <div ref="memoryChart" class="chart-container"></div>
                </div>
              </div>
            </div>
          </div>
        </div>
      </div>

      <!-- API 效能 -->
      <div class="api-section">
        <div class="card">
          <div class="card-header">
            <h4>API 效能統計</h4>
          </div>
          <div class="card-body">
            <div class="table-responsive">
              <table class="table table-striped">
                <thead>
                  <tr>
                    <th>API 端點</th>
                    <th>請求次數</th>
                    <th>平均回應時間</th>
                    <th>錯誤率</th>
                    <th>狀態</th>
                  </tr>
                </thead>
                <tbody>
                  <tr v-for="api in apiStats" :key="api.endpoint">
                    <td>{{ api.endpoint }}</td>
                    <td>{{ api.requestCount.toLocaleString() }}</td>
                    <td>{{ api.avgResponseTime }}ms</td>
                    <td>
                      <span :class="getErrorRateClass(api.errorRate)">
                        {{ api.errorRate }}%
                      </span>
                    </td>
                    <td>
                      <span :class="getStatusClass(api.status)">
                        {{ api.status }}
                      </span>
                    </td>
                  </tr>
                </tbody>
              </table>
            </div>
          </div>
        </div>
      </div>

      <!-- 錯誤日誌 -->
      <div class="error-section">
        <div class="card">
          <div class="card-header d-flex justify-content-between align-items-center">
            <h4>最近錯誤</h4>
            <button class="btn btn-sm btn-outline-primary" @click="refreshErrorLogs">
              <i class="fas fa-sync-alt me-1"></i>
              重新整理
            </button>
          </div>
          <div class="card-body">
            <div class="table-responsive">
              <table class="table table-sm">
                <thead>
                  <tr>
                    <th>時間</th>
                    <th>等級</th>
                    <th>訊息</th>
                    <th>來源</th>
                    <th>操作</th>
                  </tr>
                </thead>
                <tbody>
                  <tr v-for="error in errorLogs" :key="error.id">
                    <td>{{ formatDateTime(error.timestamp) }}</td>
                    <td>
                      <span :class="getLogLevelClass(error.level)">
                        {{ error.level }}
                      </span>
                    </td>
                    <td class="error-message">{{ error.message }}</td>
                    <td>{{ error.source }}</td>
                    <td>
                      <button class="btn btn-sm btn-outline-info" @click="viewErrorDetail(error)">
                        詳情
                      </button>
                    </td>
                  </tr>
                </tbody>
              </table>
            </div>
          </div>
        </div>
      </div>

      <!-- 系統健康檢查 -->
      <div class="health-section">
        <div class="card">
          <div class="card-header">
            <h4>系統健康檢查</h4>
          </div>
          <div class="card-body">
            <div class="row">
              <div class="col-md-4" v-for="service in healthChecks" :key="service.name">
                <div class="health-item">
                  <div class="d-flex justify-content-between align-items-center">
                    <div>
                      <strong>{{ service.name }}</strong>
                      <br>
                      <small class="text-muted">{{ service.description }}</small>
                    </div>
                    <div>
                      <span :class="getHealthStatusClass(service.status)">
                        <i :class="getHealthStatusIcon(service.status)"></i>
                        {{ service.status }}
                      </span>
                    </div>
                  </div>
                  <div class="mt-2">
                    <small class="text-muted">
                      最後檢查: {{ formatDateTime(service.lastCheck) }}
                    </small>
                  </div>
                </div>
              </div>
            </div>
          </div>
        </div>
      </div>
    </div>
  </div>
</template>

<script setup>
import { ref, onMounted, onUnmounted } from 'vue'
import api from '@/api/api'

const systemStats = ref({
  uptime: '載入中...',
  activeUsers: '載入中...',
  dbSize: '載入中...',
  errorCount: 3
})

// 系統指標數據
const systemMetrics = ref({
  cpuUsage: 0,
  memoryUsage: 0,
  systemHealth: 'loading'
})

const apiStats = ref([
  {
    endpoint: '/api/restaurants',
    requestCount: 15420,
    avgResponseTime: 245,
    errorRate: 0.2,
    status: 'healthy'
  },
  {
    endpoint: '/api/reservations',
    requestCount: 8930,
    avgResponseTime: 180,
    errorRate: 0.1,
    status: 'healthy'
  },
  {
    endpoint: '/api/users',
    requestCount: 5670,
    avgResponseTime: 320,
    errorRate: 1.2,
    status: 'warning'
  }
])

const errorLogs = ref([
  {
    id: 1,
    timestamp: new Date(),
    level: 'ERROR',
    message: 'Database connection timeout',
    source: 'ReservationService'
  },
  {
    id: 2,
    timestamp: new Date(Date.now() - 300000),
    level: 'WARNING',
    message: 'High memory usage detected',
    source: 'SystemMonitor'
  }
])

const healthChecks = ref([
  {
    name: '資料庫',
    description: 'PostgreSQL 連線狀態',
    status: 'healthy',
    lastCheck: new Date()
  },
  {
    name: 'Redis',
    description: '快取服務狀態',
    status: 'healthy',
    lastCheck: new Date()
  },
  {
    name: '檔案儲存',
    description: '檔案上傳服務',
    status: 'warning',
    lastCheck: new Date()
  }
])

let refreshInterval = null

onMounted(() => {
  loadSystemReports()

  // 改為手動刷新，避免自動刷新影響性能
  // refreshInterval = setInterval(() => {
  //   loadSystemReports()
  // }, 30000)
})

onUnmounted(() => {
  if (refreshInterval) {
    clearInterval(refreshInterval)
  }
})

const loadSystemReports = async () => {
  try {
    // 載入資料庫大小
    await loadDatabaseSize()
    // 載入系統狀態
    await loadSystemStatus()
    // 載入系統指標（包含 CPU 使用率）
    await loadSystemMetrics()
    console.log('載入系統報表')
  } catch (error) {
    console.error('載入系統報表失敗:', error)
  }
}

const loadSystemStatus = async () => {
  try {
    console.log('開始載入系統狀態...')
    const response = await api.get('/admin/system/status')
    console.log('系統狀態 API 響應:', response.data)

    if (response.data.success) {
      const data = response.data.data
      systemStats.value.uptime = data.uptime || '無法獲取'
      systemStats.value.activeUsers = data.activeUsers || 0
      console.log('系統狀態更新:', systemStats.value)
    }
  } catch (error) {
    console.error('載入系統狀態失敗:', error)
    systemStats.value.uptime = '載入失敗'
    systemStats.value.activeUsers = '載入失敗'
  }
}

const loadDatabaseSize = async () => {
  try {
    console.log('開始載入資料庫大小...')
    // 使用配置好的 api 實例而不是原生 fetch
    const response = await api.get('/admin/system/database-size')
    console.log('資料庫大小 API 響應:', response.data)

    if (response.data.success) {
      systemStats.value.dbSize = response.data.data.displaySize
      console.log('資料庫大小設置為:', systemStats.value.dbSize)
    } else {
      systemStats.value.dbSize = '無法獲取'
      console.log('API 返回失敗:', response.data)
    }
  } catch (error) {
    console.error('載入資料庫大小失敗:', error)
    console.error('錯誤詳情:', error.response?.data)
    systemStats.value.dbSize = '載入失敗'
  }
}

const loadSystemMetrics = async () => {
  try {
    console.log('開始載入系統指標...')
    const response = await api.get('/admin/system/metrics')
    console.log('系統指標 API 響應:', response.data)

    if (response.data.success) {
      const data = response.data.data
      systemMetrics.value.cpuUsage = data.cpuUsage || 0
      systemMetrics.value.memoryUsage = data.memoryUsage || 0
      systemMetrics.value.systemHealth = data.systemHealth || 'unknown'

      // 更新圖表
      initCharts()
      console.log('系統指標更新:', systemMetrics.value)
    }
  } catch (error) {
    console.error('載入系統指標失敗:', error)
    systemMetrics.value.cpuUsage = 0
    systemMetrics.value.memoryUsage = 0
    systemMetrics.value.systemHealth = 'error'
  }
}

const initCharts = () => {
  // 初始化 CPU 使用率圖表
  initCpuChart()
  // 初始化記憶體使用率圖表
  initMemoryChart()
  console.log('圖表初始化完成')
}

// 添加 ref 引用
const cpuChart = ref(null)
const memoryChart = ref(null)

const initCpuChart = () => {
  const chartElement = cpuChart.value
  if (!chartElement) return

  // 簡單的進度條顯示
  const cpuUsage = systemMetrics.value.cpuUsage
  const statusClass = getCpuStatusClass(cpuUsage)

  chartElement.innerHTML = `
    <div class="metric-display">
      <div class="metric-value ${statusClass}">${cpuUsage}%</div>
      <div class="metric-progress">
        <div class="progress">
          <div class="progress-bar ${getProgressBarClass(statusClass)}" 
               style="width: ${cpuUsage}%"></div>
        </div>
      </div>
      <div class="metric-status">狀態: ${getCpuStatusText(cpuUsage)}</div>
    </div>
  `
}

const initMemoryChart = () => {
  const chartElement = memoryChart.value
  if (!chartElement) return

  // 簡單的進度條顯示
  const memoryUsage = systemMetrics.value.memoryUsage
  const statusClass = getMemoryStatusClass(memoryUsage)

  chartElement.innerHTML = `
    <div class="metric-display">
      <div class="metric-value ${statusClass}">${memoryUsage}%</div>
      <div class="metric-progress">
        <div class="progress">
          <div class="progress-bar ${getProgressBarClass(statusClass)}" 
               style="width: ${memoryUsage}%"></div>
        </div>
      </div>
      <div class="metric-status">狀態: ${getMemoryStatusText(memoryUsage)}</div>
    </div>
  `
}

const getCpuStatusClass = (usage) => {
  if (usage > 90) return 'status-critical'
  if (usage > 70) return 'status-warning'
  if (usage > 50) return 'status-caution'
  return 'status-normal'
}

const getMemoryStatusClass = (usage) => {
  if (usage > 95) return 'status-critical'
  if (usage > 80) return 'status-warning'
  if (usage > 60) return 'status-caution'
  return 'status-normal'
}

const getProgressBarClass = (statusClass) => {
  const classMap = {
    'status-critical': 'bg-danger',
    'status-warning': 'bg-warning',
    'status-caution': 'bg-info',
    'status-normal': 'bg-success'
  }
  return classMap[statusClass] || 'bg-secondary'
}

const getCpuStatusText = (usage) => {
  if (usage > 90) return '嚴重'
  if (usage > 70) return '警告'
  if (usage > 50) return '注意'
  return '正常'
}

const getMemoryStatusText = (usage) => {
  if (usage > 95) return '嚴重'
  if (usage > 80) return '警告'
  if (usage > 60) return '注意'
  return '正常'
}

const refreshErrorLogs = async () => {
  try {
    // TODO: 重新載入錯誤日誌
    console.log('重新整理錯誤日誌')
  } catch (error) {
    console.error('重新整理錯誤日誌失敗:', error)
  }
}

const getErrorRateClass = (rate) => {
  if (rate < 1) return 'text-success'
  if (rate < 5) return 'text-warning'
  return 'text-danger'
}

const getStatusClass = (status) => {
  const classes = {
    'healthy': 'badge bg-success',
    'warning': 'badge bg-warning',
    'error': 'badge bg-danger'
  }
  return classes[status] || 'badge bg-secondary'
}

const getLogLevelClass = (level) => {
  const classes = {
    'ERROR': 'badge bg-danger',
    'WARNING': 'badge bg-warning',
    'INFO': 'badge bg-info'
  }
  return classes[level] || 'badge bg-secondary'
}

const getHealthStatusClass = (status) => {
  const classes = {
    'healthy': 'text-success',
    'warning': 'text-warning',
    'error': 'text-danger'
  }
  return classes[status] || 'text-secondary'
}

const getHealthStatusIcon = (status) => {
  const icons = {
    'healthy': 'fas fa-check-circle',
    'warning': 'fas fa-exclamation-triangle',
    'error': 'fas fa-times-circle'
  }
  return icons[status] || 'fas fa-question-circle'
}

const formatDateTime = (date) => {
  return new Date(date).toLocaleString('zh-TW')
}

const viewErrorDetail = (error) => {
  // TODO: 顯示錯誤詳情
  console.log('查看錯誤詳情:', error)
}
</script>

<style scoped>
.system-reports {
  padding: 20px;
}

.page-header {
  margin-bottom: 30px;
}

.reports-dashboard>div {
  margin-bottom: 30px;
}

.stat-card .card {
  border-radius: 8px;
  box-shadow: 0 2px 4px rgba(0, 0, 0, 0.1);
  transition: transform 0.2s;
}

.stat-card .card:hover {
  transform: translateY(-2px);
}

.chart-card .card,
.api-section .card,
.error-section .card,
.health-section .card {
  border-radius: 8px;
  box-shadow: 0 2px 4px rgba(0, 0, 0, 0.1);
}

.chart-container {
  height: 180px;
  display: flex;
  align-items: center;
  justify-content: center;
}

.error-message {
  max-width: 300px;
  overflow: hidden;
  text-overflow: ellipsis;
  white-space: nowrap;
}

.health-item {
  padding: 15px;
  border: 1px solid #eee;
  border-radius: 8px;
  margin-bottom: 15px;
}

.badge {
  padding: 4px 8px;
  border-radius: 4px;
  font-size: 0.75rem;
}

/* 系統指標顯示樣式 */
.metric-display {
  text-align: center;
  padding: 15px;
  display: flex;
  flex-direction: column;
  justify-content: center;
  align-items: center;
  width: 100%;
}

.metric-value {
  font-size: 1.8rem;
  font-weight: bold;
  margin-bottom: 10px;
}

.metric-value.status-normal {
  color: #28a745;
}

.metric-value.status-caution {
  color: #17a2b8;
}

.metric-value.status-warning {
  color: #ffc107;
}

.metric-value.status-critical {
  color: #dc3545;
}

.metric-progress {
  margin: 10px auto;
  max-width: 200px;
}

.progress {
  height: 12px;
  border-radius: 6px;
  background-color: #e9ecef;
}

.progress-bar {
  border-radius: 6px;
  transition: width 0.3s ease;
}

.metric-status {
  font-size: 0.8rem;
  color: #6c757d;
  margin-top: 8px;
}
</style>