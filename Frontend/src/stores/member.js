import { defineStore } from 'pinia'
import { ref, computed, watch } from 'vue'
import { 
  fetchMyProfile, 
  fetchMyReservations, 
  fetchMyComments,
  fetchPointLogs 
} from '@/api/member'
import { useAuthStore } from '@/stores/auth'

/**
 * 會員數據 Store
 * 提供會員相關數據的狀態管理、緩存和計算屬性
 */
export const useMemberStore = defineStore('member', () => {
  // 獲取認證 Store
  const authStore = useAuthStore()
  
  // 主要數據狀態
  const profile = ref({})
  const reservations = ref([])
  const comments = ref([])
  const pointLogs = ref([])
  
  // 載入狀態
  const isLoadingProfile = ref(false)
  const isLoadingReservations = ref(false)
  const isLoadingComments = ref(false)
  const isLoadingPointLogs = ref(false)
  
  // 緩存管理
  const profileCacheExpiry = ref(null)
  const reservationsCacheExpiry = ref(null)
  const commentsCacheExpiry = ref(null)
  const pointLogsCacheExpiry = ref(null)
  
  // 緩存持續時間配置
  const CACHE_DURATION = 5 * 60 * 1000 // 5 分鐘
  const LONG_CACHE_DURATION = 30 * 60 * 1000 // 30 分鐘
  
  // 數據請求重試配置
  const MAX_RETRIES = 3
  const RETRY_DELAY = 1000 // 毫秒
  
  // 數據請求批次大小
  const BATCH_SIZE = 20
  
  // 監聽認證狀態變化
  watch(() => authStore.isAuthenticated, (isAuthenticated) => {
    if (!isAuthenticated) {
      // 用戶登出時重置 Store
      resetStore()
    }
  })
  
  // 計算屬性 - 會員統計數據
  const memberStats = computed(() => ({
    reservationCount: Array.isArray(reservations.value) ? reservations.value.length : 0,
    commentCount: Array.isArray(comments.value) ? comments.value.length : 0,
    totalPoints: profile.value?.points || 0,
    usedPoints: Array.isArray(pointLogs.value) 
      ? pointLogs.value
          .filter(log => log.pointChange < 0)
          .reduce((sum, log) => sum + Math.abs(log.pointChange), 0)
      : 0,
    earnedPoints: Array.isArray(pointLogs.value)
      ? pointLogs.value
          .filter(log => log.pointChange > 0)
          .reduce((sum, log) => sum + log.pointChange, 0)
      : 0,
    memberLevel: profile.value?.level || '一般會員',
    // 新增統計數據
    memberSince: profile.value?.createdDate ? new Date(profile.value.createdDate) : null,
    memberDays: profile.value?.createdDate 
      ? Math.floor((new Date() - new Date(profile.value.createdDate)) / (1000 * 60 * 60 * 24))
      : 0,
    lastLogin: profile.value?.lastLoginDate ? new Date(profile.value.lastLoginDate) : null,
    completionRate: calculateProfileCompletionRate(profile.value),
    // 預約相關統計
    upcomingReservations: Array.isArray(reservations.value)
      ? reservations.value.filter(r => new Date(r.reserveDate) > new Date()).length
      : 0,
    completedReservations: Array.isArray(reservations.value)
      ? reservations.value.filter(r => r.status === 'completed').length
      : 0,
    cancelledReservations: Array.isArray(reservations.value)
      ? reservations.value.filter(r => r.status === 'cancelled').length
      : 0,
    // 評論相關統計
    averageRating: Array.isArray(comments.value) && comments.value.length > 0
      ? comments.value.reduce((sum, comment) => sum + comment.rating, 0) / comments.value.length
      : 0
  }))
  
  // 計算個人資料完整度
  function calculateProfileCompletionRate(profile) {
    if (!profile) return 0
    
    const fields = [
      'nickname', 'email', 'phone', 'birthDate', 'avatar'
    ]
    
    const completedFields = fields.filter(field => {
      const value = profile[field]
      return value !== null && value !== undefined && value !== ''
    })
    
    return (completedFields.length / fields.length) * 100
  }
  
  // 計算屬性 - 最近活動
  const recentActivities = computed(() => {
    const activities = []
    const now = new Date()
    const DAYS_LIMIT = 30 // 只顯示最近30天的活動
    
    // 添加最近預約
    if (Array.isArray(reservations.value)) {
      reservations.value
        .filter(reservation => {
          const reserveDate = new Date(reservation.reserveDate)
          const daysDiff = Math.floor((now - reserveDate) / (1000 * 60 * 60 * 24))
          return daysDiff <= DAYS_LIMIT
        })
        .slice(0, 3)
        .forEach(reservation => {
          activities.push({
            id: `reservation-${reservation.id}`,
            type: 'reservation',
            description: `在 ${reservation.restaurantName} 的預約`,
            time: reservation.reserveDate,
            relatedId: reservation.id,
            status: reservation.status,
            data: reservation // 保存完整數據以便後續使用
          })
        })
    }
    
    // 添加最近評論
    if (Array.isArray(comments.value)) {
      comments.value
        .filter(comment => {
          const commentDate = new Date(comment.commentDate)
          const daysDiff = Math.floor((now - commentDate) / (1000 * 60 * 60 * 24))
          return daysDiff <= DAYS_LIMIT
        })
        .slice(0, 3)
        .forEach(comment => {
          activities.push({
            id: `comment-${comment.id}`,
            type: 'comment',
            description: `對 ${comment.restaurantName} 發表了評論`,
            time: comment.commentDate,
            relatedId: comment.id,
            rating: comment.rating,
            data: comment // 保存完整數據以便後續使用
          })
        })
    }
    
    // 添加最近積分活動
    if (Array.isArray(pointLogs.value)) {
      pointLogs.value
        .filter(log => {
          const logDate = new Date(log.createdDate)
          const daysDiff = Math.floor((now - logDate) / (1000 * 60 * 60 * 24))
          return daysDiff <= DAYS_LIMIT
        })
        .slice(0, 3)
        .forEach(log => {
          activities.push({
            id: `points-${log.id}`,
            type: 'points',
            description: log.pointChange > 0 
              ? `獲得 ${log.pointChange} 積分 - ${log.description}`
              : `使用 ${Math.abs(log.pointChange)} 積分 - ${log.description}`,
            time: log.createdDate,
            relatedId: log.id,
            pointChange: log.pointChange,
            data: log // 保存完整數據以便後續使用
          })
        })
    }
    
    // 按時間排序（最新的在前）並限制數量
    return activities
      .sort((a, b) => new Date(b.time) - new Date(a.time))
      .slice(0, 5)
  })
  
  // 計算屬性 - 所有活動（不限數量）
  const allActivities = computed(() => {
    const activities = []
    const now = new Date()
    const DAYS_LIMIT = 90 // 顯示最近90天的活動
    
    // 添加所有預約
    if (Array.isArray(reservations.value)) {
      reservations.value
        .filter(reservation => {
          const reserveDate = new Date(reservation.reserveDate)
          const daysDiff = Math.floor((now - reserveDate) / (1000 * 60 * 60 * 24))
          return daysDiff <= DAYS_LIMIT
        })
        .forEach(reservation => {
          activities.push({
            id: `reservation-${reservation.id}`,
            type: 'reservation',
            description: `在 ${reservation.restaurantName} 的預約`,
            time: reservation.reserveDate,
            relatedId: reservation.id,
            status: reservation.status,
            data: reservation
          })
        })
    }
    
    // 添加所有評論
    if (Array.isArray(comments.value)) {
      comments.value
        .filter(comment => {
          const commentDate = new Date(comment.commentDate)
          const daysDiff = Math.floor((now - commentDate) / (1000 * 60 * 60 * 24))
          return daysDiff <= DAYS_LIMIT
        })
        .forEach(comment => {
          activities.push({
            id: `comment-${comment.id}`,
            type: 'comment',
            description: `對 ${comment.restaurantName} 發表了評論`,
            time: comment.commentDate,
            relatedId: comment.id,
            rating: comment.rating,
            data: comment
          })
        })
    }
    
    // 添加所有積分活動
    if (Array.isArray(pointLogs.value)) {
      pointLogs.value
        .filter(log => {
          const logDate = new Date(log.createdDate)
          const daysDiff = Math.floor((now - logDate) / (1000 * 60 * 60 * 24))
          return daysDiff <= DAYS_LIMIT
        })
        .forEach(log => {
          activities.push({
            id: `points-${log.id}`,
            type: 'points',
            description: log.pointChange > 0 
              ? `獲得 ${log.pointChange} 積分 - ${log.description}`
              : `使用 ${Math.abs(log.pointChange)} 積分 - ${log.description}`,
            time: log.createdDate,
            relatedId: log.id,
            pointChange: log.pointChange,
            data: log
          })
        })
    }
    
    // 按時間排序（最新的在前）
    return activities.sort((a, b) => new Date(b.time) - new Date(a.time))
  })
  
  // 輔助函數 - 檢查緩存是否有效
  const isCacheValid = (cacheExpiry) => {
    return cacheExpiry && Date.now() < cacheExpiry
  }
  
  // 輔助函數 - 處理 API 響應
  const handleApiResponse = (response, defaultValue = []) => {
    if (response?.data?.success) {
      return {
        success: true,
        data: Array.isArray(response.data.data) ? response.data.data : response.data.data || defaultValue
      }
    } else {
      return {
        success: false,
        message: response?.data?.message || '獲取數據失敗',
        data: defaultValue
      }
    }
  }
  
  // 輔助函數 - 處理 API 錯誤
  const handleApiError = (error, context, defaultValue = []) => {
    console.error(`${context} error:`, error)
    return {
      success: false,
      message: error.response?.data?.message || error.message || `${context}失敗`,
      data: defaultValue
    }
  }
  
  // 操作 - 獲取個人資料
  const fetchProfile = async (force = false) => {
    // 使用緩存（如果有效且未強制刷新）
    if (!force && isCacheValid(profileCacheExpiry.value)) {
      return { success: true, data: profile.value }
    }
    
    isLoadingProfile.value = true
    try {
      const response = await fetchMyProfile()
      const result = handleApiResponse(response, {})
      
      if (result.success) {
        profile.value = result.data
        profileCacheExpiry.value = Date.now() + LONG_CACHE_DURATION // 個人資料使用較長的緩存時間
      } else {
        profile.value = {}
      }
      
      return { success: result.success, data: profile.value }
    } catch (error) {
      profile.value = {}
      return handleApiError(error, '獲取個人資料', {})
    } finally {
      isLoadingProfile.value = false
    }
  }
  
  // 操作 - 獲取預約記錄
  const fetchReservations = async (force = false) => {
    // 使用緩存（如果有效且未強制刷新）
    if (!force && isCacheValid(reservationsCacheExpiry.value)) {
      return { success: true, data: reservations.value }
    }
    
    isLoadingReservations.value = true
    try {
      const response = await fetchMyReservations()
      const result = handleApiResponse(response, [])
      
      if (result.success) {
        reservations.value = result.data
        reservationsCacheExpiry.value = Date.now() + CACHE_DURATION
      } else {
        reservations.value = []
      }
      
      return { success: true, data: reservations.value }
    } catch (error) {
      reservations.value = []
      return handleApiError(error, '獲取預約記錄', [])
    } finally {
      isLoadingReservations.value = false
    }
  }
  
  // 操作 - 獲取評論記錄
  const fetchComments = async (force = false) => {
    // 使用緩存（如果有效且未強制刷新）
    if (!force && isCacheValid(commentsCacheExpiry.value)) {
      return { success: true, data: comments.value }
    }
    
    isLoadingComments.value = true
    try {
      const response = await fetchMyComments()
      const result = handleApiResponse(response, [])
      
      if (result.success) {
        comments.value = result.data
        commentsCacheExpiry.value = Date.now() + CACHE_DURATION
      } else {
        comments.value = []
      }
      
      return { success: true, data: comments.value }
    } catch (error) {
      comments.value = []
      return handleApiError(error, '獲取評論記錄', [])
    } finally {
      isLoadingComments.value = false
    }
  }
  
  // 操作 - 獲取積分記錄
  const fetchPoints = async (params = {}, force = false) => {
    // 使用緩存（如果有效且未強制刷新，且不是分頁請求）
    if (!force && isCacheValid(pointLogsCacheExpiry.value) && !params.page) {
      return { success: true, data: pointLogs.value }
    }
    
    isLoadingPointLogs.value = true
    try {
      // 設置批次大小
      const requestParams = { ...params, pageSize: params.pageSize || BATCH_SIZE }
      const response = await fetchPointLogs(requestParams)
      const result = handleApiResponse(response, [])
      
      if (result.success) {
        const newPointLogs = result.data
        
        // 如果是分頁請求，則附加到現有數據
        if (params.page && params.page > 1) {
          pointLogs.value = [...pointLogs.value, ...newPointLogs]
        } else {
          pointLogs.value = newPointLogs
          pointLogsCacheExpiry.value = Date.now() + CACHE_DURATION
        }
      } else if (!params.page || params.page === 1) {
        pointLogs.value = []
      }
      
      return { success: true, data: pointLogs.value }
    } catch (error) {
      if (!params.page || params.page === 1) {
        pointLogs.value = []
      }
      return handleApiError(error, '獲取積分記錄', [])
    } finally {
      isLoadingPointLogs.value = false
    }
  }
  
  // 操作 - 獲取所有會員數據
  const fetchAllMemberData = async (force = false) => {
    // 使用 Promise.allSettled 並行獲取所有數據
    const results = await Promise.allSettled([
      fetchProfile(force),
      fetchReservations(force),
      fetchComments(force),
      fetchPoints({}, force)
    ])
    
    // 收集錯誤
    const errors = results
      .filter(result => result.status === 'rejected' || !result.value?.success)
      .map(result => result.reason || result.value?.message)
    
    // 返回整合後的數據
    return {
      success: errors.length === 0,
      errors: errors,
      profile: profile.value,
      reservations: reservations.value,
      comments: comments.value,
      pointLogs: pointLogs.value,
      stats: memberStats.value,
      activities: recentActivities.value,
      allActivities: allActivities.value
    }
  }
  
  // 操作 - 清除緩存
  const clearCache = () => {
    profileCacheExpiry.value = null
    reservationsCacheExpiry.value = null
    commentsCacheExpiry.value = null
    pointLogsCacheExpiry.value = null
  }
  
  // 操作 - 重置 Store
  const resetStore = () => {
    profile.value = {}
    reservations.value = []
    comments.value = []
    pointLogs.value = []
    clearCache()
  }
  
  // 操作 - 更新個人資料
  const updateProfile = (newProfile) => {
    profile.value = { ...profile.value, ...newProfile }
  }
  
  // 操作 - 添加新預約
  const addReservation = (reservation) => {
    if (!reservation?.id) return
    
    // 檢查是否已存在
    const existingIndex = reservations.value.findIndex(r => r.id === reservation.id)
    
    if (existingIndex >= 0) {
      // 更新現有預約
      reservations.value[existingIndex] = { ...reservations.value[existingIndex], ...reservation }
    } else {
      // 添加新預約
      reservations.value = [reservation, ...reservations.value]
    }
  }
  
  // 操作 - 添加新評論
  const addComment = (comment) => {
    if (!comment?.id) return
    
    // 檢查是否已存在
    const existingIndex = comments.value.findIndex(c => c.id === comment.id)
    
    if (existingIndex >= 0) {
      // 更新現有評論
      comments.value[existingIndex] = { ...comments.value[existingIndex], ...comment }
    } else {
      // 添加新評論
      comments.value = [comment, ...comments.value]
    }
  }
  
  // 操作 - 添加新積分記錄
  const addPointLog = (pointLog) => {
    if (!pointLog?.id) return
    
    // 檢查是否已存在
    const existingIndex = pointLogs.value.findIndex(p => p.id === pointLog.id)
    
    if (existingIndex >= 0) {
      // 更新現有積分記錄
      pointLogs.value[existingIndex] = { ...pointLogs.value[existingIndex], ...pointLog }
    } else {
      // 添加新積分記錄
      pointLogs.value = [pointLog, ...pointLogs.value]
      
      // 更新個人資料中的積分
      if (pointLog.pointChange && profile.value?.points !== undefined) {
        profile.value.points += pointLog.pointChange
      }
    }
  }
  
  // 計算屬性 - 載入狀態
  const isLoadingAny = computed(() => 
    isLoadingProfile.value || 
    isLoadingReservations.value || 
    isLoadingComments.value || 
    isLoadingPointLogs.value
  )
  
  return {
    // 狀態
    profile,
    reservations,
    comments,
    pointLogs,
    
    // 載入狀態
    isLoadingProfile,
    isLoadingReservations,
    isLoadingComments,
    isLoadingPointLogs,
    isLoadingAny,
    
    // 計算屬性
    memberStats,
    recentActivities,
    allActivities,
    
    // 操作
    fetchProfile,
    fetchReservations,
    fetchComments,
    fetchPoints,
    fetchAllMemberData,
    clearCache,
    resetStore,
    updateProfile,
    addReservation,
    addComment,
    addPointLog
  }
})