// 統一的錯誤處理系統

import { ElMessage, ElNotification } from 'element-plus'
import { useRouter } from 'vue-router'

// 錯誤類型定義
export const ERROR_TYPES = {
  // 網路錯誤
  NETWORK_ERROR: 'NETWORK_ERROR',
  TIMEOUT_ERROR: 'TIMEOUT_ERROR',
  CONNECTION_ERROR: 'CONNECTION_ERROR',
  
  // HTTP 錯誤
  BAD_REQUEST: 'BAD_REQUEST', // 400
  UNAUTHORIZED: 'UNAUTHORIZED', // 401
  FORBIDDEN: 'FORBIDDEN', // 403
  NOT_FOUND: 'NOT_FOUND', // 404
  METHOD_NOT_ALLOWED: 'METHOD_NOT_ALLOWED', // 405
  CONFLICT: 'CONFLICT', // 409
  VALIDATION_ERROR: 'VALIDATION_ERROR', // 422
  TOO_MANY_REQUESTS: 'TOO_MANY_REQUESTS', // 429
  SERVER_ERROR: 'SERVER_ERROR', // 500
  BAD_GATEWAY: 'BAD_GATEWAY', // 502
  SERVICE_UNAVAILABLE: 'SERVICE_UNAVAILABLE', // 503
  
  // 業務邏輯錯誤
  BUSINESS_ERROR: 'BUSINESS_ERROR',
  VALIDATION_FAILED: 'VALIDATION_FAILED',
  PERMISSION_DENIED: 'PERMISSION_DENIED',
  RESOURCE_NOT_FOUND: 'RESOURCE_NOT_FOUND',
  OPERATION_FAILED: 'OPERATION_FAILED',
  
  // 系統錯誤
  SYSTEM_ERROR: 'SYSTEM_ERROR',
  DATABASE_ERROR: 'DATABASE_ERROR',
  CACHE_ERROR: 'CACHE_ERROR',
  
  // 用戶錯誤
  USER_INPUT_ERROR: 'USER_INPUT_ERROR',
  FILE_UPLOAD_ERROR: 'FILE_UPLOAD_ERROR',
  
  // 未知錯誤
  UNKNOWN_ERROR: 'UNKNOWN_ERROR'
}

// 錯誤嚴重程度
export const ERROR_SEVERITY = {
  LOW: 'low',
  MEDIUM: 'medium',
  HIGH: 'high',
  CRITICAL: 'critical'
}

// 錯誤類別
export class AppError extends Error {
  constructor(message, type = ERROR_TYPES.UNKNOWN_ERROR, severity = ERROR_SEVERITY.MEDIUM, details = {}) {
    super(message)
    this.name = 'AppError'
    this.type = type
    this.severity = severity
    this.details = details
    this.timestamp = new Date().toISOString()
    this.id = this.generateErrorId()
  }
  
  generateErrorId() {
    return `ERR_${Date.now()}_${Math.random().toString(36).substr(2, 9)}`
  }
  
  toJSON() {
    return {
      id: this.id,
      name: this.name,
      message: this.message,
      type: this.type,
      severity: this.severity,
      details: this.details,
      timestamp: this.timestamp,
      stack: this.stack
    }
  }
}

// HTTP 錯誤類別
export class HttpError extends AppError {
  constructor(message, status, type, details = {}) {
    super(message, type, ERROR_SEVERITY.MEDIUM, { ...details, status })
    this.name = 'HttpError'
    this.status = status
  }
}

// 業務邏輯錯誤類別
export class BusinessError extends AppError {
  constructor(message, code, details = {}) {
    super(message, ERROR_TYPES.BUSINESS_ERROR, ERROR_SEVERITY.LOW, { ...details, code })
    this.name = 'BusinessError'
    this.code = code
  }
}

// 驗證錯誤類別
export class ValidationError extends AppError {
  constructor(message, field, value, details = {}) {
    super(message, ERROR_TYPES.VALIDATION_FAILED, ERROR_SEVERITY.LOW, { ...details, field, value })
    this.name = 'ValidationError'
    this.field = field
    this.value = value
  }
}

// 權限錯誤類別
export class PermissionError extends AppError {
  constructor(message, requiredRole, userRoles = [], details = {}) {
    super(message, ERROR_TYPES.PERMISSION_DENIED, ERROR_SEVERITY.MEDIUM, { 
      ...details, 
      requiredRole, 
      userRoles 
    })
    this.name = 'PermissionError'
    this.requiredRole = requiredRole
    this.userRoles = userRoles
  }
}

// 錯誤處理器類別
export class ErrorHandler {
  constructor() {
    this.errorLog = []
    this.maxLogSize = 100
    this.reportingEnabled = true
    this.router = null
  }
  
  // 設定路由器
  setRouter(router) {
    this.router = router
  }
  
  // 處理錯誤
  handle(error, context = {}) {
    const processedError = this.processError(error, context)
    
    // 記錄錯誤
    this.logError(processedError)
    
    // 顯示用戶友好的錯誤訊息
    this.showUserMessage(processedError)
    
    // 處理特殊錯誤類型
    this.handleSpecialCases(processedError)
    
    // 回報錯誤 (如果啟用)
    if (this.reportingEnabled) {
      this.reportError(processedError)
    }
    
    return processedError
  }
  
  // 處理錯誤物件
  processError(error, context) {
    if (error instanceof AppError) {
      return { ...error.toJSON(), context }
    }
    
    // 處理 HTTP 錯誤
    if (error.response) {
      return this.processHttpError(error, context)
    }
    
    // 處理網路錯誤
    if (error.request) {
      return this.processNetworkError(error, context)
    }
    
    // 處理一般 JavaScript 錯誤
    return this.processJavaScriptError(error, context)
  }
  
  // 處理 HTTP 錯誤
  processHttpError(error, context) {
    const status = error.response.status
    const data = error.response.data || {}
    
    let type = ERROR_TYPES.SERVER_ERROR
    let severity = ERROR_SEVERITY.MEDIUM
    
    switch (status) {
      case 400:
        type = ERROR_TYPES.BAD_REQUEST
        severity = ERROR_SEVERITY.LOW
        break
      case 401:
        type = ERROR_TYPES.UNAUTHORIZED
        severity = ERROR_SEVERITY.MEDIUM
        break
      case 403:
        type = ERROR_TYPES.FORBIDDEN
        severity = ERROR_SEVERITY.MEDIUM
        break
      case 404:
        type = ERROR_TYPES.NOT_FOUND
        severity = ERROR_SEVERITY.LOW
        break
      case 422:
        type = ERROR_TYPES.VALIDATION_ERROR
        severity = ERROR_SEVERITY.LOW
        break
      case 429:
        type = ERROR_TYPES.TOO_MANY_REQUESTS
        severity = ERROR_SEVERITY.MEDIUM
        break
      case 500:
        type = ERROR_TYPES.SERVER_ERROR
        severity = ERROR_SEVERITY.HIGH
        break
      case 502:
        type = ERROR_TYPES.BAD_GATEWAY
        severity = ERROR_SEVERITY.HIGH
        break
      case 503:
        type = ERROR_TYPES.SERVICE_UNAVAILABLE
        severity = ERROR_SEVERITY.HIGH
        break
    }
    
    return new HttpError(
      data.message || error.message || this.getDefaultMessage(type),
      status,
      type,
      { ...data, context, originalError: error }
    ).toJSON()
  }
  
  // 處理網路錯誤
  processNetworkError(error, context) {
    let type = ERROR_TYPES.NETWORK_ERROR
    
    if (error.code === 'ECONNABORTED') {
      type = ERROR_TYPES.TIMEOUT_ERROR
    } else if (error.code === 'NETWORK_ERROR') {
      type = ERROR_TYPES.CONNECTION_ERROR
    }
    
    return new AppError(
      this.getDefaultMessage(type),
      type,
      ERROR_SEVERITY.MEDIUM,
      { context, originalError: error }
    ).toJSON()
  }
  
  // 處理 JavaScript 錯誤
  processJavaScriptError(error, context) {
    let message = error.message || '發生未知錯誤';
    if (typeof error === 'object' && error !== null && !error.message) {
      try {
        message = JSON.stringify(error, Object.getOwnPropertyNames(error));
      } catch (e) {
        message = '無法序列化的錯誤物件';
      }
    }

    return new AppError(
      message,
      ERROR_TYPES.SYSTEM_ERROR,
      ERROR_SEVERITY.MEDIUM,
      { context, originalError: error, stack: error.stack }
    ).toJSON()
  }
  
  // 記錄錯誤
  logError(error) {
    console.error('Error:', error)
    
    this.errorLog.unshift(error)
    
    // 限制日誌大小
    if (this.errorLog.length > this.maxLogSize) {
      this.errorLog = this.errorLog.slice(0, this.maxLogSize)
    }
  }
  
  // 顯示用戶訊息
  showUserMessage(error) {
    const message = this.getUserFriendlyMessage(error)
    
    switch (error.severity) {
      case ERROR_SEVERITY.LOW:
        ElMessage.warning(message)
        break
      case ERROR_SEVERITY.MEDIUM:
        ElMessage.error(message)
        break
      case ERROR_SEVERITY.HIGH:
      case ERROR_SEVERITY.CRITICAL:
        ElNotification.error({
          title: '系統錯誤',
          message: message,
          duration: 0 // 不自動關閉
        })
        break
      default:
        ElMessage.error(message)
    }
  }
  
  // 處理特殊情況
  handleSpecialCases(error) {
    switch (error.type) {
      case ERROR_TYPES.UNAUTHORIZED:
        this.handleUnauthorized(error)
        break
      case ERROR_TYPES.FORBIDDEN:
        this.handleForbidden(error)
        break
      case ERROR_TYPES.NOT_FOUND:
        this.handleNotFound(error)
        break
      case ERROR_TYPES.SERVICE_UNAVAILABLE:
        this.handleServiceUnavailable(error)
        break
    }
  }
  
  // 處理未授權錯誤
  handleUnauthorized(error) {
    // 清除用戶資料
    localStorage.removeItem('token')
    localStorage.removeItem('user')
    
    // 重定向到登入頁面
    if (this.router) {
      this.router.push('/login')
    }
  }
  
  // 處理權限不足錯誤
  handleForbidden(error) {
    if (this.router) {
      this.router.push('/error/unauthorized')
    }
  }
  
  // 處理資源不存在錯誤
  handleNotFound(error) {
    if (this.router && error.context?.isPageError) {
      this.router.push('/error/not-found')
    }
  }
  
  // 處理服務不可用錯誤
  handleServiceUnavailable(error) {
    if (this.router) {
      this.router.push('/maintenance')
    }
  }
  
  // 獲取用戶友好的錯誤訊息
  getUserFriendlyMessage(error) {
    const messageMap = {
      [ERROR_TYPES.NETWORK_ERROR]: '網路連線異常，請檢查您的網路設定',
      [ERROR_TYPES.TIMEOUT_ERROR]: '請求逾時，請稍後再試',
      [ERROR_TYPES.CONNECTION_ERROR]: '無法連接到伺服器，請稍後再試',
      [ERROR_TYPES.UNAUTHORIZED]: '您的登入已過期，請重新登入',
      [ERROR_TYPES.FORBIDDEN]: '您沒有權限執行此操作',
      [ERROR_TYPES.NOT_FOUND]: '找不到請求的資源',
      [ERROR_TYPES.VALIDATION_ERROR]: '輸入資料格式不正確',
      [ERROR_TYPES.TOO_MANY_REQUESTS]: '請求過於頻繁，請稍後再試',
      [ERROR_TYPES.SERVER_ERROR]: '伺服器發生錯誤，請稍後再試',
      [ERROR_TYPES.SERVICE_UNAVAILABLE]: '服務暫時不可用，請稍後再試'
    }
    
    return error.message || messageMap[error.type] || '發生未知錯誤，請稍後再試'
  }
  
  // 獲取預設錯誤訊息
  getDefaultMessage(type) {
    const messageMap = {
      [ERROR_TYPES.NETWORK_ERROR]: '網路連線錯誤',
      [ERROR_TYPES.TIMEOUT_ERROR]: '請求逾時',
      [ERROR_TYPES.CONNECTION_ERROR]: '連線錯誤',
      [ERROR_TYPES.BAD_REQUEST]: '請求參數錯誤',
      [ERROR_TYPES.UNAUTHORIZED]: '未授權訪問',
      [ERROR_TYPES.FORBIDDEN]: '權限不足',
      [ERROR_TYPES.NOT_FOUND]: '資源不存在',
      [ERROR_TYPES.VALIDATION_ERROR]: '資料驗證失敗',
      [ERROR_TYPES.TOO_MANY_REQUESTS]: '請求過於頻繁',
      [ERROR_TYPES.SERVER_ERROR]: '伺服器內部錯誤',
      [ERROR_TYPES.BAD_GATEWAY]: '閘道錯誤',
      [ERROR_TYPES.SERVICE_UNAVAILABLE]: '服務不可用'
    }
    
    return messageMap[type] || '未知錯誤'
  }
  
  // 回報錯誤
  async reportError(error) {
    try {
      // 只回報嚴重錯誤
      if (error.severity === ERROR_SEVERITY.HIGH || error.severity === ERROR_SEVERITY.CRITICAL) {
        await fetch('/api/errors/report', {
          method: 'POST',
          headers: {
            'Content-Type': 'application/json'
          },
          body: JSON.stringify({
            error: error,
            userAgent: navigator.userAgent,
            url: window.location.href,
            timestamp: new Date().toISOString()
          })
        })
      }
    } catch (reportError) {
      console.warn('Failed to report error:', reportError)
    }
  }
  
  // 獲取錯誤日誌
  getErrorLog() {
    return [...this.errorLog]
  }
  
  // 清除錯誤日誌
  clearErrorLog() {
    this.errorLog = []
  }
  
  // 啟用/停用錯誤回報
  setReporting(enabled) {
    this.reportingEnabled = enabled
  }
}

// 建立全域錯誤處理器實例
export const errorHandler = new ErrorHandler()

// 便利函數
export const handleError = (error, context) => {
  return errorHandler.handle(error, context)
}

export const createError = (message, type, severity, details) => {
  return new AppError(message, type, severity, details)
}

export const createHttpError = (message, status, type, details) => {
  return new HttpError(message, status, type, details)
}

export const createBusinessError = (message, code, details) => {
  return new BusinessError(message, code, details)
}

export const createValidationError = (message, field, value, details) => {
  return new ValidationError(message, field, value, details)
}

export const createPermissionError = (message, requiredRole, userRoles, details) => {
  return new PermissionError(message, requiredRole, userRoles, details)
}

export const parseError = (error, context = '') => {
  if (error instanceof AppError) {
    return {
      type: error.type,
      message: error.message,
      details: error.details,
      context
    }
  }
  if (error && error.response && error.response.data) {
    return {
      type: error.response.data.type || 'API_ERROR',
      message: error.response.data.message || error.message,
      details: error.response.data,
      context
    }
  }
  return {
    type: 'UNKNOWN_ERROR',
    message: error?.message || '未知錯誤',
    details: error,
    context
  }
}

// Vue 插件
export const ErrorHandlerPlugin = {
  install(app, options = {}) {
    // 設定全域錯誤處理器
    app.config.errorHandler = (error, instance, info) => {
      handleError(error, { component: instance?.$options.name, info })
    }
    
    // 設定全域屬性
    app.config.globalProperties.$handleError = handleError
    app.config.globalProperties.$createError = createError
    
    // 提供錯誤處理器
    app.provide('errorHandler', errorHandler)
  }
}

export const handleComponentError = (error, operation = '', options = {}) => {
  const context = { operation, ...options }
  return handleError(error, context)
}

export const handleLoadingError = (error, context = '') => {
  return handleError(error, context || '載入資料時發生錯誤')
}

export const handleStoreError = (error, context = '') => {
  return handleError(error, context || 'Store 操作時發生錯誤')
}

// 顯示成功訊息
export const showSuccessMessage = (message, duration = 3000) => {
  ElMessage.success({
    message: message,
    duration: duration,
    showClose: true,
  })
}

// 處理與預約相關的錯誤
export const handleReservationError = (error, operation = '操作') => {
  const parsedError = parseError(error)
  const errorMessage = `預約${operation}失敗：${parsedError.message}`
  
  handleError(new AppError(errorMessage, parsedError.type, ERROR_SEVERITY.MEDIUM, parsedError.details))
}

// 處理網路錯誤並提供重試選項
export const handleNetworkErrorWithRetry = (error, retryCallback) => {
  const parsedError = parseError(error)
  
  if (
    parsedError.type === ERROR_TYPES.NETWORK_ERROR ||
    parsedError.type === ERROR_TYPES.TIMEOUT_ERROR ||
    parsedError.type === ERROR_TYPES.CONNECTION_ERROR
  ) {
    ElMessageBox.confirm(
      `${parsedError.message}。是否要重試？`, 
      '網路錯誤', 
      {
        confirmButtonText: '重試',
        cancelButtonText: '取消',
        type: 'warning',
      }
    ).then(() => {
      if (retryCallback && typeof retryCallback === 'function') {
        retryCallback()
      }
    }).catch(() => {
      // User cancelled the retry
    });
  } else {
    // For other errors, just handle them normally
    handleError(error)
  }
}


export default {
  ErrorHandler,
  AppError,
  HttpError,
  BusinessError,
  ValidationError,
  PermissionError,
  ERROR_TYPES,
  ERROR_SEVERITY,
  errorHandler,
  handleError,
  createError,
  createHttpError,
  createBusinessError,
  createValidationError,
  createPermissionError,
  ErrorHandlerPlugin,
  parseError,
  handleComponentError,
  handleLoadingError,
  handleStoreError,
  showSuccessMessage,
  handleReservationError,
  handleNetworkErrorWithRetry,
}
''