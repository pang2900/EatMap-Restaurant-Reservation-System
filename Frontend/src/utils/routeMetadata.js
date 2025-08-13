/**
 * 路由元數據工具函數
 * 
 * 提供統一的路由元數據管理和操作功能
 */

import { RouteStatus, RouteGroups } from '@/config/routeStructure'
import { ROLES } from './permissions.js'

/**
 * 權限級別枚舉
 * @readonly
 * @enum {string}
 */
export const PermissionLevels = {
  READ: 'read',
  WRITE: 'write',
  DELETE: 'delete',
  ADMIN: 'admin'
}

/**
 * 快取策略枚舉
 * @readonly
 * @enum {string}
 */
export const CacheStrategies = {
  NO_CACHE: 'no-cache',
  BROWSER_CACHE: 'browser-cache',
  MEMORY_CACHE: 'memory-cache',
  PERSISTENT_CACHE: 'persistent-cache'
}

/**
 * 創建基礎路由元數據
 * @param {Object} options - 元數據選項
 * @returns {Object} 路由元數據
 */
export function createBasicRouteMeta(options) {
  const {
    title,
    icon,
    description,
    group,
    status = RouteStatus.ACTIVE,
    requiresAuth = true,
    roles = [ROLES.ADMIN]
  } = options

  return {
    title,
    icon,
    description,
    group,
    status,
    requiresAuth,
    roles,
    // 預設值
    showInNav: true,
    order: 0,
    breadcrumb: [],
    permissions: {},
    cache: {
      strategy: CacheStrategies.BROWSER_CACHE,
      ttl: 300 // 5 分鐘
    }
  }
}

/**
 * 創建詳情頁面路由元數據
 * @param {Object} options - 元數據選項
 * @returns {Object} 路由元數據
 */
export function createDetailRouteMeta(options) {
  const basicMeta = createBasicRouteMeta(options)
  
  return {
    ...basicMeta,
    showInNav: false, // 詳情頁面通常不在導覽中顯示
    cache: {
      strategy: CacheStrategies.NO_CACHE, // 詳情頁面不快取
      ttl: 0
    },
    permissions: {
      [PermissionLevels.READ]: true,
      [PermissionLevels.WRITE]: options.allowEdit !== false,
      [PermissionLevels.DELETE]: options.allowDelete === true
    }
  }
}

/**
 * 創建管理頁面路由元數據
 * @param {Object} options - 元數據選項
 * @returns {Object} 路由元數據
 */
export function createManagementRouteMeta(options) {
  const basicMeta = createBasicRouteMeta(options)
  
  return {
    ...basicMeta,
    permissions: {
      [PermissionLevels.READ]: true,
      [PermissionLevels.WRITE]: true,
      [PermissionLevels.DELETE]: options.allowDelete !== false,
      [PermissionLevels.ADMIN]: true
    },
    cache: {
      strategy: CacheStrategies.MEMORY_CACHE,
      ttl: 60 // 1 分鐘
    }
  }
}

/**
 * 創建報表頁面路由元數據
 * @param {Object} options - 元數據選項
 * @returns {Object} 路由元數據
 */
export function createReportRouteMeta(options) {
  const basicMeta = createBasicRouteMeta(options)
  
  return {
    ...basicMeta,
    permissions: {
      [PermissionLevels.READ]: true,
      [PermissionLevels.WRITE]: false, // 報表通常只讀
      [PermissionLevels.DELETE]: false,
      [PermissionLevels.ADMIN]: false
    },
    cache: {
      strategy: CacheStrategies.PERSISTENT_CACHE,
      ttl: 1800 // 30 分鐘
    }
  }
}

/**
 * 創建設定頁面路由元數據
 * @param {Object} options - 元數據選項
 * @returns {Object} 路由元數據
 */
export function createSettingsRouteMeta(options) {
  const basicMeta = createBasicRouteMeta(options)
  
  return {
    ...basicMeta,
    roles: [ROLES.SUPER_ADMIN], // 設定頁面需要更高權限
    permissions: {
      [PermissionLevels.READ]: true,
      [PermissionLevels.WRITE]: true,
      [PermissionLevels.DELETE]: false,
      [PermissionLevels.ADMIN]: true
    },
    cache: {
      strategy: CacheStrategies.NO_CACHE, // 設定頁面不快取
      ttl: 0
    }
  }
}

/**
 * 生成麵包屑路徑
 * @param {string} group - 分組名稱
 * @param {string} feature - 功能名稱
 * @param {string} [action] - 操作名稱（可選）
 * @returns {string[]} 麵包屑路徑
 */
export function generateBreadcrumb(group, feature, action = '') {
  const groupTitles = {
    [RouteGroups.DASHBOARD]: '儀表板',
    [RouteGroups.USERS]: '用戶管理',
    [RouteGroups.RESTAURANTS]: '餐廳管理',
    [RouteGroups.OPERATIONS]: '營運管理',
    [RouteGroups.NOTIFICATIONS]: '通知管理',
    [RouteGroups.REPORTS]: '報表統計',
    [RouteGroups.SYSTEM]: '系統管理'
  }

  const featureTitles = {
    // 用戶管理
    'management': '用戶管理',
    'roles': '角色權限管理',
    'detail': '用戶詳情',
    'permissions': '權限設定',
    
    // 餐廳管理
    'list': '餐廳列表',
    'approval': '餐廳審核',
    
    // 營運管理
    'reservations': '預約管理',
    'comments': '評論管理',
    'orders': '訂單管理',
    
    // 通知管理
    'notifications': '通知管理',
    'templates': '通知模板',
    
    // 報表統計
    'users': '用戶報表',
    'system': '系統報表',
    'revenue': '營收報表',
    
    // 系統管理
    'settings': '系統設定',
    'logs': '操作日誌',
    'monitoring': '系統監控'
  }

  const breadcrumb = [groupTitles[group] || group]
  
  if (feature && featureTitles[feature]) {
    breadcrumb.push(featureTitles[feature])
  }
  
  if (action) {
    breadcrumb.push(action)
  }
  
  return breadcrumb
}

/**
 * 檢查路由是否需要特定權限
 * @param {Object} routeMeta - 路由元數據
 * @param {string} permission - 權限類型
 * @returns {boolean} 是否需要權限
 */
export function requiresPermission(routeMeta, permission) {
  if (!routeMeta.permissions) {
    return false
  }
  
  return routeMeta.permissions[permission] === true
}

/**
 * 檢查用戶是否有訪問路由的權限
 * @param {Object} routeMeta - 路由元數據
 * @param {Object} user - 用戶對象
 * @returns {boolean} 是否有權限
 */
export function hasRouteAccess(routeMeta, user) {
  // 檢查認證要求
  if (routeMeta.requiresAuth && !user) {
    return false
  }
  
  // 檢查角色要求
  if (routeMeta.roles && routeMeta.roles.length > 0) {
    if (!user || !user.role || !routeMeta.roles.includes(user.role)) {
      return false
    }
  }
  
  // 檢查路由狀態
  if (routeMeta.status === RouteStatus.HIDDEN) {
    return false
  }
  
  return true
}

/**
 * 獲取路由的快取配置
 * @param {Object} routeMeta - 路由元數據
 * @returns {Object} 快取配置
 */
export function getRouteCacheConfig(routeMeta) {
  const defaultCache = {
    strategy: CacheStrategies.BROWSER_CACHE,
    ttl: 300
  }
  
  return routeMeta.cache || defaultCache
}

/**
 * 檢查路由是否應該在導覽中顯示
 * @param {Object} routeMeta - 路由元數據
 * @param {Object} user - 用戶對象
 * @returns {boolean} 是否顯示
 */
export function shouldShowInNav(routeMeta, user) {
  // 基本顯示檢查
  if (routeMeta.showInNav === false) {
    return false
  }
  
  // 權限檢查
  if (!hasRouteAccess(routeMeta, user)) {
    return false
  }
  
  // 狀態檢查
  if (routeMeta.status === RouteStatus.HIDDEN) {
    return false
  }
  
  return true
}

/**
 * 獲取路由的排序權重
 * @param {Object} routeMeta - 路由元數據
 * @returns {number} 排序權重
 */
export function getRouteOrder(routeMeta) {
  return routeMeta.order || 0
}

/**
 * 創建路由重定向配置
 * @param {string} from - 原路由路徑
 * @param {string} to - 目標路由路徑
 * @param {boolean} [permanent] - 是否永久重定向
 * @returns {Object} 重定向配置
 */
export function createRedirectRoute(from, to, permanent = false) {
  return {
    path: from,
    redirect: to,
    meta: {
      title: '重定向',
      status: RouteStatus.DEPRECATED,
      permanent,
      redirectTo: to
    }
  }
}

/**
 * 批量創建重定向路由
 * @param {Object} redirectMap - 重定向映射
 * @returns {Array} 重定向路由配置數組
 */
export function createRedirectRoutes(redirectMap) {
  return Object.entries(redirectMap).map(([from, to]) => 
    createRedirectRoute(from, to)
  )
}

/**
 * 驗證路由元數據
 * @param {Object} routeMeta - 路由元數據
 * @returns {Object} 驗證結果
 */
export function validateRouteMeta(routeMeta) {
  const errors = []
  const warnings = []
  
  // 必需字段檢查
  if (!routeMeta.title) {
    errors.push('Missing required field: title')
  }
  
  if (!routeMeta.group) {
    errors.push('Missing required field: group')
  }
  
  // 狀態檢查
  if (routeMeta.status && !Object.values(RouteStatus).includes(routeMeta.status)) {
    errors.push(`Invalid status: ${routeMeta.status}`)
  }
  
  // 角色檢查
  if (routeMeta.roles && Array.isArray(routeMeta.roles)) {
    const validRoles = Object.values(ROLES)
    const invalidRoles = routeMeta.roles.filter(role => !validRoles.includes(role))
    if (invalidRoles.length > 0) {
      warnings.push(`Invalid roles: ${invalidRoles.join(', ')}`)
    }
  }
  
  // 權限檢查
  if (routeMeta.permissions) {
    const validPermissions = Object.values(PermissionLevels)
    const invalidPermissions = Object.keys(routeMeta.permissions)
      .filter(perm => !validPermissions.includes(perm))
    if (invalidPermissions.length > 0) {
      warnings.push(`Invalid permissions: ${invalidPermissions.join(', ')}`)
    }
  }
  
  return {
    isValid: errors.length === 0,
    errors,
    warnings
  }
}

/**
 * 獲取路由元數據摘要
 * @param {Object} routeMeta - 路由元數據
 * @returns {Object} 元數據摘要
 */
export function getRouteMetaSummary(routeMeta) {
  return {
    title: routeMeta.title,
    group: routeMeta.group,
    status: routeMeta.status || RouteStatus.ACTIVE,
    requiresAuth: routeMeta.requiresAuth !== false,
    roles: routeMeta.roles || [],
    showInNav: routeMeta.showInNav !== false,
    hasPermissions: Boolean(routeMeta.permissions),
    hasCacheConfig: Boolean(routeMeta.cache),
    breadcrumbLength: routeMeta.breadcrumb ? routeMeta.breadcrumb.length : 0
  }
}