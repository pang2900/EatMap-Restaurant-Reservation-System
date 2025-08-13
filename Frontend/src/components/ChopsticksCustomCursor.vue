<template>
  <div v-if="shouldShowCursor" class="chopsticks-cursor-container">
    <!-- 自定義筷子游標 -->
    <div 
      ref="cursorRef" 
      class="chopsticks-cursor" 
      :class="{ 
        'clicking': isClicking,
        'hovering': isHovering,
        'food-hovering': isFoodHovering
      }"
    >
      <!-- 筷子 SVG -->
      <svg 
        width="50" 
        height="50" 
        viewBox="0 0 50 50" 
        class="chopsticks-svg"
      >
        <!-- 筷子陰影和漸變定義 -->
        <defs>
          <filter id="shadow" x="-50%" y="-50%" width="200%" height="200%">
            <feDropShadow dx="2" dy="2" stdDeviation="2" flood-color="rgba(0,0,0,0.4)"/>
          </filter>
          
          <!-- 上筷子漸變 -->
          <linearGradient id="topChopstick" x1="0%" y1="0%" x2="100%" y2="100%">
            <stop offset="0%" style="stop-color:#DEB887"/>
            <stop offset="30%" style="stop-color:#D2691E"/>
            <stop offset="70%" style="stop-color:#8B4513"/>
            <stop offset="100%" style="stop-color:#654321"/>
          </linearGradient>
          
          <!-- 下筷子漸變 -->
          <linearGradient id="bottomChopstick" x1="0%" y1="0%" x2="100%" y2="100%">
            <stop offset="0%" style="stop-color:#F4A460"/>
            <stop offset="30%" style="stop-color:#CD853F"/>
            <stop offset="70%" style="stop-color:#A0522D"/>
            <stop offset="100%" style="stop-color:#8B4513"/>
          </linearGradient>
          
          <!-- 筷子木紋效果 -->
          <pattern id="woodGrain" patternUnits="userSpaceOnUse" width="2" height="20">
            <rect width="2" height="20" fill="rgba(139,69,19,0.1)"/>
            <line x1="1" y1="0" x2="1" y2="20" stroke="rgba(101,67,33,0.2)" stroke-width="0.5"/>
          </pattern>
        </defs>
        
        <!-- 筷子組 -->
        <g class="chopsticks-group">
          <!-- 上筷子（可動） -->
          <g class="chopstick-top">
            <!-- 筷子主體 -->
            <line 
              x1="12" y1="35" 
              x2="35" y2="15" 
              stroke="url(#topChopstick)" 
              stroke-width="4" 
              stroke-linecap="round"
              filter="url(#shadow)"
            />
            <!-- 木紋效果 -->
            <line 
              x1="12" y1="35" 
              x2="35" y2="15" 
              stroke="url(#woodGrain)" 
              stroke-width="3" 
              stroke-linecap="round"
            />
            <!-- 筷子尖端 -->
            <ellipse cx="12" cy="35" rx="2.5" ry="1.5" fill="#654321" transform="rotate(-40 12 35)"/>
            <!-- 筷子握柄 -->
            <ellipse cx="35" cy="15" rx="2" ry="1.2" fill="#DEB887" transform="rotate(-40 35 15)"/>
          </g>
          
          <!-- 下筷子（固定） -->
          <g class="chopstick-bottom">
            <!-- 筷子主體 -->
            <line 
              x1="15" y1="38" 
              x2="38" y2="18" 
              stroke="url(#bottomChopstick)" 
              stroke-width="4" 
              stroke-linecap="round"
              filter="url(#shadow)"
            />
            <!-- 木紋效果 -->
            <line 
              x1="15" y1="38" 
              x2="38" y2="18" 
              stroke="url(#woodGrain)" 
              stroke-width="3" 
              stroke-linecap="round"
            />
            <!-- 筷子尖端 -->
            <ellipse cx="15" cy="38" rx="2.5" ry="1.5" fill="#8B4513" transform="rotate(-40 15 38)"/>
            <!-- 筷子握柄 -->
            <ellipse cx="38" cy="18" rx="2" ry="1.2" fill="#F4A460" transform="rotate(-40 38 18)"/>
          </g>
        </g>
        
        <!-- 美食圖標（當懸停在食物相關元素時顯示） -->
        <g class="food-icon" v-show="isFoodHovering">
          <circle cx="25" cy="10" r="4" fill="#FFD700" opacity="0.9"/>
          <text x="25" y="14" text-anchor="middle" font-size="8" fill="#FF6B35">🍜</text>
        </g>
        
        <!-- 夾取效果指示器 -->
        <g class="clamp-indicator" v-show="isClicking">
          <circle cx="13.5" cy="36.5" r="3" fill="none" stroke="#FF6B35" stroke-width="1" opacity="0.8"/>
          <circle cx="13.5" cy="36.5" r="1.5" fill="#FF6B35" opacity="0.6"/>
        </g>
      </svg>
      
      <!-- 點擊效果粒子 -->
      <div 
        v-for="particle in particles" 
        :key="particle.id"
        class="particle"
        :style="particle.style"
      >
        {{ particle.emoji }}
      </div>
      
      <!-- 軌跡效果 -->
      <div 
        v-for="trail in trails" 
        :key="trail.id"
        class="cursor-trail"
        :style="trail.style"
      ></div>
    </div>
  </div>
</template>

<script setup>
import { ref, onMounted, onUnmounted, nextTick, computed } from 'vue'
import { useCursorStore } from '@/stores/cursor'

const cursorStore = useCursorStore()
const cursorRef = ref(null)
const isClicking = ref(false)
const isHovering = ref(false)
const isFoodHovering = ref(false)
const particles = ref([])
const trails = ref([])

let mouseX = 0
let mouseY = 0
let particleId = 0
let trailId = 0
let lastTrailTime = 0

// 更新游標位置
const updateCursorPosition = (e) => {
  mouseX = e.clientX
  mouseY = e.clientY
  
  if (cursorRef.value) {
    cursorRef.value.style.left = `${mouseX}px`
    cursorRef.value.style.top = `${mouseY}px`
  }
  
  // 創建軌跡效果
  createTrail(mouseX, mouseY)
}

// 創建軌跡效果
const createTrail = (x, y) => {
  const now = Date.now()
  if (now - lastTrailTime < 50) return // 限制軌跡頻率
  
  lastTrailTime = now
  const trail = {
    id: trailId++,
    style: {
      left: `${x}px`,
      top: `${y}px`,
      transform: 'translate(-50%, -50%)'
    }
  }
  
  trails.value.push(trail)
  
  // 500ms 後移除軌跡
  setTimeout(() => {
    const index = trails.value.findIndex(t => t.id === trail.id)
    if (index > -1) {
      trails.value.splice(index, 1)
    }
  }, 500)
}

// 處理鼠標點擊
const handleMouseDown = () => {
  isClicking.value = true
  createClickParticles()
  
  // 添加震動效果（如果支持）
  try {
    if (navigator.vibrate) {
      navigator.vibrate([50, 30, 50])
    }
  } catch (error) {
    // 忽略震動錯誤
  }
}

const handleMouseUp = () => {
  isClicking.value = false
}

// 處理懸停效果
const handleMouseEnter = (e) => {
  const target = e.target
  
  // 檢查是否懸停在可點擊元素上
  if (target.tagName === 'BUTTON' || 
      target.classList.contains('clickable') ||
      target.closest('button') ||
      target.closest('a') ||
      target.closest('.el-button')) {
    isHovering.value = true
  }
  
  // 檢查是否懸停在美食相關元素上
  if (target.classList.contains('restaurant-item') ||
      target.classList.contains('food-item') ||
      target.closest('.restaurant-item') ||
      target.closest('.food-item') ||
      target.closest('.restaurant-card') ||
      target.alt?.includes('餐廳') ||
      target.alt?.includes('美食')) {
    isFoodHovering.value = true
  }
}

const handleMouseLeave = () => {
  isHovering.value = false
  isFoodHovering.value = false
}

// 創建點擊粒子效果
const createClickParticles = () => {
  const particleCount = 8
  const foodEmojis = ['🍜', '🍱', '🍣', '🥟', '🍲', '🥢', '✨', '💫']
  
  for (let i = 0; i < particleCount; i++) {
    const angle = (i * 360) / particleCount
    const distance = 20 + Math.random() * 10
    const particle = {
      id: particleId++,
      emoji: foodEmojis[Math.floor(Math.random() * foodEmojis.length)],
      style: {
        left: '50%',
        top: '50%',
        transform: `translate(-50%, -50%)`,
        '--angle': `${angle}deg`,
        '--distance': `${distance}px`,
        animationDelay: `${i * 30}ms`
      }
    }
    
    particles.value.push(particle)
    
    // 1.2秒後移除粒子
    setTimeout(() => {
      const index = particles.value.findIndex(p => p.id === particle.id)
      if (index > -1) {
        particles.value.splice(index, 1)
      }
    }, 1200)
  }
}

// 計算是否顯示筷子游標
const shouldShowCursor = computed(() => cursorStore.isChopsticksEnabled)

onMounted(() => {
  // 添加事件監聽器
  document.addEventListener('mousemove', updateCursorPosition)
  document.addEventListener('mousedown', handleMouseDown)
  document.addEventListener('mouseup', handleMouseUp)
  document.addEventListener('mouseover', handleMouseEnter)
  document.addEventListener('mouseout', handleMouseLeave)
  
  // 初始化游標位置
  nextTick(() => {
    if (cursorRef.value) {
      cursorRef.value.style.left = '0px'
      cursorRef.value.style.top = '0px'
    }
  })
})

onUnmounted(() => {
  // 移除事件監聽器
  document.removeEventListener('mousemove', updateCursorPosition)
  document.removeEventListener('mousedown', handleMouseDown)
  document.removeEventListener('mouseup', handleMouseUp)
  document.removeEventListener('mouseover', handleMouseEnter)
  document.removeEventListener('mouseout', handleMouseLeave)
  
  // 清理所有粒子和軌跡
  particles.value = []
  trails.value = []
})
</script>

<style scoped>
.chopsticks-cursor-container {
  position: fixed;
  top: 0;
  left: 0;
  width: 100vw;
  height: 100vh;
  pointer-events: none;
  z-index: 9999;
}

.chopsticks-cursor {
  position: fixed;
  width: 50px;
  height: 50px;
  pointer-events: none;
  z-index: 9999;
  transform: translate(-25px, -25px);
  transition: transform 0.15s cubic-bezier(0.25, 0.46, 0.45, 0.94);
}

.chopsticks-svg {
  width: 100%;
  height: 100%;
  filter: drop-shadow(2px 2px 4px rgba(0, 0, 0, 0.2));
  transition: all 0.3s cubic-bezier(0.25, 0.46, 0.45, 0.94);
}

/* 懸停效果 */
.chopsticks-cursor.hovering {
  transform: translate(-25px, -25px) scale(1.2) rotate(3deg);
}

.chopsticks-cursor.hovering .chopsticks-svg {
  filter: drop-shadow(3px 3px 6px rgba(0, 0, 0, 0.3));
}

.chopsticks-cursor.hovering .chopsticks-group {
  animation: chopsticks-ready 0.8s ease-in-out infinite alternate;
}

/* 美食懸停效果 */
.chopsticks-cursor.food-hovering {
  transform: translate(-25px, -25px) scale(1.3) rotate(-3deg);
}

.chopsticks-cursor.food-hovering .chopsticks-svg {
  filter: drop-shadow(4px 4px 8px rgba(255, 107, 53, 0.4));
}

.chopsticks-cursor.food-hovering .food-icon {
  animation: food-bounce 0.6s ease-in-out infinite alternate;
}

.chopsticks-cursor.food-hovering .chopsticks-group {
  animation: chopsticks-excited 0.4s ease-in-out infinite alternate;
}

/* 點擊動畫 */
.chopsticks-cursor.clicking {
  transform: translate(-25px, -25px) scale(0.9) rotate(8deg);
}

.chopsticks-cursor.clicking .chopstick-top {
  animation: chopstick-clamp 0.3s cubic-bezier(0.68, -0.55, 0.265, 1.55);
}

.chopsticks-cursor.clicking .clamp-indicator {
  animation: clamp-pulse 0.3s ease-out;
}

/* 筷子夾取動畫 - 只有上筷子動 */
@keyframes chopstick-clamp {
  0% { transform: rotate(0deg); }
  50% { transform: rotate(-12deg); }
  100% { transform: rotate(0deg); }
}

/* 夾取指示器脈衝 */
@keyframes clamp-pulse {
  0% { 
    opacity: 0;
    transform: scale(0.5);
  }
  50% { 
    opacity: 1;
    transform: scale(1.2);
  }
  100% { 
    opacity: 0;
    transform: scale(1);
  }
}

/* 筷子準備動畫 */
@keyframes chopsticks-ready {
  0% { transform: translateY(0px); }
  100% { transform: translateY(-1px); }
}

/* 筷子興奮動畫 */
@keyframes chopsticks-excited {
  0% { transform: translateY(0px) rotate(0deg); }
  100% { transform: translateY(-2px) rotate(1deg); }
}

/* 美食圖標彈跳動畫 */
@keyframes food-bounce {
  0% { transform: translateY(0px) scale(1); }
  100% { transform: translateY(-3px) scale(1.1); }
}

/* 粒子效果 */
.particle {
  position: absolute;
  width: 16px;
  height: 16px;
  pointer-events: none;
  font-size: 12px;
  display: flex;
  align-items: center;
  justify-content: center;
  animation: particle-burst 1.2s cubic-bezier(0.25, 0.46, 0.45, 0.94) forwards;
}

@keyframes particle-burst {
  0% {
    opacity: 1;
    transform: translate(-50%, -50%) rotate(var(--angle)) translateX(0px) scale(1);
  }
  50% {
    opacity: 0.8;
    transform: translate(-50%, -50%) rotate(var(--angle)) translateX(var(--distance)) scale(1.2);
  }
  100% {
    opacity: 0;
    transform: translate(-50%, -50%) rotate(var(--angle)) translateX(calc(var(--distance) * 1.5)) scale(0.5);
  }
}

/* 軌跡效果 */
.cursor-trail {
  position: fixed;
  width: 6px;
  height: 6px;
  background: radial-gradient(circle, rgba(255, 107, 53, 0.6), rgba(255, 165, 0, 0.3));
  border-radius: 50%;
  pointer-events: none;
  z-index: 9998;
  animation: trail-fade 0.5s ease-out forwards;
}

@keyframes trail-fade {
  0% {
    opacity: 0.8;
    transform: translate(-50%, -50%) scale(1);
  }
  100% {
    opacity: 0;
    transform: translate(-50%, -50%) scale(0.3);
  }
}

/* 筷子組效果 */
.chopsticks-group {
  transition: all 0.3s ease;
}

.chopstick-top {
  transform-origin: 35px 15px;
}

.chopsticks-cursor.hovering .chopstick-top line,
.chopsticks-cursor.hovering .chopstick-bottom line {
  stroke-width: 4.5;
}

.chopsticks-cursor.food-hovering .chopstick-top line,
.chopsticks-cursor.food-hovering .chopstick-bottom line {
  stroke-width: 5;
}

/* 筷子尖端高亮效果 */
.chopsticks-cursor.clicking .chopstick-top ellipse:first-of-type,
.chopsticks-cursor.clicking .chopstick-bottom ellipse:first-of-type {
  fill: #FF6B35;
  filter: drop-shadow(0 0 3px rgba(255, 107, 53, 0.8));
}

/* 響應式設計 */
@media (max-width: 768px) {
  .chopsticks-cursor-container {
    display: none;
  }
}

@media (prefers-reduced-motion: reduce) {
  .chopsticks-cursor {
    transition: none;
  }
  
  .particle {
    animation: none;
    opacity: 0;
  }
  
  .cursor-trail {
    animation: none;
    opacity: 0;
  }
}
</style>