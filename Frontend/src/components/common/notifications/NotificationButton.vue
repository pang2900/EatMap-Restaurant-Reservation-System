<template>
  <div class="notification-button-container">
    <!-- 桌面版通知按鈕 -->
    <el-button 
      type="primary"
      class="notification-btn desktop-btn"
      @click="goToNotificationCenter"
      :class="{ 'has-notifications': unreadCount > 0 }"
    >
      <el-icon class="notification-icon">
        <Bell />
      </el-icon>
      <span class="notification-text">通知</span>
      <el-badge 
        v-if="unreadCount > 0" 
        :value="unreadCount > 99 ? '99+' : unreadCount"
        class="notification-badge"
      />
    </el-button>

    <!-- 手機版通知按鈕 -->
    <el-button 
      type="primary"
      class="notification-btn mobile-btn"
      @click="goToNotificationCenter"
      :class="{ 'has-notifications': unreadCount > 0 }"
      circle
    >
      <el-badge 
        v-if="unreadCount > 0" 
        :value="unreadCount > 99 ? '99+' : unreadCount"
        class="mobile-badge"
      >
        <el-icon class="notification-icon">
          <Bell />
        </el-icon>
      </el-badge>
      <el-icon v-else class="notification-icon">
        <Bell />
      </el-icon>
    </el-button>
  </div>
</template>

<script setup>
import { ref, onMounted, onUnmounted, computed } from 'vue'
import { useRouter } from 'vue-router'
import { useAuthStore } from '@/stores/auth'
import { Bell } from '@element-plus/icons-vue'
import notificationApi from '@/api/notification'

const router = useRouter()
const authStore = useAuthStore()
const unreadCount = ref(0)

const isAuthenticated = computed(() => authStore.isAuthenticated)

let pollTimer = null

// 獲取未讀通知數量
const fetchUnreadCount = async () => {
  if (!isAuthenticated.value) return
  
  try {
    const response = await notificationApi.getUnreadCount()
    if (response.data.success) {
      unreadCount.value = response.data.data.unreadCount
    }
  } catch (error) {
    console.error('獲取未讀通知數量失敗:', error)
  }
}

// 跳轉到通知中心 - 根據用戶角色決定跳轉路徑
const goToNotificationCenter = () => {
  const userRoles = authStore.userRoles || []
  const activeRole = authStore.activeRole
  const user = authStore.user
  
  console.log('🔔 NotificationButton - 角色檢查:', {
    activeRole,
    userRoles,
    isRestaurantAdmin: authStore.isRestaurantAdmin,
    isAdmin: authStore.isAdmin,
    user: user ? { id: user.id, roles: user.roles } : null
  })
  
  // 優先檢查是否為餐廳管理員
  if (authStore.isRestaurantAdmin || 
      activeRole === 'restaurantowner' || 
      userRoles.includes('restaurantowner') ||
      userRoles.includes('RestaurantOwner')) {
    console.log('🏪 跳轉到餐廳管理員通知頁面')
    router.push('/restaurant-admin/notifications')
  } 
  // 檢查是否為系統管理員
  else if (authStore.isAdmin || 
           activeRole === 'admin' || 
           activeRole === 'systemadmin' || 
           userRoles.includes('admin') || 
           userRoles.includes('systemadmin')) {
    console.log('👨‍💼 跳轉到系統管理員通知頁面')
    router.push('/admin/notifications')
  } 
  // 預設為會員
  else {
    console.log('👤 跳轉到會員通知頁面')
    router.push('/member/notifications')
  }
}

// 開始輪詢
const startPolling = () => {
  if (isAuthenticated.value) {
    fetchUnreadCount()
    // 每30秒檢查一次未讀通知數量
    pollTimer = setInterval(() => {
      if (isAuthenticated.value) {
        fetchUnreadCount()
      }
    }, 30000)
  }
}

// 停止輪詢
const stopPolling = () => {
  if (pollTimer) {
    clearInterval(pollTimer)
    pollTimer = null
  }
}

// 監聽登入狀態變化
let unwatchAuth = null

onMounted(() => {
  if (isAuthenticated.value) {
    startPolling()
  }
  
  // 設置狀態監聽
  unwatchAuth = authStore.$subscribe(() => {
    if (isAuthenticated.value) {
      startPolling()
    } else {
      stopPolling()
      unreadCount.value = 0
    }
  })
})

onUnmounted(() => {
  stopPolling()
  if (unwatchAuth && typeof unwatchAuth === 'function') {
    unwatchAuth()
    unwatchAuth = null
  }
})
</script>

<style scoped lang="scss">
@use '@/styles/variables' as vars;

.notification-button-container {
  position: relative;
}

.notification-btn {
  background: rgba(255, 255, 255, 0.1) !important;
  border: 1px solid rgba(255, 255, 255, 0.3) !important;
  color: white !important;
  transition: vars.$transition-base;
  backdrop-filter: blur(10px);
  
  &:hover {
    background: rgba(255, 255, 255, 0.2) !important;
    border-color: rgba(255, 255, 255, 0.5) !important;
    color: white !important;
    transform: translateY(-1px);
    box-shadow: 0 4px 12px rgba(0, 0, 0, 0.2);
  }
  
  &:focus {
    background: rgba(255, 255, 255, 0.2) !important;
    border-color: rgba(255, 255, 255, 0.5) !important;
    color: white !important;
    box-shadow: 0 0 0 0.2rem rgba(255, 255, 255, 0.25);
  }
  
  &.has-notifications {
    background: rgba(vars.$primary-color, 0.3) !important;
    border-color: vars.$primary-color !important;
    animation: glow 2s infinite alternate;
    
    &:hover {
      background: rgba(vars.$primary-color, 0.4) !important;
    }
  }
}

// 桌面版通知按鈕
.desktop-btn {
  display: flex;
  align-items: center;
  gap: vars.$spacing-sm;
  padding: vars.$spacing-sm vars.$spacing-md;
  border-radius: vars.$border-radius-xl;
  font-size: vars.$font-size-sm;
  font-weight: vars.$font-weight-medium;
  white-space: nowrap;
  
  .notification-text {
    @media (max-width: 1200px) {
      display: none;
    }
  }
  
  .notification-badge {
    margin-left: vars.$spacing-xs;
  }
  
  @media (max-width: 991px) {
    display: none;
  }
}

// 手機版通知按鈕
.mobile-btn {
  display: none;
  width: 42px;
  height: 42px;
  padding: 0;
  
  &:hover {
    transform: scale(1.05);
  }
  
  &.has-notifications {
    animation: pulse 2s infinite;
  }
  
  .mobile-badge {
    :deep(.el-badge__content) {
      font-size: 10px;
      min-width: 16px;
      height: 16px;
      line-height: 16px;
    }
  }
  
  @media (max-width: 991px) {
    display: flex;
  }
}

.notification-icon {
  font-size: 16px;
}

// 動畫效果
@keyframes glow {
  0% {
    box-shadow: 0 0 5px rgba(vars.$primary-color, 0.5);
  }
  100% {
    box-shadow: 0 0 15px rgba(vars.$primary-color, 0.8);
  }
}

@keyframes pulse {
  0% {
    transform: scale(1);
  }
  50% {
    transform: scale(1.05);
  }
  100% {
    transform: scale(1);
  }
}

// Element Plus 樣式覆蓋
:deep(.el-button) {
  &.is-circle {
    border-radius: 50%;
  }
}

:deep(.el-badge) {
  .el-badge__content {
    background-color: vars.$danger-color;
    border: 2px solid white;
    font-size: 11px;
    font-weight: vars.$font-weight-bold;
  }
}
</style>