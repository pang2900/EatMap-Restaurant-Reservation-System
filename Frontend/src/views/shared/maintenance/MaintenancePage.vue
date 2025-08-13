<template>
  <div class="maintenance-page">
    <div class="maintenance-container">
      <!-- 維護圖示 -->
      <div class="maintenance-illustration">
        <div class="maintenance-icon">
          <i class="fas fa-tools"></i>
        </div>
        <div class="maintenance-gears">
          <i class="fas fa-cog gear-1"></i>
          <i class="fas fa-cog gear-2"></i>
        </div>
      </div>

      <!-- 維護訊息 -->
      <div class="maintenance-content">
        <h1 class="maintenance-title">{{ title }}</h1>
        <p class="maintenance-message">{{ message }}</p>
        
        <!-- 維護詳情 -->
        <div class="maintenance-details" v-if="showDetails">
          <div class="detail-item">
            <i class="fas fa-clock"></i>
            <span>預計維護時間：{{ estimatedDuration }}</span>
          </div>
          <div class="detail-item" v-if="startTime">
            <i class="fas fa-play"></i>
            <span>開始時間：{{ formatTime(startTime) }}</span>
          </div>
          <div class="detail-item" v-if="endTime">
            <i class="fas fa-stop"></i>
            <span>預計完成：{{ formatTime(endTime) }}</span>
          </div>
        </div>

        <!-- 倒數計時 -->
        <div class="countdown-section" v-if="showCountdown && endTime">
          <h3 class="countdown-title">預計恢復時間</h3>
          <div class="countdown-timer">
            <div class="time-unit">
              <div class="time-value">{{ countdown.hours }}</div>
              <div class="time-label">小時</div>
            </div>
            <div class="time-separator">:</div>
            <div class="time-unit">
              <div class="time-value">{{ countdown.minutes }}</div>
              <div class="time-label">分鐘</div>
            </div>
            <div class="time-separator">:</div>
            <div class="time-unit">
              <div class="time-value">{{ countdown.seconds }}</div>
              <div class="time-label">秒</div>
            </div>
          </div>
        </div>

        <!-- 進度條 -->
        <div class="progress-section" v-if="showProgress">
          <h3 class="progress-title">維護進度</h3>
          <div class="progress-container">
            <div class="progress-bar">
              <div class="progress-fill" :style="{ width: `${progress}%` }"></div>
            </div>
            <div class="progress-text">{{ progress }}% 完成</div>
          </div>
          <div class="progress-steps" v-if="steps.length > 0">
            <div 
              v-for="(step, index) in steps" 
              :key="index"
              class="step-item"
              :class="{ 
                'completed': index < currentStep,
                'active': index === currentStep,
                'pending': index > currentStep
              }"
            >
              <div class="step-icon">
                <i v-if="index < currentStep" class="fas fa-check"></i>
                <i v-else-if="index === currentStep" class="fas fa-spinner fa-spin"></i>
                <span v-else>{{ index + 1 }}</span>
              </div>
              <div class="step-text">{{ step }}</div>
            </div>
          </div>
        </div>
      </div>

      <!-- 聯絡資訊 -->
      <div class="contact-section">
        <h3 class="contact-title">需要協助？</h3>
        <div class="contact-options">
          <div class="contact-item">
            <i class="fas fa-envelope"></i>
            <span>客服信箱：{{ supportEmail }}</span>
          </div>
          <div class="contact-item" v-if="supportPhone">
            <i class="fas fa-phone"></i>
            <span>客服電話：{{ supportPhone }}</span>
          </div>
          <div class="contact-item" v-if="statusPageUrl">
            <i class="fas fa-info-circle"></i>
            <a :href="statusPageUrl" target="_blank">查看系統狀態頁面</a>
          </div>
        </div>
      </div>

      <!-- 社群媒體 -->
      <div class="social-section" v-if="socialLinks.length > 0">
        <h3 class="social-title">關注我們獲取最新消息</h3>
        <div class="social-links">
          <a 
            v-for="social in socialLinks" 
            :key="social.name"
            :href="social.url" 
            target="_blank"
            class="social-link"
            :title="social.name"
          >
            <i :class="social.icon"></i>
          </a>
        </div>
      </div>

      <!-- 重新整理按鈕 -->
      <div class="refresh-section">
        <el-button type="primary" @click="refreshPage" :loading="refreshing">
          <i class="fas fa-sync-alt me-2" v-if="!refreshing"></i>
          {{ refreshing ? '檢查中...' : '重新檢查' }}
        </el-button>
        <p class="refresh-note">
          頁面將每 {{ autoRefreshInterval / 1000 }} 秒自動重新整理
        </p>
      </div>

      <!-- 維護原因 -->
      <div class="reason-section" v-if="maintenanceReason">
        <el-collapse>
          <el-collapse-item title="維護詳情" name="reason">
            <div class="reason-content">
              <h4>維護原因</h4>
              <p>{{ maintenanceReason }}</p>
              
              <h4 v-if="improvements.length > 0">本次更新內容</h4>
              <ul v-if="improvements.length > 0">
                <li v-for="improvement in improvements" :key="improvement">
                  {{ improvement }}
                </li>
              </ul>
            </div>
          </el-collapse-item>
        </el-collapse>
      </div>
    </div>

    <!-- 背景動畫 -->
    <div class="maintenance-background">
      <div class="bg-circle" v-for="i in 5" :key="i" :style="getCircleStyle(i)"></div>
    </div>
  </div>
</template>

<script setup>
import { ref, computed, onMounted, onUnmounted } from 'vue'
import { ElButton, ElCollapse, ElCollapseItem } from 'element-plus'

// Props
const props = defineProps({
  title: {
    type: String,
    default: '系統維護中'
  },
  message: {
    type: String,
    default: '我們正在進行系統維護以提供更好的服務，請稍後再試。'
  },
  startTime: {
    type: Date,
    default: null
  },
  endTime: {
    type: Date,
    default: null
  },
  estimatedDuration: {
    type: String,
    default: '約 2 小時'
  },
  showDetails: {
    type: Boolean,
    default: true
  },
  showCountdown: {
    type: Boolean,
    default: true
  },
  showProgress: {
    type: Boolean,
    default: false
  },
  progress: {
    type: Number,
    default: 0,
    validator: (value) => value >= 0 && value <= 100
  },
  currentStep: {
    type: Number,
    default: 0
  },
  steps: {
    type: Array,
    default: () => [
      '準備維護環境',
      '備份系統資料',
      '執行系統更新',
      '測試系統功能',
      '恢復服務運行'
    ]
  },
  supportEmail: {
    type: String,
    default: 'support@eatmap.com'
  },
  supportPhone: {
    type: String,
    default: ''
  },
  statusPageUrl: {
    type: String,
    default: ''
  },
  maintenanceReason: {
    type: String,
    default: ''
  },
  improvements: {
    type: Array,
    default: () => []
  },
  socialLinks: {
    type: Array,
    default: () => [
      { name: 'Facebook', url: '#', icon: 'fab fa-facebook' },
      { name: 'Twitter', url: '#', icon: 'fab fa-twitter' },
      { name: 'Instagram', url: '#', icon: 'fab fa-instagram' }
    ]
  },
  autoRefreshInterval: {
    type: Number,
    default: 30000 // 30秒
  }
})

// 響應式資料
const refreshing = ref(false)
const countdown = ref({
  hours: 0,
  minutes: 0,
  seconds: 0
})

let countdownInterval = null
let refreshInterval = null

// 計算屬性
const timeRemaining = computed(() => {
  if (!props.endTime) return 0
  return Math.max(0, props.endTime.getTime() - Date.now())
})

// 方法
const formatTime = (date) => {
  return date.toLocaleString('zh-TW')
}

const updateCountdown = () => {
  if (!props.endTime) return
  
  const remaining = timeRemaining.value
  if (remaining <= 0) {
    countdown.value = { hours: 0, minutes: 0, seconds: 0 }
    return
  }
  
  const hours = Math.floor(remaining / (1000 * 60 * 60))
  const minutes = Math.floor((remaining % (1000 * 60 * 60)) / (1000 * 60))
  const seconds = Math.floor((remaining % (1000 * 60)) / 1000)
  
  countdown.value = {
    hours: hours.toString().padStart(2, '0'),
    minutes: minutes.toString().padStart(2, '0'),
    seconds: seconds.toString().padStart(2, '0')
  }
}

const refreshPage = async () => {
  refreshing.value = true
  
  try {
    // 檢查系統是否恢復
    const response = await fetch('/api/health', { 
      method: 'GET',
      cache: 'no-cache'
    })
    
    if (response.ok) {
      // 系統恢復，重新載入頁面
      window.location.reload()
    }
  } catch (error) {
    // 系統仍在維護中
    console.log('系統仍在維護中')
  } finally {
    setTimeout(() => {
      refreshing.value = false
    }, 1000)
  }
}

const getCircleStyle = (index) => {
  const positions = [
    { top: '10%', left: '10%', animationDelay: '0s', size: '100px' },
    { top: '20%', right: '15%', animationDelay: '1s', size: '60px' },
    { bottom: '30%', left: '20%', animationDelay: '2s', size: '80px' },
    { bottom: '20%', right: '10%', animationDelay: '3s', size: '120px' },
    { top: '50%', left: '5%', animationDelay: '4s', size: '40px' }
  ]
  
  const pos = positions[index - 1] || {}
  return {
    ...pos,
    width: pos.size,
    height: pos.size
  }
}

const startCountdown = () => {
  if (props.showCountdown && props.endTime) {
    updateCountdown()
    countdownInterval = setInterval(updateCountdown, 1000)
  }
}

const startAutoRefresh = () => {
  refreshInterval = setInterval(refreshPage, props.autoRefreshInterval)
}

const stopIntervals = () => {
  if (countdownInterval) {
    clearInterval(countdownInterval)
    countdownInterval = null
  }
  if (refreshInterval) {
    clearInterval(refreshInterval)
    refreshInterval = null
  }
}

// 生命週期
onMounted(() => {
  startCountdown()
  startAutoRefresh()
})

onUnmounted(() => {
  stopIntervals()
})
</script>

<style scoped>
.maintenance-page {
  min-height: 100vh;
  display: flex;
  align-items: center;
  justify-content: center;
  background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
  padding: 20px;
  position: relative;
  overflow: hidden;
}

.maintenance-container {
  background: white;
  border-radius: 20px;
  padding: 60px 40px;
  max-width: 800px;
  width: 100%;
  text-align: center;
  box-shadow: 0 20px 60px rgba(0, 0, 0, 0.1);
  position: relative;
  z-index: 10;
}

.maintenance-illustration {
  margin-bottom: 40px;
  position: relative;
}

.maintenance-icon {
  font-size: 80px;
  color: #667eea;
  margin-bottom: 20px;
}

.maintenance-gears {
  position: relative;
  height: 60px;
}

.gear-1, .gear-2 {
  position: absolute;
  font-size: 40px;
  color: #764ba2;
}

.gear-1 {
  left: 45%;
  animation: rotate-clockwise 3s linear infinite;
}

.gear-2 {
  right: 45%;
  animation: rotate-counter-clockwise 3s linear infinite;
}

.maintenance-content {
  margin-bottom: 40px;
}

.maintenance-title {
  font-size: 36px;
  font-weight: 700;
  color: #333;
  margin-bottom: 16px;
}

.maintenance-message {
  font-size: 18px;
  color: #666;
  line-height: 1.6;
  margin-bottom: 32px;
}

.maintenance-details {
  display: flex;
  flex-direction: column;
  gap: 12px;
  margin-bottom: 32px;
  padding: 20px;
  background: #f8f9fa;
  border-radius: 12px;
}

.detail-item {
  display: flex;
  align-items: center;
  justify-content: center;
  gap: 8px;
  font-size: 16px;
  color: #555;
}

.detail-item i {
  color: #667eea;
  width: 20px;
}

.countdown-section {
  margin-bottom: 32px;
}

.countdown-title {
  font-size: 20px;
  font-weight: 600;
  color: #333;
  margin-bottom: 16px;
}

.countdown-timer {
  display: flex;
  justify-content: center;
  align-items: center;
  gap: 16px;
  margin-bottom: 16px;
}

.time-unit {
  background: #667eea;
  color: white;
  padding: 16px 20px;
  border-radius: 12px;
  min-width: 80px;
}

.time-value {
  font-size: 32px;
  font-weight: 700;
  line-height: 1;
}

.time-label {
  font-size: 14px;
  margin-top: 4px;
}

.time-separator {
  font-size: 24px;
  font-weight: 700;
  color: #667eea;
}

.progress-section {
  margin-bottom: 32px;
}

.progress-title {
  font-size: 20px;
  font-weight: 600;
  color: #333;
  margin-bottom: 16px;
}

.progress-container {
  margin-bottom: 20px;
}

.progress-bar {
  width: 100%;
  height: 8px;
  background: #f0f0f0;
  border-radius: 4px;
  overflow: hidden;
  margin-bottom: 8px;
}

.progress-fill {
  height: 100%;
  background: linear-gradient(90deg, #667eea, #764ba2);
  border-radius: 4px;
  transition: width 0.3s ease;
}

.progress-text {
  font-size: 14px;
  color: #666;
}

.progress-steps {
  display: flex;
  flex-direction: column;
  gap: 12px;
  text-align: left;
}

.step-item {
  display: flex;
  align-items: center;
  gap: 12px;
  padding: 12px;
  border-radius: 8px;
  transition: all 0.3s ease;
}

.step-item.completed {
  background: #d4edda;
}

.step-item.active {
  background: #fff3cd;
}

.step-item.pending {
  background: #f8f9fa;
}

.step-icon {
  width: 32px;
  height: 32px;
  border-radius: 50%;
  display: flex;
  align-items: center;
  justify-content: center;
  font-weight: 600;
  color: white;
}

.step-item.completed .step-icon {
  background: #28a745;
}

.step-item.active .step-icon {
  background: #ffc107;
  color: #333;
}

.step-item.pending .step-icon {
  background: #6c757d;
}

.step-text {
  font-size: 16px;
  color: #333;
}

.contact-section, .social-section {
  margin-bottom: 32px;
}

.contact-title, .social-title {
  font-size: 18px;
  font-weight: 600;
  color: #333;
  margin-bottom: 16px;
}

.contact-options {
  display: flex;
  flex-direction: column;
  gap: 12px;
}

.contact-item {
  display: flex;
  align-items: center;
  justify-content: center;
  gap: 8px;
  font-size: 16px;
  color: #555;
}

.contact-item i {
  color: #667eea;
  width: 20px;
}

.contact-item a {
  color: #667eea;
  text-decoration: none;
}

.contact-item a:hover {
  text-decoration: underline;
}

.social-links {
  display: flex;
  justify-content: center;
  gap: 16px;
}

.social-link {
  width: 48px;
  height: 48px;
  border-radius: 50%;
  background: #667eea;
  color: white;
  display: flex;
  align-items: center;
  justify-content: center;
  font-size: 20px;
  text-decoration: none;
  transition: all 0.3s ease;
}

.social-link:hover {
  background: #764ba2;
  transform: translateY(-2px);
}

.refresh-section {
  margin-bottom: 32px;
}

.refresh-note {
  font-size: 14px;
  color: #888;
  margin-top: 12px;
}

.reason-section {
  text-align: left;
}

.reason-content h4 {
  color: #333;
  margin-bottom: 12px;
}

.reason-content p {
  color: #666;
  line-height: 1.6;
  margin-bottom: 16px;
}

.reason-content ul {
  color: #666;
  padding-left: 20px;
}

.reason-content li {
  margin-bottom: 8px;
}

.maintenance-background {
  position: absolute;
  top: 0;
  left: 0;
  right: 0;
  bottom: 0;
  pointer-events: none;
  opacity: 0.1;
}

.bg-circle {
  position: absolute;
  background: white;
  border-radius: 50%;
  animation: float 6s ease-in-out infinite;
}

/* 動畫 */
@keyframes rotate-clockwise {
  from {
    transform: rotate(0deg);
  }
  to {
    transform: rotate(360deg);
  }
}

@keyframes rotate-counter-clockwise {
  from {
    transform: rotate(0deg);
  }
  to {
    transform: rotate(-360deg);
  }
}

@keyframes float {
  0%, 100% {
    transform: translateY(0px);
  }
  50% {
    transform: translateY(-20px);
  }
}

@media (max-width: 768px) {
  .maintenance-container {
    padding: 40px 20px;
  }
  
  .maintenance-title {
    font-size: 28px;
  }
  
  .countdown-timer {
    flex-wrap: wrap;
    gap: 12px;
  }
  
  .time-unit {
    min-width: 60px;
    padding: 12px 16px;
  }
  
  .time-value {
    font-size: 24px;
  }
  
  .contact-options {
    align-items: center;
  }
  
  .progress-steps {
    align-items: center;
  }
}

@media (max-width: 480px) {
  .maintenance-container {
    padding: 30px 16px;
  }
  
  .maintenance-icon {
    font-size: 60px;
  }
  
  .maintenance-title {
    font-size: 24px;
  }
  
  .detail-item {
    flex-direction: column;
    gap: 4px;
  }
}
</style>