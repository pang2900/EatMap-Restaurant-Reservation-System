import axios from 'axios'
import { useFeedbackStore } from '@/stores/feedback'

// 創建一個全局的反饋實例
let feedbackStore = null

// 初始化反饋攔截器
export const initializeFeedbackInterceptor = () => {
  // 延遲獲取 store 實例，確保 Pinia 已經初始化
  if (!feedbackStore) {
    feedbackStore = useFeedbackStore()
  }

  // 請求攔截器
  axios.interceptors.request.use(
    (config) => {
      // 記錄請求開始時間
      config.metadata = { startTime: Date.now() }
      
      // 設置載入狀態
      const loadingKey = `${config.method?.toUpperCase()}_${config.url}`
      feedbackStore.setLoading(loadingKey, true, '請求處理中...')
      
      // 追蹤 API 調用
      feedbackStore.trackUserAction('api_request', {
        method: config.method?.toUpperCase(),
        url: config.url,
        endpoint: getEndpointName(config.url)
      })

      return config
    },
    (error) => {
      feedbackStore.showError('請求發送失敗', {
        errorCode: 'REQUEST_FAILED'
      })
      return Promise.reject(error)
    }
  )

  // 響應攔截器
  axios.interceptors.response.use(
    (response) => {
      // 計算響應時間
      const responseTime = Date.now() - response.config.metadata.startTime
      const endpoint = getEndpointName(response.config.url)
      const loadingKey = `${response.config.method?.toUpperCase()}_${response.config.url}`
      
      // 清除載入狀態
      feedbackStore.setLoading(loadingKey, false)
      
      // 追蹤 API 響應
      feedbackStore.trackApiResponse(endpoint, responseTime, 'success')
      
      // 根據響應狀態提供反饋
      handleSuccessResponse(response, responseTime)
      
      return response
    },
    (error) => {
      // 計算響應時間（如果有的話）
      const responseTime = error.config?.metadata?.startTime 
        ? Date.now() - error.config.metadata.startTime 
        : 0
      
      const endpoint = getEndpointName(error.config?.url)
      const loadingKey = error.config 
        ? `${error.config.method?.toUpperCase()}_${error.config.url}`
        : 'unknown'
      
      // 清除載入狀態
      feedbackStore.setLoading(loadingKey, false)
      
      // 追蹤 API 錯誤
      if (responseTime > 0) {
        feedbackStore.trackApiResponse(endpoint, responseTime, 'error')
      }
      
      // 處理錯誤響應
      handleErrorResponse(error)
      
      return Promise.reject(error)
    }
  )
}

// 獲取端點名稱
const getEndpointName = (url) => {
  if (!url) return 'unknown'
  
  // 移除基礎 URL 和查詢參數
  const cleanUrl = url.split('?')[0].replace(/^https?:\/\/[^\/]+/, '')
  
  // 提取端點名稱
  const segments = cleanUrl.split('/').filter(Boolean)
  return segments.length > 0 ? segments.join('/') : 'root'
}

// 處理成功響應
const handleSuccessResponse = (response, responseTime) => {
  const { config, data } = response
  const endpoint = getEndpointName(config.url)
  
  // 檢查響應時間並提供反饋
  if (responseTime > 5000) {
    feedbackStore.showWarning(`API 響應較慢: ${endpoint} (${responseTime}ms)`, {
      duration: 3000
    })
  }
  
  // 檢查業務邏輯錯誤
  if (data && typeof data === 'object') {
    if (data.success === false && data.message) {
      feedbackStore.showError(data.message, {
        errorCode: 'BUSINESS_ERROR'
      })
    } else if (data.warning && data.warning.message) {
      feedbackStore.showWarning(data.warning.message)
    }
  }
  
  // 記錄成功的操作
  const successfulOperations = [
    'POST', 'PUT', 'PATCH', 'DELETE'
  ]
  
  if (successfulOperations.includes(config.method?.toUpperCase())) {
    const operationMessages = {
      'POST': '創建成功',
      'PUT': '更新成功',
      'PATCH': '修改成功',
      'DELETE': '刪除成功'
    }
    
    const message = getOperationMessage(endpoint, config.method) || 
                   operationMessages[config.method?.toUpperCase()]
    
    if (message && !config.skipSuccessMessage) {
      feedbackStore.showSuccess(message, {
        duration: 2000
      })
    }
  }
}

// 處理錯誤響應
const handleErrorResponse = (error) => {
  const { response, config, message } = error
  const endpoint = getEndpointName(config?.url)
  
  let errorMessage = '操作失敗'
  let errorCode = 'UNKNOWN_ERROR'
  
  if (response) {
    // HTTP 錯誤
    const { status, data } = response
    errorCode = `HTTP_${status}`
    
    switch (status) {
      case 400:
        errorMessage = data?.message || '請求參數錯誤'
        break
      case 401:
        errorMessage = '未授權，請重新登入'
        // 可以在這裡觸發登出邏輯
        break
      case 403:
        errorMessage = '權限不足'
        break
      case 404:
        errorMessage = '請求的資源不存在'
        break
      case 422:
        errorMessage = data?.message || '數據驗證失敗'
        // 處理驗證錯誤詳情
        if (data?.errors) {
          handleValidationErrors(data.errors)
        }
        break
      case 429:
        errorMessage = '請求過於頻繁，請稍後再試'
        break
      case 500:
        errorMessage = '伺服器內部錯誤'
        break
      case 502:
        errorMessage = '網關錯誤'
        break
      case 503:
        errorMessage = '服務暫時不可用'
        break
      default:
        errorMessage = data?.message || `請求失敗 (${status})`
    }
  } else if (message.includes('Network Error')) {
    // 網路錯誤
    errorMessage = '網路連線失敗，請檢查網路狀態'
    errorCode = 'NETWORK_ERROR'
  } else if (message.includes('timeout')) {
    // 超時錯誤
    errorMessage = '請求超時，請稍後再試'
    errorCode = 'TIMEOUT_ERROR'
  }
  
  // 顯示錯誤訊息
  feedbackStore.showError(errorMessage, {
    errorCode,
    endpoint
  })
  
  // 記錄錯誤詳情
  feedbackStore.trackUserAction('api_error', {
    endpoint,
    status: response?.status,
    errorCode,
    message: errorMessage,
    originalError: message
  })
}

// 處理驗證錯誤
const handleValidationErrors = (errors) => {
  if (typeof errors === 'object') {
    Object.entries(errors).forEach(([field, messages]) => {
      const errorMessages = Array.isArray(messages) ? messages : [messages]
      errorMessages.forEach(msg => {
        feedbackStore.showError(`${field}: ${msg}`, {
          errorCode: 'VALIDATION_ERROR',
          field
        })
      })
    })
  }
}

// 獲取操作訊息
const getOperationMessage = (endpoint, method) => {
  const operationMap = {
    // 用戶管理
    'users': {
      'POST': '用戶創建成功',
      'PUT': '用戶資料更新成功',
      'DELETE': '用戶刪除成功'
    },
    // 餐廳管理
    'restaurants': {
      'POST': '餐廳創建成功',
      'PUT': '餐廳資料更新成功',
      'DELETE': '餐廳刪除成功'
    },
    // 預約管理
    'reservations': {
      'POST': '預約創建成功',
      'PUT': '預約更新成功',
      'DELETE': '預約取消成功'
    },
    // 通知管理
    'notifications': {
      'POST': '通知發送成功',
      'PUT': '通知更新成功',
      'DELETE': '通知刪除成功'
    }
  }
  
  // 嘗試匹配端點
  for (const [key, messages] of Object.entries(operationMap)) {
    if (endpoint.includes(key)) {
      return messages[method?.toUpperCase()]
    }
  }
  
  return null
}

// 創建帶有反饋的 API 調用包裝器
export const createApiWithFeedback = (baseConfig = {}) => {
  const api = axios.create(baseConfig)
  
  // 為這個實例添加攔截器
  api.interceptors.request.use(
    (config) => {
      config.metadata = { startTime: Date.now() }
      return config
    }
  )
  
  api.interceptors.response.use(
    (response) => {
      const responseTime = Date.now() - response.config.metadata.startTime
      const endpoint = getEndpointName(response.config.url)
      
      if (feedbackStore) {
        feedbackStore.trackApiResponse(endpoint, responseTime, 'success')
      }
      
      return response
    },
    (error) => {
      const responseTime = error.config?.metadata?.startTime 
        ? Date.now() - error.config.metadata.startTime 
        : 0
      
      const endpoint = getEndpointName(error.config?.url)
      
      if (feedbackStore && responseTime > 0) {
        feedbackStore.trackApiResponse(endpoint, responseTime, 'error')
      }
      
      return Promise.reject(error)
    }
  )
  
  return api
}

// 手動觸發反饋的工具函數
export const triggerFeedback = {
  success: (message, options = {}) => {
    if (feedbackStore) {
      feedbackStore.showSuccess(message, options)
    }
  },
  
  error: (message, options = {}) => {
    if (feedbackStore) {
      feedbackStore.showError(message, options)
    }
  },
  
  warning: (message, options = {}) => {
    if (feedbackStore) {
      feedbackStore.showWarning(message, options)
    }
  },
  
  info: (message, options = {}) => {
    if (feedbackStore) {
      feedbackStore.showInfo(message, options)
    }
  },
  
  notification: (title, message, type = 'info', options = {}) => {
    if (feedbackStore) {
      feedbackStore.showNotification(title, message, type, options)
    }
  }
}

// 性能監控工具
export const performanceMonitor = {
  startTiming: (key) => {
    const startTime = performance.now()
    return {
      end: () => {
        const duration = performance.now() - startTime
        if (feedbackStore) {
          feedbackStore.trackUserAction('performance_timing', {
            key,
            duration
          })
        }
        return duration
      }
    }
  },
  
  trackPageLoad: (pageName) => {
    if (feedbackStore) {
      const loadTime = performance.now()
      feedbackStore.trackPageLoad(pageName, loadTime)
    }
  },
  
  trackUserInteraction: (action, data = {}) => {
    if (feedbackStore) {
      feedbackStore.trackUserAction(action, data)
    }
  }
}

export default {
  initializeFeedbackInterceptor,
  createApiWithFeedback,
  triggerFeedback,
  performanceMonitor
}