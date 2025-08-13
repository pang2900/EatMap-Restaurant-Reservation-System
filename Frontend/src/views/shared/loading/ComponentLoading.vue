<template>
  <div class="component-loading" :class="loadingClass" :style="loadingStyle">
    <div class="loading-content">
      <!-- 載入動畫 -->
      <div class="loading-spinner" :class="size">
        <!-- 簡單旋轉器 -->
        <div v-if="type === 'spinner'" class="spinner">
          <div class="spinner-circle"></div>
        </div>
        
        <!-- 點狀載入器 -->
        <div v-else-if="type === 'dots'" class="dots-loader">
          <div class="dot"></div>
          <div class="dot"></div>
          <div class="dot"></div>
        </div>
        
        <!-- 脈衝載入器 -->
        <div v-else-if="type === 'pulse'" class="pulse-loader">
          <div class="pulse-circle"></div>
        </div>
        
        <!-- 條狀載入器 -->
        <div v-else-if="type === 'bars'" class="bars-loader">
          <div class="bar"></div>
          <div class="bar"></div>
          <div class="bar"></div>
          <div class="bar"></div>
        </div>
        
        <!-- 骨架屏 -->
        <div v-else-if="type === 'skeleton'" class="skeleton-loader">
          <div class="skeleton-line" v-for="i in skeletonLines" :key="i" :style="getSkeletonLineStyle(i)"></div>
        </div>
      </div>
      
      <!-- 載入文字 -->
      <div class="loading-text" v-if="showText && text">
        {{ text }}
      </div>
    </div>
    
    <!-- 遮罩層 -->
    <div class="loading-overlay" v-if="overlay"></div>
  </div>
</template>

<script setup>
import { computed } from 'vue'

// Props
const props = defineProps({
  // 載入器類型
  type: {
    type: String,
    default: 'spinner', // spinner, dots, pulse, bars, skeleton
    validator: (value) => ['spinner', 'dots', 'pulse', 'bars', 'skeleton'].includes(value)
  },
  
  // 大小
  size: {
    type: String,
    default: 'medium', // small, medium, large
    validator: (value) => ['small', 'medium', 'large'].includes(value)
  },
  
  // 載入文字
  text: {
    type: String,
    default: ''
  },
  
  // 是否顯示文字
  showText: {
    type: Boolean,
    default: false
  },
  
  // 是否顯示遮罩
  overlay: {
    type: Boolean,
    default: false
  },
  
  // 自定義顏色
  color: {
    type: String,
    default: '#409EFF'
  },
  
  // 背景色
  background: {
    type: String,
    default: 'transparent'
  },
  
  // 最小高度
  minHeight: {
    type: [String, Number],
    default: 'auto'
  },
  
  // 骨架屏行數
  skeletonLines: {
    type: Number,
    default: 3
  },
  
  // 是否居中
  centered: {
    type: Boolean,
    default: true
  },
  
  // 是否為內聯顯示
  inline: {
    type: Boolean,
    default: false
  }
})

// 計算屬性
const loadingClass = computed(() => ({
  'loading-centered': props.centered,
  'loading-inline': props.inline,
  'loading-overlay-active': props.overlay,
  [`loading-${props.size}`]: true
}))

const loadingStyle = computed(() => ({
  '--loading-color': props.color,
  '--loading-background': props.background,
  minHeight: typeof props.minHeight === 'number' ? `${props.minHeight}px` : props.minHeight
}))

// 方法
const getSkeletonLineStyle = (index) => {
  const widths = ['100%', '80%', '60%', '90%', '70%']
  return {
    width: widths[(index - 1) % widths.length]
  }
}
</script>

<style scoped>
.component-loading {
  position: relative;
  display: flex;
  align-items: center;
  justify-content: center;
  background: var(--loading-background);
  color: var(--loading-color);
}

.component-loading.loading-centered {
  min-height: 100px;
}

.component-loading.loading-inline {
  display: inline-flex;
  min-height: auto;
}

.loading-content {
  display: flex;
  flex-direction: column;
  align-items: center;
  gap: 12px;
  z-index: 2;
}

.loading-spinner {
  display: flex;
  align-items: center;
  justify-content: center;
}

/* 大小變體 */
.loading-small .loading-spinner {
  width: 20px;
  height: 20px;
}

.loading-medium .loading-spinner {
  width: 32px;
  height: 32px;
}

.loading-large .loading-spinner {
  width: 48px;
  height: 48px;
}

/* 旋轉器 */
.spinner {
  width: 100%;
  height: 100%;
}

.spinner-circle {
  width: 100%;
  height: 100%;
  border: 2px solid rgba(64, 158, 255, 0.2);
  border-top: 2px solid var(--loading-color);
  border-radius: 50%;
  animation: spin 1s linear infinite;
}

/* 點狀載入器 */
.dots-loader {
  display: flex;
  gap: 4px;
}

.loading-small .dots-loader .dot {
  width: 4px;
  height: 4px;
}

.loading-medium .dots-loader .dot {
  width: 6px;
  height: 6px;
}

.loading-large .dots-loader .dot {
  width: 8px;
  height: 8px;
}

.dots-loader .dot {
  background: var(--loading-color);
  border-radius: 50%;
  animation: dot-bounce 1.4s ease-in-out infinite both;
}

.dots-loader .dot:nth-child(1) {
  animation-delay: -0.32s;
}

.dots-loader .dot:nth-child(2) {
  animation-delay: -0.16s;
}

/* 脈衝載入器 */
.pulse-loader {
  width: 100%;
  height: 100%;
}

.pulse-circle {
  width: 100%;
  height: 100%;
  background: var(--loading-color);
  border-radius: 50%;
  animation: pulse 1.5s ease-in-out infinite;
}

/* 條狀載入器 */
.bars-loader {
  display: flex;
  gap: 2px;
  align-items: flex-end;
  height: 100%;
}

.loading-small .bars-loader .bar {
  width: 3px;
}

.loading-medium .bars-loader .bar {
  width: 4px;
}

.loading-large .bars-loader .bar {
  width: 6px;
}

.bars-loader .bar {
  background: var(--loading-color);
  border-radius: 1px;
  animation: bar-scale 1.2s ease-in-out infinite;
}

.bars-loader .bar:nth-child(1) {
  animation-delay: -0.45s;
}

.bars-loader .bar:nth-child(2) {
  animation-delay: -0.3s;
}

.bars-loader .bar:nth-child(3) {
  animation-delay: -0.15s;
}

.bars-loader .bar:nth-child(4) {
  animation-delay: 0s;
}

/* 骨架屏 */
.skeleton-loader {
  width: 100%;
  max-width: 300px;
}

.skeleton-line {
  height: 12px;
  background: linear-gradient(90deg, #f0f0f0 25%, #e0e0e0 50%, #f0f0f0 75%);
  background-size: 200% 100%;
  border-radius: 6px;
  margin-bottom: 8px;
  animation: skeleton-loading 1.5s ease-in-out infinite;
}

.skeleton-line:last-child {
  margin-bottom: 0;
}

.loading-small .skeleton-line {
  height: 8px;
  margin-bottom: 6px;
}

.loading-large .skeleton-line {
  height: 16px;
  margin-bottom: 10px;
}

/* 載入文字 */
.loading-text {
  font-size: 14px;
  color: #666;
  text-align: center;
}

.loading-small .loading-text {
  font-size: 12px;
}

.loading-large .loading-text {
  font-size: 16px;
}

/* 遮罩層 */
.loading-overlay {
  position: absolute;
  top: 0;
  left: 0;
  right: 0;
  bottom: 0;
  background: rgba(255, 255, 255, 0.8);
  backdrop-filter: blur(2px);
  z-index: 1;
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

@keyframes dot-bounce {
  0%, 80%, 100% {
    transform: scale(0);
  }
  40% {
    transform: scale(1);
  }
}

@keyframes pulse {
  0% {
    transform: scale(0);
    opacity: 1;
  }
  100% {
    transform: scale(1);
    opacity: 0;
  }
}

@keyframes bar-scale {
  0%, 40%, 100% {
    transform: scaleY(0.4);
  }
  20% {
    transform: scaleY(1);
  }
}

@keyframes skeleton-loading {
  0% {
    background-position: -200% 0;
  }
  100% {
    background-position: 200% 0;
  }
}

/* 響應式設計 */
@media (max-width: 768px) {
  .loading-large .loading-spinner {
    width: 40px;
    height: 40px;
  }
  
  .loading-medium .loading-spinner {
    width: 28px;
    height: 28px;
  }
}
</style>