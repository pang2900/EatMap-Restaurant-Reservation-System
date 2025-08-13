<template>
  <div class="system-status">
    <div class="page-header">
      <h1>系統狀態</h1>
      <p class="text-muted">輕量級系統監控（不影響性能）</p>
    </div>

    <!-- 基本系統信息 -->
    <div class="basic-info">
      <div class="row">
        <div class="col-md-3">
          <div class="stat-card">
            <div class="card">
              <div class="card-body text-center">
                <i class="fas fa-server fa-2x text-success mb-2"></i>
                <h3>運行中</h3>
                <p class="text-muted">系統狀態</p>
                <small class="text-success">服務正常</small>
              </div>
            </div>
          </div>
        </div>
        <div class="col-md-3">
          <div class="stat-card">
            <div class="card">
              <div class="card-body text-center">
                <i class="fas fa-database fa-2x text-info mb-2"></i>
                <h3>{{ dbSize }}</h3>
                <p class="text-muted">資料庫大小</p>
                <small class="text-info">實時數據</small>
              </div>
            </div>
          </div>
        </div>
        <div class="col-md-3">
          <div class="stat-card">
            <div class="card">
              <div class="card-body text-center">
                <i class="fas fa-clock fa-2x text-primary mb-2"></i>
                <h3>{{ uptime }}</h3>
                <p class="text-muted">系統運行時間</p>
                <small class="text-muted">真實數據</small>
              </div>
            </div>
          </div>
        </div>
        <div class="col-md-3">
          <div class="stat-card">
            <div class="card">
              <div class="card-body text-center">
                <i class="fas fa-users fa-2x text-success mb-2"></i>
                <h3>{{ activeUsers }}</h3>
                <p class="text-muted">活躍用戶</p>
                <small class="text-success">過去24小時</small>
              </div>
            </div>
          </div>
        </div>
      </div>
    </div>

    <!-- 簡單的服務狀態 -->
    <div class="services-status">
      <div class="card">
        <div class="card-header">
          <h4>核心服務狀態</h4>
        </div>
        <div class="card-body">
          <div class="row">
            <div class="col-md-4" v-for="service in services" :key="service.name">
              <div class="service-item">
                <div class="d-flex justify-content-between align-items-center">
                  <div>
                    <strong>{{ service.name }}</strong>
                    <br>
                    <small class="text-muted">{{ service.description }}</small>
                  </div>
                  <div>
                    <span :class="getStatusClass(service.status)">
                      <i :class="getStatusIcon(service.status)"></i>
                      {{ service.statusText }}
                    </span>
                  </div>
                </div>
              </div>
            </div>
          </div>
        </div>
      </div>
    </div>

    <!-- 基本統計 -->
    <div class="basic-stats">
      <div class="card">
        <div class="card-header">
          <h4>系統統計</h4>
        </div>
        <div class="card-body">
          <div class="row">
            <div class="col-md-4">
              <div class="text-center">
                <h3 class="text-primary">{{ systemStats.totalMembers }}</h3>
                <p class="text-muted">總會員數</p>
              </div>
            </div>
            <div class="col-md-4">
              <div class="text-center">
                <h3 class="text-success">{{ systemStats.totalRestaurants }}</h3>
                <p class="text-muted">總餐廳數</p>
              </div>
            </div>
            <div class="col-md-4">
              <div class="text-center">
                <h3 class="text-info">{{ systemStats.totalReservations }}</h3>
                <p class="text-muted">總預約數</p>
              </div>
            </div>
          </div>
        </div>
      </div>
    </div>

    <!-- 性能建議 -->
    <div class="performance-tips">
      <div class="card">
        <div class="card-header">
          <h4>性能優化建議</h4>
        </div>
        <div class="card-body">
          <div class="alert alert-info">
            <h6><i class="fas fa-lightbulb me-2"></i>為什麼不使用詳細監控？</h6>
            <ul class="mb-0">
              <li>詳細的系統監控會增加資料庫查詢負擔</li>
              <li>頻繁的統計查詢會影響用戶體驗</li>
              <li>實時監控會消耗大量系統資源</li>
              <li>對於中小型應用，基本狀態監控已足夠</li>
            </ul>
          </div>
          
          <div class="alert alert-success">
            <h6><i class="fas fa-check me-2"></i>推薦的監控方式</h6>
            <ul class="mb-0">
              <li>使用外部監控工具（如 Uptime Robot）</li>
              <li>設置關鍵錯誤的郵件通知</li>
              <li>定期手動檢查系統狀態</li>
              <li>使用日誌文件進行問題排查</li>
            </ul>
          </div>
        </div>
      </div>
    </div>
  </div>
</template>

<script setup>
import { ref, onMounted, onUnmounted } from 'vue'
import api from '@/api/api'

const currentTime = ref('')
const currentDate = ref('')
const dbSize = ref('載入中...')
const uptime = ref('載入中...')
const activeUsers = ref('載入中...')
const systemStats = ref({
  totalMembers: 0,
  totalRestaurants: 0,
  totalReservations: 0
})

const services = ref([
  {
    name: 'Web 服務',
    description: 'ASP.NET Core API',
    status: 'healthy',
    statusText: '正常'
  },
  {
    name: '資料庫',
    description: 'SQL Server',
    status: 'healthy',
    statusText: '正常'
  },
  {
    name: '檔案服務',
    description: '圖片上傳',
    status: 'healthy',
    statusText: '正常'
  }
])

let timeInterval = null

onMounted(() => {
  updateTime()
  loadSystemStatus()
  // 只更新時間，不查詢資料庫
  timeInterval = setInterval(updateTime, 1000)
})

onUnmounted(() => {
  if (timeInterval) {
    clearInterval(timeInterval)
  }
})

const updateTime = () => {
  const now = new Date()
  currentTime.value = now.toLocaleTimeString('zh-TW')
  currentDate.value = now.toLocaleDateString('zh-TW')
}

const getStatusClass = (status) => {
  const classes = {
    'healthy': 'text-success',
    'warning': 'text-warning',
    'error': 'text-danger'
  }
  return classes[status] || 'text-secondary'
}

const getStatusIcon = (status) => {
  const icons = {
    'healthy': 'fas fa-check-circle',
    'warning': 'fas fa-exclamation-triangle',
    'error': 'fas fa-times-circle'
  }
  return icons[status] || 'fas fa-question-circle'
}

const loadSystemStatus = async () => {
  try {
    // 載入資料庫大小
    const dbResponse = await api.get('/admin/system/database-size')
    
    if (dbResponse.data.success) {
      dbSize.value = dbResponse.data.data.displaySize
    }

    // 載入系統狀態
    const statusResponse = await api.get('/admin/system/status')
    
    if (statusResponse.data.success) {
      systemStats.value = statusResponse.data.data.basicStats
      uptime.value = statusResponse.data.data.uptime
      activeUsers.value = statusResponse.data.data.activeUsers
      // 更新服務狀態
      services.value = statusResponse.data.data.services.map(service => ({
        ...service,
        statusText: service.status === 'healthy' ? '正常' : 
                   service.status === 'warning' ? '警告' : '錯誤'
      }))
    }
  } catch (error) {
    console.error('載入系統狀態失敗:', error)
    dbSize.value = '載入失敗'
  }
}
</script>

<style scoped>
.system-status {
  padding: 20px;
}

.page-header {
  margin-bottom: 30px;
}

.basic-info,
.services-status,
.basic-stats,
.performance-tips {
  margin-bottom: 30px;
}

.stat-card .card {
  border-radius: 8px;
  box-shadow: 0 2px 4px rgba(0,0,0,0.1);
  transition: transform 0.2s;
}

.stat-card .card:hover {
  transform: translateY(-2px);
}

.card {
  border-radius: 8px;
  box-shadow: 0 2px 4px rgba(0,0,0,0.1);
}

.service-item {
  padding: 15px;
  border: 1px solid #eee;
  border-radius: 8px;
  margin-bottom: 15px;
}

@media (max-width: 768px) {
  .system-status {
    padding: 10px;
  }
}
</style>