import { ref, computed, onMounted, onUnmounted } from 'vue'
import { ElMessage } from 'element-plus'
import api from '@/api/api'

/**
 * 統一監控組合式函數
 * 整合用戶報表和系統監控的真實數據 API
 */
export function useUnifiedMonitoring(options = {}) {
  const {
    autoRefresh = false,
    refreshInterval = 30000, // 30秒
    showErrorMessage = true
  } = options

  // ===== 響應式狀態 =====
  const isLoading = ref(false)
  const isInitialLoading = ref(true)
  const error = ref(null)
  const lastUpdated = ref(null)
  
  // 用戶數據
  const userMetrics = ref({
    totalUsers: 0,
    newUsersToday: 0,
    activeUsers: 0,
    tempUsers: 0,
    blockedUsers: 0
  })
  
  const userLevelDistribution = ref([])
  const userRegistrationTrend = ref([])
  const topActiveUsers = ref([])
  
  // 系統數據
  const systemMetrics = ref({
    cpuUsage: 0,
    memoryUsage: 0,
    activeUsers: 0,
    todayNewMembers: 0,
    todayReservations: 0,
    totalMembers: 0,
    totalReservations: 0,
    systemHealth: 'loading'
  })
  
  const systemStatus = ref({
    uptime: '載入中...',
    serverTime: null,
    databaseConnection: false,
    services: []
  })
  
  const databaseInfo = ref({
    databaseName: '',
    totalSizeMB: 0,
    usedSizeMB: 0,
    displaySize: '載入中...',
    usagePercentage: 0
  })
  
  const systemAlerts = ref([])

  // ===== 計算屬性 =====
  const unifiedMetrics = computed(() => ({
    // 關鍵指標卡片數據
    keyMetrics: {
      totalUsers: userMetrics.value.totalUsers,
      activeUsers: Math.max(userMetrics.value.activeUsers, systemMetrics.value.activeUsers),
      newUsersToday: Math.max(userMetrics.value.newUsersToday, systemMetrics.value.todayNewMembers),
      systemHealth: systemMetrics.value.systemHealth,
      cpuUsage: systemMetrics.value.cpuUsage,
      memoryUsage: systemMetrics.value.memoryUsage,
      databaseSize: databaseInfo.value.displaySize
    },
    
    // 用戶分析數據
    userAnalysis: {
      overview: userMetrics.value,
      levelDistribution: userLevelDistribution.value,
      registrationTrend: userRegistrationTrend.value,
      topActiveUsers: topActiveUsers.value
    },
    
    // 系統性能數據
    systemPerformance: {
      metrics: systemMetrics.value,
      status: systemStatus.value,
      database: databaseInfo.value,
      alerts: systemAlerts.value
    }
  }))

  const systemHealthStatus = computed(() => {
    const health = systemMetrics.value.systemHealth
    const cpuUsage = systemMetrics.value.cpuUsage
    const memoryUsage = systemMetrics.value.memoryUsage
    
    if (health === 'critical' || cpuUsage > 90 || memoryUsage > 95) {
      return { status: 'critical', text: '嚴重', color: 'danger' }
    } else if (health === 'warning' || cpuUsage > 70 || memoryUsage > 80) {
      return { status: 'warning', text: '警告', color: 'warning' }
    } else if (health === 'caution' || cpuUsage > 50 || memoryUsage > 60) {
      return { status: 'caution', text: '注意', color: 'info' }
    } else if (health === 'healthy') {
      return { status: 'healthy', text: '正常', color: 'success' }
    } else {
      return { status: 'loading', text: '載入中', color: 'info' }
    }
  })

  const criticalAlertsCount = computed(() => {
    return systemAlerts.value.filter(alert => alert.severity === 'critical').length
  })

  const warningAlertsCount = computed(() => {
    return systemAlerts.value.filter(alert => alert.severity === 'warning').length
  })

  // ===== API 調用方法 =====
  
  /**
   * 獲取用戶統計概覽
   */
  const fetchUserOverview = async () => {
    try {
      const response = await api.get('/admin/reports/users/overview')
      if (response.data.success) {
        userMetrics.value = response.data.data
      }
    } catch (err) {
      console.error('獲取用戶概覽失敗:', err)
      throw new Error('獲取用戶統計失敗')
    }
  }

  /**
   * 獲取用戶等級分布
   */
  const fetchUserLevelDistribution = async () => {
    try {
      const response = await api.get('/admin/reports/users/level-distribution')
      if (response.data.success) {
        userLevelDistribution.value = response.data.data
      }
    } catch (err) {
      console.error('獲取用戶等級分布失敗:', err)
      throw new Error('獲取用戶等級分布失敗')
    }
  }

  /**
   * 獲取用戶註冊趨勢
   */
  const fetchUserRegistrationTrend = async (days = 30) => {
    try {
      const response = await api.get('/admin/reports/users/registration-trend', {
        params: { days }
      })
      if (response.data.success) {
        userRegistrationTrend.value = response.data.data
      }
    } catch (err) {
      console.error('獲取註冊趨勢失敗:', err)
      throw new Error('獲取註冊趨勢失敗')
    }
  }

  /**
   * 獲取最活躍用戶
   */
  const fetchTopActiveUsers = async (limit = 10) => {
    try {
      const response = await api.get('/admin/reports/users/top-active-users', {
        params: { limit }
      })
      if (response.data.success) {
        topActiveUsers.value = response.data.data
      }
    } catch (err) {
      console.error('獲取活躍用戶失敗:', err)
      throw new Error('獲取活躍用戶失敗')
    }
  }

  /**
   * 獲取系統指標
   */
  const fetchSystemMetrics = async () => {
    try {
      const response = await api.get('/admin/system/metrics')
      if (response.data.success) {
        systemMetrics.value = response.data.data
      }
    } catch (err) {
      console.error('獲取系統指標失敗:', err)
      throw new Error('獲取系統指標失敗')
    }
  }

  /**
   * 獲取系統狀態
   */
  const fetchSystemStatus = async () => {
    try {
      const response = await api.get('/admin/system/status')
      if (response.data.success) {
        systemStatus.value = response.data.data
      }
    } catch (err) {
      console.error('獲取系統狀態失敗:', err)
      throw new Error('獲取系統狀態失敗')
    }
  }

  /**
   * 獲取資料庫資訊
   */
  const fetchDatabaseInfo = async () => {
    try {
      const response = await api.get('/admin/system/database-size')
      if (response.data.success) {
        databaseInfo.value = response.data.data
      }
    } catch (err) {
      console.error('獲取資料庫資訊失敗:', err)
      throw new Error('獲取資料庫資訊失敗')
    }
  }

  /**
   * 獲取系統警報
   */
  const fetchSystemAlerts = async () => {
    try {
      const response = await api.get('/admin/system/alerts')
      if (response.data.success) {
        systemAlerts.value = response.data.data
      }
    } catch (err) {
      console.error('獲取系統警報失敗:', err)
      throw new Error('獲取系統警報失敗')
    }
  }

  /**
   * 獲取所有監控數據
   */
  const fetchAllData = async () => {
    isLoading.value = true
    error.value = null
    
    try {
      // 並行獲取所有數據以提高性能
      await Promise.all([
        fetchUserOverview(),
        fetchUserLevelDistribution(),
        fetchUserRegistrationTrend(),
        fetchTopActiveUsers(),
        fetchSystemMetrics(),
        fetchSystemStatus(),
        fetchDatabaseInfo(),
        fetchSystemAlerts()
      ])
      
      lastUpdated.value = new Date()
      
      if (showErrorMessage) {
        ElMessage.success('監控數據已更新')
      }
    } catch (err) {
      error.value = err.message
      if (showErrorMessage) {
        ElMessage.error(err.message)
      }
      throw err
    } finally {
      isLoading.value = false
      isInitialLoading.value = false
    }
  }

  /**
   * 刷新特定模組數據
   */
  const refreshUserData = async () => {
    try {
      await Promise.all([
        fetchUserOverview(),
        fetchUserLevelDistribution(),
        fetchUserRegistrationTrend(),
        fetchTopActiveUsers()
      ])
      ElMessage.success('用戶數據已更新')
    } catch (err) {
      ElMessage.error('更新用戶數據失敗')
    }
  }

  const refreshSystemData = async () => {
    try {
      await Promise.all([
        fetchSystemMetrics(),
        fetchSystemStatus(),
        fetchDatabaseInfo(),
        fetchSystemAlerts()
      ])
      ElMessage.success('系統數據已更新')
    } catch (err) {
      ElMessage.error('更新系統數據失敗')
    }
  }

  // ===== 自動刷新邏輯 =====
  let refreshTimer = null

  const startAutoRefresh = () => {
    if (refreshTimer) return
    
    refreshTimer = setInterval(async () => {
      try {
        await fetchAllData()
      } catch (err) {
        console.error('自動刷新失敗:', err)
      }
    }, refreshInterval)
  }

  const stopAutoRefresh = () => {
    if (refreshTimer) {
      clearInterval(refreshTimer)
      refreshTimer = null
    }
  }

  const toggleAutoRefresh = () => {
    if (refreshTimer) {
      stopAutoRefresh()
      return false
    } else {
      startAutoRefresh()
      return true
    }
  }

  // ===== 生命週期 =====
  onMounted(async () => {
    try {
      await fetchAllData()
      
      if (autoRefresh) {
        startAutoRefresh()
      }
    } catch (err) {
      console.error('初始化監控數據失敗:', err)
    }
  })

  onUnmounted(() => {
    stopAutoRefresh()
  })

  // ===== 返回的 API =====
  return {
    // 狀態
    isLoading,
    isInitialLoading,
    error,
    lastUpdated,
    
    // 數據
    userMetrics,
    userLevelDistribution,
    userRegistrationTrend,
    topActiveUsers,
    systemMetrics,
    systemStatus,
    databaseInfo,
    systemAlerts,
    
    // 計算屬性
    unifiedMetrics,
    systemHealthStatus,
    criticalAlertsCount,
    warningAlertsCount,
    
    // 方法
    fetchAllData,
    refreshUserData,
    refreshSystemData,
    fetchUserRegistrationTrend,
    
    // 自動刷新
    startAutoRefresh,
    stopAutoRefresh,
    toggleAutoRefresh
  }
}