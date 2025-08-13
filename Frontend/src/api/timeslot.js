// src/api/timeslot.js
import api from './api';
import { handleError, ERROR_TYPES } from '@/utils/errorHandler';

// 時間槽 API 基礎路徑
const TIMESLOT_BASE_URL = ''; // 將基礎路徑設置為空，由具體 API 函數提供完整路徑

// 重試配置
const RETRY_CONFIG = {
  maxRetries: 3,
  retryDelay: 1000, // 1秒
  retryDelayMultiplier: 2 // 每次重試延遲翻倍
};

/**
 * 延遲函數
 * @param {number} ms 延遲毫秒數
 * @returns {Promise}
 */
const delay = (ms) => new Promise(resolve => setTimeout(resolve, ms));

/**
 * 驗證日期格式
 * @param {string|Date} date 日期
 * @returns {boolean} 是否為有效日期
 */
const validateDate = (date) => {
  if (!date) return false;
  
  const dateObj = new Date(date);
  return dateObj instanceof Date && !isNaN(dateObj.getTime());
};

/**
 * 格式化日期為 API 所需格式 (yyyy-MM-dd)
 * @param {string|Date} date 日期
 * @returns {string} 格式化後的日期字串
 */
const formatDateForAPI = (date) => {
  const dateObj = new Date(date);
  const year = dateObj.getFullYear();
  const month = (dateObj.getMonth() + 1).toString().padStart(2, '0');
  const day = dateObj.getDate().toString().padStart(2, '0');
  return `${year}-${month}-${day}`;
};

/**
 * 驗證餐廳ID
 * @param {number} restaurantId 餐廳ID
 * @returns {boolean} 是否為有效餐廳ID
 */
const validateRestaurantId = (restaurantId) => {
  return restaurantId && Number.isInteger(Number(restaurantId)) && Number(restaurantId) > 0;
};

/**
 * 驗證時間槽回應資料格式
 * @param {Object} response API回應資料
 * @returns {boolean} 資料格式是否正確
 */
const validateTimeSlotResponse = (response) => {
  if (!Array.isArray(response)) { // 直接檢查是否為陣列
    return false;
  }

  // 檢查每個時間槽物件的必要屬性
  return response.every(slot => {
    return slot &&
           typeof slot === 'object' &&
           slot.hasOwnProperty('startTime') &&
           slot.hasOwnProperty('availableSeats') &&
           slot.hasOwnProperty('bookedSeats') && // 添加 bookedSeats 檢查
           slot.hasOwnProperty('isAvailable') && // 檢查 isAvailable
           typeof slot.availableSeats === 'number' &&
           typeof slot.bookedSeats === 'number' && // 確保 bookedSeats 是數字
           typeof slot.isAvailable === 'boolean'; // 檢查 isAvailable
  });
};

/**
 * 帶重試機制的 API 調用
 * @param {Function} apiCall API 調用函數
 * @param {Object} config 重試配置
 * @returns {Promise} API 回應
 */
const withRetry = async (apiCall, config = RETRY_CONFIG) => {
  let lastError;
  
  for (let attempt = 0; attempt <= config.maxRetries; attempt++) {
    try {
      const response = await apiCall();
      return response;
    } catch (error) {
      lastError = error;
      
      // 如果是最後一次嘗試，直接拋出錯誤
      if (attempt === config.maxRetries) {
        break;
      }
      
      // 檢查是否應該重試（只對網路錯誤和伺服器錯誤重試）
      const shouldRetry = !error.response || 
                         error.response.status >= 500 || 
                         error.code === 'NETWORK_ERROR' ||
                         error.code === 'ECONNABORTED';
      
      if (!shouldRetry) {
        break;
      }
      
      // 計算延遲時間
      const delayTime = config.retryDelay * Math.pow(config.retryDelayMultiplier, attempt);
      console.warn(`API 調用失敗，${delayTime}ms 後進行第 ${attempt + 1} 次重試:`, error.message);
      
      await delay(delayTime);
    }
  }
  
  throw lastError;
};

/**
 * 獲取可用時間槽
 * @param {number} restaurantId 餐廳ID
 * @param {string|Date} date 查詢日期
 * @param {Object} options 選項配置
 * @returns {Promise<Object>} 時間槽資料
 */
const fetchAvailableTimeSlots = async (restaurantId, date, options = {}) => {
  // 輸入驗證
  if (!validateRestaurantId(restaurantId)) {
    throw new Error('無效的餐廳ID');
  }
  
  if (!validateDate(date)) {
    throw new Error('無效的日期格式');
  }
  
  // 檢查是否為過去日期
  const queryDate = new Date(date);
  const today = new Date();
  today.setHours(0, 0, 0, 0);
  
  if (queryDate < today) {
    throw new Error('無法查詢過去日期的時間槽');
  }
  
  const formattedDate = formatDateForAPI(date);
  
  try {
    // 使用重試機制調用 API
    const response = await withRetry(async () => {
      return await api.get(`/reservations/timeslots/${restaurantId}`, {
        params: { date: formattedDate },
        timeout: options.timeout || 10000
      });
    }, options.retryConfig);
    
    // 驗證回應資料格式
    if (!response.data || !response.data.data || !Array.isArray(response.data.data.timeSlots)) {
      throw new Error('伺服器回應資料格式不正確');
    }
    
    // 處理成功回應
    const data = response.data.data.timeSlots; // 實際時間槽資料在 response.data.data.timeSlots 中
    
    // 對時間槽按開始時間排序
    const sortedTimeSlots = data.sort((a, b) => 
      new Date(a.startTime) - new Date(b.startTime)
    );
    
    return {
      success: true, // 假設成功
      data: sortedTimeSlots,
      message: '獲取時間槽成功', // 假設成功訊息
      metadata: {}, // 假設沒有 metadata
      totalSlots: sortedTimeSlots.length,
      availableSlots: sortedTimeSlots.filter(slot => slot.isActive).length // 檢查 isActive
    };
    
  } catch (error) {
    console.error('獲取時間槽時發生錯誤:', error);
    
    // 使用統一錯誤處理
    const { type, message } = handleError(error, 'fetchAvailableTimeSlots');
    
    // 根據錯誤類型提供更具體的錯誤訊息
    let userFriendlyMessage = message;
    
    if (type === ERROR_TYPES.NETWORK) {
      userFriendlyMessage = '網路連線失敗，請檢查您的網路連接後重試';
    } else if (type === ERROR_TYPES.SERVER) {
      userFriendlyMessage = '伺服器暫時無法處理請求，請稍後再試';
    } else if (error.response?.status === 404) {
      userFriendlyMessage = '找不到指定的餐廳，請確認餐廳資訊';
    } else if (error.response?.status === 400) {
      userFriendlyMessage = error.response.data?.message || '請求參數有誤，請檢查日期格式';
    }
    
    throw new Error(userFriendlyMessage);
  }
};

/**
 * 檢查特定時間槽的座位可用性
 * @param {number} restaurantId 餐廳ID
 * @param {string|Date} date 日期
 * @param {string} startTime 開始時間 (HH:mm 格式)
 * @param {number} partySize 用餐人數
 * @returns {Promise<Object>} 座位可用性資訊
 */
const checkSeatAvailability = async (restaurantId, date, startTime, partySize) => {
  try {
    const timeSlots = await fetchAvailableTimeSlots(restaurantId, date);
    
    // 找到對應的時間槽
    const targetSlot = timeSlots.data.find(slot => {
      const slotStartTime = new Date(slot.startTime);
      const timeString = slotStartTime.toTimeString().substring(0, 5); // HH:mm
      return timeString === startTime;
    });
    
    if (!targetSlot) {
      return {
        available: false,
        message: '找不到指定的時間槽',
        suggestion: '請選擇其他時間'
      };
    }
    
    const hasEnoughSeats = targetSlot.availableSeats >= partySize;
    
    return {
      available: hasEnoughSeats,
      availableSeats: targetSlot.availableSeats,
      requestedSeats: partySize,
      message: hasEnoughSeats 
        ? `可預約，剩餘 ${targetSlot.availableSeats} 個座位`
        : `座位不足，僅剩 ${targetSlot.availableSeats} 個座位`,
      suggestion: hasEnoughSeats 
        ? null 
        : '請減少用餐人數或選擇其他時間'
    };
    
  } catch (error) {
    console.error('檢查座位可用性時發生錯誤:', error);
    throw error;
  }
};

/**
 * 獲取替代時間建議
 * @param {number} restaurantId 餐廳ID
 * @param {string|Date} date 日期
 * @param {number} partySize 用餐人數
 * @param {number} maxSuggestions 最大建議數量
 * @returns {Promise<Array>} 替代時間建議列表
 */
const getAlternativeTimeSlots = async (restaurantId, date, partySize, maxSuggestions = 5) => {
  try {
    const timeSlots = await fetchAvailableTimeSlots(restaurantId, date);
    
    // 篩選出有足夠座位的時間槽
    const availableSlots = timeSlots.data
      .filter(slot => slot.isAvailable && slot.availableSeats >= partySize)
      .slice(0, maxSuggestions)
      .map(slot => ({
        startTime: slot.startTime,
        endTime: slot.endTime,
        timeSlotText: slot.timeSlotText,
        availableSeats: slot.availableSeats,
        availabilityStatus: slot.availabilityStatus
      }));
    
    return availableSlots;
    
  } catch (error) {
    console.error('獲取替代時間建議時發生錯誤:', error);
    throw error;
  }
};

// 導出 API 服務
export default {
  fetchAvailableTimeSlots,
  checkSeatAvailability,
  getAlternativeTimeSlots
};

// 導出個別函數以便按需使用
export {
  fetchAvailableTimeSlots,
  checkSeatAvailability,
  getAlternativeTimeSlots,
  validateDate,
  formatDateForAPI,
  validateRestaurantId
};