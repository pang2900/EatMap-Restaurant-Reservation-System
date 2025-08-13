// src/composables/useSystemMonitoring.js
import { ref, computed, onMounted, onUnmounted } from 'vue'
import { ElMessage } from 'element-plus'
import { systemMonitoringApi } from '@/api/systemMonitoring'

/**
 * 系統監控組合式函數
 */
export function useSystemMonitoring(options = {}) {
  const {
    autoFetch = true,
    autoRefresh = false,
    refreshInterval = 30000,
    showErrorMessage = true
  } = options

  // 響應式狀態
  const isLoading = ref(false)
  const isInitialLoading = ref(false)
  const error = ref(null)
  const lastUpdated = ref(null)

  // 監控數據
  const metrics = ref({
    cpuUsage: 0,
    memoryUsage: 0,
    activeUsers: 0,
    todayNewMembers: 0,
    todayReservations: 0,
    totalMembers: 0,
    totalReservations: 0,
    systemHealth: 'unknown'
  })

  const alerts = ref([])
  const logs = ref([])

  // 自動刷新控制
  let refreshTimer = null
  const isAutoRefreshEnabled = ref(false)

  // 計算屬性
  const formattedMetrics = computed(() => ({
    cpuUsage: `${metrics.value.cpuUsage}%`,
    memoryUsage: `${metrics.value.memoryUsage}%`,
    activeUsers: metrics.value.activeUsers.toLocaleString(),
    todayNewMembers: metrics.value.todayNewMembers.toLocaleString(),
    todayReservations: metrics.value.todayReservations.toLocaleString(),
    totalMembers: metrics.value.totalMembers.toLocaleString(),
    totalReservations: metrics.value.totalReservations.toLocaleString()
  }))

  const systemHealthText = computed(() => {
    switch (metrics.value.systemHealth) {
      case 'healthy': return '正常'
      case 'caution': return '注意'
      case 'warning': return '警告'
      case 'critical': return '嚴重'
      default: return '未知'
    }
  })

  const systemHealthTagType = computed(() => {
    switch (metrics.value.systemHealth) {
      case 'healthy': return 'success'
      case 'caution': return 'info'
      case 'warning': return 'warning'
      case 'critical': return 'danger'
      default: return 'info'
    }
  })

  const criticalAlertsCount = computed(() => {
    return alerts.value.filter(alert => alert.severity === 'critical').length
  })

  const errorLogsCount = computed(() => {
    return logs.value.filter(log => log.level === 'error').length
  })

  const formattedLastUpdate = computed(() => {
    if (!lastUpdated.value) return '從未更新'
    return new Date(lastUpdated.value).toLocaleString('zh-TW')
  })

  // 方法
  const fetchMonitoringData = async () => {
    if (!isInitialLoading.value) {
      isLoading.value = true
    }
    error.value = null

    try {
      const result = await systemMonitoringApi.getSystemMonitoring()
      
      if (result.success) {
        metrics.value = result.data.metrics
        alerts.value = result.data.alerts || []
        logs.value = result.data.logs || []
        lastUpdated.value = result.data.lastUpdated || new Date()
      } else {
        throw new Error(result.error)
      }
    } catch (err) {
      error.value = err.message || '獲取監控數據失敗'
      if (showErrorMessage) {
        ElMessage.error(error.value)
      }
    } finally {
      isLoading.value = false
      isInitialLoading.value = false
    }
  }

  const fetchMetrics = async () => {
    try {
      const result = await systemMonitoringApi.getSystemMetrics()
      if (result.success) {
        metrics.value = result.data
        lastUpdated.value = new Date()
      } else {
        throw new Error(result.error)
      }
    } catch (err) {
      error.value = err.message || '獲取系統指標失敗'
      if (showErrorMessage) {
        ElMessage.error(error.value)
      }
    }
  }

  const fetchAlerts = async () => {
    try {
      const result = await systemMonitoringApi.getSystemAlerts()
      if (result.success) {
        alerts.value = result.data
      } else {
        throw new Error(result.error)
      }
    } catch (err) {
      error.value = err.message || '獲取系統警報失敗'
      if (showErrorMessage) {
        ElMessage.error(error.value)
      }
    }
  }

  const fetchLogs = async (limit = 50) => {
    try {
      const result = await systemMonitoringApi.getSystemLogs(limit)
      if (result.success) {
        logs.value = result.data
      } else {
        throw new Error(result.error)
      }
    } catch (err) {
      error.value = err.message || '獲取系統日誌失敗'
      if (showErrorMessage) {
        ElMessage.error(error.value)
      }
    }
  }

  const refreshAll = async () => {
    await fetchMonitoringData()
  }

  const startAutoRefresh = () => {
    if (refreshTimer) {
      clearInterval(refreshTimer)
    }
    
    refreshTimer = setInterval(async () => {
      await fetchMonitoringData()
    }, refreshInterval)
    
    isAutoRefreshEnabled.value = true
  }

  const stopAutoRefresh = () => {
    if (refreshTimer) {
      clearInterval(refreshTimer)
      refreshTimer = null
    }
    isAutoRefreshEnabled.value = false
  }

  const toggleAutoRefresh = () => {
    if (isAutoRefreshEnabled.value) {
      stopAutoRefresh()
    } else {
      startAutoRefresh()
    }
  }

  // 生命週期
  onMounted(async () => {
    if (autoFetch) {
      isInitialLoading.value = true
      await fetchMonitoringData()
    }
    
    if (autoRefresh) {
      startAutoRefresh()
    }
  })

  onUnmounted(() => {
    stopAutoRefresh()
  })

  return {
    // 狀態
    isLoading,
    isInitialLoading,
    error,
    lastUpdated,
    
    // 數據
    metrics,
    alerts,
    logs,
    
    // 計算屬性
    formattedMetrics,
    systemHealthText,
    systemHealthTagType,
    criticalAlertsCount,
    errorLogsCount,
    formattedLastUpdate,
    
    // 自動刷新
    isAutoRefreshEnabled,
    
    // 方法
    fetchMonitoringData,
    fetchMetrics,
    fetchAlerts,
    fetchLogs,
    refreshAll,
    startAutoRefresh,
    stopAutoRefresh,
    toggleAutoRefresh
  }
}

export default useSystemMonitoring