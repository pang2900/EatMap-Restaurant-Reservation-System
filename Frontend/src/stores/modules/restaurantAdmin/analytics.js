import { defineStore } from 'pinia'
import { ref, computed } from 'vue'
import api from '@/api/api'

export const useRestaurantAnalyticsStore = defineStore('restaurantAnalytics', () => {
  // 狀態
  const loading = ref(false)
  const error = ref(null)
  
  // 各種分析數據
  const revenueData = ref({})
  const reservationData = ref({})
  const customerData = ref({})
  const menuData = ref({})
  const operationalData = ref({})
  const comparisonData = ref({})
  
  // 日期範圍
  const dateRange = ref({
    start: new Date(Date.now() - 30 * 24 * 60 * 60 * 1000).toISOString().split('T')[0],
    end: new Date().toISOString().split('T')[0]
  })

  // 計算屬性
  const totalRevenue = computed(() => {
    return revenueData.value.total || 0
  })

  const totalOrders = computed(() => {
    return revenueData.value.totalOrders || 0
  })

  const averageOrderValue = computed(() => {
    const total = totalRevenue.value
    const orders = totalOrders.value
    return orders > 0 ? (total / orders).toFixed(2) : 0
  })

  const revenueGrowth = computed(() => {
    return revenueData.value.growth || 0
  })

  const totalReservations = computed(() => {
    return reservationData.value.total || 0
  })

  const completionRate = computed(() => {
    const total = totalReservations.value
    const completed = reservationData.value.completed || 0
    return total > 0 ? ((completed / total) * 100).toFixed(1) : 0
  })

  const totalCustomers = computed(() => {
    return customerData.value.total || 0
  })

  const newCustomers = computed(() => {
    return customerData.value.new || 0
  })

  const customerRetentionRate = computed(() => {
    const total = totalCustomers.value
    const returning = customerData.value.returning || 0
    return total > 0 ? ((returning / total) * 100).toFixed(1) : 0
  })

  const topDishes = computed(() => {
    return menuData.value.topDishes || []
  })

  const tableUtilization = computed(() => {
    return operationalData.value.tableUtilization || 0
  })

  const averageServiceTime = computed(() => {
    return operationalData.value.averageServiceTime || 0
  })

  // 動作
  const fetchRevenueData = async (restaurantId, params = {}) => {
    loading.value = true
    error.value = null
    
    try {
      // 調用真實 API
      const response = await api.get('/restaurant-admin/analytics/revenue', {
        params: {
          restaurantId,
          startDate: dateRange.value.start,
          endDate: dateRange.value.end,
          ...params
        }
      })
      
      if (response.data && response.data.success) {
        revenueData.value = response.data.data || {}
        return revenueData.value
      } else {
        revenueData.value = {}
        console.warn('API 響應格式異常:', response.data)
        return {}
      }
    } catch (err) {
      console.error('獲取營收數據失敗:', err)
      error.value = err.response?.data?.message || err.message || '獲取營收數據失敗'
      revenueData.value = {}
      throw err
    } finally {
      loading.value = false
    }
  }

  const fetchReservationData = async (restaurantId, params = {}) => {
    loading.value = true
    error.value = null
    
    try {
      // 調用真實 API
      const response = await api.get('/restaurant-admin/analytics/reservations', {
        params: {
          restaurantId,
          startDate: dateRange.value.start,
          endDate: dateRange.value.end,
          ...params
        }
      })
      
      if (response.data && response.data.success) {
        reservationData.value = response.data.data || {}
        return reservationData.value
      } else {
        reservationData.value = {}
        console.warn('API 響應格式異常:', response.data)
        return {}
      }
    } catch (err) {
      console.error('獲取預約數據失敗:', err)
      error.value = err.response?.data?.message || err.message || '獲取預約數據失敗'
      reservationData.value = {}
      throw err
    } finally {
      loading.value = false
    }
  }

  const fetchCustomerData = async (restaurantId, params = {}) => {
    loading.value = true
    error.value = null
    
    try {
      // 調用真實 API
      const response = await api.get('/restaurant-admin/analytics/customers', {
        params: {
          restaurantId,
          startDate: dateRange.value.start,
          endDate: dateRange.value.end,
          ...params
        }
      })
      
      if (response.data && response.data.success) {
        customerData.value = response.data.data || {}
        return customerData.value
      } else {
        customerData.value = {}
        console.warn('API 響應格式異常:', response.data)
        return {}
      }
    } catch (err) {
      console.error('獲取客戶數據失敗:', err)
      error.value = err.response?.data?.message || err.message || '獲取客戶數據失敗'
      customerData.value = {}
      throw err
    } finally {
      loading.value = false
    }
  }

  const fetchMenuData = async (restaurantId, params = {}) => {
    loading.value = true
    error.value = null
    
    try {
      // 調用真實 API
      const response = await api.get('/restaurant-admin/analytics/menu', {
        params: {
          restaurantId,
          startDate: dateRange.value.start,
          endDate: dateRange.value.end,
          ...params
        }
      })
      
      if (response.data && response.data.success) {
        menuData.value = response.data.data || {}
        return menuData.value
      } else {
        menuData.value = {}
        console.warn('API 響應格式異常:', response.data)
        return {}
      }
    } catch (err) {
      console.error('獲取菜單數據失敗:', err)
      error.value = err.response?.data?.message || err.message || '獲取菜單數據失敗'
      menuData.value = {}
      throw err
    } finally {
      loading.value = false
    }
  }

  const fetchOperationalData = async (restaurantId, params = {}) => {
    loading.value = true
    error.value = null
    
    try {
      // 調用真實 API
      const response = await api.get('/restaurant-admin/analytics/operational', {
        params: {
          restaurantId,
          startDate: dateRange.value.start,
          endDate: dateRange.value.end,
          ...params
        }
      })
      
      if (response.data && response.data.success) {
        operationalData.value = response.data.data || {}
        return operationalData.value
      } else {
        operationalData.value = {}
        console.warn('API 響應格式異常:', response.data)
        return {}
      }
    } catch (err) {
      console.error('獲取營運數據失敗:', err)
      error.value = err.response?.data?.message || err.message || '獲取營運數據失敗'
      operationalData.value = {}
      throw err
    } finally {
      loading.value = false
    }
  }

  const fetchComparisonData = async (restaurantId, params = {}) => {
    loading.value = true
    error.value = null
    
    try {
      // 調用真實 API
      const response = await api.get('/restaurant-admin/analytics/comparison', {
        params: {
          restaurantId,
          startDate: dateRange.value.start,
          endDate: dateRange.value.end,
          ...params
        }
      })
      
      if (response.data && response.data.success) {
        comparisonData.value = response.data.data || {}
        return comparisonData.value
      } else {
        comparisonData.value = {}
        console.warn('API 響應格式異常:', response.data)
        return {}
      }
    } catch (err) {
      console.error('獲取比較數據失敗:', err)
      error.value = err.response?.data?.message || err.message || '獲取比較數據失敗'
      comparisonData.value = {}
      throw err
    } finally {
      loading.value = false
    }
  }

  const fetchAllAnalytics = async (restaurantId, params = {}) => {
    loading.value = true
    error.value = null
    
    try {
      // 並行調用所有分析 API
      const [
        revenueRes,
        reservationRes,
        customerRes,
        menuRes,
        operationalRes,
        comparisonRes
      ] = await Promise.allSettled([
        fetchRevenueData(restaurantId, params),
        fetchReservationData(restaurantId, params),
        fetchCustomerData(restaurantId, params),
        fetchMenuData(restaurantId, params),
        fetchOperationalData(restaurantId, params),
        fetchComparisonData(restaurantId, params)
      ])

      // 處理結果
      const results = {
        revenue: revenueRes.status === 'fulfilled' ? revenueRes.value : {},
        reservations: reservationRes.status === 'fulfilled' ? reservationRes.value : {},
        customers: customerRes.status === 'fulfilled' ? customerRes.value : {},
        menu: menuRes.status === 'fulfilled' ? menuRes.value : {},
        operational: operationalRes.status === 'fulfilled' ? operationalRes.value : {},
        comparison: comparisonRes.status === 'fulfilled' ? comparisonRes.value : {}
      }

      return results
    } catch (err) {
      console.error('獲取分析數據失敗:', err)
      error.value = err.message || '獲取分析數據失敗'
      throw err
    } finally {
      loading.value = false
    }
  }

  const exportReport = async (restaurantId, format = 'excel', params = {}) => {
    loading.value = true
    error.value = null
    
    try {
      // 調用真實 API
      const response = await api.post('/restaurant-admin/analytics/export', {
        restaurantId,
        format,
        startDate: dateRange.value.start,
        endDate: dateRange.value.end,
        ...params
      }, {
        responseType: 'blob'
      })
      
      // 處理檔案下載
      const blob = new Blob([response.data])
      const url = window.URL.createObjectURL(blob)
      const link = document.createElement('a')
      link.href = url
      link.download = `analytics-report-${Date.now()}.${format === 'excel' ? 'xlsx' : 'pdf'}`
      document.body.appendChild(link)
      link.click()
      document.body.removeChild(link)
      window.URL.revokeObjectURL(url)
      
      return true
    } catch (err) {
      console.error('匯出報表失敗:', err)
      error.value = err.response?.data?.message || err.message || '匯出報表失敗'
      throw err
    } finally {
      loading.value = false
    }
  }

  const setDateRange = (start, end) => {
    dateRange.value = { start, end }
  }

  const clearError = () => {
    error.value = null
  }

  const resetStore = () => {
    loading.value = false
    error.value = null
    revenueData.value = {}
    reservationData.value = {}
    customerData.value = {}
    menuData.value = {}
    operationalData.value = {}
    comparisonData.value = {}
    dateRange.value = {
      start: new Date(Date.now() - 30 * 24 * 60 * 60 * 1000).toISOString().split('T')[0],
      end: new Date().toISOString().split('T')[0]
    }
  }

  return {
    // 狀態
    loading,
    error,
    revenueData,
    reservationData,
    customerData,
    menuData,
    operationalData,
    comparisonData,
    dateRange,
    
    // 計算屬性
    totalRevenue,
    totalOrders,
    averageOrderValue,
    revenueGrowth,
    totalReservations,
    completionRate,
    totalCustomers,
    newCustomers,
    customerRetentionRate,
    topDishes,
    tableUtilization,
    averageServiceTime,
    
    // 動作
    fetchRevenueData,
    fetchReservationData,
    fetchCustomerData,
    fetchMenuData,
    fetchOperationalData,
    fetchComparisonData,
    fetchAllAnalytics,
    exportReport,
    setDateRange,
    clearError,
    resetStore
  }
})