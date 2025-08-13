<template>
  <div class="server-error-page">
    <div class="error-container">
      <!-- 錯誤圖示 -->
      <div class="error-illustration">
        <div class="error-icon">
          <i class="fas fa-server"></i>
        </div>
        <div class="error-number">500</div>
      </div>

      <!-- 錯誤訊息 -->
      <div class="error-content">
        <h1 class="error-title">伺服器發生錯誤</h1>
        <p class="error-message">
          抱歉，我們的伺服器目前遇到了一些問題。
        </p>
        <p class="error-submessage">
          我們正在努力修復這個問題，請稍後再試。
        </p>
      </div>

      <!-- 狀態資訊 -->
      <div class="status-info">
        <div class="status-item">
          <div class="status-label">錯誤代碼</div>
          <div class="status-value">{{ errorCode || '500' }}</div>
        </div>
        <div class="status-item">
          <div class="status-label">發生時間</div>
          <div class="status-value">{{ errorTime }}</div>
        </div>
        <div class="status-item" v-if="errorId">
          <div class="status-label">錯誤ID</div>
          <div class="status-value">{{ errorId }}</div>
        </div>
      </div>

      <!-- 操作按鈕 -->
      <div class="error-actions">
        <el-button type="primary" size="large" @click="retryRequest" :loading="retrying">
          <i class="fas fa-redo me-2" v-if="!retrying"></i>
          {{ retrying ? '重試中...' : '重新嘗試' }}
        </el-button>
        
        <el-button size="large" @click="goHome">
          <i class="fas fa-home me-2"></i>
          返回首頁
        </el-button>
        
        <el-button type="info" size="large" @click="contactSupport">
          <i class="fas fa-headset me-2"></i>
          聯繫客服
        </el-button>
      </div>

      <!-- 系統狀態 -->
      <div class="system-status">
        <h3 class="status-title">系統狀態</h3>
        <div class="status-grid">
          <div class="service-status" :class="getServiceStatusClass('api')">
            <div class="service-name">API 服務</div>
            <div class="service-indicator"></div>
            <div class="service-text">{{ getServiceStatusText('api') }}</div>
          </div>
          
          <div class="service-status" :class="getServiceStatusClass('database')">
            <div class="service-name">資料庫</div>
            <div class="service-indicator"></div>
            <div class="service-text">{{ getServiceStatusText('database') }}</div>
          </div>
          
          <div class="service-status" :class="getServiceStatusClass('cache')">
            <div class="service-name">快取服務</div>
            <div class="service-indicator"></div>
            <div class="service-text">{{ getServiceStatusText('cache') }}</div>
          </div>
        </div>
      </div>

      <!-- 建議操作 -->
      <div class="suggestions">
        <h3 class="suggestions-title">您可以嘗試：</h3>
        <ul class="suggestions-list">
          <li>
            <i class="fas fa-clock"></i>
            等待幾分鐘後重新整理頁面
          </li>
          <li>
            <i class="fas fa-wifi"></i>
            檢查您的網路連線是否正常
          </li>
          <li>
            <i class="fas fa-browser"></i>
            清除瀏覽器快取並重新載入
          </li>
          <li>
            <i class="fas fa-mobile-alt"></i>
            嘗試使用其他裝置或瀏覽器
          </li>
        </ul>
      </div>

      <!-- 錯誤詳情 (開發模式) -->
      <div class="error-details" v-if="isDevelopment && errorDetails">
        <el-collapse>
          <el-collapse-item title="錯誤詳情 (開發模式)" name="details">
            <div class="debug-info">
              <p><strong>錯誤訊息：</strong>{{ typeof errorDetails.message === 'string' ? errorDetails.message : JSON.stringify(errorDetails, null, 2) }}</p>
              <p><strong>請求路徑：</strong>{{ errorDetails.path }}</p>
              <p><strong>請求方法：</strong>{{ errorDetails.method }}</p>
              <p><strong>狀態碼：</strong>{{ errorDetails.status }}</p>
              <p><strong>時間戳：</strong>{{ errorDetails.timestamp }}</p>
              <div v-if="errorDetails.stack">
                <strong>堆疊追蹤：</strong>
                <pre class="error-stack">{{ errorDetails.stack }}</pre>
              </div>
            </div>
          </el-collapse-item>
        </el-collapse>
      </div>

      <!-- 回報問題 -->
      <div class="report-section">
        <p class="report-text">
          如果問題持續發生，請
          <el-button type="primary" link @click="reportError">回報錯誤</el-button>
          或聯繫我們的技術支援團隊
        </p>
      </div>
    </div>
  </div>
</template>

<script setup>
import { ref, computed, onMounted } from 'vue'
import { useRouter, useRoute } from 'vue-router'
import { ElButton, ElCollapse, ElCollapseItem, ElMessage } from 'element-plus'

const router = useRouter()
const route = useRoute()

// Props
const props = defineProps({
  errorCode: {
    type: [String, Number],
    default: 500
  },
  errorMessage: {
    type: String,
    default: ''
  },
  errorId: {
    type: String,
    default: ''
  },
  errorDetails: {
    type: Object,
    default: null
  }
})

// 響應式資料
const retrying = ref(false)
const errorTime = ref('')
const systemStatus = ref({
  api: 'unknown',
  database: 'unknown',
  cache: 'unknown'
})

// 計算屬性
const isDevelopment = computed(() => process.env.NODE_ENV === 'development')

// 方法
const retryRequest = async () => {
  retrying.value = true
  
  try {
    // 等待一段時間模擬重試
    await new Promise(resolve => setTimeout(resolve, 2000))
    
    // 重新載入當前頁面
    window.location.reload()
  } catch (error) {
    ElMessage.error('重試失敗，請稍後再試')
  } finally {
    retrying.value = false
  }
}

const goHome = () => {
  router.push('/')
}

const contactSupport = () => {
  // 開啟客服對話或跳轉到客服頁面
  const supportUrl = 'mailto:support@eatmap.com?subject=伺服器錯誤回報&body=' + 
    encodeURIComponent(`錯誤代碼: ${props.errorCode}\n錯誤ID: ${props.errorId}\n發生時間: ${errorTime.value}\n頁面路徑: ${route.fullPath}`)
  
  window.open(supportUrl)
}

const reportError = () => {
  const errorReport = {
    code: props.errorCode,
    message: props.errorMessage,
    id: props.errorId,
    path: route.fullPath,
    time: errorTime.value,
    userAgent: navigator.userAgent,
    details: props.errorDetails
  }
  
  // 這裡可以實作錯誤回報功能
  console.log('Error Report:', errorReport)
  ElMessage.success('錯誤回報已送出，感謝您的協助')
}

const checkSystemStatus = async () => {
  try {
    // 模擬檢查系統狀態
    // 實際應用中應該調用健康檢查 API
    const statusChecks = [
      { service: 'api', url: '/api/health' },
      { service: 'database', url: '/api/health/db' },
      { service: 'cache', url: '/api/health/cache' }
    ]
    
    for (const check of statusChecks) {
      try {
        const response = await fetch(check.url, { 
          method: 'GET',
          timeout: 5000 
        })
        systemStatus.value[check.service] = response.ok ? 'healthy' : 'unhealthy'
      } catch (error) {
        systemStatus.value[check.service] = 'unhealthy'
      }
    }
  } catch (error) {
    console.warn('無法檢查系統狀態:', error)
  }
}

const getServiceStatusClass = (service) => {
  const status = systemStatus.value[service]
  return {
    'status-healthy': status === 'healthy',
    'status-unhealthy': status === 'unhealthy',
    'status-unknown': status === 'unknown'
  }
}

const getServiceStatusText = (service) => {
  const status = systemStatus.value[service]
  const statusMap = {
    healthy: '正常',
    unhealthy: '異常',
    unknown: '檢查中'
  }
  return statusMap[status] || '未知'
}

// 生命週期
onMounted(() => {
  errorTime.value = new Date().toLocaleString('zh-TW')
  checkSystemStatus()
  
  // 記錄錯誤
  console.error('Server Error:', {
    code: props.errorCode,
    message: props.errorMessage,
    id: props.errorId,
    path: route.fullPath,
    time: errorTime.value
  })
})
</script>

<style scoped>
.server-error-page {
  min-height: 100vh;
  display: flex;
  align-items: center;
  justify-content: center;
  background: linear-gradient(135deg, #ff6b6b 0%, #ee5a24 100%);
  padding: 20px;
}

.error-container {
  background: white;
  border-radius: 20px;
  padding: 60px 40px;
  max-width: 700px;
  width: 100%;
  text-align: center;
  box-shadow: 0 20px 60px rgba(0, 0, 0, 0.1);
}

.error-illustration {
  margin-bottom: 40px;
}

.error-icon {
  font-size: 80px;
  color: #ff6b6b;
  margin-bottom: 20px;
}

.error-number {
  font-size: 120px;
  font-weight: 900;
  color: #ff6b6b;
  line-height: 1;
  margin-bottom: 20px;
  text-shadow: 2px 2px 4px rgba(0, 0, 0, 0.1);
}

.error-content {
  margin-bottom: 40px;
}

.error-title {
  font-size: 32px;
  font-weight: 700;
  color: #333;
  margin-bottom: 16px;
}

.error-message {
  font-size: 18px;
  color: #666;
  margin-bottom: 12px;
  line-height: 1.6;
}

.error-submessage {
  font-size: 16px;
  color: #888;
  line-height: 1.5;
}

.status-info {
  display: flex;
  justify-content: center;
  gap: 32px;
  margin-bottom: 40px;
  padding: 20px;
  background: #f8f9fa;
  border-radius: 12px;
}

.status-item {
  text-align: center;
}

.status-label {
  font-size: 14px;
  color: #666;
  margin-bottom: 4px;
}

.status-value {
  font-size: 16px;
  font-weight: 600;
  color: #333;
}

.error-actions {
  display: flex;
  gap: 16px;
  justify-content: center;
  flex-wrap: wrap;
  margin-bottom: 50px;
}

.system-status {
  margin-bottom: 40px;
}

.status-title {
  font-size: 20px;
  font-weight: 600;
  color: #333;
  margin-bottom: 20px;
}

.status-grid {
  display: grid;
  grid-template-columns: repeat(auto-fit, minmax(150px, 1fr));
  gap: 16px;
}

.service-status {
  padding: 16px;
  border-radius: 8px;
  background: #f8f9fa;
  transition: all 0.3s ease;
}

.service-status.status-healthy {
  background: #d4edda;
  border-left: 4px solid #28a745;
}

.service-status.status-unhealthy {
  background: #f8d7da;
  border-left: 4px solid #dc3545;
}

.service-status.status-unknown {
  background: #fff3cd;
  border-left: 4px solid #ffc107;
}

.service-name {
  font-weight: 600;
  margin-bottom: 8px;
}

.service-indicator {
  width: 8px;
  height: 8px;
  border-radius: 50%;
  margin: 0 auto 8px;
}

.status-healthy .service-indicator {
  background: #28a745;
}

.status-unhealthy .service-indicator {
  background: #dc3545;
}

.status-unknown .service-indicator {
  background: #ffc107;
}

.service-text {
  font-size: 14px;
  color: #666;
}

.suggestions {
  margin-bottom: 40px;
  text-align: left;
}

.suggestions-title {
  font-size: 18px;
  font-weight: 600;
  color: #333;
  margin-bottom: 16px;
  text-align: center;
}

.suggestions-list {
  list-style: none;
  padding: 0;
  margin: 0;
}

.suggestions-list li {
  display: flex;
  align-items: center;
  gap: 12px;
  padding: 12px 0;
  border-bottom: 1px solid #eee;
  font-size: 16px;
  color: #666;
}

.suggestions-list li:last-child {
  border-bottom: none;
}

.suggestions-list li i {
  color: #ff6b6b;
  width: 20px;
}

.error-details {
  margin-bottom: 30px;
  text-align: left;
}

.debug-info p {
  margin: 8px 0;
  font-size: 14px;
  color: #666;
}

.error-stack {
  background: #f8f9fa;
  padding: 12px;
  border-radius: 4px;
  font-size: 12px;
  color: #666;
  overflow-x: auto;
  white-space: pre-wrap;
  margin-top: 8px;
}

.report-section {
  padding-top: 20px;
  border-top: 1px solid #eee;
}

.report-text {
  font-size: 14px;
  color: #888;
  margin: 0;
}

@media (max-width: 768px) {
  .error-container {
    padding: 40px 20px;
  }
  
  .error-number {
    font-size: 80px;
  }
  
  .error-title {
    font-size: 24px;
  }
  
  .status-info {
    flex-direction: column;
    gap: 16px;
  }
  
  .error-actions {
    flex-direction: column;
    align-items: center;
  }
  
  .error-actions .el-button {
    width: 200px;
  }
  
  .status-grid {
    grid-template-columns: 1fr;
  }
}

@media (max-width: 480px) {
  .error-container {
    padding: 30px 16px;
  }
  
  .error-icon {
    font-size: 60px;
  }
  
  .error-number {
    font-size: 60px;
  }
}
</style>