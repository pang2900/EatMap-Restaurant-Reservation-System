import { ref, computed, onMounted, onUnmounted, watch } from 'vue'
import { ElMessage, ElLoading } from 'element-plus'
import { useMemberStore } from '@/stores/member'
import { useAuthStore } from '@/stores/auth'
import { useRouter } from 'vue-router'

/**
 * 會員數據整合 Composable
 * 提供統一的會員數據獲取、處理和狀態管理
 * 
 * @param {Object} options 配置選項
 * @param {boolean} options.autoFetch 是否自動獲取數據
 * @param {boolean} options.showErrorMessage 是否顯示錯誤訊息
 * @param {number} options.retryAttempts 重試次數
 * @param {number} options.retryDelay 重試延遲(毫秒)
 * @param {boolean} options.useLoadingScreen 是否使用全屏載入
 * @param {boolean} options.prefetchAll 是否預先獲取所有數據
 * @param {boolean} options.autoRefresh 是否自動刷新數據
 * @param {number} options.refreshInterval 自動刷新間隔(毫秒)
 * @returns {Object} 會員數據和操作方法
 */
export function useMemberData(options = {}) {
  const {
    autoFetch = true,
    showErrorMessage = true,
    retryAttempts = 3,
    retryDelay = 1000,
    useLoadingScreen = false,
    prefetchAll = false,
    autoRefresh = false,
    refreshInterval = 5 * 60 * 1000, // 5 minutes default
    loadingText = '載入會員資料中...'
  } = options
  
  const memberStore = useMemberStore()
  const authStore = useAuthStore()
  const router = useRouter()
  
  // Local state
  const error = ref(null)
  const retryCount = ref(0)
  const lastFetchTime = ref(null)
  const dataStatus = ref({
    profile: 'idle', // idle, loading, success, error
    reservations: 'idle',
    comments: 'idle',
    pointLogs: 'idle'
  })
  const loadingInstance = ref(null)
  
  // Computed states
  const isLoading = computed(() => memberStore.isLoadingAny)
  const hasError = computed(() => !!error.value)
  const canRetry = computed(() => retryCount.value < retryAttempts)
  const isDataReady = computed(() => {
    return Object.values(dataStatus.value).every(status => status === 'success')
  })
  
  // 顯示全屏載入
  const showLoading = () => {
    if (useLoadingScreen && !loadingInstance.value) {
      loadingInstance.value = ElLoading.service({
        lock: true,
        text: loadingText,
        background: 'rgba(255, 255, 255, 0.8)'
      })
    }
  }
  
  // 隱藏全屏載入
  const hideLoading = () => {
    if (loadingInstance.value) {
      loadingInstance.value.close()
      loadingInstance.value = null
    }
  }
  
  // Error handling
  const handleError = (err, context = '') => {
    console.error(`Member data error ${context}:`, err)
    error.value = err
    
    if (showErrorMessage) {
      const message = typeof err === 'string' ? err : err.message || '載入會員資料失敗'
      ElMessage.error(message)
    }
    
    // 處理特定錯誤
    if (err?.response?.status === 401) {
      // 登入過期，重定向到登入頁
      authStore.logout()
      router.push('/login')
    }
  }
  
  // Retry mechanism with exponential backoff
  const retry = async () => {
    if (!canRetry.value) {
      return { success: false, message: '重試次數已達上限' }
    }
    
    retryCount.value++
    error.value = null
    
    // 指數退避算法，每次重試延遲時間增加
    const backoffDelay = retryDelay * Math.pow(2, retryCount.value - 1)
    
    // Add delay before retry
    if (backoffDelay > 0) {
      await new Promise(resolve => setTimeout(resolve, backoffDelay))
    }
    
    return await fetchMemberData(true)
  }
  
  // Main fetch function with optimized loading
  const fetchMemberData = async (force = false) => {
    if (!authStore.isAuthenticated) {
      const authError = '用戶未登入'
      handleError(authError, 'authentication check')
      return { success: false, message: authError }
    }
    
    try {
      error.value = null
      showLoading()
      
      const result = await memberStore.fetchAllMemberData(force)
      
      if (result.success) {
        retryCount.value = 0
        lastFetchTime.value = Date.now()
        
        // 更新所有數據狀態為成功
        Object.keys(dataStatus.value).forEach(key => {
          dataStatus.value[key] = 'success'
        })
        
        return { 
          success: true, 
          data: {
            profile: result.profile,
            stats: result.stats,
            activities: result.activities,
            reservations: result.reservations,
            comments: result.comments,
            pointLogs: result.pointLogs
          }
        }
      } else {
        const errorMessage = result.errors.length > 0 
          ? result.errors.join(', ') 
          : '載入會員資料失敗'
        handleError(errorMessage, 'fetch all data')
        return { success: false, message: errorMessage }
      }
    } catch (err) {
      handleError(err, 'fetch member data')
      return { success: false, message: err.message || '載入會員資料失敗' }
    } finally {
      hideLoading()
    }
  }
  
  // Fetch individual data types with status tracking
  const fetchProfile = async (force = false) => {
    try {
      dataStatus.value.profile = 'loading'
      const result = await memberStore.fetchProfile(force)
      
      if (result.success) {
        dataStatus.value.profile = 'success'
      } else {
        dataStatus.value.profile = 'error'
        handleError(result.message, 'fetch profile')
      }
      
      return result
    } catch (err) {
      dataStatus.value.profile = 'error'
      handleError(err, 'fetch profile')
      return { success: false, message: err.message }
    }
  }
  
  const fetchReservations = async (force = false) => {
    try {
      dataStatus.value.reservations = 'loading'
      const result = await memberStore.fetchReservations(force)
      
      if (result.success) {
        dataStatus.value.reservations = 'success'
      } else {
        dataStatus.value.reservations = 'error'
        handleError(result.message, 'fetch reservations')
      }
      
      return result
    } catch (err) {
      dataStatus.value.reservations = 'error'
      handleError(err, 'fetch reservations')
      return { success: false, message: err.message }
    }
  }
  
  const fetchComments = async (force = false) => {
    try {
      dataStatus.value.comments = 'loading'
      const result = await memberStore.fetchComments(force)
      
      if (result.success) {
        dataStatus.value.comments = 'success'
      } else {
        dataStatus.value.comments = 'error'
        handleError(result.message, 'fetch comments')
      }
      
      return result
    } catch (err) {
      dataStatus.value.comments = 'error'
      handleError(err, 'fetch comments')
      return { success: false, message: err.message }
    }
  }
  
  const fetchPointLogs = async (params = {}, force = false) => {
    try {
      dataStatus.value.pointLogs = 'loading'
      const result = await memberStore.fetchPoints(params, force)
      
      if (result.success) {
        dataStatus.value.pointLogs = 'success'
      } else {
        dataStatus.value.pointLogs = 'error'
        handleError(result.message, 'fetch point logs')
      }
      
      return result
    } catch (err) {
      dataStatus.value.pointLogs = 'error'
      handleError(err, 'fetch point logs')
      return { success: false, message: err.message }
    }
  }
  
  // 按需獲取數據 - 智能加載
  const fetchDataOnDemand = async (dataType, force = false) => {
    switch (dataType) {
      case 'profile':
        return await fetchProfile(force)
      case 'reservations':
        return await fetchReservations(force)
      case 'comments':
        return await fetchComments(force)
      case 'pointLogs':
        return await fetchPointLogs({}, force)
      case 'all':
        return await fetchMemberData(force)
      default:
        console.warn(`Unknown data type: ${dataType}`)
        return { success: false, message: `Unknown data type: ${dataType}` }
    }
  }
  
  // 批量獲取指定數據
  const fetchMultipleData = async (dataTypes = [], force = false) => {
    if (!Array.isArray(dataTypes) || dataTypes.length === 0) {
      return { success: false, message: '未指定數據類型' }
    }
    
    showLoading()
    
    try {
      const results = await Promise.allSettled(
        dataTypes.map(type => fetchDataOnDemand(type, force))
      )
      
      const errors = results
        .filter(result => result.status === 'rejected' || !result.value?.success)
        .map(result => result.reason || result.value?.message)
      
      return {
        success: errors.length === 0,
        errors,
        results: results.map(r => r.value)
      }
    } finally {
      hideLoading()
    }
  }
  
  // 刷新數據 - 強制重新獲取
  const refreshData = async (dataType = 'all') => {
    return await fetchDataOnDemand(dataType, true)
  }
  
  // 清除錯誤
  const clearError = () => {
    error.value = null
    retryCount.value = 0
  }
  
  // 自動刷新功能
  let refreshTimerId = null
  
  const startAutoRefresh = (interval = refreshInterval) => {
    if (refreshTimerId) {
      clearInterval(refreshTimerId)
    }
    
    refreshTimerId = setInterval(async () => {
      if (authStore.isAuthenticated && !isLoading.value) {
        await fetchMemberData(false) // 使用緩存如果可用
      }
    }, interval)
  }
  
  const stopAutoRefresh = () => {
    if (refreshTimerId) {
      clearInterval(refreshTimerId)
      refreshTimerId = null
    }
  }
  
  // 監聽認證狀態變化
  watch(() => authStore.isAuthenticated, (isAuthenticated) => {
    if (!isAuthenticated) {
      // 用戶登出，停止自動刷新
      stopAutoRefresh()
    } else if (autoRefresh) {
      // 用戶登入，啟動自動刷新
      startAutoRefresh()
    }
  })
  
  // 生命週期
  onMounted(async () => {
    if (autoFetch && authStore.isAuthenticated) {
      if (prefetchAll) {
        await fetchMemberData()
      } else {
        // 只獲取基本資料
        await fetchProfile()
      }
    }
    
    if (autoRefresh && authStore.isAuthenticated) {
      startAutoRefresh()
    }
  })
  
  onUnmounted(() => {
    stopAutoRefresh()
    hideLoading()
  })
  
  // 數據統計和分析
  const memberDataAnalytics = computed(() => {
    const stats = memberStore.memberStats
    
    return {
      ...stats,
      // 額外的統計數據
      pointsBalance: stats.totalPoints - stats.usedPoints,
      pointsUsageRate: stats.totalPoints > 0 ? (stats.usedPoints / stats.totalPoints) * 100 : 0,
      activityCount: memberStore.recentActivities.length,
      lastActivity: memberStore.recentActivities[0]?.time || null,
      // 活動類型分佈
      activityDistribution: memberStore.recentActivities.reduce((acc, activity) => {
        acc[activity.type] = (acc[activity.type] || 0) + 1
        return acc
      }, {})
    }
  })
  
  // 活動數據過濾和分組
  const getFilteredActivities = (filter = {}) => {
    const activities = memberStore.recentActivities
    
    if (!filter || Object.keys(filter).length === 0) {
      return activities
    }
    
    return activities.filter(activity => {
      let match = true
      
      if (filter.type && activity.type !== filter.type) {
        match = false
      }
      
      if (filter.dateFrom) {
        const activityDate = new Date(activity.time)
        const fromDate = new Date(filter.dateFrom)
        if (activityDate < fromDate) {
          match = false
        }
      }
      
      if (filter.dateTo) {
        const activityDate = new Date(activity.time)
        const toDate = new Date(filter.dateTo)
        if (activityDate > toDate) {
          match = false
        }
      }
      
      return match
    })
  }
  
  // 數據分組函數
  const groupActivitiesByDate = (activities) => {
    return activities.reduce((groups, activity) => {
      const date = new Date(activity.time).toLocaleDateString('zh-TW')
      if (!groups[date]) {
        groups[date] = []
      }
      groups[date].push(activity)
      return groups
    }, {})
  }
  
  return {
    // 狀態
    error,
    isLoading,
    hasError,
    canRetry,
    lastFetchTime,
    dataStatus,
    isDataReady,
    
    // 數據
    profile: computed(() => memberStore.profile),
    reservations: computed(() => memberStore.reservations),
    comments: computed(() => memberStore.comments),
    pointLogs: computed(() => memberStore.pointLogs),
    memberStats: computed(() => memberStore.memberStats),
    recentActivities: computed(() => memberStore.recentActivities),
    memberDataAnalytics,
    
    // 數據操作
    fetchMemberData,
    fetchProfile,
    fetchReservations,
    fetchComments,
    fetchPointLogs,
    fetchDataOnDemand,
    fetchMultipleData,
    refreshData,
    retry,
    clearError,
    
    // 數據處理
    getFilteredActivities,
    groupActivitiesByDate,
    
    // 自動刷新
    startAutoRefresh,
    stopAutoRefresh
  }
}