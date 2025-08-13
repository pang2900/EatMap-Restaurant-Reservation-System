import { defineStore } from 'pinia'
import { ref, computed } from 'vue'
import api from '@/api/api'

export const useRestaurantTablesStore = defineStore('restaurantTables', () => {
  // 狀態
  const tables = ref([])
  const currentTable = ref(null)
  const loading = ref(false)
  const error = ref(null)
  const tableLayout = ref({
    width: 800,
    height: 600,
    tables: []
  })
  
  const filters = ref({
    status: '',
    capacity: '',
    area: ''
  })
  
  const pagination = ref({
    page: 1,
    limit: 20,
    total: 0
  })

  // 計算屬性
  const filteredTables = computed(() => {
    let filtered = tables.value
    
    if (filters.value.status) {
      filtered = filtered.filter(table => table.status === filters.value.status)
    }
    
    if (filters.value.capacity) {
      filtered = filtered.filter(table => table.capacity >= parseInt(filters.value.capacity))
    }
    
    if (filters.value.area) {
      filtered = filtered.filter(table => table.area === filters.value.area)
    }
    
    return filtered
  })

  const availableTables = computed(() => {
    return tables.value.filter(table => table.status === 'available')
  })

  const occupiedTables = computed(() => {
    return tables.value.filter(table => table.status === 'occupied')
  })

  const reservedTables = computed(() => {
    return tables.value.filter(table => table.status === 'reserved')
  })

  const maintenanceTables = computed(() => {
    return tables.value.filter(table => table.status === 'maintenance')
  })

  const tableStats = computed(() => ({
    total: tables.value.length,
    available: availableTables.value.length,
    occupied: occupiedTables.value.length,
    reserved: reservedTables.value.length,
    maintenance: maintenanceTables.value.length,
    occupancyRate: tables.value.length > 0 
      ? ((occupiedTables.value.length + reservedTables.value.length) / tables.value.length * 100).toFixed(1)
      : 0
  }))

  const totalPages = computed(() => {
    return Math.ceil(pagination.value.total / pagination.value.limit)
  })

  // 動作
  const fetchTables = async (restaurantId, params = {}) => {
    loading.value = true
    error.value = null
    
    try {
      // 調用真實 API
      const response = await api.get('/restaurant-admin/tables', { 
        params: {
          restaurantId,
          page: pagination.value.page,
          limit: pagination.value.limit,
          ...params
        }
      })
      
      if (response.data && response.data.success) {
        tables.value = response.data.data || []
        pagination.value.total = response.data.totalCount || 0
      } else {
        tables.value = []
        pagination.value.total = 0
        console.warn('API 響應格式異常:', response.data)
      }
    } catch (err) {
      console.error('獲取桌位列表失敗:', err)
      error.value = err.response?.data?.message || err.message || '獲取桌位列表失敗'
      tables.value = []
      pagination.value.total = 0
    } finally {
      loading.value = false
    }
  }

  const fetchTable = async (tableId) => {
    loading.value = true
    error.value = null
    
    try {
      // 調用真實 API
      const response = await api.get(`/restaurant-admin/tables/${tableId}`)
      
      if (response.data && response.data.success) {
        currentTable.value = response.data.data
      } else {
        throw new Error('桌位不存在')
      }
    } catch (err) {
      console.error('獲取桌位詳情失敗:', err)
      error.value = err.response?.data?.message || err.message || '獲取桌位詳情失敗'
      currentTable.value = null
    } finally {
      loading.value = false
    }
  }

  const createTable = async (tableData) => {
    loading.value = true
    error.value = null
    
    try {
      // 調用真實 API
      const response = await api.post('/restaurant-admin/tables', tableData)
      
      if (response.data && response.data.success) {
        const newTable = response.data.data
        tables.value.push(newTable)
        pagination.value.total += 1
        return newTable
      } else {
        throw new Error('創建桌位失敗')
      }
    } catch (err) {
      console.error('創建桌位失敗:', err)
      error.value = err.response?.data?.message || err.message || '創建桌位失敗'
      throw err
    } finally {
      loading.value = false
    }
  }

  const updateTable = async (tableId, updates) => {
    loading.value = true
    error.value = null
    
    try {
      // 調用真實 API
      const response = await api.put(`/restaurant-admin/tables/${tableId}`, updates)
      
      if (response.data && response.data.success) {
        const updatedTable = response.data.data
        const index = tables.value.findIndex(t => t.id === tableId)
        
        if (index !== -1) {
          tables.value[index] = updatedTable
        }
        
        if (currentTable.value?.id === tableId) {
          currentTable.value = updatedTable
        }
        
        return updatedTable
      } else {
        throw new Error('更新桌位失敗')
      }
    } catch (err) {
      console.error('更新桌位失敗:', err)
      error.value = err.response?.data?.message || err.message || '更新桌位失敗'
      throw err
    } finally {
      loading.value = false
    }
  }

  const deleteTable = async (tableId) => {
    loading.value = true
    error.value = null
    
    try {
      // 調用真實 API
      const response = await api.delete(`/restaurant-admin/tables/${tableId}`)
      
      if (response.data && response.data.success) {
        const index = tables.value.findIndex(t => t.id === tableId)
        if (index !== -1) {
          tables.value.splice(index, 1)
          pagination.value.total -= 1
        }
        
        if (currentTable.value?.id === tableId) {
          currentTable.value = null
        }
      } else {
        throw new Error('刪除桌位失敗')
      }
    } catch (err) {
      console.error('刪除桌位失敗:', err)
      error.value = err.response?.data?.message || err.message || '刪除桌位失敗'
      throw err
    } finally {
      loading.value = false
    }
  }

  const updateTableStatus = async (tableId, status) => {
    return updateTable(tableId, { status })
  }

  const updateTableLayout = async (layout) => {
    loading.value = true
    error.value = null
    
    try {
      tableLayout.value = { ...tableLayout.value, ...layout }
      
      // 更新桌位位置
      if (layout.tables) {
        layout.tables.forEach(layoutTable => {
          const table = tables.value.find(t => t.id === layoutTable.id)
          if (table) {
            table.position = layoutTable.position
            table.size = layoutTable.size
          }
        })
      }
    } catch (err) {
      error.value = err.message
      throw err
    } finally {
      loading.value = false
    }
  }

  const getTableReservations = async (tableId, date) => {
    loading.value = true
    error.value = null
    
    try {
      // 調用真實 API
      const response = await api.get(`/restaurant-admin/tables/${tableId}/reservations`, {
        params: { date }
      })
      
      if (response.data && response.data.success) {
        return response.data.data || []
      } else {
        return []
      }
    } catch (err) {
      console.error('獲取桌位預約失敗:', err)
      error.value = err.response?.data?.message || err.message || '獲取桌位預約失敗'
      throw err
    } finally {
      loading.value = false
    }
  }

  const setFilters = (newFilters) => {
    filters.value = { ...filters.value, ...newFilters }
  }

  const setPagination = (newPagination) => {
    pagination.value = { ...pagination.value, ...newPagination }
  }

  const clearFilters = () => {
    filters.value = {
      status: '',
      capacity: '',
      area: ''
    }
  }

  const clearError = () => {
    error.value = null
  }

  const resetStore = () => {
    tables.value = []
    currentTable.value = null
    loading.value = false
    error.value = null
    tableLayout.value = {
      width: 800,
      height: 600,
      tables: []
    }
    clearFilters()
    pagination.value = {
      page: 1,
      limit: 20,
      total: 0
    }
  }

  return {
    // 狀態
    tables,
    currentTable,
    loading,
    error,
    tableLayout,
    filters,
    pagination,
    
    // 計算屬性
    filteredTables,
    availableTables,
    occupiedTables,
    reservedTables,
    maintenanceTables,
    tableStats,
    totalPages,
    
    // 動作
    fetchTables,
    fetchTable,
    createTable,
    updateTable,
    deleteTable,
    updateTableStatus,
    updateTableLayout,
    getTableReservations,
    setFilters,
    setPagination,
    clearFilters,
    clearError,
    resetStore
  }
})