// src/utils/memberDataUtils.js

/**
 * 會員數據處理工具
 * 提供會員數據的格式化、計算和處理函數
 */

/**
 * 格式化活動時間
 * @param {string|Date} time 時間
 * @returns {string} 格式化後的時間字符串
 */
export function formatActivityTime(time) {
  const date = new Date(time)
  const now = new Date()
  const diffInHours = Math.floor((now - date) / (1000 * 60 * 60))
  
  if (diffInHours < 1) {
    return '剛剛'
  } else if (diffInHours < 24) {
    return `${diffInHours} 小時前`
  } else if (diffInHours < 24 * 7) {
    const days = Math.floor(diffInHours / 24)
    return `${days} 天前`
  } else {
    return date.toLocaleDateString('zh-TW', {
      month: 'short',
      day: 'numeric'
    })
  }
}

/**
 * 獲取活動圖標
 * @param {string} type 活動類型
 * @returns {string} 圖標名稱
 */
export function getActivityIcon(type) {
  const iconMap = {
    reservation: 'Calendar',
    comment: 'ChatDotRound',
    points: 'Trophy',
    profile: 'User',
    rating: 'Star'
  }
  return iconMap[type] || 'InfoFilled'
}

/**
 * 獲取活動顏色
 * @param {string} type 活動類型
 * @returns {string} 顏色代碼
 */
export function getActivityColor(type) {
  const colorMap = {
    reservation: '#409eff',
    comment: '#67c23a',
    points: '#e6a23c',
    profile: '#909399',
    rating: '#f56c6c'
  }
  return colorMap[type] || '#909399'
}

/**
 * 獲取活動類型文字
 * @param {string} type 活動類型
 * @returns {string} 類型文字
 */
export function getActivityTypeText(type) {
  const textMap = {
    reservation: '預約',
    comment: '評論',
    points: '積分',
    profile: '個人資料',
    rating: '評分'
  }
  return textMap[type] || '活動'
}

/**
 * 計算個人資料完整度
 * @param {Object} profile 個人資料
 * @returns {number} 完整度百分比
 */
export function calculateProfileCompletionRate(profile) {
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

/**
 * 按日期分組活動
 * @param {Array} activities 活動列表
 * @returns {Object} 按日期分組的活動
 */
export function groupActivitiesByDate(activities) {
  if (!Array.isArray(activities)) return {}
  
  return activities.reduce((groups, activity) => {
    const date = new Date(activity.time).toLocaleDateString('zh-TW')
    if (!groups[date]) {
      groups[date] = []
    }
    groups[date].push(activity)
    return groups
  }, {})
}

/**
 * 過濾活動
 * @param {Array} activities 活動列表
 * @param {Object} filter 過濾條件
 * @returns {Array} 過濾後的活動
 */
export function filterActivities(activities, filter = {}) {
  if (!Array.isArray(activities)) return []
  if (!filter || Object.keys(filter).length === 0) return activities
  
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
    
    if (filter.status && activity.status !== filter.status) {
      match = false
    }
    
    return match
  })
}

/**
 * 格式化會員等級
 * @param {string} level 會員等級
 * @returns {Object} 格式化後的等級信息
 */
export function formatMemberLevel(level) {
  const levelMap = {
    '一般會員': { color: '#909399', icon: 'User' },
    '銀牌會員': { color: '#C0C0C0', icon: 'Medal' },
    '金牌會員': { color: '#FFD700', icon: 'Medal' },
    '鑽石會員': { color: '#B9F2FF', icon: 'Diamond' },
    '餐廳管理員': { color: '#67C23A', icon: 'Shop' }
  }
  
  return levelMap[level] || { color: '#909399', icon: 'User' }
}

/**
 * 格式化預約狀態
 * @param {string} status 預約狀態
 * @returns {Object} 格式化後的狀態信息
 */
export function formatReservationStatus(status) {
  const statusMap = {
    'pending': { text: '待確認', color: '#E6A23C', icon: 'Clock' },
    'confirmed': { text: '已確認', color: '#409EFF', icon: 'Check' },
    'completed': { text: '已完成', color: '#67C23A', icon: 'CircleCheck' },
    'cancelled': { text: '已取消', color: '#F56C6C', icon: 'Close' },
    'no_show': { text: '未出席', color: '#909399', icon: 'CircleClose' }
  }
  
  return statusMap[status] || { text: '未知', color: '#909399', icon: 'QuestionFilled' }
}

/**
 * 格式化評分
 * @param {number} rating 評分
 * @returns {string} 格式化後的評分文字
 */
export function formatRating(rating) {
  if (rating >= 4.5) return '極佳'
  if (rating >= 4) return '很好'
  if (rating >= 3.5) return '良好'
  if (rating >= 3) return '普通'
  if (rating >= 2) return '不佳'
  return '差'
}

/**
 * 格式化積分變動
 * @param {number} pointChange 積分變動
 * @returns {Object} 格式化後的積分變動信息
 */
export function formatPointChange(pointChange) {
  if (pointChange > 0) {
    return {
      text: `+${pointChange}`,
      color: '#67C23A',
      type: 'earned'
    }
  } else {
    return {
      text: pointChange.toString(),
      color: '#F56C6C',
      type: 'used'
    }
  }
}

/**
 * 格式化會員統計數據
 * @param {Object} stats 統計數據
 * @returns {Array} 格式化後的統計數據列表
 */
export function formatMemberStats(stats) {
  return [
    {
      key: 'reservationCount',
      label: '預約次數',
      value: stats.reservationCount || 0,
      icon: 'Calendar',
      color: '#409EFF'
    },
    {
      key: 'commentCount',
      label: '評論數量',
      value: stats.commentCount || 0,
      icon: 'ChatDotRound',
      color: '#67C23A'
    },
    {
      key: 'totalPoints',
      label: '累積積分',
      value: stats.totalPoints || 0,
      icon: 'Trophy',
      color: '#E6A23C'
    },
    {
      key: 'memberDays',
      label: '會員天數',
      value: stats.memberDays || 0,
      icon: 'Timer',
      color: '#909399'
    }
  ]
}