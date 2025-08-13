import { defineStore } from 'pinia'
import { ref, computed } from 'vue'
import api from '@/api/api'

export const useRestaurantStaffStore = defineStore('restaurantStaff', () => {
  // 狀態
  const staff = ref([])
  const currentStaff = ref(null)
  const loading = ref(false)
  const error = ref(null)
  const schedules = ref([])
  const permissions = ref([])
  
  const filters = ref({
    role: '',
    status: '',
    department: '',
    search: ''
  })
  
  const pagination = ref({
    page: 1,
    limit: 20,
    total: 0
  })

  // 計算屬性
  const filteredStaff = computed(() => {
    let filtered = staff.value
    
    if (filters.value.role) {
      filtered = filtered.filter(member => member.role === filters.value.role)
    }
    
    if (filters.value.status) {
      filtered = filtered.filter(member => member.status === filters.value.status)
    }
    
    if (filters.value.department) {
      filtered = filtered.filter(member => member.department === filters.value.department)
    }
    
    if (filters.value.search) {
      const search = filters.value.search.toLowerCase()
      filtered = filtered.filter(member => 
        member.name.toLowerCase().includes(search) ||
        member.email.toLowerCase().includes(search) ||
        member.phone.toLowerCase().includes(search)
      )
    }
    
    return filtered
  })

  const activeStaff = computed(() => {
    return staff.value.filter(member => member.status === 'active')
  })

  const inactiveStaff = computed(() => {
    return staff.value.filter(member => member.status === 'inactive')
  })

  const onDutyStaff = computed(() => {
    const now = new Date()
    const currentTime = now.getHours() * 100 + now.getMinutes()
    const today = now.toISOString().split('T')[0]
    
    return staff.value.filter(member => {
      const todaySchedule = schedules.value.find(schedule => 
        schedule.staffId === member.id && 
        schedule.date === today
      )
      
      if (!todaySchedule) return false
      
      const startTime = parseInt(todaySchedule.startTime.replace(':', ''))
      const endTime = parseInt(todaySchedule.endTime.replace(':', ''))
      
      return currentTime >= startTime && currentTime <= endTime
    })
  })

  const staffByRole = computed(() => {
    const roles = {}
    staff.value.forEach(member => {
      if (!roles[member.role]) {
        roles[member.role] = []
      }
      roles[member.role].push(member)
    })
    return roles
  })

  const staffStats = computed(() => ({
    total: staff.value.length,
    active: activeStaff.value.length,
    inactive: inactiveStaff.value.length,
    onDuty: onDutyStaff.value.length,
    byRole: Object.keys(staffByRole.value).map(role => ({
      role,
      count: staffByRole.value[role].length
    }))
  }))

  const totalPages = computed(() => {
    return Math.ceil(pagination.value.total / pagination.value.limit)
  })

  // 動作
  const fetchStaff = async (restaurantId, params = {}) => {
    loading.value = true
    error.value = null
    
    try {
      // 調用真實 API
      const response = await api.get('/restaurant-admin/staff', {
        params: {
          restaurantId,
          page: pagination.value.page,
          limit: pagination.value.limit,
          ...params
        }
      })
      
      if (response.data && response.data.success) {
        staff.value = response.data.data || []
        pagination.value.total = response.data.totalCount || 0
      } else {
        staff.value = []
        pagination.value.total = 0
        console.warn('API 響應格式異常:', response.data)
      }
    } catch (err) {
      console.error('獲取員工列表失敗:', err)
      error.value = err.response?.data?.message || err.message || '獲取員工列表失敗'
      staff.value = []
      pagination.value.total = 0
    } finally {
      loading.value = false
    }
  }

  const fetchStaffMember = async (staffId) => {
    loading.value = true
    error.value = null
    
    try {
      // 調用真實 API
      const response = await api.get(`/restaurant-admin/staff/${staffId}`)
      
      if (response.data && response.data.success) {
        currentStaff.value = response.data.data
      } else {
        throw new Error('員工不存在')
      }
    } catch (err) {
      console.error('獲取員工詳情失敗:', err)
      error.value = err.response?.data?.message || err.message || '獲取員工詳情失敗'
      currentStaff.value = null
    } finally {
      loading.value = false
    }
  }

  const createStaffMember = async (staffData) => {
    loading.value = true
    error.value = null
    
    try {
      // 調用真實 API
      const response = await api.post('/restaurant-admin/staff', staffData)
      
      if (response.data && response.data.success) {
        const newStaff = response.data.data
        staff.value.push(newStaff)
        pagination.value.total += 1
        return newStaff
      } else {
        throw new Error('創建員工失敗')
      }
    } catch (err) {
      console.error('創建員工失敗:', err)
      error.value = err.response?.data?.message || err.message || '創建員工失敗'
      throw err
    } finally {
      loading.value = false
    }
  }

  const updateStaffMember = async (staffId, updates) => {
    loading.value = true
    error.value = null
    
    try {
      // 調用真實 API
      const response = await api.put(`/restaurant-admin/staff/${staffId}`, updates)
      
      if (response.data && response.data.success) {
        const updatedStaff = response.data.data
        const index = staff.value.findIndex(s => s.id === staffId)
        
        if (index !== -1) {
          staff.value[index] = updatedStaff
        }
        
        if (currentStaff.value?.id === staffId) {
          currentStaff.value = updatedStaff
        }
        
        return updatedStaff
      } else {
        throw new Error('更新員工失敗')
      }
    } catch (err) {
      console.error('更新員工失敗:', err)
      error.value = err.response?.data?.message || err.message || '更新員工失敗'
      throw err
    } finally {
      loading.value = false
    }
  }

  const deleteStaffMember = async (staffId) => {
    loading.value = true
    error.value = null
    
    try {
      // 調用真實 API
      const response = await api.delete(`/restaurant-admin/staff/${staffId}`)
      
      if (response.data && response.data.success) {
        const index = staff.value.findIndex(s => s.id === staffId)
        if (index !== -1) {
          staff.value.splice(index, 1)
          pagination.value.total -= 1
        }
        
        if (currentStaff.value?.id === staffId) {
          currentStaff.value = null
        }
      } else {
        throw new Error('刪除員工失敗')
      }
    } catch (err) {
      console.error('刪除員工失敗:', err)
      error.value = err.response?.data?.message || err.message || '刪除員工失敗'
      throw err
    } finally {
      loading.value = false
    }
  }

  const updateStaffStatus = async (staffId, status) => {
    return updateStaffMember(staffId, { status })
  }

  const updateStaffPermissions = async (staffId, permissions) => {
    return updateStaffMember(staffId, { permissions })
  }

  const fetchSchedules = async (restaurantId, startDate, endDate) => {
    loading.value = true
    error.value = null
    
    try {
      // 調用真實 API
      const response = await api.get('/restaurant-admin/staff/schedules', {
        params: {
          restaurantId,
          startDate,
          endDate
        }
      })
      
      if (response.data && response.data.success) {
        schedules.value = response.data.data || []
        return schedules.value
      } else {
        schedules.value = []
        return []
      }
    } catch (err) {
      console.error('獲取排班資料失敗:', err)
      error.value = err.response?.data?.message || err.message || '獲取排班資料失敗'
      schedules.value = []
      throw err
    } finally {
      loading.value = false
    }
  }

  const createSchedule = async (scheduleData) => {
    loading.value = true
    error.value = null
    
    try {
      // 調用真實 API
      const response = await api.post('/restaurant-admin/staff/schedules', scheduleData)
      
      if (response.data && response.data.success) {
        const newSchedule = response.data.data
        schedules.value.push(newSchedule)
        return newSchedule
      } else {
        throw new Error('創建排班失敗')
      }
    } catch (err) {
      console.error('創建排班失敗:', err)
      error.value = err.response?.data?.message || err.message || '創建排班失敗'
      throw err
    } finally {
      loading.value = false
    }
  }

  const updateSchedule = async (scheduleId, updates) => {
    loading.value = true
    error.value = null
    
    try {
      // 調用真實 API
      const response = await api.put(`/restaurant-admin/staff/schedules/${scheduleId}`, updates)
      
      if (response.data && response.data.success) {
        const updatedSchedule = response.data.data
        const index = schedules.value.findIndex(s => s.id === scheduleId)
        
        if (index !== -1) {
          schedules.value[index] = updatedSchedule
        }
        
        return updatedSchedule
      } else {
        throw new Error('更新排班失敗')
      }
    } catch (err) {
      console.error('更新排班失敗:', err)
      error.value = err.response?.data?.message || err.message || '更新排班失敗'
      throw err
    } finally {
      loading.value = false
    }
  }

  const deleteSchedule = async (scheduleId) => {
    loading.value = true
    error.value = null
    
    try {
      // 調用真實 API
      const response = await api.delete(`/restaurant-admin/staff/schedules/${scheduleId}`)
      
      if (response.data && response.data.success) {
        const index = schedules.value.findIndex(s => s.id === scheduleId)
        if (index !== -1) {
          schedules.value.splice(index, 1)
        }
      } else {
        throw new Error('刪除排班失敗')
      }
    } catch (err) {
      console.error('刪除排班失敗:', err)
      error.value = err.response?.data?.message || err.message || '刪除排班失敗'
      throw err
    } finally {
      loading.value = false
    }
  }

  const fetchPermissions = async () => {
    loading.value = true
    error.value = null
    
    try {
      // 調用真實 API
      const response = await api.get('/restaurant-admin/staff/permissions')
      
      if (response.data && response.data.success) {
        permissions.value = response.data.data || []
        return permissions.value
      } else {
        permissions.value = []
        return []
      }
    } catch (err) {
      console.error('獲取權限列表失敗:', err)
      error.value = err.response?.data?.message || err.message || '獲取權限列表失敗'
      permissions.value = []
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
      role: '',
      status: '',
      department: '',
      search: ''
    }
  }

  const clearError = () => {
    error.value = null
  }

  const resetStore = () => {
    staff.value = []
    currentStaff.value = null
    loading.value = false
    error.value = null
    schedules.value = []
    permissions.value = []
    clearFilters()
    pagination.value = {
      page: 1,
      limit: 20,
      total: 0
    }
  }

  return {
    // 狀態
    staff,
    currentStaff,
    loading,
    error,
    schedules,
    permissions,
    filters,
    pagination,
    
    // 計算屬性
    filteredStaff,
    activeStaff,
    inactiveStaff,
    onDutyStaff,
    staffByRole,
    staffStats,
    totalPages,
    
    // 動作
    fetchStaff,
    fetchStaffMember,
    createStaffMember,
    updateStaffMember,
    deleteStaffMember,
    updateStaffStatus,
    updateStaffPermissions,
    fetchSchedules,
    createSchedule,
    updateSchedule,
    deleteSchedule,
    fetchPermissions,
    setFilters,
    setPagination,
    clearFilters,
    clearError,
    resetStore
  }
})