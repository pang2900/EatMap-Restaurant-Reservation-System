import { defineStore } from 'pinia'
import { ref } from 'vue'
import { fetchPendingApplicationsCount } from '@/api/restaurant'

export const useAdminStore = defineStore('admin', () => {
  // 狀態
  const pendingApplicationsCount = ref(0)
  const loading = ref(false)

  // 獲取待審核申請數量
  const fetchPendingCount = async () => {
    loading.value = true
    try {
      console.log('🔍 正在獲取待審核申請數量...')
      const response = await fetchPendingApplicationsCount()
      
      if (response.data && typeof response.data.count === 'number') {
        pendingApplicationsCount.value = response.data.count
      } else if (response.data && typeof response.data === 'number') {
        pendingApplicationsCount.value = response.data
      } else {
        pendingApplicationsCount.value = 0
      }
      
      console.log('📊 待審核餐廳申請數量:', pendingApplicationsCount.value)
      return pendingApplicationsCount.value
    } catch (error) {
      console.error('❌ 獲取待審核申請數量失敗:', error)
      pendingApplicationsCount.value = 0
      throw error
    } finally {
      loading.value = false
    }
  }

  // 減少待審核數量（當審核完成時調用）
  const decrementPendingCount = () => {
    if (pendingApplicationsCount.value > 0) {
      pendingApplicationsCount.value--
      console.log('📉 待審核數量減少至:', pendingApplicationsCount.value)
    }
  }

  // 重置數量
  const resetPendingCount = () => {
    pendingApplicationsCount.value = 0
  }

  return {
    // 狀態
    pendingApplicationsCount,
    loading,
    
    // 方法
    fetchPendingCount,
    decrementPendingCount,
    resetPendingCount
  }
})