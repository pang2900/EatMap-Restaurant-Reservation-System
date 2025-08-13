// D:/iSpanProject/EatMap_FrontEnd/src/api/notification.js
import api from './api';

const BASE_URL = '/Notification';

export default {
  // 獲取會員通知列表
  getNotifications(isRead = null) {
    const params = {};
    if (isRead !== null) {
      params.isRead = isRead;
    }
    return api.get(BASE_URL, { params });
  },

  // 標記通知為已讀
  markNotificationAsRead(id) {
    return api.put(`${BASE_URL}/${id}/read`);
  },

  // 標記所有通知為已讀
  markAllNotificationsAsRead() {
    return api.put(`${BASE_URL}/read-all`);
  },

  // 刪除通知
  deleteNotification(id) {
    return api.delete(`${BASE_URL}/${id}`);
  },

  // 獲取未讀通知數量
  getUnreadCount() {
    return api.get(`${BASE_URL}/unread-count`);
  }
};