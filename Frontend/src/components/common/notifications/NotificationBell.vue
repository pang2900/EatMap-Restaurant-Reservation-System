<template>
  <div class="notification-bell">
    <el-dropdown trigger="click" @command="handleCommand">
      <span class="el-dropdown-link">
        <el-badge :value="unreadCount" :hidden="unreadCount === 0">
          <el-button link>
            <el-icon><bell /></el-icon>
          </el-button>
        </el-badge>
      </span>
      <template #dropdown>
        <el-dropdown-menu>
          <el-dropdown-item v-for="notification in notifications" :key="notification.id" :command="notification">
            <div class="notification-item">
              <p>{{ notification.message }}</p>
              <small>{{ notification.time }}</small>
            </div>
          </el-dropdown-item>
          <el-dropdown-item divided command="view-all">
            <el-button link>查看所有通知</el-button>
          </el-dropdown-item>
          <el-dropdown-item command="mark-all-read">
            <el-button link>全部標為已讀</el-button>
          </el-dropdown-item>
        </el-dropdown-menu>
      </template>
    </el-dropdown>

    <el-dialog
      v-model="dialogVisible"
      title="通知中心"
      width="50%"
    >
      <div v-for="notification in notifications" :key="notification.id">
        <p>{{ notification.message }}</p>
        <small>{{ notification.time }}</small>
        <el-divider></el-divider>
      </div>
      <template #footer>
        <span class="dialog-footer">
          <el-button link @click="dialogVisible = false">關閉</el-button>
        </span>
      </template>
    </el-dialog>
  </div>
</template>

<script setup>
import { ref, onMounted, onUnmounted } from 'vue'
import { useRouter } from 'vue-router'
import { ElMessage } from 'element-plus'
import { Bell } from '@element-plus/icons-vue'
import notificationApi from '@/api/notification'

const router = useRouter()

// 響應式數據
const unreadCount = ref(0)
const recentNotifications = ref([])
const showDropdown = ref(false)
const loading = ref(false)
const popoverRef = ref()

// 定時器
let pollTimer = null

// 獲取未讀通知數量
const fetchUnreadCount = async () => {
  try {
    const response = await notificationApi.getUnreadCount()
    if (response.data.success) {
      unreadCount.value = response.data.data.unreadCount
    }
  } catch (error) {
    console.error('獲取未讀通知數量失敗:', error)
  }
}

// 獲取最近通知
const fetchRecentNotifications = async () => {
  loading.value = true
  try {
    const response = await notificationApi.getNotifications()
    if (response.data.success) {
      // 只顯示最近5條通知
      recentNotifications.value = response.data.data.slice(0, 5)
    }
  } catch (error) {
    console.error('獲取最近通知失敗:', error)
  } finally {
    loading.value = false
  }
}

// 切換下拉選單
const toggleDropdown = () => {
  showDropdown.value = !showDropdown.value
  if (showDropdown.value) {
    fetchRecentNotifications()
  }
}

// 標記單個通知為已讀
const markAsRead = async (notificationId) => {
  try {
    const response = await notificationApi.markNotificationAsRead(notificationId)
    if (response.data.success) {
      // 更新本地數據
      const notification = recentNotifications.value.find(n => n.notificationId === notificationId)
      if (notification) {
        notification.isRead = true
        unreadCount.value = Math.max(0, unreadCount.value - 1)
      }
      ElMessage.success('已標記為已讀')
    }
  } catch (error) {
    console.error('標記已讀失敗:', error)
    ElMessage.error('標記已讀失敗')
  }
}

// 標記所有通知為已讀
const markAllAsRead = async () => {
  try {
    const response = await notificationApi.markAllNotificationsAsRead()
    if (response.data.success) {
      recentNotifications.value.forEach(n => n.isRead = true)
      unreadCount.value = 0
      ElMessage.success(response.data.message)
    }
  } catch (error) {
    console.error('標記全部已讀失敗:', error)
    ElMessage.error('標記全部已讀失敗')
  }
}

// 處理通知點擊
const handleNotificationClick = (notification) => {
  // 如果未讀，先標記為已讀
  if (!notification.isRead) {
    markAsRead(notification.notificationId)
  }
  
  // 根據通知類型跳轉到相應頁面
  if (notification.targetType === 'Reservation' && notification.targetId) {
    router.push(`/member/reservations/${notification.targetId}`)
  } else {
    // 默認跳轉到通知中心
    goToNotificationCenter()
  }
  
  showDropdown.value = false
}

// 跳轉到通知中心
const goToNotificationCenter = () => {
  router.push('/member/notifications')
  showDropdown.value = false
}

// 格式化相對時間
const formatRelativeTime = (dateString) => {
  const date = new Date(dateString)
  const now = new Date()
  const diffInSeconds = Math.floor((now - date) / 1000)
  
  if (diffInSeconds < 60) {
    return '剛剛'
  } else if (diffInSeconds < 3600) {
    return `${Math.floor(diffInSeconds / 60)}分鐘前`
  } else if (diffInSeconds < 86400) {
    return `${Math.floor(diffInSeconds / 3600)}小時前`
  } else if (diffInSeconds < 604800) {
    return `${Math.floor(diffInSeconds / 86400)}天前`
  } else {
    return date.toLocaleDateString('zh-TW')
  }
}

// 開始輪詢
const startPolling = () => {
  // 每30秒檢查一次未讀通知數量
  pollTimer = setInterval(() => {
    fetchUnreadCount()
  }, 30000)
}

// 停止輪詢
const stopPolling = () => {
  if (pollTimer) {
    clearInterval(pollTimer)
    pollTimer = null
  }
}

// 點擊外部關閉下拉選單
const handleClickOutside = (event) => {
  if (popoverRef.value && !popoverRef.value.$el.contains(event.target)) {
    showDropdown.value = false
  }
}

onMounted(() => {
  fetchUnreadCount()
  startPolling()
  document.addEventListener('click', handleClickOutside)
})

onUnmounted(() => {
  stopPolling()
  document.removeEventListener('click', handleClickOutside)
})
</script>

<style scoped>
.notification-bell {
  position: relative;
  display: inline-block;
}

.bell-button {
  padding: 8px;
  border: none;
  background: transparent;
  color: #606266;
  transition: color 0.3s;
}

.bell-button:hover {
  color: #409eff;
}

.bell-button.has-notifications {
  color: #409eff;
}

.notification-dropdown {
  max-height: 400px;
  overflow: hidden;
}

.dropdown-header {
  display: flex;
  justify-content: space-between;
  align-items: center;
  padding: 12px 16px;
  border-bottom: 1px solid #ebeef5;
}

.dropdown-header h4 {
  margin: 0;
  font-size: 16px;
  color: #303133;
}

.header-actions {
  display: flex;
  gap: 8px;
}

.dropdown-content {
  max-height: 300px;
  overflow-y: auto;
}

.loading-container {
  padding: 16px;
}

.empty-state {
  padding: 20px;
  text-align: center;
}

.notification-list {
  padding: 0;
}

.notification-item {
  display: flex;
  justify-content: space-between;
  align-items: flex-start;
  padding: 12px 16px;
  border-bottom: 1px solid #f5f5f5;
  cursor: pointer;
  transition: background-color 0.3s;
}

.notification-item:hover {
  background-color: #f8f9fa;
}

.notification-item.unread {
  background-color: #f0f9ff;
  border-left: 3px solid #409eff;
}

.notification-content {
  flex: 1;
  min-width: 0;
}

.notification-title {
  font-size: 14px;
  font-weight: 600;
  color: #303133;
  margin-bottom: 4px;
  overflow: hidden;
  text-overflow: ellipsis;
  white-space: nowrap;
}

.notification-text {
  font-size: 12px;
  color: #606266;
  line-height: 1.4;
  margin-bottom: 4px;
  overflow: hidden;
  text-overflow: ellipsis;
  display: -webkit-box;
  -webkit-line-clamp: 2;
  -webkit-box-orient: vertical;
}

.notification-time {
  font-size: 11px;
  color: #909399;
}

.notification-actions {
  margin-left: 8px;
  flex-shrink: 0;
}

/* 自定義滾動條 */
.dropdown-content::-webkit-scrollbar {
  width: 4px;
}

.dropdown-content::-webkit-scrollbar-track {
  background: #f1f1f1;
}

.dropdown-content::-webkit-scrollbar-thumb {
  background: #c1c1c1;
  border-radius: 2px;
}

.dropdown-content::-webkit-scrollbar-thumb:hover {
  background: #a8a8a8;
}
</style>

<style>
/* 全局樣式，用於自定義 popover */
.notification-popover {
  padding: 0 !important;
  border-radius: 8px !important;
  box-shadow: 0 4px 12px rgba(0, 0, 0, 0.15) !important;
}
</style>