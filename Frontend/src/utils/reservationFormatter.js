// 預約數據格式化工具函數
// 統一處理前後端數據格式差異

/**
 * 狀態映射配置
 * 將後端狀態碼映射到前端顯示文字和樣式
 */
const STATUS_MAP = {
  '待確認': { text: '待確認', type: 'warning', color: '#E6A23C' },
  '已確認': { text: '已確認', type: 'success', color: '#67C23A' },
  '已取消': { text: '已取消', type: 'info', color: '#909399' },
  '已完成': { text: '已完成', type: 'success', color: '#67C23A' }
};

/**
 * 統一狀態映射函數
 * @param {number} status - 後端狀態碼
 * @returns {Object} 包含 text, type, color 的狀態對象
 */
export const mapReservationStatus = (status) => {
  return STATUS_MAP[status] || { text: '未知', type: 'info', color: '#909399' };
};

/**
 * 獲取狀態顯示文字
 * @param {number} status - 後端狀態碼
 * @returns {string} 狀態顯示文字
 */
export const getStatusText = (status) => {
  return mapReservationStatus(status).text;
};

/**
 * 獲取狀態標籤類型（用於 el-tag）
 * @param {number} status - 後端狀態碼
 * @returns {string} Element Plus 標籤類型
 */
export const getStatusTagType = (status) => {
  return mapReservationStatus(status).type;
};

/**
 * 統一日期時間格式化函數
 * 處理多種可能的日期時間格式
 * @param {string|Date} date - 日期（可能是字符串或Date對象）
 * @param {string} time - 時間字符串
 * @returns {string} 格式化後的日期時間字符串
 */
export const formatDateTime = (date, time) => {
  try {
    // 如果傳入的是完整的日期時間字符串
    if (date && !time && typeof date === 'string') {
      const dateObj = new Date(date);
      if (!isNaN(dateObj.getTime())) {
        return formatDateObject(dateObj);
      }
      return date; // 如果無法解析，返回原始值
    }

    // 如果分別傳入日期和時間
    if (date && time) {
      let dateStr = '';

      // 處理日期部分
      if (date instanceof Date) {
        dateStr = date.toISOString().split('T')[0];
      } else if (typeof date === 'string') {
        // 確保日期格式為 YYYY-MM-DD
        const dateMatch = date.match(/(\d{4})-(\d{2})-(\d{2})/);
        if (dateMatch) {
          dateStr = `${dateMatch[1]}-${dateMatch[2]}-${dateMatch[3]}`;
        } else {
          const dateObj = new Date(date);
          if (!isNaN(dateObj.getTime())) {
            dateStr = dateObj.toISOString().split('T')[0];
          } else {
            dateStr = date;
          }
        }
      }

      // 處理時間部分，確保格式為 HH:mm
      let timeStr = '';
      if (typeof time === 'string') {
        const timeMatch = time.match(/(\d{1,2}):(\d{2})/);
        if (timeMatch) {
          const hours = timeMatch[1].padStart(2, '0');
          const minutes = timeMatch[2];
          timeStr = `${hours}:${minutes}`;
        } else {
          timeStr = time;
        }
      }

      return `${dateStr} ${timeStr}`;
    }

    // 如果只有日期
    if (date) {
      if (date instanceof Date) {
        return formatDateObject(date);
      } else if (typeof date === 'string') {
        const dateObj = new Date(date);
        if (!isNaN(dateObj.getTime())) {
          return formatDateObject(dateObj);
        }
        return date;
      }
    }

    return '';
  } catch (error) {
    console.error('日期時間格式化錯誤:', error);
    return date || '';
  }
};

/**
 * 格式化 Date 對象為字符串
 * @param {Date} dateObj - Date 對象
 * @returns {string} 格式化後的日期時間字符串
 */
const formatDateObject = (dateObj) => {
  const year = dateObj.getFullYear();
  const month = (dateObj.getMonth() + 1).toString().padStart(2, '0');
  const day = dateObj.getDate().toString().padStart(2, '0');
  const hours = dateObj.getHours().toString().padStart(2, '0');
  const minutes = dateObj.getMinutes().toString().padStart(2, '0');

  return `${year}-${month}-${day} ${hours}:${minutes}`;
};

/**
 * 僅格式化日期部分
 * @param {string|Date} date - 日期
 * @returns {string} 格式化後的日期字符串 (YYYY-MM-DD)
 */
export const formatDate = (date) => {
  try {
    if (!date) return '';

    if (date instanceof Date) {
      const year = date.getFullYear();
      const month = (date.getMonth() + 1).toString().padStart(2, '0');
      const day = date.getDate().toString().padStart(2, '0');
      return `${year}-${month}-${day}`;
    } else if (typeof date === 'string') {
      const dateObj = new Date(date);
      if (!isNaN(dateObj.getTime())) {
        return formatDate(dateObj);
      }
      // 如果已經是 YYYY-MM-DD 格式，直接返回
      const dateMatch = date.match(/(\d{4})-(\d{2})-(\d{2})/);
      if (dateMatch) {
        return `${dateMatch[1]}-${dateMatch[2]}-${dateMatch[3]}`;
      }
      return date;
    }

    return '';
  } catch (error) {
    console.error('日期格式化錯誤:', error);
    return date || '';
  }
};

/**
 * 僅格式化時間部分
 * @param {string} time - 時間字符串
 * @returns {string} 格式化後的時間字符串 (HH:mm)
 */
export const formatTime = (time) => {
  try {
    if (!time) return '';

    if (typeof time === 'string') {
      const timeMatch = time.match(/(\d{1,2}):(\d{2})/);
      if (timeMatch) {
        const hours = timeMatch[1].padStart(2, '0');
        const minutes = timeMatch[2];
        return `${hours}:${minutes}`;
      }
    }

    return time;
  } catch (error) {
    console.error('時間格式化錯誤:', error);
    return time || '';
  }
};

/**
 * 統一處理預約數據的日期時間字段
 * 處理後端可能返回的不同字段名稱
 * @param {Object} reservation - 預約數據對象
 * @returns {Object} 處理後的預約數據對象
 */
export const normalizeReservationData = (reservation) => {
  if (!reservation) return reservation;

  const normalized = { ...reservation };

  // 統一日期字段
  if (reservation.reservationDate) {
    normalized.reservationDate = formatDate(reservation.reservationDate);
  } else if (reservation.reserveDate) {
    normalized.reservationDate = formatDate(reservation.reserveDate);
    normalized.reserveDate = normalized.reservationDate; // 保持向後兼容
  }

  // 統一時間字段
  if (reservation.reservationTime) {
    normalized.reservationTime = formatTime(reservation.reservationTime);
  } else if (reservation.reserveTime) {
    normalized.reservationTime = formatTime(reservation.reserveTime);
    normalized.reserveTime = normalized.reservationTime; // 保持向後兼容
  }

  // 如果有完整的日期時間字段，也進行處理
  if (reservation.reservationDateTime) {
    const formatted = formatDateTime(reservation.reservationDateTime);
    normalized.reservationDateTime = formatted;

    // 如果沒有單獨的日期和時間字段，從完整日期時間中提取
    if (!normalized.reservationDate || !normalized.reservationTime) {
      const parts = formatted.split(' ');
      if (parts.length >= 2) {
        normalized.reservationDate = parts[0];
        normalized.reservationTime = parts[1];
      }
    }
  }

  // 確保必要字段有預設值
  normalized.restaurantName = normalized.restaurantName || '未知餐廳';
  normalized.contactPhone = normalized.contactPhone || '';
  normalized.specialRequests = normalized.specialRequests || '';
  normalized.partySize = normalized.partySize || 1;
  normalized.status = normalized.status !== undefined ? normalized.status : 0;

  return normalized;
};

/**
 * 檢查預約是否可以修改
 * @param {Object} reservation - 預約數據
 * @returns {boolean} 是否可以修改
 */
export const canModifyReservation = (reservation) => {
  if (!reservation) return false;

  // 已取消的預約不能修改
  if (reservation.status === 2) return false;

  // 如果後端已經提供了 canEdit 字段，直接使用
  if (reservation.canEdit !== undefined) {
    return reservation.canEdit;
  }

  // 否則根據時間判斷（需要提前48小時）
  try {
    const reservationDateTime = getReservationDateTime(reservation);
    if (!reservationDateTime) return false;

    const now = new Date();
    const timeDiff = reservationDateTime.getTime() - now.getTime();
    const hoursDiff = timeDiff / (1000 * 60 * 60);

    return hoursDiff > 48;
  } catch (error) {
    console.error('檢查修改權限時發生錯誤:', error);
    return false;
  }
};

/**
 * 檢查預約是否可以取消
 * @param {Object} reservation - 預約數據
 * @returns {boolean} 是否可以取消
 */
export const canCancelReservation = (reservation) => {
  if (!reservation) return false;

  // 已付款、已退款的預約不能再取消
  if (reservation.PaymentStatus === '已付款' || reservation.PaymentStatus === '已退款') return false;

  // 否則根據時間判斷（需要提前24小時）
  try {
    const reservationDateTime = getReservationDateTime(reservation);
    if (!reservationDateTime) return false;

    const now = new Date();
    const timeDiff = reservationDateTime.getTime() - now.getTime();
    const hoursDiff = timeDiff / (1000 * 60 * 60);

    return hoursDiff > 24;
  } catch (error) {
    console.error('檢查取消權限時發生錯誤:', error);
    return false;
  }


};

/**
 * 獲取預約的完整日期時間對象
 * @param {Object} reservation - 預約數據
 * @returns {Date|null} 日期時間對象
 */
const getReservationDateTime = (reservation) => {
  try {
    let dateStr = '';
    let timeStr = '';

    // 獲取日期
    if (reservation.reservationDate) {
      dateStr = reservation.reservationDate;
    } else if (reservation.reserveDate) {
      dateStr = reservation.reserveDate;
    }

    // 獲取時間
    if (reservation.reservationTime) {
      timeStr = reservation.reservationTime;
    } else if (reservation.reserveTime) {
      timeStr = reservation.reserveTime;
    }

    if (dateStr && timeStr) {
      const dateTimeStr = `${dateStr}T${timeStr}:00`;
      const dateTime = new Date(dateTimeStr);

      if (!isNaN(dateTime.getTime())) {
        return dateTime;
      }
    }

    // 如果有完整的日期時間字段
    if (reservation.reservationDateTime) {
      const dateTime = new Date(reservation.reservationDateTime);
      if (!isNaN(dateTime.getTime())) {
        return dateTime;
      }
    }

    return null;
  } catch (error) {
    console.error('解析預約日期時間時發生錯誤:', error);
    return null;
  }
};

/**
 * 獲取支付狀態標籤類型
 * @param {boolean} hasPayment - 是否已付款
 * @returns {string} Element Plus 標籤類型
 */
export const getPaymentTagType = (paymentStatus) => {
  return paymentStatus === '已付款' ? 'success' : 'warning';
};

/**
 * 統一錯誤處理函數（針對預約相關操作）
 * @param {Error} error - 錯誤對象
 * @param {string} context - 操作上下文
 * @returns {Object} 處理後的錯誤信息
 */
export const handleReservationError = (error, context) => {
  console.error(`${context}錯誤:`, error);

  const message = error.response?.data?.message ||
    error.userMessage ||
    error.message ||
    `${context}失敗，請稍後再試`;

  return {
    type: error.type || 'unknown',
    message,
    originalError: error
  };
};

// 導出所有函數
export default {
  mapReservationStatus,
  getStatusText,
  getStatusTagType,
  formatDateTime,
  formatDate,
  formatTime,
  normalizeReservationData,
  canModifyReservation,
  canCancelReservation,
  getPaymentTagType,
  handleReservationError
};