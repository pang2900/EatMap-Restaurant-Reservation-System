/**
 * 路由遷移工具
 * 
 * 處理從舊路由結構到新路由結構的遷移
 * 提供向後相容性和平滑過渡功能
 */

import { RouteRedirects } from '@/config/routeStructure'

/**
 * 遷移狀態枚舉
 * @readonly
 * @enum {string}
 */
export const MigrationStatus = {
  PENDING: 'pending',     // 待遷移
  IN_PROGRESS: 'in_progress', // 遷移中
  COMPLETED: 'completed', // 已完成
  FAILED: 'failed'        // 遷移失敗
}

/**
 * 遷移類型枚舉
 * @readonly
 * @enum {string}
 */
export const MigrationType = {
  REDIRECT: 'redirect',   // 重定向
  RENAME: 'rename',       // 重命名
  MERGE: 'merge',         // 合併
  SPLIT: 'split',         // 拆分
  REMOVE: 'remove'        // 移除
}

/**
 * 路由遷移配置
 */
export const RouteMigrationConfig = {
  // 通知管理相關遷移
  notifications: {
    type: MigrationType.MERGE,
    status: MigrationStatus.COMPLETED,
    description: '合併通知列表和通知模板管理為統一的通知管理',
    migrations: [
      {
        from: { name: 'AdminNotificationList', path: '/admin/notifications/list' },
        to: { name: 'AdminNotificationManagement', path: '/admin/notifications' },
        type: MigrationType.REDIRECT,
        reason: '統一通知管理入口'
      },
      {
        from: { name: 'AdminNotificationTemplates', path: '/admin/notifications/templates' },
        to: { name: 'AdminNotificationManagement', path: '/admin/notifications' },
        type: MigrationType.MERGE,
        reason: '整合到統一通知管理頁面'
      }
    ]
  },

  // 用戶管理相關遷移
  users: {
    type: MigrationType.MERGE,
    status: MigrationStatus.COMPLETED,
    description: '合併用戶管理和會員管理為統一的用戶管理',
    migrations: [
      {
        from: { name: 'AdminMemberManagement', path: '/admin/member-management' },
        to: { name: 'AdminUserManagement', path: '/admin/users' },
        type: MigrationType.MERGE,
        reason: '統一用戶管理功能'
      },
      {
        from: { name: 'AdminMemberManagementExtended', path: '/admin/users/members' },
        to: { name: 'AdminUserManagement', path: '/admin/users' },
        type: MigrationType.MERGE,
        reason: '整合會員管理功能'
      }
    ]
  },

  // 營運管理相關遷移
  operations: {
    type: MigrationType.RENAME,
    status: MigrationStatus.COMPLETED,
    description: '將分散的營運功能整合到營運管理分組',
    migrations: [
      {
        from: { name: 'AdminReservations', path: '/admin/reservations' },
        to: { name: 'AdminReservationManagement', path: '/admin/operations/reservations' },
        type: MigrationType.RENAME,
        reason: '統一營運管理結構'
      },
      {
        from: { name: 'AdminComments', path: '/admin/comments' },
        to: { name: 'AdminCommentManagement', path: '/admin/operations/comments' },
        type: MigrationType.RENAME,
        reason: '統一營運管理結構'
      },
      {
        from: { name: 'AdminOrders', path: '/admin/orders' },
        to: { name: 'AdminOrderManagement', path: '/admin/operations/orders' },
        type: MigrationType.RENAME,
        reason: '統一營運管理結構'
      }
    ]
  },

  // 系統管理相關遷移
  system: {
    type: MigrationType.SPLIT,
    status: MigrationStatus.IN_PROGRESS,
    description: '將系統管理下的功能重新分組',
    migrations: [
      {
        from: { name: 'AdminSystemNotificationManagement', path: '/admin/system/notification-management' },
        to: { name: 'AdminNotificationManagement', path: '/admin/notifications' },
        type: MigrationType.RENAME,
        reason: '通知管理獨立為一個分組'
      },
      {
        from: { name: 'AdminSystemReservationManagement', path: '/admin/system/reservation-management' },
        to: { name: 'AdminReservationManagement', path: '/admin/operations/reservations' },
        type: MigrationType.RENAME,
        reason: '預約管理移至營運管理分組'
      }
    ]
  }
}

/**
 * 獲取路由遷移記錄
 * @returns {Array} 遷移記錄列表
 */
export function getMigrationHistory() {
  const history = []
  
  Object.entries(RouteMigrationConfig).forEach(([category, config]) => {
    config.migrations.forEach(migration => {
      history.push({
        category,
        ...migration,
        status: config.status,
        timestamp: new Date().toISOString()
      })
    })
  })
  
  return history.sort((a, b) => new Date(b.timestamp) - new Date(a.timestamp))
}

/**
 * 檢查路由是否需要遷移
 * @param {string} routeName - 路由名稱
 * @returns {Object|null} 遷移資訊或 null
 */
export function checkRouteMigration(routeName) {
  for (const [category, config] of Object.entries(RouteMigrationConfig)) {
    const migration = config.migrations.find(m => m.from.name === routeName)
    if (migration) {
      return {
        category,
        ...migration,
        status: config.status
      }
    }
  }
  return null
}

/**
 * 獲取路由重定向目標
 * @param {string} routePath - 路由路徑
 * @returns {string|null} 重定向目標或 null
 */
export function getRedirectTarget(routePath) {
  return RouteRedirects[routePath] || null
}

/**
 * 創建遷移警告訊息
 * @param {Object} migration - 遷移資訊
 * @returns {string} 警告訊息
 */
export function createMigrationWarning(migration) {
  const typeMessages = {
    [MigrationType.REDIRECT]: '此路由已重定向',
    [MigrationType.RENAME]: '此路由已重命名',
    [MigrationType.MERGE]: '此功能已合併到其他頁面',
    [MigrationType.SPLIT]: '此功能已拆分到多個頁面',
    [MigrationType.REMOVE]: '此功能已移除'
  }
  
  const baseMessage = typeMessages[migration.type] || '此路由已變更'
  return `${baseMessage}，請使用新路由：${migration.to.path}。原因：${migration.reason}`
}

/**
 * 路由變更日誌存儲
 */
const routeChangeLog = []

/**
 * 記錄路由遷移事件
 * @param {Object} event - 遷移事件
 */
export function logMigrationEvent(event) {
  const logEntry = {
    id: generateLogId(),
    timestamp: new Date().toISOString(),
    type: 'route_migration',
    sessionId: getSessionId(),
    ...event
  }
  
  // 添加到本地日誌
  routeChangeLog.push(logEntry)
  
  // 保持日誌在合理範圍內
  if (routeChangeLog.length > 5000) {
    routeChangeLog.splice(0, 1000) // 移除最舊的 1000 條記錄
  }
  
  // 在開發環境下輸出到控制台
  if (process.env.NODE_ENV === 'development') {
    console.info('Route Migration:', logEntry)
  }
  
  // 存儲到 localStorage（用於持久化）
  try {
    const recentLogs = routeChangeLog.slice(-100) // 只保存最近 100 條
    localStorage.setItem('route_migration_logs', JSON.stringify(recentLogs))
  } catch (error) {
    console.warn('Failed to save migration logs to localStorage:', error)
  }
  
  // 可以在這裡添加發送到日誌服務的邏輯
  if (process.env.NODE_ENV === 'production') {
    sendToLogService(logEntry)
  }
}

/**
 * 生成日誌 ID
 * @returns {string} 唯一的日誌 ID
 */
function generateLogId() {
  return `log_${Date.now()}_${Math.random().toString(36).substr(2, 9)}`
}

/**
 * 獲取會話 ID
 * @returns {string} 會話 ID
 */
function getSessionId() {
  let sessionId = sessionStorage.getItem('route_session_id')
  if (!sessionId) {
    sessionId = `session_${Date.now()}_${Math.random().toString(36).substr(2, 9)}`
    sessionStorage.setItem('route_session_id', sessionId)
  }
  return sessionId
}

/**
 * 發送日誌到服務端
 * @param {Object} logEntry - 日誌條目
 */
function sendToLogService(logEntry) {
  // 這裡可以實現發送到後端日誌服務的邏輯
  // 例如：
  // fetch('/api/logs/route-migration', {
  //   method: 'POST',
  //   headers: { 'Content-Type': 'application/json' },
  //   body: JSON.stringify(logEntry)
  // }).catch(error => console.warn('Failed to send log to service:', error))
}

/**
 * 獲取路由變更日誌
 * @param {Object} options - 查詢選項
 * @returns {Array} 日誌列表
 */
export function getRouteChangeLogs(options = {}) {
  const {
    limit = 100,
    type = null,
    startDate = null,
    endDate = null,
    sessionId = null
  } = options
  
  let logs = [...routeChangeLog]
  
  // 按類型過濾
  if (type) {
    logs = logs.filter(log => log.type === type)
  }
  
  // 按會話過濾
  if (sessionId) {
    logs = logs.filter(log => log.sessionId === sessionId)
  }
  
  // 按日期範圍過濾
  if (startDate) {
    logs = logs.filter(log => new Date(log.timestamp) >= new Date(startDate))
  }
  
  if (endDate) {
    logs = logs.filter(log => new Date(log.timestamp) <= new Date(endDate))
  }
  
  // 按時間倒序排列並限制數量
  return logs
    .sort((a, b) => new Date(b.timestamp) - new Date(a.timestamp))
    .slice(0, limit)
}

/**
 * 從 localStorage 載入歷史日誌
 */
export function loadHistoricalLogs() {
  try {
    const savedLogs = localStorage.getItem('route_migration_logs')
    if (savedLogs) {
      const logs = JSON.parse(savedLogs)
      // 合併到當前日誌中，避免重複
      logs.forEach(log => {
        if (!routeChangeLog.find(existing => existing.id === log.id)) {
          routeChangeLog.push(log)
        }
      })
    }
  } catch (error) {
    console.warn('Failed to load historical logs from localStorage:', error)
  }
}

/**
 * 清理舊日誌
 * @param {number} daysToKeep - 保留天數
 */
export function cleanupOldLogs(daysToKeep = 30) {
  const cutoffDate = new Date()
  cutoffDate.setDate(cutoffDate.getDate() - daysToKeep)
  
  const initialLength = routeChangeLog.length
  const filteredLogs = routeChangeLog.filter(log => 
    new Date(log.timestamp) >= cutoffDate
  )
  
  routeChangeLog.length = 0
  routeChangeLog.push(...filteredLogs)
  
  const removedCount = initialLength - routeChangeLog.length
  if (removedCount > 0) {
    console.info(`Cleaned up ${removedCount} old route migration logs`)
  }
  
  return removedCount
}

/**
 * 導出日誌為 JSON
 * @param {Object} options - 導出選項
 * @returns {string} JSON 格式的日誌
 */
export function exportLogs(options = {}) {
  const logs = getRouteChangeLogs(options)
  
  return JSON.stringify({
    exportedAt: new Date().toISOString(),
    totalLogs: logs.length,
    options,
    logs
  }, null, 2)
}

/**
 * 生成日誌統計報告
 * @returns {Object} 統計報告
 */
export function generateLogStatistics() {
  const logs = routeChangeLog
  const now = new Date()
  const last24Hours = new Date(now.getTime() - 24 * 60 * 60 * 1000)
  const last7Days = new Date(now.getTime() - 7 * 24 * 60 * 60 * 1000)
  
  const stats = {
    total: logs.length,
    last24Hours: logs.filter(log => new Date(log.timestamp) >= last24Hours).length,
    last7Days: logs.filter(log => new Date(log.timestamp) >= last7Days).length,
    byType: {},
    byAction: {},
    bySessions: {},
    topRedirects: {}
  }
  
  logs.forEach(log => {
    // 按類型統計
    stats.byType[log.type] = (stats.byType[log.type] || 0) + 1
    
    // 按操作統計
    if (log.action) {
      stats.byAction[log.action] = (stats.byAction[log.action] || 0) + 1
    }
    
    // 按會話統計
    if (log.sessionId) {
      stats.bySessions[log.sessionId] = (stats.bySessions[log.sessionId] || 0) + 1
    }
    
    // 統計熱門重定向
    if (log.action === 'route_redirect' && log.fromPath && log.toPath) {
      const redirectKey = `${log.fromPath} -> ${log.toPath}`
      stats.topRedirects[redirectKey] = (stats.topRedirects[redirectKey] || 0) + 1
    }
  })
  
  // 轉換為排序數組
  stats.topRedirectsList = Object.entries(stats.topRedirects)
    .sort(([, a], [, b]) => b - a)
    .slice(0, 10)
    .map(([redirect, count]) => ({ redirect, count }))
  
  stats.topSessionsList = Object.entries(stats.bySessions)
    .sort(([, a], [, b]) => b - a)
    .slice(0, 10)
    .map(([sessionId, count]) => ({ sessionId, count }))
  
  return stats
}

// 初始化時載入歷史日誌
loadHistoricalLogs()

/**
 * 處理路由遷移
 * @param {Object} router - Vue Router 實例
 * @param {string} fromRoute - 原路由
 * @param {string} toRoute - 目標路由
 */
export function handleRouteMigration(router, fromRoute, toRoute) {
  logMigrationEvent({
    action: 'redirect',
    from: fromRoute,
    to: toRoute,
    userAgent: navigator.userAgent
  })
  
  // 執行重定向
  router.replace(toRoute)
}

/**
 * 獲取遷移統計資訊
 * @returns {Object} 統計資訊
 */
export function getMigrationStatistics() {
  let totalMigrations = 0
  let completedMigrations = 0
  let pendingMigrations = 0
  let inProgressMigrations = 0
  
  const migrationsByType = {
    [MigrationType.REDIRECT]: 0,
    [MigrationType.RENAME]: 0,
    [MigrationType.MERGE]: 0,
    [MigrationType.SPLIT]: 0,
    [MigrationType.REMOVE]: 0
  }
  
  Object.values(RouteMigrationConfig).forEach(config => {
    config.migrations.forEach(migration => {
      totalMigrations++
      migrationsByType[migration.type]++
      
      switch (config.status) {
        case MigrationStatus.COMPLETED:
          completedMigrations++
          break
        case MigrationStatus.PENDING:
          pendingMigrations++
          break
        case MigrationStatus.IN_PROGRESS:
          inProgressMigrations++
          break
      }
    })
  })
  
  return {
    total: totalMigrations,
    completed: completedMigrations,
    pending: pendingMigrations,
    inProgress: inProgressMigrations,
    byType: migrationsByType,
    completionRate: totalMigrations > 0 ? (completedMigrations / totalMigrations * 100).toFixed(1) : 0
  }
}

/**
 * 驗證遷移配置
 * @returns {Object} 驗證結果
 */
export function validateMigrationConfig() {
  const errors = []
  const warnings = []
  
  Object.entries(RouteMigrationConfig).forEach(([category, config]) => {
    // 檢查必需字段
    if (!config.type) {
      errors.push(`Category ${category}: missing type`)
    }
    
    if (!config.status) {
      errors.push(`Category ${category}: missing status`)
    }
    
    if (!Array.isArray(config.migrations)) {
      errors.push(`Category ${category}: migrations must be an array`)
      return
    }
    
    // 檢查每個遷移項目
    config.migrations.forEach((migration, index) => {
      if (!migration.from || !migration.from.name || !migration.from.path) {
        errors.push(`Category ${category}, migration ${index}: invalid 'from' configuration`)
      }
      
      if (!migration.to || !migration.to.name || !migration.to.path) {
        errors.push(`Category ${category}, migration ${index}: invalid 'to' configuration`)
      }
      
      if (!migration.type || !Object.values(MigrationType).includes(migration.type)) {
        errors.push(`Category ${category}, migration ${index}: invalid type`)
      }
      
      if (!migration.reason) {
        warnings.push(`Category ${category}, migration ${index}: missing reason`)
      }
    })
  })
  
  return {
    isValid: errors.length === 0,
    errors,
    warnings
  }
}

/**
 * 生成遷移報告
 * @returns {Object} 遷移報告
 */
export function generateMigrationReport() {
  const statistics = getMigrationStatistics()
  const validation = validateMigrationConfig()
  const history = getMigrationHistory()
  
  return {
    summary: {
      totalCategories: Object.keys(RouteMigrationConfig).length,
      ...statistics
    },
    validation,
    recentMigrations: history.slice(0, 10), // 最近 10 個遷移
    categories: Object.keys(RouteMigrationConfig),
    generatedAt: new Date().toISOString()
  }
}

/**
 * 檢查是否有待處理的遷移
 * @returns {boolean} 是否有待處理的遷移
 */
export function hasPendingMigrations() {
  return Object.values(RouteMigrationConfig).some(config => 
    config.status === MigrationStatus.PENDING || 
    config.status === MigrationStatus.IN_PROGRESS
  )
}

/**
 * 獲取下一個待處理的遷移
 * @returns {Object|null} 下一個遷移或 null
 */
export function getNextPendingMigration() {
  for (const [category, config] of Object.entries(RouteMigrationConfig)) {
    if (config.status === MigrationStatus.PENDING) {
      return {
        category,
        ...config,
        migrations: config.migrations
      }
    }
  }
  return null
}

/**
 * 標記遷移為完成
 * @param {string} category - 遷移類別
 */
export function markMigrationCompleted(category) {
  if (RouteMigrationConfig[category]) {
    RouteMigrationConfig[category].status = MigrationStatus.COMPLETED
    
    logMigrationEvent({
      action: 'mark_completed',
      category,
      timestamp: new Date().toISOString()
    })
  }
}

/**
 * 回滾遷移
 * @param {string} category - 遷移類別
 */
export function rollbackMigration(category) {
  if (RouteMigrationConfig[category]) {
    RouteMigrationConfig[category].status = MigrationStatus.PENDING
    
    logMigrationEvent({
      action: 'rollback',
      category,
      timestamp: new Date().toISOString()
    })
  }
}