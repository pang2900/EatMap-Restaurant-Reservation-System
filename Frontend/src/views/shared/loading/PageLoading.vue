<template>
  <div class="page-loading" :class="{ 'fullscreen': fullscreen }">
    <div class="loading-container">
      <!-- 載入動畫 -->
      <div class="loading-animation">
        <div class="loading-spinner" :class="spinnerType">
          <!-- 預設旋轉器 -->
          <div v-if="spinnerType === 'default'" class="spinner-default">
            <div class="spinner-ring"></div>
            <div class="spinner-ring"></div>
            <div class="spinner-ring"></div>
            <div class="spinner-ring"></div>
          </div>
          
          <!-- 餐廳主題旋轉器 -->
          <div v-else-if="spinnerType === 'restaurant'" class="spinner-restaurant">
            <i class="fas fa-utensils"></i>
          </div>
          
          <!-- 點狀載入器 -->
          <div v-else-if="spinnerType === 'dots'" class="spinner-dots">
            <div class="dot"></div>
            <div class="dot"></div>
            <div class="dot"></div>
          </div>
          
          <!-- 進度條 -->
          <div v-else-if="spinnerType === 'progress'" class="spinner-progress">
            <div class="progress-bar" :style="{ width: `${progress}%` }"></div>
          </div>
        </div>
      </div>

      <!-- 載入文字 -->
      <div class="loading-content">
        <h2 class="loading-title" v-if="title">{{ title }}</h2>
        <p class="loading-message" v-if="message">{{ message }}</p>
        
        <!-- 載入提示 -->
        <div class="loading-tips" v-if="showTips && tips.length > 0">
          <transition name="fade" mode="out-in">
            <p :key="currentTipIndex" class="tip-text">
              <i class="fas fa-lightbulb"></i>
              {{ tips[currentTipIndex] }}
            </p>
          </transition>
        </div>
        
        <!-- 進度資訊 -->
        <div class="progress-info" v-if="showProgress">
          <div class="progress-text">
            {{ progressText || `載入中... ${progress}%` }}
          </div>
          <div class="progress-bar-container">
            <div class="progress-bar" :style="{ width: `${progress}%` }"></div>
          </div>
        </div>
      </div>

      <!-- 取消按鈕 -->
      <div class="loading-actions" v-if="showCancel">
        <el-button @click="handleCancel" size="small">
          取消載入
        </el-button>
      </div>
    </div>

    <!-- 背景裝飾 -->
    <div class="loading-background" v-if="showBackground">
      <div class="bg-element" v-for="i in 6" :key="i" :style="getBgElementStyle(i)"></div>
    </div>
  </div>
</template>

<script setup>
import { ref, computed, onMounted, onUnmounted } from 'vue'
import { ElButton } from 'element-plus'

// Props
const props = defineProps({
  title: {
    type: String,
    default: '載入中'
  },
  message: {
    type: String,
    default: '頁面載入中，請稍候...'
  },
  spinnerType: {
    type: String,
    default: 'default', // default, restaurant, dots, progress
    validator: (value) => ['default', 'restaurant', 'dots', 'progress'].includes(value)
  },
  fullscreen: {
    type: Boolean,
    default: true
  },
  showTips: {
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
  progressText: {
    type: String,
    default: ''
  },
  showCancel: {
    type: Boolean,
    default: false
  },
  showBackground: {
    type: Boolean,
    default: true
  },
  tips: {
    type: Array,
    default: () => [
      '正在為您準備最新的餐廳資訊...',
      '搜尋附近的美味餐廳中...',
      '載入餐廳評價和照片...',
      '準備個人化推薦內容...',
      '檢查餐廳營業狀態...',
      '載入最新優惠資訊...'
    ]
  }
})

// Emits
const emit = defineEmits(['cancel'])

// 響應式資料
const currentTipIndex = ref(0)
let tipInterval = null

// 計算屬性
const loadingClass = computed(() => ({
  'loading-fullscreen': props.fullscreen,
  'loading-inline': !props.fullscreen
}))

// 方法
const handleCancel = () => {
  emit('cancel')
}

const getBgElementStyle = (index) => {
  const positions = [
    { top: '10%', left: '10%', animationDelay: '0s' },
    { top: '20%', right: '15%', animationDelay: '0.5s' },
    { bottom: '30%', left: '20%', animationDelay: '1s' },
    { bottom: '20%', right: '10%', animationDelay: '1.5s' },
    { top: '50%', left: '5%', animationDelay: '2s' },
    { top: '70%', right: '25%', animationDelay: '2.5s' }
  ]
  
  return positions[index - 1] || {}
}

const startTipRotation = () => {
  if (props.showTips && props.tips.length > 1) {
    tipInterval = setInterval(() => {
      currentTipIndex.value = (currentTipIndex.value + 1) % props.tips.length
    }, 3000)
  }
}

const stopTipRotation = () => {
  if (tipInterval) {
    clearInterval(tipInterval)
    tipInterval = null
  }
}

// 生命週期
onMounted(() => {
  startTipRotation()
})

onUnmounted(() => {
  stopTipRotation()
})
</script>

<style scoped>
.page-loading {
  display: flex;
  align-items: center;
  justify-content: center;
  padding: 40px 20px;
  position: relative;
  overflow: hidden;
}

.page-loading.fullscreen {
  position: fixed;
  top: 0;
  left: 0;
  right: 0;
  bottom: 0;
  background: rgba(255, 255, 255, 0.95);
  backdrop-filter: blur(10px);
  z-index: 9999;
}

.loading-container {
  text-align: center;
  position: relative;
  z-index: 10;
  max-width: 400px;
  width: 100%;
}

.loading-animation {
  margin-bottom: 32px;
}

.loading-spinner {
  display: inline-block;
}

/* 預設旋轉器 */
.spinner-default {
  position: relative;
  width: 80px;
  height: 80px;
}

.spinner-ring {
  position: absolute;
  top: 0;
  left: 0;
  width: 100%;
  height: 100%;
  border: 4px solid transparent;
  border-top: 4px solid #409EFF;
  border-radius: 50%;
  animation: spin 1.2s cubic-bezier(0.5, 0, 0.5, 1) infinite;
}

.spinner-ring:nth-child(1) {
  animation-delay: -0.45s;
}

.spinner-ring:nth-child(2) {
  animation-delay: -0.3s;
}

.spinner-ring:nth-child(3) {
  animation-delay: -0.15s;
}

/* 餐廳主題旋轉器 */
.spinner-restaurant {
  font-size: 48px;
  color: #409EFF;
  animation: bounce 1.5s ease-in-out infinite;
}

/* 點狀載入器 */
.spinner-dots {
  display: flex;
  gap: 8px;
  justify-content: center;
}

.spinner-dots .dot {
  width: 12px;
  height: 12px;
  background: #409EFF;
  border-radius: 50%;
  animation: dot-bounce 1.4s ease-in-out infinite both;
}

.spinner-dots .dot:nth-child(1) {
  animation-delay: -0.32s;
}

.spinner-dots .dot:nth-child(2) {
  animation-delay: -0.16s;
}

/* 進度條旋轉器 */
.spinner-progress {
  width: 200px;
  height: 4px;
  background: #f0f0f0;
  border-radius: 2px;
  overflow: hidden;
  position: relative;
}

.spinner-progress .progress-bar {
  height: 100%;
  background: linear-gradient(90deg, #409EFF, #67C23A);
  border-radius: 2px;
  transition: width 0.3s ease;
}

.loading-content {
  margin-bottom: 24px;
}

.loading-title {
  font-size: 24px;
  font-weight: 600;
  color: #333;
  margin-bottom: 12px;
}

.loading-message {
  font-size: 16px;
  color: #666;
  margin-bottom: 20px;
  line-height: 1.5;
}

.loading-tips {
  margin-bottom: 20px;
  min-height: 24px;
}

.tip-text {
  font-size: 14px;
  color: #888;
  margin: 0;
  display: flex;
  align-items: center;
  justify-content: center;
  gap: 8px;
}

.tip-text i {
  color: #E6A23C;
}

.progress-info {
  margin-top: 20px;
}

.progress-text {
  font-size: 14px;
  color: #666;
  margin-bottom: 8px;
}

.progress-bar-container {
  width: 100%;
  height: 6px;
  background: #f0f0f0;
  border-radius: 3px;
  overflow: hidden;
}

.progress-bar-container .progress-bar {
  height: 100%;
  background: linear-gradient(90deg, #409EFF, #67C23A);
  border-radius: 3px;
  transition: width 0.3s ease;
}

.loading-actions {
  margin-top: 24px;
}

.loading-background {
  position: absolute;
  top: 0;
  left: 0;
  right: 0;
  bottom: 0;
  pointer-events: none;
  opacity: 0.1;
}

.bg-element {
  position: absolute;
  width: 60px;
  height: 60px;
  background: linear-gradient(45deg, #409EFF, #67C23A);
  border-radius: 50%;
  animation: float 6s ease-in-out infinite;
}

/* 動畫 */
@keyframes spin {
  0% {
    transform: rotate(0deg);
  }
  100% {
    transform: rotate(360deg);
  }
}

@keyframes bounce {
  0%, 20%, 53%, 80%, 100% {
    transform: translate3d(0, 0, 0);
  }
  40%, 43% {
    transform: translate3d(0, -20px, 0);
  }
  70% {
    transform: translate3d(0, -10px, 0);
  }
  90% {
    transform: translate3d(0, -4px, 0);
  }
}

@keyframes dot-bounce {
  0%, 80%, 100% {
    transform: scale(0);
  }
  40% {
    transform: scale(1);
  }
}

@keyframes float {
  0%, 100% {
    transform: translateY(0px) rotate(0deg);
  }
  33% {
    transform: translateY(-20px) rotate(120deg);
  }
  66% {
    transform: translateY(10px) rotate(240deg);
  }
}

.fade-enter-active,
.fade-leave-active {
  transition: opacity 0.5s ease;
}

.fade-enter-from,
.fade-leave-to {
  opacity: 0;
}

@media (max-width: 768px) {
  .loading-container {
    padding: 20px;
  }
  
  .loading-title {
    font-size: 20px;
  }
  
  .loading-message {
    font-size: 14px;
  }
  
  .spinner-default {
    width: 60px;
    height: 60px;
  }
  
  .spinner-restaurant {
    font-size: 36px;
  }
  
  .spinner-progress {
    width: 150px;
  }
}
</style>