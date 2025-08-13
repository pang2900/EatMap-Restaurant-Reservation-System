// D:\iSpanProject\EatMap_FrontEnd\src\api\reservation.js
import api from './api';
import { handleError, ERROR_TYPES } from '@/utils/errorHandler';

// 統一預約 API - 支援會員和非會員
const UNIFIED_BASE_URL = '/reservations';

// 重試配置
const RETRY_CONFIG = {
  maxRetries: 3,
  retryDelay: 1000, // 1秒
  retryableErrors: [408, 429, 500, 502, 503, 504]
};

// 日期時間格式驗證函數
const validateDateTime = (reservationDate, reservationTime) => {
  const errors = [];

  // 驗證日期格式 (YYYY-MM-DD)
  const dateRegex = /^\d{4}-\d{2}-\d{2}$/;
  if (!reservationDate || !dateRegex.test(reservationDate)) {
    errors.push('預約日期格式無效，請使用 YYYY-MM-DD 格式');
  } else {
    // 驗證日期是否有效
    const date = new Date(reservationDate);
    if (isNaN(date.getTime()) || date.toISOString().split('T')[0] !== reservationDate) {
      errors.push('預約日期無效');
    }
  }

  // 驗證時間格式 (HH:mm)
  const timeRegex = /^([01]?[0-9]|2[0-3]):[0-5][0-9]$/;
  if (!reservationTime || !timeRegex.test(reservationTime)) {
    errors.push('預約時間格式無效，請使用 HH:mm 格式');
  }

  return errors;
};

// 重試邏輯函數
const retryRequest = async (requestFn, config = RETRY_CONFIG) => {
  let lastError;

  for (let attempt = 0; attempt <= config.maxRetries; attempt++) {
    try {
      return await requestFn();
    } catch (error) {
      lastError = error;

      // 檢查是否為可重試的錯誤
      const isRetryable = error.response &&
        config.retryableErrors.includes(error.response.status);

      // 如果不是可重試錯誤或已達最大重試次數，直接拋出錯誤
      if (!isRetryable || attempt === config.maxRetries) {
        throw error;
      }

      // 等待後重試
      await new Promise(resolve => setTimeout(resolve, config.retryDelay * (attempt + 1)));
      console.log(`重試第 ${attempt + 1} 次...`);
    }
  }

  throw lastError;
};

export default {
  // 建立預約 - 統一API (支援會員和非會員)
  async createReservation(reservation) {
    // 直接調用統一預約API
    return this.createUnifiedReservation(reservation);
  },

  // 取得會員預約清單 - 使用統一API
  getMyReservations(params = {}) {
    return api.get('/reservations', { params });
  },

  // 取得預約詳情 - 使用統一API
  getReservation(id) {
    return api.get(`/reservations/${id}`);
  },

  // 更新預約 - 使用統一API
  async updateReservation(id, data) {
    try {
      // 驗證預約 ID
      if (!id) {
        throw new Error('預約 ID 為必填欄位');
      }

      // 如果有提供日期時間，進行格式驗證
      if (data.reservationDate || data.reservationTime) {
        const validationErrors = validateDateTime(
          data.reservationDate || '2000-01-01', // 提供預設值以跳過驗證（如果未提供）
          data.reservationTime || '00:00'
        );

        // 只有在實際提供了日期時間時才檢查錯誤
        if (data.reservationDate && data.reservationTime && validationErrors.length > 0) {
          throw new Error(validationErrors.join(', '));
        }
      }

      // 確保日期時間格式正確並準備更新資料
      const updateData = {
        ...data,
        // 只有在提供時才包含這些欄位
        ...(data.reservationDate && { reservationDate: data.reservationDate }), // YYYY-MM-DD 格式
        ...(data.reservationTime && { reservationTime: data.reservationTime }), // HH:mm 格式
        // 保持向後兼容性
        ...(data.reserveDate && { reserveDate: data.reserveDate }),
        ...(data.reserveTime && { reserveTime: data.reserveTime })
      };

      console.log('更新預約資料:', updateData);

      // 使用重試邏輯發送請求到統一API
      const response = await retryRequest(() =>
        api.put(`/reservations/${id}`, updateData)
      );

      console.log('預約更新成功:', response.data);
      return response;

    } catch (error) {
      console.error('更新預約時發生錯誤:', error);

      // 使用統一錯誤處理
      const errorInfo = handleError(error, 'updateReservation');

      // 重新拋出錯誤，讓調用者可以進一步處理
      throw {
        ...error,
        type: errorInfo.type,
        userMessage: errorInfo.message
      };
    }
  },

  // 取消預約 - 使用統一API
  cancelReservation(id, data) {
    return api.delete(`/reservations/${id}`, { data });
  },

  // 取得可用時段
  async getAvailableTimeSlots(restaurantId, date) {
    try {
      // 驗證參數
      if (!restaurantId) {
        throw new Error('餐廳 ID 為必填欄位');
      }

      if (!date) {
        throw new Error('日期為必填欄位');
      }

      // 驗證日期格式
      const dateRegex = /^\d{4}-\d{2}-\d{2}$/;
      if (!dateRegex.test(date)) {
        throw new Error('日期格式無效，請使用 YYYY-MM-DD 格式');
      }

      console.log(`取得餐廳 ${restaurantId} 在 ${date} 的可用時段`);

      // 使用重試邏輯發送請求到文件指定的正確端點
      const response = await retryRequest(() =>
        api.get(`/Restaurants/${restaurantId}/available-slots`, {
          params: { date }
        })
      );

      return response;

    } catch (error) {
      console.error('取得可用時段時發生錯誤:', error);

      // 使用統一錯誤處理
      const errorInfo = handleError(error, 'getAvailableTimeSlots');

      // 重新拋出錯誤，讓調用者可以進一步處理
      throw {
        ...error,
        type: errorInfo.type,
        userMessage: errorInfo.message
      };
    }
  },

  // 篩選預約 - 使用統一API
  filterReservations(params = {}) {
    return api.get(`${UNIFIED_BASE_URL}/filter`, { params });
  },

  // 取得預約狀態歷史 - 使用統一API
  getReservationStatusHistory(id) {
    return api.get(`${UNIFIED_BASE_URL}/${id}/history`);
  },

  // 餐廳管理者 API
  restaurant: {
    // 取得餐廳預約清單
    getReservations(params = {}) {
      return api.get('/restaurant/reservations', { params });
    },

    // 取得預約詳情
    getReservation(id) {
      return api.get(`/restaurant/reservations/${id}`);
    },

    // 取得每日統計
    getDailyStats(date) {
      return api.get('/restaurant/reservations/stats/daily', {
        params: { date }
      });
    },

    // 更新預約狀態
    updateReservationStatus(id, data) {
      return api.patch(`/restaurant/reservations/${id}/status`, data);
    }
  },

  // 管理員 API
  admin: {
    // 取得所有預約
    getAllReservations(params = {}) {
      return api.get('/admin/reservations', { params });
    },

    // 取得預約詳情
    getReservation(id) {
      return api.get(`/admin/reservations/${id}`);
    },

    // 取得系統統計
    getStats(params = {}) {
      return api.get('/admin/reservations/stats', { params });
    },

    // 更新預約狀態
    updateReservationStatus(id, data) {
      return api.patch(`/admin/reservations/${id}/status`, data);
    }
  },

  // 統一預約API - 支援會員和非會員
  async createUnifiedReservation(reservationData) {
    try {
      // 驗證必要欄位
      if (!reservationData.restaurantId) {
        throw new Error('餐廳 ID 為必填欄位');
      }

      if (!reservationData.reservationDate || !reservationData.reservationTime) {
        throw new Error('預約日期和時間為必填欄位');
      }

      // 驗證日期時間格式
      const validationErrors = validateDateTime(reservationData.reservationDate, reservationData.reservationTime);
      if (validationErrors.length > 0) {
        throw new Error(validationErrors.join(', '));
      }

      // 準備統一請求資料
      const unifiedReservationData = {
        restaurantId: reservationData.restaurantId,
        reservationDate: reservationData.reservationDate, // YYYY-MM-DD 格式
        reservationTime: reservationData.reservationTime, // HH:mm 格式
        partySize: reservationData.partySize || 1,
        specialRequests: reservationData.specialRequests || '',
        // 會員模式欄位
        contactPhone: reservationData.contactPhone || '',
        // 非會員模式欄位
        phoneNumber: reservationData.phoneNumber || '',
        nickname: reservationData.nickname || ''
      };

      console.log('發送統一預約資料:', unifiedReservationData);

      // 使用重試邏輯發送請求到統一端點
      const response = await retryRequest(() =>
        api.post('/reservations', unifiedReservationData)
      );

      console.log('統一預約建立成功:', response.data);

      // 如果有臨時token，儲存到localStorage
      if (response.data.data?.tempToken) {
        localStorage.setItem('tempToken', response.data.data.tempToken);
        console.log('臨時token已儲存');
      }

      return response;

    } catch (error) {
      console.error('建立統一預約時發生錯誤:', error);

      // 使用統一錯誤處理
      const errorInfo = handleError(error, 'createUnifiedReservation');

      // 重新拋出錯誤，讓調用者可以進一步處理
      throw {
        ...error,
        type: errorInfo.type,
        userMessage: errorInfo.message
      };
    }
  },

  // 工具方法
  utils: {
    // 驗證預約資料
    validateReservationData(data) {
      const errors = [];

      if (!data.restaurantId) {
        errors.push('餐廳 ID 為必填欄位');
      }

      if (!data.reservationDate) {
        errors.push('預約日期為必填欄位');
      }

      if (!data.reservationTime) {
        errors.push('預約時間為必填欄位');
      }

      if (data.reservationDate && data.reservationTime) {
        const dateTimeErrors = validateDateTime(data.reservationDate, data.reservationTime);
        errors.push(...dateTimeErrors);
      }

      if (!data.partySize || data.partySize < 1) {
        errors.push('用餐人數必須大於 0');
      }

      return {
        isValid: errors.length === 0,
        errors
      };
    },

    // 格式化日期時間
    formatDateTime(date, time) {
      try {
        // 確保日期格式為 YYYY-MM-DD
        let formattedDate = date;
        if (date instanceof Date) {
          formattedDate = date.toISOString().split('T')[0];
        } else if (typeof date === 'string') {
          const parsedDate = new Date(date);
          if (!isNaN(parsedDate.getTime())) {
            formattedDate = parsedDate.toISOString().split('T')[0];
          }
        }

        // 確保時間格式為 HH:mm
        let formattedTime = time;
        if (typeof time === 'string' && time.includes(':')) {
          const timeParts = time.split(':');
          if (timeParts.length >= 2) {
            const hours = timeParts[0].padStart(2, '0');
            const minutes = timeParts[1].padStart(2, '0');
            formattedTime = `${hours}:${minutes}`;
          }
        }

        return {
          date: formattedDate,
          time: formattedTime
        };
      } catch (error) {
        console.error('格式化日期時間時發生錯誤:', error);
        return {
          date: date,
          time: time
        };
      }
    },

    // 檢查日期是否為過去
    isPastDate(dateString) {
      try {
        const inputDate = new Date(dateString);
        const today = new Date();
        today.setHours(0, 0, 0, 0);
        inputDate.setHours(0, 0, 0, 0);

        return inputDate < today;
      } catch (error) {
        console.error('檢查過去日期時發生錯誤:', error);
        return false;
      }
    },

    // 準備預約資料（確保格式正確）
    prepareReservationData(rawData) {
      const { date, time } = this.formatDateTime(rawData.reservationDate, rawData.reservationTime);

      return {
        restaurantId: rawData.restaurantId,
        reservationDate: date,
        reservationTime: time,
        partySize: rawData.partySize || 1,
        specialRequests: rawData.specialRequests || '',
        contactPhone: rawData.contactPhone || '',
        // 保持向後兼容性
        ...(rawData.reserveDate && { reserveDate: rawData.reserveDate }),
        ...(rawData.reserveTime && { reserveTime: rawData.reserveTime }),
        // 包含其他欄位
        ...Object.fromEntries(
          Object.entries(rawData).filter(([key]) =>
            !['reservationDate', 'reservationTime', 'partySize', 'specialRequests', 'contactPhone'].includes(key)
          )
        )
      };
    }
  }
};