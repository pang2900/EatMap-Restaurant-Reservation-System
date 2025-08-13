import { defineStore } from 'pinia'
import { ref, computed } from 'vue'
import { ElMessage, ElNotification } from 'element-plus'

export const useFeedbackStore = defineStore('feedback', () => {
  // 狀態管理
  const notifications = ref([])
  const userActions = ref([])
  const systemStats = ref({
    pageLoadTimes: [],
    apiResponseTimes: [],
    errorCounts: {},
    userInteractions: []
  })
  const performanceMetrics = ref({
    averageLoadTime: 0,
    averageApiTime: 0,
    errorRate: 0,
    totalInteractions: 0
  })

  // 計算屬性
  const unreadNotifications = computed(() => 
    notifications.value.filter(n => !n.read)
  )

  const recentActions = computed(() => 
    userActions.value.slice(-10).reverse()
  )

  // 即時操作反饋方法
  const showSuccess = (message, options = {}) => {
    const config = {
      message,
      type: 'success',
      duration: 3000,
      showClose: true,
      ...options
    }
    
    ElMessage.success(config)
    trackUserAction('success_feedback', { message, ...options })
  }

  const showError = (message, options = {}) => {
    const config = {
      message,
      type: 'error',
      duration: 5000,
      showClose: true,
      ...options
    }
    
    ElMessage.error(config)
    trackUserAction('error_feedback', { message, ...options })
    
    // 記錄錯誤統計
    const errorKey = options.errorCode || 'unknown'
    systemStats.value.errorCounts[errorKey] = (systemStats.value.errorCounts[errorKey] || 0) + 1
  }

  const showWarning = (message, options = {}) => {
    const config = {
      message,
      type: 'warning',
      duration: 4000,
      showClose: true,
      ...options
    }
    
    ElMessage.warning(config)
    trackUserAction('warning_feedback', { message, ...options })
  }

  const showInfo = (message, options = {}) => {
    const config = {
      message,
      type: 'info',
      duration: 3000,
      showClose: true,
      ...options
    }
    
    ElMessage.info(config)
    trackUserAction('info_feedback', { message, ...options })
  }

  // 通知系統
  const showNotification = (title, message, type = 'info', options = {}) => {
    const notification = {
      id: Date.now() + Math.random(),
      title,
      message,
      type,
      timestamp: new Date(),
      read: false,
      ...options
    }

    notifications.value.unshift(notification)
    
    ElNotification({
      title,
      message,
      type,
      duration: options.duration || 4500,
      position: options.position || 'top-right',
      showClose: true,
      ...options
    })

    trackUserAction('notification_shown', { title, type })
    
    // 限制通知數量，避免記憶體洩漏
    if (notifications.value.length > 100) {
      notifications.value = notifications.value.slice(0, 50)
    }

    return notification.id
  }

  // 標記通知為已讀
  const markNotificationRead = (notificationId) => {
    const notification = notifications.value.find(n => n.id === notificationId)
    if (notification) {
      notification.read = true
      trackUserAction('notification_read', { notificationId })
    }
  }

  // 清除所有通知
  const clearAllNotifications = () => {
    notifications.value = []
    trackUserAction('notifications_cleared')
  }

  // 用戶行為追蹤
  const trackUserAction = (action, data = {}) => {
    const actionRecord = {
      id: Date.now() + Math.random(),
      action,
      data,
      timestamp: new Date(),
      url: window.location.pathname,
      userAgent: navigator.userAgent
    }

    userActions.value.push(actionRecord)
    systemStats.value.userInteractions.push(actionRecord)

    // 限制記錄數量
    if (userActions.value.length > 1000) {
      userActions.value = userActions.value.slice(-500)
    }

    console.log('📊 User Action Tracked:', actionRecord)
  }

  // 頁面載入時間追蹤
  const trackPageLoad = (pageName, loadTime) => {
    const loadRecord = {
      page: pageName,
      loadTime,
      timestamp: new Date()
    }

    systemStats.value.pageLoadTimes.push(loadRecord)
    updatePerformanceMetrics()
    
    trackUserAction('page_load', loadRecord)

    // 如果載入時間超過 3 秒，顯示警告
    if (loadTime > 3000) {
      console.warn(`⚠️ 頁面載入較慢: ${pageName} (${loadTime}ms)`)
    }
  }

  // API 回應時間追蹤
  const trackApiResponse = (endpoint, responseTime, status = 'success') => {
    const apiRecord = {
      endpoint,
      responseTime,
      status,
      timestamp: new Date()
    }

    systemStats.value.apiResponseTimes.push(apiRecord)
    updatePerformanceMetrics()
    
    trackUserAction('api_call', apiRecord)

    // 如果 API 回應時間超過 2 秒，記錄警告
    if (responseTime > 2000) {
      console.warn(`⚠️ API 回應較慢: ${endpoint} (${responseTime}ms)`)
    }
  }

  // 更新性能指標
  const updatePerformanceMetrics = () => {
    const { pageLoadTimes, apiResponseTimes, errorCounts, userInteractions } = systemStats.value

    // 計算平均載入時間
    if (pageLoadTimes.length > 0) {
      const totalLoadTime = pageLoadTimes.reduce((sum, record) => sum + record.loadTime, 0)
      performanceMetrics.value.averageLoadTime = Math.round(totalLoadTime / pageLoadTimes.length)
    }

    // 計算平均 API 回應時間
    if (apiResponseTimes.length > 0) {
      const totalApiTime = apiResponseTimes.reduce((sum, record) => sum + record.responseTime, 0)
      performanceMetrics.value.averageApiTime = Math.round(totalApiTime / apiResponseTimes.length)
    }

    // 計算錯誤率
    const totalErrors = Object.values(errorCounts).reduce((sum, count) => sum + count, 0)
    const totalActions = userInteractions.length
    performanceMetrics.value.errorRate = totalActions > 0 ? (totalErrors / totalActions * 100).toFixed(2) : 0

    // 總互動次數
    performanceMetrics.value.totalInteractions = totalActions
  }

  // 載入狀態管理
  const loadingStates = ref(new Map())

  const setLoading = (key, isLoading = true, message = '載入中...') => {
    if (isLoading) {
      loadingStates.value.set(key, { loading: true, message, startTime: Date.now() })
    } else {
      const state = loadingStates.value.get(key)
      if (state) {
        const duration = Date.now() - state.startTime
        trackApiResponse(key, duration)
        loadingStates.value.delete(key)
      }
    }
  }

  const isLoading = (key) => {
    return loadingStates.value.has(key) && loadingStates.value.get(key).loading
  }

  const getLoadingMessage = (key) => {
    const state = loadingStates.value.get(key)
    return state ? state.message : ''
  }

  // 獲取系統使用統計
  const getUsageStats = () => {
    return {
      totalActions: userActions.value.length,
      totalNotifications: notifications.value.length,
      unreadCount: unreadNotifications.value.length,
      performanceMetrics: performanceMetrics.value,
      recentActions: recentActions.value,
      errorSummary: systemStats.value.errorCounts
    }
  }

  // 導出統計數據
  const exportStats = () => {
    const stats = {
      timestamp: new Date().toISOString(),
      userActions: userActions.value,
      notifications: notifications.value,
      systemStats: systemStats.value,
      performanceMetrics: performanceMetrics.value
    }

    const blob = new Blob([JSON.stringify(stats, null, 2)], { type: 'application/json' })
    const url = URL.createObjectURL(blob)
    const a = document.createElement('a')
    a.href = url
    a.download = `feedback-stats-${new Date().toISOString().split('T')[0]}.json`
    document.body.appendChild(a)
    a.click()
    document.body.removeChild(a)
    URL.revokeObjectURL(url)

    trackUserAction('stats_exported')
    showSuccess('統計數據已導出')
  }

  // 清除統計數據
  const clearStats = () => {
    userActions.value = []
    notifications.value = []
    systemStats.value = {
      pageLoadTimes: [],
      apiResponseTimes: [],
      errorCounts: {},
      userInteractions: []
    }
    performanceMetrics.value = {
      averageLoadTime: 0,
      averageApiTime: 0,
      errorRate: 0,
      totalInteractions: 0
    }
    loadingStates.value.clear()
    
    showSuccess('統計數據已清除')
  }

  return {
    // 狀態
    notifications,
    userActions,
    systemStats,
    performanceMetrics,
    loadingStates,

    // 計算屬性
    unreadNotifications,
    recentActions,

    // 即時反饋方法
    showSuccess,
    showError,
    showWarning,
    showInfo,

    // 通知系統
    showNotification,
    markNotificationRead,
    clearAllNotifications,

    // 行為追蹤
    trackUserAction,
    trackPageLoad,
    trackApiResponse,

    // 載入狀態
    setLoading,
    isLoading,
    getLoadingMessage,

    // 統計和分析
    getUsageStats,
    exportStats,
    clearStats,
    updatePerformanceMetrics
  }
})