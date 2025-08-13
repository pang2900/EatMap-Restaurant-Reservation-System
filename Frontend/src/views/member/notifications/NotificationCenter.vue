<template>
  <div class="notification-center">
    <div class="page-header">
      <h2>通知中心</h2>
      <p class="text-muted">查看和管理您的所有通知</p>
    </div>

    <div class="notification-controls">
      <div class="row align-items-center">
        <div class="col-md-6">
          <div class="filter-tabs">
            <button
              v-for="tab in filterTabs"
              :key="tab.key"
              class="btn"
              :class="activeFilter === tab.key ? 'btn-primary' : 'btn-outline-primary'"
              @click="setActiveFilter(tab.key)"
            >
              {{ tab.label }}
              <span v-if="tab.count > 0" class="badge bg-secondary ms-2">{{ tab.count }}</span>
            </button>
          </div>
        </div>
        <div class="col-md-6 text-end">
          <div class="action-buttons">
            <button
              class="btn btn-outline-success me-2"
              :disabled="selectedNotifications.length === 0"
              @click="markSelectedAsRead"
            >
              <i class="fas fa-check me-1"></i>
              標記已讀 ({{ selectedNotifications.length }})
            </button>
            <button
              class="btn btn-outline-danger me-2"
              :disabled="selectedNotifications.length === 0"
              @click="deleteSelected"
            >
              <i class="fas fa-trash me-1"></i>
              刪除選中
            </button>
            <button class="btn btn-success" @click="markAllAsRead">
              <i class="fas fa-check-double me-1"></i>
              全部已讀
            </button>
          </div>
        </div>
      </div>
    </div>

    <div class="notifications-list">
      <div v-if="loading" class="text-center py-4">
        <div class="spinner-border" role="status">
          <span class="visually-hidden">載入中...</span>
        </div>
      </div>

      <div v-else-if="filteredNotifications.length === 0" class="empty-state">
        <div class="text-center py-5">
          <i class="fas fa-bell-slash fa-3x text-muted mb-3"></i>
          <h4>沒有通知</h4>
          <p class="text-muted">{{ getEmptyStateMessage() }}</p>
        </div>
      </div>

      <div v-else class="notification-items">
        <div class="select-all-container">
          <div class="form-check">
            <input
              class="form-check-input"
              type="checkbox"
              id="selectAll"
              :checked="isAllSelected"
              :indeterminate="isPartiallySelected"
              @change="toggleSelectAll"
            />
            <label class="form-check-label" for="selectAll">
              全選
            </label>
          </div>
        </div>

        <div
          v-for="notification in paginatedNotifications"
          :key="notification.id"
          class="notification-item"
          :class="{
            'unread': !notification.isRead,
            'selected': selectedNotifications.includes(notification.id)
          }"
        >
          <div class="notification-content">
            <div class="notification-checkbox">
              <input
                class="form-check-input"
                type="checkbox"
                :id="`notification-${notification.id}`"
                :value="notification.id"
                v-model="selectedNotifications"
              />
            </div>

            <div class="notification-icon">
              <i :class="getNotificationIcon(notification.type)" :style="{ color: getNotificationColor(notification.type) }"></i>
            </div>

            <div class="notification-body" @click="viewNotification(notification)">
              <div class="notification-header">
                <h6 class="notification-title">{{ notification.title }}</h6>
                <span class="notification-time">{{ formatTime(notification.createdAt) }}</span>
              </div>
              <p class="notification-message">{{ notification.content || notification.message }}</p>
              <div v-if="notification.actionUrl" class="notification-action">
                <button class="btn btn-sm btn-outline-primary" @click.stop="handleNotificationAction(notification)">
                  {{ notification.actionText || '查看詳情' }}
                </button>
              </div>
            </div>

            <div class="notification-actions">
              <button
                class="btn btn-sm btn-outline-success"
                v-if="!notification.isRead"
                @click="markAsRead(notification.id)"
                title="標記已讀"
              >
                <i class="fas fa-check"></i>
              </button>
              <button
                class="btn btn-sm btn-outline-danger"
                @click="deleteNotification(notification.id)"
                title="刪除"
              >
                <i class="fas fa-trash"></i>
              </button>
            </div>
          </div>
        </div>
      </div>

      <!-- 分頁 -->
      <div v-if="totalPages > 1" class="pagination-section">
        <nav>
          <ul class="pagination justify-content-center">
            <li class="page-item" :class="{ disabled: currentPage === 1 }">
              <button class="page-link" @click="changePage(currentPage - 1)">上一頁</button>
            </li>
            <li
              v-for="page in visiblePages"
              :key="page"
              class="page-item"
              :class="{ active: page === currentPage }"
            >
              <button class="page-link" @click="changePage(page)">{{ page }}</button>
            </li>
            <li class="page-item" :class="{ disabled: currentPage === totalPages }">
              <button class="page-link" @click="changePage(currentPage + 1)">下一頁</button>
            </li>
          </ul>
        </nav>
      </div>
    </div>
  </div>
</template>

<script setup>
import { ref, computed, onMounted } from 'vue'
import { useRouter } from 'vue-router'

const router = useRouter()

const loading = ref(false)
const notifications = ref([])
const activeFilter = ref('all')
const selectedNotifications = ref([])
const currentPage = ref(1)
const itemsPerPage = 10

const filterTabs = computed(() => [
  {
    key: 'all',
    label: '全部',
    count: notifications.value.length
  },
  {
    key: 'unread',
    label: '未讀',
    count: notifications.value.filter(n => !n.isRead).length
  },
  {
    key: 'reservation',
    label: '預約相關',
    count: notifications.value.filter(n => n.type === 'reservation' || n.notificationType === 'Reservation').length
  },
  {
    key: 'payment',
    label: '付款相關',
    count: notifications.value.filter(n => n.type === 'payment' || n.notificationType === 'Payment').length
  },
  {
    key: 'promotion',
    label: '優惠活動',
    count: notifications.value.filter(n => n.type === 'promotion' || n.notificationType === 'Promotion').length
  },
  {
    key: 'system',
    label: '系統通知',
    count: notifications.value.filter(n => n.type === 'system' || ['System', 'Member', 'Restaurant'].includes(n.notificationType)).length
  }
])

const filteredNotifications = computed(() => {
  let filtered = [...notifications.value]
  
  switch (activeFilter.value) {
    case 'unread':
      filtered = filtered.filter(n => !n.isRead)
      break
    case 'reservation':
      filtered = filtered.filter(n => n.type === 'reservation' || n.notificationType === 'Reservation')
      break
    case 'payment':
      filtered = filtered.filter(n => n.type === 'payment' || n.notificationType === 'Payment')
      break
    case 'promotion':
      filtered = filtered.filter(n => n.type === 'promotion' || n.notificationType === 'Promotion')
      break
    case 'system':
      filtered = filtered.filter(n => n.type === 'system' || ['System', 'Member', 'Restaurant'].includes(n.notificationType))
      break
    default:
      // 'all' - 不需要篩選
      break
  }
  
  return filtered.sort((a, b) => new Date(b.createdAt) - new Date(a.createdAt))
})

const paginatedNotifications = computed(() => {
  const start = (currentPage.value - 1) * itemsPerPage
  return filteredNotifications.value.slice(start, start + itemsPerPage)
})

const totalPages = computed(() => {
  return Math.ceil(filteredNotifications.value.length / itemsPerPage)
})

const visiblePages = computed(() => {
  const pages = []
  const start = Math.max(1, currentPage.value - 2)
  const end = Math.min(totalPages.value, start + 4)
  
  for (let i = start; i <= end; i++) {
    pages.push(i)
  }
  
  return pages
})

const isAllSelected = computed(() => {
  return paginatedNotifications.value.length > 0 && 
         paginatedNotifications.value.every(n => selectedNotifications.value.includes(n.id))
})

const isPartiallySelected = computed(() => {
  return selectedNotifications.value.length > 0 && !isAllSelected.value
})

onMounted(() => {
  loadNotifications()
})

const loadNotifications = async () => {
  loading.value = true
  try {
    // 實際 API 調用
    const response = await fetch('/api/Notification', {
      method: 'GET',
      headers: {
        'Authorization': `Bearer ${localStorage.getItem('token')}`,
        'Content-Type': 'application/json'
      }
    })
    
    if (response.ok) {
      const data = await response.json()
      if (data.success) {
        // 處理資料庫欄位對應
        const processedNotifications = (data.data || []).map(notification => ({
          id: notification.notificationID || notification.id,
          notificationType: notification.notificationType,
          type: mapNotificationType(notification.notificationType),
          title: notification.title,
          content: notification.content,
          message: notification.content, // 兼容舊版本
          isRead: notification.isRead,
          createdAt: notification.createdDate || notification.createdAt,
          createdDate: notification.createdDate,
          priority: notification.priority,
          targetType: notification.targetType,
          targetID: notification.targetID,
          actionUrl: generateActionUrl(notification),
          actionText: generateActionText(notification.notificationType)
        }))
        notifications.value = processedNotifications
      } else {
        console.warn('API 返回失敗:', data.message)
        // 使用模擬資料作為後備
        loadMockData()
      }
    } else {
      console.warn('API 請求失敗，使用模擬資料')
      loadMockData()
    }
  } catch (error) {
    console.error('載入通知失敗:', error)
    // 使用模擬資料作為後備
    loadMockData()
  } finally {
    loading.value = false
  }
}

const loadMockData = () => {
  // 模擬資料作為後備，使用與資料庫一致的欄位名稱
  notifications.value = [
    {
      id: 1,
      notificationType: 'Reservation',
      type: 'reservation', // 前端使用的類型
      title: '預約確認',
      content: '您在美味餐廳的預約已確認，預約時間：2024-02-15 19:00。請準時到達，如需取消請提前2小時通知。',
      isRead: false,
      createdDate: '2024-01-20T10:30:00',
      createdAt: '2024-01-20T10:30:00', // 兼容前端
      actionUrl: '/member/reservations/1',
      actionText: '查看預約',
      priority: 1
    },
    {
      id: 2,
      notificationType: 'System',
      type: 'system',
      title: '會員等級提升',
      content: '恭喜！您的會員等級已提升至銀卡會員。現在您可以享受更多專屬優惠和服務，包括優先訂位、生日優惠等特權。',
      isRead: true,
      createdDate: '2024-01-19T15:20:00',
      createdAt: '2024-01-19T15:20:00',
      actionUrl: '/member/profile',
      actionText: '查看會員資料',
      priority: 3
    },
    {
      id: 3,
      notificationType: 'Promotion',
      type: 'promotion',
      title: '限時優惠活動',
      content: '🎉 週末特惠來了！精選餐廳享 8 折優惠，包含義式料理、日式料理、中式料理等多種選擇。活動期間至本週日 23:59 截止，數量有限，先到先得！',
      isRead: false,
      createdDate: '2024-01-18T09:00:00',
      createdAt: '2024-01-18T09:00:00',
      actionUrl: '/restaurants',
      actionText: '立即查看',
      priority: 2
    },
    {
      id: 4,
      notificationType: 'Payment',
      type: 'payment',
      title: '付款提醒',
      content: '您有一筆預約訂單尚未完成付款。訂單編號：ORD20240120001，金額：NT$ 1,200，請於 24 小時內完成付款，逾期將自動取消預約。',
      isRead: false,
      createdDate: '2024-01-17T14:30:00',
      createdAt: '2024-01-17T14:30:00',
      actionUrl: '/member/orders/payment',
      actionText: '立即付款',
      priority: 1
    },
    {
      id: 5,
      notificationType: 'Review',
      type: 'review',
      title: '評價邀請',
      content: '感謝您在「台北101美食廣場」的用餐！您的用餐體驗如何呢？歡迎留下您寶貴的評價和建議，幫助其他用戶做出更好的選擇。',
      isRead: true,
      createdDate: '2024-01-16T20:15:00',
      createdAt: '2024-01-16T20:15:00',
      actionUrl: '/member/reviews/create',
      actionText: '立即評價',
      priority: 4
    }
  ]
}

const setActiveFilter = (filter) => {
  activeFilter.value = filter
  currentPage.value = 1
  selectedNotifications.value = []
}

const toggleSelectAll = () => {
  if (isAllSelected.value) {
    selectedNotifications.value = selectedNotifications.value.filter(
      id => !paginatedNotifications.value.some(n => n.id === id)
    )
  } else {
    const currentPageIds = paginatedNotifications.value.map(n => n.id)
    selectedNotifications.value = [...new Set([...selectedNotifications.value, ...currentPageIds])]
  }
}

const markAsRead = async (notificationId) => {
  try {
    // 實際 API 調用
    const response = await fetch(`/api/Notification/${notificationId}/read`, {
      method: 'PUT',
      headers: {
        'Authorization': `Bearer ${localStorage.getItem('token')}`,
        'Content-Type': 'application/json'
      }
    })
    
    if (response.ok) {
      const data = await response.json()
      if (data.success) {
        const notification = notifications.value.find(n => n.id === notificationId)
        if (notification) {
          notification.isRead = true
        }
      }
    } else {
      // 即使 API 失敗，也更新本地狀態
      const notification = notifications.value.find(n => n.id === notificationId)
      if (notification) {
        notification.isRead = true
      }
    }
  } catch (error) {
    console.error('標記已讀失敗:', error)
    // 即使 API 失敗，也更新本地狀態
    const notification = notifications.value.find(n => n.id === notificationId)
    if (notification) {
      notification.isRead = true
    }
  }
}

const markSelectedAsRead = async () => {
  if (selectedNotifications.value.length === 0) return
  
  try {
    // TODO: 實作批量標記已讀 API
    console.log('批量標記已讀:', selectedNotifications.value)
    
    selectedNotifications.value.forEach(id => {
      const notification = notifications.value.find(n => n.id === id)
      if (notification) {
        notification.isRead = true
      }
    })
    
    selectedNotifications.value = []
  } catch (error) {
    console.error('批量標記已讀失敗:', error)
  }
}

const markAllAsRead = async () => {
  try {
    // TODO: 實作全部標記已讀 API
    console.log('全部標記已讀')
    
    notifications.value.forEach(notification => {
      notification.isRead = true
    })
    
    selectedNotifications.value = []
  } catch (error) {
    console.error('全部標記已讀失敗:', error)
  }
}

const deleteNotification = async (notificationId) => {
  if (!confirm('確定要刪除這個通知嗎？')) return
  
  try {
    // TODO: 實作刪除通知 API
    console.log('刪除通知:', notificationId)
    
    const index = notifications.value.findIndex(n => n.id === notificationId)
    if (index > -1) {
      notifications.value.splice(index, 1)
    }
    
    selectedNotifications.value = selectedNotifications.value.filter(id => id !== notificationId)
  } catch (error) {
    console.error('刪除通知失敗:', error)
  }
}

const deleteSelected = async () => {
  if (selectedNotifications.value.length === 0) return
  
  if (!confirm(`確定要刪除選中的 ${selectedNotifications.value.length} 個通知嗎？`)) return
  
  try {
    // TODO: 實作批量刪除 API
    console.log('批量刪除:', selectedNotifications.value)
    
    notifications.value = notifications.value.filter(
      n => !selectedNotifications.value.includes(n.id)
    )
    
    selectedNotifications.value = []
  } catch (error) {
    console.error('批量刪除失敗:', error)
  }
}

const viewNotification = (notification) => {
  // 標記為已讀
  if (!notification.isRead) {
    markAsRead(notification.id)
  }
  
  // 如果有動作連結，導向該頁面
  if (notification.actionUrl) {
    handleNotificationAction(notification)
  }
}

const handleNotificationAction = (notification) => {
  if (notification.actionUrl) {
    router.push(notification.actionUrl)
  }
}

const getNotificationIcon = (type) => {
  const icons = {
    'reservation': 'fas fa-calendar-check',
    'system': 'fas fa-cog',
    'promotion': 'fas fa-tag',
    'payment': 'fas fa-credit-card',
    'review': 'fas fa-star',
    'member': 'fas fa-user',
    'restaurant': 'fas fa-utensils'
  }
  return icons[type] || 'fas fa-bell'
}

const getNotificationColor = (type) => {
  const colors = {
    'reservation': '#28a745',    // 綠色 - 預約
    'system': '#6c757d',         // 灰色 - 系統
    'promotion': '#fd7e14',      // 橙色 - 優惠
    'payment': '#dc3545',        // 紅色 - 付款（重要）
    'review': '#ffc107',         // 黃色 - 評價
    'member': '#17a2b8',         // 青色 - 會員
    'restaurant': '#6f42c1'      // 紫色 - 餐廳
  }
  return colors[type] || '#6c757d'
}

const formatTime = (dateTime) => {
  const date = new Date(dateTime)
  const now = new Date()
  const diffInHours = (now - date) / (1000 * 60 * 60)
  
  if (diffInHours < 1) {
    return '剛剛'
  } else if (diffInHours < 24) {
    return `${Math.floor(diffInHours)} 小時前`
  } else if (diffInHours < 48) {
    return '昨天'
  } else {
    return date.toLocaleDateString('zh-TW')
  }
}

const getEmptyStateMessage = () => {
  switch (activeFilter.value) {
    case 'unread':
      return '沒有未讀通知'
    case 'reservation':
      return '沒有預約相關通知'
    case 'payment':
      return '沒有付款相關通知'
    case 'promotion':
      return '沒有優惠活動通知'
    case 'system':
      return '沒有系統通知'
    default:
      return '您還沒有任何通知'
  }
}

const changePage = (page) => {
  if (page >= 1 && page <= totalPages.value) {
    currentPage.value = page
    selectedNotifications.value = []
  }
}

// 輔助函數：將資料庫的通知類型對應到前端類型
const mapNotificationType = (dbType) => {
  const typeMap = {
    'Reservation': 'reservation',
    'System': 'system',
    'Promotion': 'promotion',
    'Payment': 'payment',
    'Review': 'review',
    'Member': 'system',
    'Restaurant': 'system'
  }
  return typeMap[dbType] || 'system'
}

// 輔助函數：根據通知類型和目標生成動作連結
const generateActionUrl = (notification) => {
  const { notificationType, targetType, targetID } = notification
  
  switch (notificationType) {
    case 'Reservation':
      return targetID ? `/member/reservations/${targetID}` : '/member/reservations'
    case 'Payment':
      return targetID ? `/member/orders/${targetID}/payment` : '/member/orders'
    case 'Review':
      return targetID ? `/member/reviews/create?target=${targetID}` : '/member/reviews'
    case 'Promotion':
      return '/restaurants'
    case 'System':
    case 'Member':
      return '/member/dashboard'
    default:
      return null
  }
}

// 輔助函數：根據通知類型生成動作按鈕文字
const generateActionText = (notificationType) => {
  const textMap = {
    'Reservation': '查看預約',
    'Payment': '立即付款',
    'Review': '立即評價',
    'Promotion': '查看優惠',
    'System': '查看詳情',
    'Member': '查看詳情',
    'Restaurant': '查看詳情'
  }
  return textMap[notificationType] || '查看詳情'
}
</script>

<style scoped>
.notification-center {
  padding: 20px;
}

.page-header {
  margin-bottom: 30px;
}

.notification-controls {
  margin-bottom: 30px;
}

.filter-tabs {
  display: flex;
  gap: 10px;
  flex-wrap: wrap;
}

.filter-tabs .btn {
  border-radius: 20px;
  position: relative;
}

.action-buttons {
  display: flex;
  gap: 10px;
  flex-wrap: wrap;
}

.select-all-container {
  padding: 15px 20px;
  background-color: #f8f9fa;
  border-bottom: 1px solid #dee2e6;
}

.notification-item {
  border-bottom: 1px solid #eee;
  transition: all 0.2s;
}

.notification-item:hover {
  background-color: #f8f9fa;
}

.notification-item.unread {
  background-color: #f0f8ff;
  border-left: 4px solid #007bff;
}

.notification-item.selected {
  background-color: #e3f2fd;
}

.notification-content {
  display: flex;
  align-items: flex-start;
  padding: 20px;
  gap: 15px;
}

.notification-checkbox {
  flex-shrink: 0;
  margin-top: 5px;
}

.notification-icon {
  flex-shrink: 0;
  width: 40px;
  height: 40px;
  display: flex;
  align-items: center;
  justify-content: center;
  background-color: #f8f9fa;
  border-radius: 50%;
  font-size: 1.2rem;
}

.notification-body {
  flex: 1;
  cursor: pointer;
}

.notification-header {
  display: flex;
  justify-content: space-between;
  align-items: flex-start;
  margin-bottom: 8px;
}

.notification-title {
  margin: 0;
  font-weight: 600;
  color: #333;
}

.notification-time {
  font-size: 0.85rem;
  color: #666;
  white-space: nowrap;
}

.notification-message {
  margin: 0 0 10px 0;
  color: #666;
  line-height: 1.4;
}

.notification-action {
  margin-top: 10px;
}

.notification-actions {
  flex-shrink: 0;
  display: flex;
  gap: 5px;
  align-items: flex-start;
}

.empty-state {
  background: white;
  border-radius: 8px;
  box-shadow: 0 2px 4px rgba(0,0,0,0.1);
}

.pagination-section {
  margin-top: 30px;
}

.page-link {
  border: none;
  color: #007bff;
}

.page-item.active .page-link {
  background-color: #007bff;
  border-color: #007bff;
}

@media (max-width: 768px) {
  .notification-controls .row {
    flex-direction: column;
    gap: 15px;
  }
  
  .notification-controls .text-end {
    text-align: start !important;
  }
  
  .action-buttons {
    justify-content: flex-start;
  }
  
  .notification-content {
    padding: 15px;
    gap: 10px;
  }
  
  .notification-header {
    flex-direction: column;
    gap: 5px;
  }
  
  .notification-actions {
    flex-direction: column;
  }
}
</style>