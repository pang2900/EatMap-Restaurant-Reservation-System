// src/api/memberData.js
import api from './api'
import { 
  fetchMyProfile, 
  fetchMyReservations, 
  fetchMyComments,
  fetchPointLogs,
  updateMyProfile
} from './member'

/**
 * 會員數據 API 模組
 * 提供統一的會員數據 API 調用和數據處理
 */

// 基礎 URL 常量
const MEMBER_CENTER_BASE_URL = '/MemberCenter'
const POINT_BASE_URL = '/Point'

/**
 * 獲取會員儀表板數據
 * 包含個人資料、統計數據和最近活動
 */
export const fetchMemberDashboard = async () => {
  try {
    // 並行請求多個 API
    const [profileRes, reservationsRes, commentsRes, pointsRes] = await Promise.all([
      fetchMyProfile(),
      fetchMyReservations(),
      fetchMyComments(),
      fetchPointLogs({ pageSize: 10 })
    ])
    
    // 處理響應數據
    const profile = profileRes.data?.data || {}
    const reservations = Array.isArray(reservationsRes.data?.data) ? reservationsRes.data.data : []
    const comments = Array.isArray(commentsRes.data?.data) ? commentsRes.data.data : []
    const pointLogs = Array.isArray(pointsRes.data?.data) ? pointsRes.data.data : []
    
    // 計算統計數據
    const stats = calculateMemberStats(profile, reservations, comments, pointLogs)
    
    // 生成活動數據
    const activities = generateActivities(reservations, comments, pointLogs)
    
    return {
      success: true,
      data: {
        profile,
        stats,
        activities,
        reservations,
        comments,
        pointLogs
      }
    }
  } catch (error) {
    console.error('獲取會員儀表板數據失敗:', error)
    return {
      success: false,
      message: error.response?.data?.message || error.message || '獲取會員儀表板數據失敗',
      error
    }
  }
}

/**
 * 獲取會員活動數據
 * @param {Object} params 查詢參數
 * @param {number} params.days 天數限制
 * @param {string} params.type 活動類型
 * @param {number} params.limit 數量限制
 */
export const fetchMemberActivities = async (params = {}) => {
  try {
    const { days = 30, type, limit = 10 } = params
    
    // 根據活動類型選擇性獲取數據
    const requests = []
    
    if (!type || type === 'reservation') {
      requests.push(fetchMyReservations())
    } else {
      requests.push(Promise.resolve({ data: { data: [] } }))
    }
    
    if (!type || type === 'comment') {
      requests.push(fetchMyComments())
    } else {
      requests.push(Promise.resolve({ data: { data: [] } }))
    }
    
    if (!type || type === 'points') {
      requests.push(fetchPointLogs({ pageSize: 20 }))
    } else {
      requests.push(Promise.resolve({ data: { data: [] } }))
    }
    
    const [reservationsRes, commentsRes, pointsRes] = await Promise.all(requests)
    
    // 處理響應數據
    const reservations = Array.isArray(reservationsRes.data?.data) ? reservationsRes.data.data : []
    const comments = Array.isArray(commentsRes.data?.data) ? commentsRes.data.data : []
    const pointLogs = Array.isArray(pointsRes.data?.data) ? pointsRes.data.data : []
    
    // 生成活動數據並過濾
    const activities = generateActivities(reservations, comments, pointLogs, days)
      .slice(0, limit)
    
    return {
      success: true,
      data: activities
    }
  } catch (error) {
    console.error('獲取會員活動數據失敗:', error)
    return {
      success: false,
      message: error.response?.data?.message || error.message || '獲取會員活動數據失敗',
      error
    }
  }
}

/**
 * 獲取會員統計數據
 */
export const fetchMemberStats = async () => {
  try {
    // 並行請求多個 API
    const [profileRes, reservationsRes, commentsRes, pointsRes] = await Promise.all([
      fetchMyProfile(),
      fetchMyReservations(),
      fetchMyComments(),
      fetchPointLogs({ pageSize: 10 })
    ])
    
    // 處理響應數據
    const profile = profileRes.data?.data || {}
    const reservations = Array.isArray(reservationsRes.data?.data) ? reservationsRes.data.data : []
    const comments = Array.isArray(commentsRes.data?.data) ? commentsRes.data.data : []
    const pointLogs = Array.isArray(pointsRes.data?.data) ? pointsRes.data.data : []
    
    // 計算統計數據
    const stats = calculateMemberStats(profile, reservations, comments, pointLogs)
    
    return {
      success: true,
      data: stats
    }
  } catch (error) {
    console.error('獲取會員統計數據失敗:', error)
    return {
      success: false,
      message: error.response?.data?.message || error.message || '獲取會員統計數據失敗',
      error
    }
  }
}

/**
 * 更新會員個人資料並返回更新後的資料
 * @param {Object} data 要更新的資料
 */
export const updateAndFetchProfile = async (data) => {
  try {
    // 更新個人資料
    const updateRes = await updateMyProfile(data)
    
    if (!updateRes.data?.success) {
      throw new Error(updateRes.data?.message || '更新個人資料失敗')
    }
    
    // 獲取更新後的個人資料
    const profileRes = await fetchMyProfile()
    
    return {
      success: true,
      data: profileRes.data?.data || {},
      message: '個人資料更新成功'
    }
  } catch (error) {
    console.error('更新個人資料失敗:', error)
    return {
      success: false,
      message: error.response?.data?.message || error.message || '更新個人資料失敗',
      error
    }
  }
}

/**
 * 獲取會員積分摘要
 */
export const fetchPointsSummary = async () => {
  try {
    const response = await api.get(`${POINT_BASE_URL}/summary`)
    
    return {
      success: true,
      data: response.data?.data || {
        totalPoints: 0,
        usedPoints: 0,
        availablePoints: 0
      }
    }
  } catch (error) {
    console.error('獲取積分摘要失敗:', error)
    return {
      success: false,
      message: error.response?.data?.message || error.message || '獲取積分摘要失敗',
      error
    }
  }
}

/**
 * 獲取會員預約摘要
 */
export const fetchReservationsSummary = async () => {
  try {
    const response = await api.get(`${MEMBER_CENTER_BASE_URL}/reservations/summary`)
    
    return {
      success: true,
      data: response.data?.data || {
        total: 0,
        upcoming: 0,
        completed: 0,
        cancelled: 0
      }
    }
  } catch (error) {
    console.error('獲取預約摘要失敗:', error)
    
    // 如果 API 不存在，則通過獲取所有預約來計算摘要
    try {
      const reservationsRes = await fetchMyReservations()
      const reservations = Array.isArray(reservationsRes.data?.data) ? reservationsRes.data.data : []
      
      const now = new Date()
      const summary = {
        total: reservations.length,
        upcoming: reservations.filter(r => new Date(r.reserveDate) > now).length,
        completed: reservations.filter(r => r.status === 'completed').length,
        cancelled: reservations.filter(r => r.status === 'cancelled').length
      }
      
      return {
        success: true,
        data: summary
      }
    } catch (fallbackError) {
      return {
        success: false,
        message: '獲取預約摘要失敗',
        error: fallbackError
      }
    }
  }
}

// 輔助函數 - 計算會員統計數據
function calculateMemberStats(profile, reservations, comments, pointLogs) {
  const now = new Date()
  
  // 計算積分相關數據
  const usedPoints = Array.isArray(pointLogs)
    ? pointLogs
        .filter(log => log.pointChange < 0)
        .reduce((sum, log) => sum + Math.abs(log.pointChange), 0)
    : 0
    
  const earnedPoints = Array.isArray(pointLogs)
    ? pointLogs
        .filter(log => log.pointChange > 0)
        .reduce((sum, log) => sum + log.pointChange, 0)
    : 0
  
  // 計算預約相關數據
  const upcomingReservations = Array.isArray(reservations)
    ? reservations.filter(r => new Date(r.reserveDate) > now).length
    : 0
    
  const completedReservations = Array.isArray(reservations)
    ? reservations.filter(r => r.status === 'completed').length
    : 0
    
  const cancelledReservations = Array.isArray(reservations)
    ? reservations.filter(r => r.status === 'cancelled').length
    : 0
  
  // 計算評論相關數據
  const averageRating = Array.isArray(comments) && comments.length > 0
    ? comments.reduce((sum, comment) => sum + comment.rating, 0) / comments.length
    : 0
  
  // 計算個人資料完整度
  const profileFields = ['nickname', 'email', 'phone', 'birthDate', 'avatar']
  const completedFields = profileFields.filter(field => {
    const value = profile[field]
    return value !== null && value !== undefined && value !== ''
  })
  const profileCompletionRate = (completedFields.length / profileFields.length) * 100
  
  // 計算會員天數
  const memberDays = profile?.createdDate
    ? Math.floor((now - new Date(profile.createdDate)) / (1000 * 60 * 60 * 24))
    : 0
  
  return {
    reservationCount: Array.isArray(reservations) ? reservations.length : 0,
    commentCount: Array.isArray(comments) ? comments.length : 0,
    totalPoints: profile?.points || 0,
    usedPoints,
    earnedPoints,
    availablePoints: (profile?.points || 0) - usedPoints,
    memberLevel: profile?.level || '一般會員',
    memberSince: profile?.createdDate ? new Date(profile.createdDate) : null,
    memberDays,
    lastLogin: profile?.lastLoginDate ? new Date(profile.lastLoginDate) : null,
    profileCompletionRate,
    upcomingReservations,
    completedReservations,
    cancelledReservations,
    averageRating: parseFloat(averageRating.toFixed(1))
  }
}

// 輔助函數 - 生成活動數據
function generateActivities(reservations, comments, pointLogs, daysLimit = 30) {
  const activities = []
  const now = new Date()
  
  // 添加預約活動
  if (Array.isArray(reservations)) {
    reservations
      .filter(reservation => {
        const reserveDate = new Date(reservation.reserveDate)
        const daysDiff = Math.floor((now - reserveDate) / (1000 * 60 * 60 * 24))
        return daysDiff <= daysLimit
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
  
  // 添加評論活動
  if (Array.isArray(comments)) {
    comments
      .filter(comment => {
        const commentDate = new Date(comment.commentDate)
        const daysDiff = Math.floor((now - commentDate) / (1000 * 60 * 60 * 24))
        return daysDiff <= daysLimit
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
  
  // 添加積分活動
  if (Array.isArray(pointLogs)) {
    pointLogs
      .filter(log => {
        const logDate = new Date(log.createdDate)
        const daysDiff = Math.floor((now - logDate) / (1000 * 60 * 60 * 24))
        return daysDiff <= daysLimit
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
}

// 導出所有會員 API 函數，方便統一引入
export {
  fetchMyProfile,
  fetchMyReservations,
  fetchMyComments,
  fetchPointLogs,
  updateMyProfile
}