<template>
  <div class="notification-container">
    <el-card class="notification-card">
      <template #header>
        <div class="card-header">
          <h2>通知中心</h2>
          <div class="header-actions">
            <el-badge :value="unreadCount" :hidden="unreadCount === 0" class="unread-badge">
              <el-button type="primary" size="small" @click="markAllAsRead" :disabled="unreadCount === 0">
                全部標記為已讀
              </el-button>
            </el-badge>
            <el-button type="info" size="small" @click="refreshNotifications" :loading="loading">
              <el-icon><Refresh /></el-icon>
              重新整理
            </el-button>
          </div>
        </div>
      </template>

      <!-- 類型篩選 -->
      <div class="filter-container">
        <el-radio-group v-model="selectedType" size="small" @change="filterNotifications">
          <el-radio-button value="all">全部類型</el-radio-button>
          <el-radio-button value="Reservation">預約通知</el-radio-button>
          <el-radio-button value="System">系統通知</el-radio-button>
          <!-- <el-radio-button value="Points">積分通知</el-radio-button> -->
        </el-radio-group>
      </div>

      <el-tabs v-model="activeTab" class="notification-tabs" @tab-change="handleTabChange">
        <el-tab-pane label="所有通知" name="all">
          <div v-if="loading" class="loading-container">
            <el-skeleton :rows="3" animated />
          </div>
          <el-empty v-else-if="displayNotifications.length === 0" description="目前沒有通知" />
          <el-timeline v-else>
            <el-timeline-item
              v-for="notification in displayNotifications"
              :key="notification.notificationId"
              :timestamp="formatDate(notification.createdDate)"
              :type="notification.isRead ? 'info' : 'primary'"
              placement="top"
            >
              <el-card :class="{ 'unread-notification': !notification.isRead }">
                <div class="notification-header">
                  <h4>{{ notification.title }}</h4>
                  <el-tag :type="getNotificationTypeColor(notification.targetType)" size="small">
                    {{ getNotificationTypeText(notification.targetType) }}
                  </el-tag>
                </div>
                <p class="notification-content">{{ notification.content }}</p>
                <div class="card-actions">
                  <el-button 
                    v-if="!notification.isRead" 
                    type="primary" 
                    link 
                    @click="markAsRead(notification.notificationId)"
                  >
                    標記為已讀
                  </el-button>
                  <el-button 
                    type="danger" 
                    link 
                    @click="handleDelete(notification.notificationId)"
                  >
                    刪除
                  </el-button>
                </div>
              </el-card>
            </el-timeline-item>
          </el-timeline>
        </el-tab-pane>
        
        <el-tab-pane name="unread">
          <template #label>
            <span>未讀通知</span>
            <el-badge :value="unreadCount" :hidden="unreadCount === 0" class="tab-badge" />
          </template>
          <div v-if="loading" class="loading-container">
            <el-skeleton :rows="3" animated />
          </div>
          <el-empty v-else-if="displayNotifications.length === 0" description="目前沒有未讀通知" />
          <el-timeline v-else>
            <el-timeline-item
              v-for="notification in displayNotifications"
              :key="notification.notificationId"
              :timestamp="formatDate(notification.createdDate)"
              type="primary"
              placement="top"
            >
              <el-card class="unread-notification">
                <div class="notification-header">
                  <h4>{{ notification.title }}</h4>
                  <el-tag :type="getNotificationTypeColor(notification.targetType)" size="small">
                    {{ getNotificationTypeText(notification.targetType) }}
                  </el-tag>
                </div>
                <p class="notification-content">{{ notification.content }}</p>
                <div class="card-actions">
                  <el-button 
                    type="primary" 
                    link 
                    @click="markAsRead(notification.notificationId)"
                  >
                    標記為已讀
                  </el-button>
                  <el-button 
                    type="danger" 
                    link 
                    @click="handleDelete(notification.notificationId)"
                  >
                    刪除
                  </el-button>
                </div>
              </el-card>
            </el-timeline-item>
          </el-timeline>
        </el-tab-pane>
      </el-tabs>
    </el-card>
  </div>
</template>

<script setup>
import { ref, onMounted, computed } from 'vue'
import { ElMessage, ElMessageBox } from 'element-plus'
import { Refresh } from '@element-plus/icons-vue'
import notificationApi from '@/api/notification'

const activeTab = ref('all')
const notifications = ref([])
const selectedType = ref('all')
const loading = ref(false)
const unreadCount = ref(0)

// 根據當前標籤和類型篩選顯示的通知
const displayNotifications = computed(() => {
  return notifications.value.filter(n => {
    const isTabMatch = activeTab.value === 'all' || (activeTab.value === 'unread' && !n.isRead);
    const isTypeMatch = selectedType.value === 'all' || n.targetType === selectedType.value;
    return isTabMatch && isTypeMatch;
  });
});

// 獲取通知列表
const fetchNotifications = async (isRead = null) => {
  loading.value = true;
  try {
    const response = await notificationApi.getNotifications(isRead);
    if (response.data.success) {
      notifications.value = response.data.data;
    } else {
      ElMessage.error('獲取通知失敗');
    }
  } catch (error) {
    console.error('獲取通知失敗:', error);
    ElMessage.error('獲取通知失敗，請稍後再試');
  } finally {
    loading.value = false;
  }
}

// 獲取未讀通知數量
const fetchUnreadCount = async () => {
  try {
    const response = await notificationApi.getUnreadCount();
    if (response.data.success) {
      unreadCount.value = response.data.data.unreadCount;
    }
  } catch (error) {
    console.error('獲取未讀數量失敗:', error);
  }
}

// 標記單個通知為已讀
const markAsRead = async (id) => {
  try {
    const response = await notificationApi.markNotificationAsRead(id);
    if (response.data.success) {
      const index = notifications.value.findIndex(n => n.notificationId === id);
      if (index !== -1) {
        notifications.value[index].isRead = true;
        unreadCount.value = Math.max(0, unreadCount.value - 1);
      }
      ElMessage.success('通知已標記為已讀');
    }
  } catch (error) {
    console.error('標記已讀失敗:', error);
    ElMessage.error('標記已讀失敗，請稍後再試');
  }
}

// 標記所有通知為已讀
const markAllAsRead = async () => {
  try {
    const response = await notificationApi.markAllNotificationsAsRead();
    if (response.data.success) {
      notifications.value.forEach(n => n.isRead = true);
      unreadCount.value = 0;
      ElMessage.success(response.data.message);
    }
  } catch (error) {
    console.error('標記全部已讀失敗:', error);
    ElMessage.error('標記全部已讀失敗，請稍後再試');
  }
}

// 刪除通知
const handleDelete = async (id) => {
  try {
    await ElMessageBox.confirm(
      '確定要刪除這則通知嗎？此操作無法復原。',
      '警告',
      {
        confirmButtonText: '確定',
        cancelButtonText: '取消',
        type: 'warning',
      }
    );
    
    const response = await notificationApi.deleteNotification(id);
    if (response.data.success) {
      const index = notifications.value.findIndex(n => n.notificationId === id);
      if (index !== -1) {
        const wasUnread = !notifications.value[index].isRead;
        notifications.value.splice(index, 1);
        if (wasUnread) {
          unreadCount.value = Math.max(0, unreadCount.value - 1);
        }
      }
      ElMessage.success('通知已刪除');
    }
  } catch (error) {
    if (error !== 'cancel') {
      console.error('刪除通知失敗:', error);
      ElMessage.error('刪除通知失敗，請稍後再試');
    }
  }
}

// 重新整理通知
const refreshNotifications = async () => {
  await Promise.all([
    fetchNotifications(),
    fetchUnreadCount()
  ]);
}

// 處理標籤切換
const handleTabChange = (tabName) => {
  if (tabName === 'unread') {
    fetchNotifications(false); // 只獲取未讀通知
  } else {
    fetchNotifications(); // 獲取所有通知
  }
}

// 篩選通知
const filterNotifications = () => {
  // 當類型篩選改變時，重新獲取數據
  if (activeTab.value === 'unread') {
    fetchNotifications(false);
  } else {
    fetchNotifications();
  }
}

// 格式化日期
const formatDate = (dateString) => {
  const date = new Date(dateString);
  return date.toLocaleString('zh-TW', {
    year: 'numeric',
    month: '2-digit',
    day: '2-digit',
    hour: '2-digit',
    minute: '2-digit'
  });
}

// 獲取通知類型顏色
const getNotificationTypeColor = (type) => {
  const colorMap = {
    'Reservation': 'success',
    'System': 'info',
    // 'Points': 'warning',
    'Promotion': 'danger'
  };
  return colorMap[type] || 'info';
}

// 獲取通知類型文字
const getNotificationTypeText = (type) => {
  const textMap = {
    'Reservation': '預約通知',
    'System': '系統通知',
    // 'Points': '積分通知',
    'Promotion': '促銷通知'
  };
  return textMap[type] || '一般通知';
}

onMounted(() => {
  refreshNotifications();
})
</script>

<style scoped>
.notification-container {
  min-height: 100vh;
  padding: 20px;
  background: linear-gradient(135deg, #f5f5f5 0%, #e0eafc 100%);
}

.notification-card {
  width: 100%;
  max-width: 900px;
  margin: 0 auto;
  box-shadow: 0 4px 12px rgba(0, 0, 0, 0.1);
}

.card-header {
  display: flex;
  justify-content: space-between;
  align-items: center;
  flex-wrap: wrap;
  gap: 15px;
}

.card-header h2 {
  margin: 0;
  color: #409eff;
  font-size: 24px;
}

.header-actions {
  display: flex;
  gap: 10px;
  align-items: center;
}

.unread-badge {
  margin-right: 10px;
}

.filter-container {
  margin-bottom: 20px;
  display: flex;
  justify-content: center;
  padding: 15px 0;
  border-bottom: 1px solid #ebeef5;
}

.notification-tabs {
  min-height: 400px;
}

.notification-tabs :deep(.el-tabs__content) {
  padding: 20px 0;
}

.loading-container {
  padding: 20px;
}

.notification-header {
  display: flex;
  justify-content: space-between;
  align-items: flex-start;
  margin-bottom: 10px;
}

.notification-header h4 {
  margin: 0;
  color: #303133;
  font-size: 16px;
  font-weight: 600;
  flex: 1;
  margin-right: 10px;
}

.notification-content {
  color: #606266;
  line-height: 1.6;
  margin: 10px 0;
  word-break: break-word;
}

.card-actions {
  margin-top: 15px;
  text-align: right;
  border-top: 1px solid #f0f0f0;
  padding-top: 10px;
}

.unread-notification {
  border-left: 4px solid #409eff;
  background-color: #f0f9ff;
}

.tab-badge {
  margin-left: 8px;
}

/* 時間軸樣式優化 */
:deep(.el-timeline-item__timestamp) {
  color: #909399;
  font-size: 12px;
}

:deep(.el-timeline-item__node--primary) {
  background-color: #409eff;
}

:deep(.el-timeline-item__node--info) {
  background-color: #909399;
}

/* 響應式設計 */
@media (max-width: 768px) {
  .notification-container {
    padding: 10px;
  }
  
  .card-header {
    flex-direction: column;
    align-items: stretch;
  }
  
  .header-actions {
    justify-content: center;
  }
  
  .filter-container {
    overflow-x: auto;
    justify-content: flex-start;
  }
  
  .notification-header {
    flex-direction: column;
    gap: 8px;
  }
  
  .notification-header h4 {
    margin-right: 0;
  }
}

/* 空狀態樣式 */
:deep(.el-empty) {
  padding: 60px 0;
}

/* 按鈕樣式優化 */
.el-button + .el-button {
  margin-left: 8px;
}
</style>
