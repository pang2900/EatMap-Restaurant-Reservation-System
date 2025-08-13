/**
 * 路由重定向管理器
 * 
 * 處理路由重定向邏輯、日誌記錄和遷移策略
 * 確保舊 URL 能夠正確重定向到新的路由結構
 */

import { RouteRedirects } from '@/config/routeStructure'
import { logMigrationEvent } from './routeMigration'

/**
 * 重定向類型枚舉
 * @readonly
 * @enum {string}
 */
export const RedirectType = {
  /** 永久重定向 - 路由已永久移動 */
  PERMANENT: 'permanent',
  /** 臨時重定向 - 路由暫時移動 */
  TEMPORARY: 'temporary',
  /** 功能合併 - 功能已合併到其他頁面 */
  MERGE: 'merge',
  /** 結構重組 - 路由結構重新組織 */
  RESTRUCTURE: 'restructure'
}

/**
 * 重定向原因枚舉
 * @readonly
 * @enum {string}
 */
export const RedirectReason = {
  ROUTE_RESTRUCTURE: 'route_restructure',
  FEATURE_MERGE: 'feature_merge',
  NAVIGATION_REORGANIZE: 'navigation_reorganize',
  LEGACY_COMPATIBILITY: 'legacy_compatibility',
  URL_STANDARDIZATION: 'url_standardization'
}

/**
 * 詳細的重定向配置
 * 包含重定向規則、類型、原因和元數據
 */
export const DetailedRedirectConfig = {
  // 通知管理相關重定向
  '/admin/system/notification-management': {
    target: '/admin/notifications',
    targetName: 'AdminNotificationManagement',
    type: RedirectType.RESTRUCTURE,
    reason: RedirectReason.NAVIGATION_REORGANIZE,
    description: '通知管理從系統管理分組移至獨立的通知管理分組',
    implementedAt: '2024-01-15',
    deprecatedAt: null,
    removeAt: '2024-06-01'
  },
  
  '/admin/notifications/list': {
    target: '/admin/notifications',
    targetName: 'AdminNotificationManagement',
    type: RedirectType.MERGE,
    reason: RedirectReason.FEATURE_MERGE,
    description: '通知列表功能合併到統一的通知管理頁面',
    implementedAt: '2024-01-15',
    deprecatedAt: null,
    removeAt: '2024-06-01'
  },
  
  '/admin/notifications/templates': {
    target: '/admin/notifications',
    targetName: 'AdminNotificationManagement',
    type: RedirectType.MERGE,
    reason: RedirectReason.FEATURE_MERGE,
    description: '通知模板管理整合到統一的通知管理頁面',
    implementedAt: '2024-01-15',
    deprecatedAt: null,
    removeAt: '2024-06-01'
  },

  // 用戶管理相關重定向
  '/admin/member-management': {
    target: '/admin/users',
    targetName: 'AdminUserManagement',
    type: RedirectType.MERGE,
    reason: RedirectReason.FEATURE_MERGE,
    description: '會員管理功能合併到統一的用戶管理',
    implementedAt: '2024-01-15',
    deprecatedAt: null,
    removeAt: '2024-06-01'
  },
  
  '/admin/user-management': {
    target: '/admin/users',
    targetName: 'AdminUserManagement',
    type: RedirectType.PERMANENT,
    reason: RedirectReason.URL_STANDARDIZATION,
    description: '用戶管理 URL 標準化',
    implementedAt: '2024-01-15',
    deprecatedAt: null,
    removeAt: '2024-06-01'
  },

  // 營運管理相關重定向
  '/admin/system/reservation-management': {
    target: '/admin/operations/reservations',
    targetName: 'AdminReservationManagement',
    type: RedirectType.RESTRUCTURE,
    reason: RedirectReason.NAVIGATION_REORGANIZE,
    description: '預約管理從系統管理分組移至營運管理分組',
    implementedAt: '2024-01-15',
    deprecatedAt: null,
    removeAt: '2024-06-01'
  },
  
  '/admin/reservations': {
    target: '/admin/operations/reservations',
    targetName: 'AdminReservationManagement',
    type: RedirectType.RESTRUCTURE,
    reason: RedirectReason.ROUTE_RESTRUCTURE,
    description: '預約管理路由結構重組',
    implementedAt: '2024-01-15',
    deprecatedAt: null,
    removeAt: '2024-06-01'
  },
  
  '/admin/comments': {
    target: '/admin/operations/comments',
    targetName: 'AdminCommentManagement',
    type: RedirectType.RESTRUCTURE,
    reason: RedirectReason.ROUTE_RESTRUCTURE,
    description: '評論管理路由結構重組',
    implementedAt: '2024-01-15',
    deprecatedAt: null,
    removeAt: '2024-06-01'
  },
  
  '/admin/orders': {
    target: '/admin/operations/orders',
    targetName: 'AdminOrderManagement',
    type: RedirectType.RESTRUCTURE,
    reason: RedirectReason.ROUTE_RESTRUCTURE,
    description: '訂單管理路由結構重組',
    implementedAt: '2024-01-15',
    deprecatedAt: null,
    removeAt: '2024-06-01'
  },

  // 報表統計相關重定向
  '/admin/user-reports': {
    target: '/admin/reports/users',
    targetName: 'AdminUserReports',
    type: RedirectType.RESTRUCTURE,
    reason: RedirectReason.NAVIGATION_REORGANIZE,
    description: '用戶報表移至報表統計分組',
    implementedAt: '2024-01-15',
    deprecatedAt: null,
    removeAt: '2024-06-01'
  },
  
  '/admin/reservation-reports': {
    target: '/admin/reports/reservations',
    targetName: 'AdminReservationReports',
    type: RedirectType.RESTRUCTURE,
    reason: RedirectReason.NAVIGATION_REORGANIZE,
    description: '預約報表移至報表統計分組',
    implementedAt: '2024-01-15',
    deprecatedAt: null,
    removeAt: '2024-06-01'
  },
  
  '/admin/revenue-reports': {
    target: '/admin/reports/revenue',
    targetName: 'AdminRevenueReports',
    type: RedirectType.RESTRUCTURE,
    reason: RedirectReason.NAVIGATION_REORGANIZE,
    description: '營收報表移至報表統計分組',
    implementedAt: '2024-01-15',
    deprecatedAt: null,
    removeAt: '2024-06-01'
  },
  
  '/admin/system-reports': {
    target: '/admin/reports/system',
    targetName: 'AdminSystemReports',
    type: RedirectType.RESTRUCTURE,
    reason: RedirectReason.NAVIGATION_REORGANIZE,
    description: '系統報表移至報表統計分組',
    implementedAt: '2024-01-15',
    deprecatedAt: null,
    removeAt: '2024-06-01'
  },

  // 系統管理相關重定向
  '/admin/settings': {
    target: '/admin/system/settings',
    targetName: 'AdminSystemSettings',
    type: RedirectType.RESTRUCTURE,
    reason: RedirectReason.ROUTE_RESTRUCTURE,
    description: '系統設定路由結構重組',
    implementedAt: '2024-01-15',
    deprecatedAt: null,
    removeAt: '2024-06-01'
  },
  
  '/admin/logs': {
    target: '/admin/system/logs',
    targetName: 'AdminSystemLogs',
    type: RedirectType.RESTRUCTURE,
    reason: RedirectReason.ROUTE_RESTRUCTURE,
    description: '操作日誌路由結構重組',
    implementedAt: '2024-01-15',
    deprecatedAt: null,
    removeAt: '2024-06-01'
  },
  
  '/admin/monitoring': {
    target: '/admin/system/monitoring',
    targetName: 'AdminSystemMonitoring',
    type: RedirectType.RESTRUCTURE,
    reason: RedirectReason.ROUTE_RESTRUCTURE,
    description: '系統監控路由結構重組',
    implementedAt: '2024-01-15',
    deprecatedAt: null,
    removeAt: '2024-06-01'
  },

  // 餐廳管理相關重定向
  '/admin/restaurant-list': {
    target: '/admin/restaurants',
    targetName: 'AdminRestaurantManagement',
    type: RedirectType.PERMANENT,
    reason: RedirectReason.URL_STANDARDIZATION,
    description: '餐廳列表 URL 標準化',
    implementedAt: '2024-01-15',
    deprecatedAt: null,
    removeAt: '2024-06-01'
  },
  
  '/admin/restaurant-approval': {
    target: '/admin/restaurants/approvals',
    targetName: 'AdminRestaurantApproval',
    type: RedirectType.RESTRUCTURE,
    reason: RedirectReason.ROUTE_RESTRUCTURE,
    description: '餐廳審核路由結構重組',
    implementedAt: '2024-01-15',
    deprecatedAt: null,
    removeAt: '2024-06-01'
  }
}

/**
 * 路由重定向管理器類
 */
export class RouteRedirectManager {
  constructor() {
    this.redirectHistory = []
    this.redirectStats = {
      totalRedirects: 0,
      redirectsByType: {},
      redirectsByReason: {},
      recentRedirects: []
    }
  }

  /**
   * 檢查路由是否需要重定向
   * @param {string} path - 當前路由路徑
   * @returns {Object|null} 重定向配置或 null
   */
  checkRedirect(path) {
    // 標準化路徑（移除尾部斜線）
    const normalizedPath = path.replace(/\/$/, '') || '/'
    
    // 檢查詳細配置
    if (DetailedRedirectConfig[normalizedPath]) {
      return DetailedRedirectConfig[normalizedPath]
    }
    
    // 檢查基本重定向配置
    if (RouteRedirects[normalizedPath]) {
      return {
        target: RouteRedirects[normalizedPath],
        type: RedirectType.PERMANENT,
        reason: RedirectReason.LEGACY_COMPATIBILITY,
        description: '舊路由重定向'
      }
    }
    
    return null
  }

  /**
   * 執行路由重定向
   * @param {Object} router - Vue Router 實例
   * @param {Object} from - 來源路由
   * @param {Object} to - 目標路由
   * @param {Object} redirectConfig - 重定向配置
   */
  executeRedirect(router, from, to, redirectConfig) {
    const redirectEvent = {
      timestamp: new Date().toISOString(),
      fromPath: from.fullPath,
      toPath: redirectConfig.target,
      targetName: redirectConfig.targetName,
      type: redirectConfig.type,
      reason: redirectConfig.reason,
      description: redirectConfig.description,
      userAgent: navigator.userAgent,
      referrer: document.referrer
    }

    // 記錄重定向事件
    this.logRedirect(redirectEvent)
    
    // 更新統計資訊
    this.updateStats(redirectConfig)
    
    // 執行重定向
    if (redirectConfig.targetName) {
      router.replace({ name: redirectConfig.targetName })
    } else {
      router.replace(redirectConfig.target)
    }
  }

  /**
   * 記錄重定向事件
   * @param {Object} event - 重定向事件
   */
  logRedirect(event) {
    // 添加到歷史記錄
    this.redirectHistory.push(event)
    
    // 保持歷史記錄在合理範圍內
    if (this.redirectHistory.length > 1000) {
      this.redirectHistory = this.redirectHistory.slice(-500)
    }
    
    // 記錄到遷移日誌
    logMigrationEvent({
      action: 'route_redirect',
      ...event
    })
    
    // 開發環境下輸出到控制台
    if (process.env.NODE_ENV === 'development') {
      console.info(`Route Redirect: ${event.fromPath} -> ${event.toPath}`, {
        type: event.type,
        reason: event.reason,
        description: event.description
      })
    }
    
    // 生產環境下可以發送到分析服務
    if (process.env.NODE_ENV === 'production') {
      this.sendToAnalytics(event)
    }
  }

  /**
   * 更新重定向統計資訊
   * @param {Object} redirectConfig - 重定向配置
   */
  updateStats(redirectConfig) {
    this.redirectStats.totalRedirects++
    
    // 按類型統計
    const type = redirectConfig.type
    this.redirectStats.redirectsByType[type] = (this.redirectStats.redirectsByType[type] || 0) + 1
    
    // 按原因統計
    const reason = redirectConfig.reason
    this.redirectStats.redirectsByReason[reason] = (this.redirectStats.redirectsByReason[reason] || 0) + 1
    
    // 記錄最近的重定向
    this.redirectStats.recentRedirects.unshift({
      timestamp: new Date().toISOString(),
      type,
      reason,
      target: redirectConfig.target
    })
    
    // 保持最近記錄在合理範圍內
    if (this.redirectStats.recentRedirects.length > 50) {
      this.redirectStats.recentRedirects = this.redirectStats.recentRedirects.slice(0, 50)
    }
  }

  /**
   * 發送重定向事件到分析服務
   * @param {Object} event - 重定向事件
   */
  sendToAnalytics(event) {
    // 這裡可以集成 Google Analytics、Mixpanel 等分析服務
    // 例如：
    // gtag('event', 'route_redirect', {
    //   from_path: event.fromPath,
    //   to_path: event.toPath,
    //   redirect_type: event.type,
    //   redirect_reason: event.reason
    // })
  }

  /**
   * 獲取重定向統計資訊
   * @returns {Object} 統計資訊
   */
  getStats() {
    return {
      ...this.redirectStats,
      totalConfigurations: Object.keys(DetailedRedirectConfig).length,
      activeRedirects: Object.values(DetailedRedirectConfig).filter(
        config => !config.deprecatedAt || new Date(config.deprecatedAt) > new Date()
      ).length
    }
  }

  /**
   * 獲取重定向歷史記錄
   * @param {number} limit - 限制數量
   * @returns {Array} 歷史記錄
   */
  getHistory(limit = 100) {
    return this.redirectHistory.slice(-limit).reverse()
  }

  /**
   * 清理過期的重定向配置
   * @returns {Array} 被清理的配置
   */
  cleanupExpiredRedirects() {
    const now = new Date()
    const expired = []
    
    Object.entries(DetailedRedirectConfig).forEach(([path, config]) => {
      if (config.removeAt && new Date(config.removeAt) <= now) {
        expired.push({ path, config })
        delete DetailedRedirectConfig[path]
      }
    })
    
    if (expired.length > 0) {
      console.info(`Cleaned up ${expired.length} expired redirect configurations:`, expired)
    }
    
    return expired
  }

  /**
   * 驗證重定向配置
   * @returns {Object} 驗證結果
   */
  validateRedirectConfig() {
    const errors = []
    const warnings = []
    
    Object.entries(DetailedRedirectConfig).forEach(([path, config]) => {
      // 檢查必需字段
      if (!config.target) {
        errors.push(`Redirect ${path}: missing target`)
      }
      
      if (!config.type) {
        errors.push(`Redirect ${path}: missing type`)
      }
      
      if (!config.reason) {
        errors.push(`Redirect ${path}: missing reason`)
      }
      
      // 檢查日期格式
      if (config.implementedAt && isNaN(Date.parse(config.implementedAt))) {
        errors.push(`Redirect ${path}: invalid implementedAt date`)
      }
      
      if (config.removeAt && isNaN(Date.parse(config.removeAt))) {
        errors.push(`Redirect ${path}: invalid removeAt date`)
      }
      
      // 檢查是否即將過期
      if (config.removeAt) {
        const removeDate = new Date(config.removeAt)
        const warningDate = new Date()
        warningDate.setMonth(warningDate.getMonth() + 1) // 一個月後
        
        if (removeDate <= warningDate) {
          warnings.push(`Redirect ${path}: will be removed on ${config.removeAt}`)
        }
      }
    })
    
    return {
      isValid: errors.length === 0,
      errors,
      warnings,
      totalConfigurations: Object.keys(DetailedRedirectConfig).length
    }
  }

  /**
   * 生成重定向報告
   * @returns {Object} 重定向報告
   */
  generateReport() {
    const stats = this.getStats()
    const validation = this.validateRedirectConfig()
    const recentHistory = this.getHistory(20)
    
    return {
      summary: {
        totalConfigurations: stats.totalConfigurations,
        activeRedirects: stats.activeRedirects,
        totalExecutions: stats.totalRedirects,
        configurationHealth: validation.isValid ? 'healthy' : 'issues_found'
      },
      statistics: stats,
      validation,
      recentActivity: recentHistory,
      upcomingRemovals: Object.entries(DetailedRedirectConfig)
        .filter(([, config]) => config.removeAt && new Date(config.removeAt) > new Date())
        .map(([path, config]) => ({
          path,
          removeAt: config.removeAt,
          description: config.description
        }))
        .sort((a, b) => new Date(a.removeAt) - new Date(b.removeAt)),
      generatedAt: new Date().toISOString()
    }
  }
}

// 創建全局重定向管理器實例
export const redirectManager = new RouteRedirectManager()

/**
 * Vue Router 導航守衛，處理路由重定向
 * @param {Object} to - 目標路由
 * @param {Object} from - 來源路由
 * @param {Function} next - 導航守衛回調
 */
export function handleRouteRedirect(to, from, next) {
  const redirectConfig = redirectManager.checkRedirect(to.path)
  
  if (redirectConfig) {
    // 記錄重定向事件
    redirectManager.logRedirect({
      timestamp: new Date().toISOString(),
      fromPath: from.fullPath,
      toPath: redirectConfig.target,
      targetName: redirectConfig.targetName,
      type: redirectConfig.type,
      reason: redirectConfig.reason,
      description: redirectConfig.description,
      userAgent: navigator.userAgent,
      referrer: document.referrer
    })
    
    // 更新統計資訊
    redirectManager.updateStats(redirectConfig)
    
    // 執行重定向
    if (redirectConfig.targetName) {
      next({ name: redirectConfig.targetName })
    } else {
      next(redirectConfig.target)
    }
  } else {
    next()
  }
}

/**
 * 初始化重定向管理器
 * @param {Object} router - Vue Router 實例
 */
export function initializeRedirectManager(router) {
  // 注意：不要在這裡添加 beforeEach 守衛，因為它已經在 guards.js 中處理了
  
  // 定期清理過期配置
  setInterval(() => {
    redirectManager.cleanupExpiredRedirects()
  }, 24 * 60 * 60 * 1000) // 每天檢查一次
  
  // 開發環境下輸出初始化資訊
  if (process.env.NODE_ENV === 'development') {
    const stats = redirectManager.getStats()
    console.info('Route Redirect Manager initialized:', {
      totalConfigurations: stats.totalConfigurations,
      activeRedirects: stats.activeRedirects
    })
  }
}

export default redirectManager