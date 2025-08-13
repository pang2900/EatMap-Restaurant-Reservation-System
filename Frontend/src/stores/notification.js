import { defineStore } from 'pinia';
import { ref, computed } from 'vue';
import notificationApi from '@/api/notification';

export const useNotificationStore = defineStore('notification', () => {
  // 狀態
  const notifications = ref([]);
  const unreadCount = ref(0);
  const loading = ref(false);
  const error = ref(null);
  const pagination = ref({
    totalCount: 0,
    pageSize: 10,
    currentPage: 1,
    totalPages: 0
  });
  const notificationSettings = ref({
    emailEnabled: true,
    pushEnabled: true,
    reservationReminder: true,
    paymentReminder: true,
    statusChange: true,
    promotions: false
  });

  // 計算屬性
  const hasNotifications = computed(() => notifications.value.length > 0);
  const hasUnread = computed(() => unreadCount.value > 0);
  const unreadNotifications = computed(() => 
    notifications.value.filter(n => !n.isRead)
  );
  const readNotifications = computed(() => 
    notifications.value.filter(n => n.isRead)
  );

  // 動作
  const fetchNotifications = async (page = 1, pageSize = 10) => {
    loading.value = true;
    error.value = null;
    
    try {
      const response = await notificationApi.getNotifications({
        page,
        pageSize
      });
      
      notifications.value = response.data.notifications;
      pagination.value = response.data.pagination;
      return response.data;
    } catch (err) {
      console.error('獲取通知列表失敗:', err);
      error.value = err.response?.data?.message || '獲取通知列表失敗';
      throw err;
    } finally {
      loading.value = false;
    }
  };

  const fetchUnreadCount = async () => {
    try {
      const response = await notificationApi.getUnreadCount();
      unreadCount.value = response.data.count;
      return response.data.count;
    } catch (err) {
      console.error('獲取未讀通知數量失敗:', err);
      error.value = err.response?.data?.message || '獲取未讀通知數量失敗';
      throw err;
    }
  };

  const markAsRead = async (id) => {
    loading.value = true;
    error.value = null;
    
    try {
      await notificationApi.markNotificationAsRead(id);
      
      // 更新本地狀態
      const index = notifications.value.findIndex(n => n.id === id);
      if (index !== -1) {
        notifications.value[index].isRead = true;
      }
      
      // 更新未讀數量
      if (unreadCount.value > 0) {
        unreadCount.value--;
      }
      
      return true;
    } catch (err) {
      console.error('標記通知為已讀失敗:', err);
      error.value = err.response?.data?.message || '標記通知為已讀失敗';
      throw err;
    } finally {
      loading.value = false;
    }
  };

  const markAllAsRead = async () => {
    loading.value = true;
    error.value = null;
    
    try {
      await notificationApi.markAllNotificationsAsRead();
      
      // 更新本地狀態
      notifications.value.forEach(n => {
        n.isRead = true;
      });
      
      // 更新未讀數量
      unreadCount.value = 0;
      
      return true;
    } catch (err) {
      console.error('標記所有通知為已讀失敗:', err);
      error.value = err.response?.data?.message || '標記所有通知為已讀失敗';
      throw err;
    } finally {
      loading.value = false;
    }
  };

  const deleteNotification = async (id) => {
    loading.value = true;
    error.value = null;
    
    try {
      await notificationApi.deleteNotification(id);
      
      // 更新本地狀態
      const index = notifications.value.findIndex(n => n.id === id);
      if (index !== -1) {
        // 如果刪除的是未讀通知，更新未讀數量
        if (!notifications.value[index].isRead && unreadCount.value > 0) {
          unreadCount.value--;
        }
        
        // 從列表中移除
        notifications.value.splice(index, 1);
      }
      
      return true;
    } catch (err) {
      console.error('刪除通知失敗:', err);
      error.value = err.response?.data?.message || '刪除通知失敗';
      throw err;
    } finally {
      loading.value = false;
    }
  };

  const fetchReservationNotifications = async (reservationId) => {
    loading.value = true;
    error.value = null;
    
    try {
      const response = await notificationApi.getReservationNotifications(reservationId);
      return response.data;
    } catch (err) {
      console.error('獲取預約通知失敗:', err);
      error.value = err.response?.data?.message || '獲取預約通知失敗';
      throw err;
    } finally {
      loading.value = false;
    }
  };

  const fetchNotificationSettings = async () => {
    loading.value = true;
    error.value = null;
    
    try {
      const response = await notificationApi.getNotificationSettings();
      notificationSettings.value = response.data;
      return response.data;
    } catch (err) {
      console.error('獲取通知設置失敗:', err);
      error.value = err.response?.data?.message || '獲取通知設置失敗';
      throw err;
    } finally {
      loading.value = false;
    }
  };

  const updateNotificationSettings = async (settings) => {
    loading.value = true;
    error.value = null;
    
    try {
      const response = await notificationApi.updateNotificationSettings(settings);
      notificationSettings.value = response.data;
      return response.data;
    } catch (err) {
      console.error('更新通知設置失敗:', err);
      error.value = err.response?.data?.message || '更新通知設置失敗';
      throw err;
    } finally {
      loading.value = false;
    }
  };

  // 顯示預約通知預覽
  const showReservationNotification = (type, message, reservationDetails, additionalInfo = null) => {
    // 這個方法不直接與API交互，而是用於在前端顯示通知預覽
    // 實際實現將在組件中使用
    return {
      type,
      message,
      reservationDetails,
      additionalInfo
    };
  };

  return {
    // 狀態
    notifications,
    unreadCount,
    loading,
    error,
    pagination,
    notificationSettings,
    
    // 計算屬性
    hasNotifications,
    hasUnread,
    unreadNotifications,
    readNotifications,
    
    // 動作
    fetchNotifications,
    fetchUnreadCount,
    markAsRead,
    markAllAsRead,
    deleteNotification,
    fetchReservationNotifications,
    fetchNotificationSettings,
    updateNotificationSettings,
    showReservationNotification
  };
});