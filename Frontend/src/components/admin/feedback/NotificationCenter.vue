<template>
  <div class="notification-center">
    <el-popover
      placement="bottom-end"
      :width="400"
      trigger="click"
      popper-class="notification-popover"
    >
      <template #reference>
        <div class="notification-trigger" @click="handleTriggerClick">
          <el-badge :value="unreadCount" :hidden="unreadCount === 0" :max="99">
            <el-button circle>
              <i class="fas fa-bell"></i>
            </el-button>
          </el-badge>
        </div>
      </template>

      <div class="notification-panel">
        <!-- 標題欄 -->
        <div class="panel-header">
          <h4>系統通知</h4>
          <div class="header-actions">
            <el-button 
              size="small" 
              type="text"
              @click="markAllAsRead"
              :disabled="unreadCount === 0"
            >
              全部已讀
            </el-button>
            <el-button 
              size="small" 
              type="text"
              @click="clearAll"
            >
              清除全部
            </el-button>
          </div>
        </div>

        <!-- 篩選標籤 -->
        <div class="filter-tabs">
          <el-radio-group v-model="activeFilter" size="small">
            <el-radio-button label="all">全部 ({{ totalCount }})</el-radio-button>
            <el-radio-button label="unread">未讀 ({{ unreadCount }})</el-radio-button>
            <el-radio-button label="system">系統</el-radio-button>
            <el-radio-button label="user">用戶</el-radio-button>
          </el-radio-group>
        </div>

        <!-- 通知列表 -->
        <div class="notifications-list">
          <div v-if="filteredNotifications.length === 0" class="empty-state">
            <i class="fas fa-bell-slash"></i>
            <p>暫無通知</p>
          </div>

          <div
            v-for="notification in filteredNotifications"
            :key="notification.id"
            class="notification-item"
            :class="{
              'unread': !notification.read,
              [`type-${notification.type}`]: true
            }"
            @click="handleNotificationClick(notification)"
          >
            <div class="notification-icon">
              <i :class="getNotificationIcon(notification.type)"></i>
            </div>

            <div class="notification-content">
              <div class="notification-title">{{ notification.title }}</div>
              <div class="notification-message">{{ notification.message }}</div>
              <div class="notification-meta">
                <span class="notification-time">{{ formatTime(notification.timestamp) }}</span>
                <span v-if="notification.category" class="notification-category">
                  {{ notification.category }}
                </span>
              </div>
            </div>

            <div class="notification-actions">
              <el-button
                v-if="!notification.read"
                size="mini"
                type="text"
                @click.stop="markAsRead(notification.id)"
              >
                <i class="fas fa-check"></i>
              </el-button>
              <el-button
                size="mini"
                type="text"
                @click.stop="removeNotification(notification.id)"
              >
                <i class="fas fa-times"></i>
              </el-button>
            </div>
          </div>
        </div>

        <!-- 載入更多 -->
        <div class="panel-footer" v-if="hasMore">
          <el-button 
            size="small" 
            type="text"
            @click="loadMore"
            :loading="loadingMore"
          >
            載入更多
          </el-button>
        </div>
      </div>
    </el-popover>

    <!-- 浮動通知 -->
    <div class="floating-notifications">
      <transition-group name="notification-slide" tag="div">
        <div
          v-for="notification in floatingNotifications"
          :key="notification.id"
          class="floating-notification"
          :class="`type-${notification.type}`"
        >
          <div class="floating-icon">
            <i :class="getNotificationIcon(notification.type)"></i>
          </div>
          <div class="floating-content">
            <div class="floating-title">{{ notification.title }}</div>
            <div class="floating-message">{{ notification.message }}</div>
          </div>
          <div class="floating-actions">
            <el-button
              size="mini"
              type="text"
              @click="dismissFloating(notification.id)"
            >
              <i class="fas fa-times"></i>
            </el-button>
          </div>
        </div>
      </transition-group>
    </div>
  </div>
</template>

<script setup>
import { ref, computed, onMounted, onUnmounted } from 'vue'
import { useFeedback } from '@/composables/useFeedback'

const feedback = useFeedback()

// 響應式數據
const activeFilter = ref('all')
const loadingMore = ref(false)
const hasMore = ref(false)
const floatingNotifications = ref([])
const displayLimit = ref(20)

// 計算屬性
const notifications = computed(() => feedback.notifications)
const unreadCount = computed(() => feedback.unreadNotifications.length)
const totalCount = computed(() => notifications.value.length)

const filteredNotifications = computed(() => {
  let filtered = notifications.value

  switch (activeFilter.value) {
    case 'unread':
      filtered = filtered.filter(n => !n.read)
      break
    case 'system':
      filtered = filtered.filter(n => n.category === 'system')
      break
    case 'user':
      filtered = filtered.filter(n => n.category === 'user')
      break
  }

  return filtered.slice(0, displayLimit.value)
})

// 方法
const handleTriggerClick = () => {
  feedback.trackClick('notification_center_open')
}

const handleNotificationClick = (notification) => {
  if (!notification.read) {
    markAsRead(notification.id)
  }

  // 如果通知有關聯的動作，執行它
  if (notification.action) {
    executeNotificationAction(notification.action)
  }

  feedback.trackClick('notification_item_click', {
    notificationId: notification.id,
    type: notification.type
  })
}

const markAsRead = (notificationId) => {
  feedback.markNotificationRead(notificationId)
  feedback.trackClick('notification_mark_read', { notificationId })
}

const markAllAsRead = () => {
  feedback.notifications.forEach(notification => {
    if (!notification.read) {
      feedback.markNotificationRead(notification.id)
    }
  })
  feedback.trackClick('notification_mark_all_read')
  feedback.showSuccess('所有通知已標記為已讀')
}

const removeNotification = (notificationId) => {
  const index = feedback.notifications.findIndex(n => n.id === notificationId)
  if (index > -1) {
    feedback.notifications.splice(index, 1)
  }
  feedback.trackClick('notification_remove', { notificationId })
}

const clearAll = () => {
  feedback.clearAllNotifications()
  feedback.trackClick('notification_clear_all')
  feedback.showSuccess('所有通知已清除')
}

const loadMore = () => {
  loadingMore.value = true
  
  setTimeout(() => {
    displayLimit.value += 20
    loadingMore.value = false
    hasMore.value = displayLimit.value < notifications.value.length
  }, 500)

  feedback.trackClick('notification_load_more')
}

const dismissFloating = (notificationId) => {
  const index = floatingNotifications.value.findIndex(n => n.id === notificationId)
  if (index > -1) {
    floatingNotifications.value.splice(index, 1)
  }
  feedback.trackClick('floating_notification_dismiss', { notificationId })
}

const getNotificationIcon = (type) => {
  const iconMap = {
    'success': 'fas fa-check-circle',
    'error': 'fas fa-exclamation-circle',
    'warning': 'fas fa-exclamation-triangle',
    'info': 'fas fa-info-circle',
    'system': 'fas fa-cog',
    'user': 'fas fa-user',
    'security': 'fas fa-shield-alt',
    'update': 'fas fa-sync-alt'
  }
  return iconMap[type] || 'fas fa-bell'
}

const formatTime = (timestamp) => {
  const now = new Date()
  const time = new Date(timestamp)
  const diff = now - time

  if (diff < 60000) { // 1分鐘內
    return '剛剛'
  } else if (diff < 3600000) { // 1小時內
    return `${Math.floor(diff / 60000)}分鐘前`
  } else if (diff < 86400000) { // 24小時內
    return `${Math.floor(diff / 3600000)}小時前`
  } else if (diff < 604800000) { // 7天內
    return `${Math.floor(diff / 86400000)}天前`
  } else {
    return time.toLocaleDateString('zh-TW')
  }
}

const executeNotificationAction = (action) => {
  switch (action.type) {
    case 'navigate':
      // 導航到指定頁面
      if (action.route) {
        this.$router.push(action.route)
      }
      break
    case 'refresh':
      // 刷新頁面
      window.location.reload()
      break
    case 'api_call':
      // 執行 API 調用
      if (action.endpoint) {
        // 這裡可以調用相應的 API
        console.log('執行 API 調用:', action.endpoint)
      }
      break
  }
}

const showFloatingNotification = (notification) => {
  // 添加到浮動通知列表
  floatingNotifications.value.unshift({
    ...notification,
    id: notification.id + '_floating'
  })

  // 自動移除浮動通知
  setTimeout(() => {
    dismissFloating(notification.id + '_floating')
  }, notification.duration || 5000)
}

// 監聽新通知
const watchNotifications = () => {
  let lastCount = notifications.value.length

  setInterval(() => {
    const currentCount = notifications.value.length
    if (currentCount > lastCount) {
      // 有新通知
      const newNotifications = notifications.value.slice(0, currentCount - lastCount)
      newNotifications.forEach(notification => {
        if (notification.showFloating !== false) {
          showFloatingNotification(notification)
        }
      })
    }
    lastCount = currentCount
  }, 1000)
}

// 生命週期
onMounted(() => {
  feedback.trackPageLoad('NotificationCenter')
  watchNotifications()
  
  // 檢查是否有更多通知
  hasMore.value = displayLimit.value < notifications.value.length
})

onUnmounted(() => {
  // 清理浮動通知
  floatingNotifications.value = []
})

// 暴露方法給父組件
defineExpose({
  showNotification: feedback.showNotification,
  markAsRead,
  clearAll
})
</script>

<style scoped lang="scss">
.notification-center {
  position: relative;
}

.notification-trigger {
  cursor: pointer;

  .el-button {
    border: none;
    background: transparent;
    color: #606266;

    &:hover {
      background: #f5f7fa;
    }
  }
}

.notification-panel {
  max-height: 600px;
  display: flex;
  flex-direction: column;
}

.panel-header {
  display: flex;
  justify-content: space-between;
  align-items: center;
  padding: 16px 16px 12px;
  border-bottom: 1px solid #e9ecef;

  h4 {
    margin: 0;
    font-size: 16px;
    color: #2c3e50;
  }

  .header-actions {
    display: flex;
    gap: 8px;
  }
}

.filter-tabs {
  padding: 12px 16px;
  border-bottom: 1px solid #e9ecef;

  :deep(.el-radio-group) {
    width: 100%;

    .el-radio-button {
      flex: 1;

      .el-radio-button__inner {
        width: 100%;
        font-size: 12px;
        padding: 6px 8px;
      }
    }
  }
}

.notifications-list {
  flex: 1;
  overflow-y: auto;
  max-height: 400px;
}

.empty-state {
  text-align: center;
  padding: 40px 20px;
  color: #909399;

  i {
    font-size: 48px;
    margin-bottom: 16px;
    opacity: 0.5;
  }

  p {
    margin: 0;
    font-size: 14px;
  }
}

.notification-item {
  display: flex;
  align-items: flex-start;
  gap: 12px;
  padding: 12px 16px;
  border-bottom: 1px solid #f0f0f0;
  cursor: pointer;
  transition: all 0.2s;

  &:hover {
    background: #f8f9fa;
  }

  &.unread {
    background: #e3f2fd;
    border-left: 3px solid #409EFF;

    .notification-title {
      font-weight: 600;
    }
  }

  &.type-success {
    .notification-icon {
      color: #67C23A;
    }
  }

  &.type-error {
    .notification-icon {
      color: #F56C6C;
    }
  }

  &.type-warning {
    .notification-icon {
      color: #E6A23C;
    }
  }

  &.type-info {
    .notification-icon {
      color: #409EFF;
    }
  }

  .notification-icon {
    width: 32px;
    height: 32px;
    display: flex;
    align-items: center;
    justify-content: center;
    border-radius: 50%;
    background: #f8f9fa;
    font-size: 14px;
    flex-shrink: 0;
  }

  .notification-content {
    flex: 1;
    min-width: 0;

    .notification-title {
      font-size: 14px;
      color: #2c3e50;
      margin-bottom: 4px;
      line-height: 1.4;
    }

    .notification-message {
      font-size: 13px;
      color: #606266;
      line-height: 1.4;
      margin-bottom: 6px;
      display: -webkit-box;
      -webkit-line-clamp: 2;
      -webkit-box-orient: vertical;
      overflow: hidden;
    }

    .notification-meta {
      display: flex;
      align-items: center;
      gap: 8px;
      font-size: 12px;

      .notification-time {
        color: #909399;
      }

      .notification-category {
        background: #e9ecef;
        color: #495057;
        padding: 2px 6px;
        border-radius: 10px;
        font-size: 11px;
      }
    }
  }

  .notification-actions {
    display: flex;
    flex-direction: column;
    gap: 4px;
    opacity: 0;
    transition: opacity 0.2s;

    .el-button {
      padding: 4px;
      min-height: auto;
    }
  }

  &:hover .notification-actions {
    opacity: 1;
  }
}

.panel-footer {
  padding: 12px 16px;
  text-align: center;
  border-top: 1px solid #e9ecef;
}

/* 浮動通知樣式 */
.floating-notifications {
  position: fixed;
  top: 80px;
  right: 20px;
  z-index: 2000;
  pointer-events: none;
}

.floating-notification {
  display: flex;
  align-items: flex-start;
  gap: 12px;
  background: white;
  border-radius: 8px;
  padding: 16px;
  margin-bottom: 12px;
  box-shadow: 0 4px 12px rgba(0, 0, 0, 0.15);
  max-width: 350px;
  pointer-events: auto;
  border-left: 4px solid #409EFF;

  &.type-success {
    border-left-color: #67C23A;
  }

  &.type-error {
    border-left-color: #F56C6C;
  }

  &.type-warning {
    border-left-color: #E6A23C;
  }

  .floating-icon {
    width: 24px;
    height: 24px;
    display: flex;
    align-items: center;
    justify-content: center;
    border-radius: 50%;
    background: #f8f9fa;
    font-size: 12px;
    flex-shrink: 0;
  }

  .floating-content {
    flex: 1;

    .floating-title {
      font-size: 14px;
      font-weight: 600;
      color: #2c3e50;
      margin-bottom: 4px;
    }

    .floating-message {
      font-size: 13px;
      color: #606266;
      line-height: 1.4;
    }
  }

  .floating-actions {
    .el-button {
      padding: 4px;
      min-height: auto;
    }
  }
}

/* 動畫 */
.notification-slide-enter-active,
.notification-slide-leave-active {
  transition: all 0.3s ease;
}

.notification-slide-enter-from {
  opacity: 0;
  transform: translateX(100%);
}

.notification-slide-leave-to {
  opacity: 0;
  transform: translateX(100%);
}

/* 全局樣式覆蓋 */
:global(.notification-popover) {
  padding: 0 !important;
  
  .el-popover__arrow {
    display: none;
  }
}
</style>