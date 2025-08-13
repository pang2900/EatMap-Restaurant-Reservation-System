/**
 * 管理員系統路由結構設計
 * 
 * 本文件定義了統一的路由結構、命名規範、元數據結構和重定向策略
 * 確保路由結構清晰、一致且易於維護
 */

import { ROLES } from '../utils/permissions.js'

/**
 * 路由狀態枚舉
 * @readonly
 * @enum {string}
 */
export const RouteStatus = {
  /** 功能完整可用 */
  ACTIVE: 'active',
  /** 開發中 */
  DEVELOPMENT: 'development',
  /** 暫時隱藏 */
  HIDDEN: 'hidden',
  /** 已棄用，將被移除 */
  DEPRECATED: 'deprecated'
}

/**
 * 路由分組枚舉
 * @readonly
 * @enum {string}
 */
export const RouteGroups = {
  DASHBOARD: 'dashboard',
  USERS: 'users',
  RESTAURANTS: 'restaurants',
  OPERATIONS: 'operations',
  NOTIFICATIONS: 'notifications',
  REPORTS: 'reports',
  SYSTEM: 'system'
}

/**
 * 路由命名規範
 * 
 * 格式：Admin{Group}{Feature}[{Action}]
 * 
 * 範例：
 * - AdminDashboard (儀表板)
 * - AdminUserManagement (用戶管理)
 * - AdminUserDetail (用戶詳情)
 * - AdminRestaurantApproval (餐廳審核)
 * - AdminSystemSettings (系統設定)
 */
export const RouteNamingConvention = {
  PREFIX: 'Admin',
  SEPARATOR: '',
  
  /**
   * 生成路由名稱
   * @param {string} group - 分組名稱
   * @param {string} feature - 功能名稱
   * @param {string} [action] - 操作名稱（可選）
   * @returns {string} 路由名稱
   */
  generateName(group, feature, action = '') {
    const groupName = group.charAt(0).toUpperCase() + group.slice(1)
    const featureName = feature.charAt(0).toUpperCase() + feature.slice(1)
    const actionName = action ? action.charAt(0).toUpperCase() + action.slice(1) : ''
    
    return `${this.PREFIX}${groupName}${featureName}${actionName}`
  }
}

/**
 * 路由路徑規範
 * 
 * 格式：/admin/{group}[/{feature}][/{action}][/{id}]
 * 
 * 範例：
 * - /admin/dashboard
 * - /admin/users
 * - /admin/users/roles
 * - /admin/users/:id
 * - /admin/restaurants/approvals
 */
export const RoutePathConvention = {
  BASE: '/admin',
  
  /**
   * 生成路由路徑
   * @param {string} group - 分組名稱
   * @param {string} [feature] - 功能名稱（可選）
   * @param {string} [action] - 操作名稱（可選）
   * @param {boolean} [hasId] - 是否包含 ID 參數
   * @returns {string} 路由路徑
   */
  generatePath(group, feature = '', action = '', hasId = false) {
    let path = `${this.BASE}/${group}`
    
    if (feature) {
      path += `/${feature}`
    }
    
    if (action) {
      path += `/${action}`
    }
    
    if (hasId) {
      path += '/:id'
    }
    
    return path
  }
}

/**
 * 標準路由元數據結構
 * @typedef {Object} RouteMetadata
 * @property {string} title - 頁面標題
 * @property {string} [icon] - 頁面圖示
 * @property {string[]} breadcrumb - 麵包屑路徑
 * @property {RouteStatus} status - 路由狀態
 * @property {boolean} requiresAuth - 是否需要認證
 * @property {string[]} roles - 允許的角色列表
 * @property {RouteGroups} group - 所屬分組
 * @property {string} [description] - 頁面描述
 * @property {Object} [permissions] - 詳細權限配置
 * @property {boolean} [showInNav] - 是否在導覽中顯示
 * @property {number} [order] - 排序順序
 * @property {string} [redirect] - 重定向目標
 * @property {Object} [cache] - 快取配置
 */

/**
 * 創建標準路由元數據
 * @param {Object} options - 元數據選項
 * @returns {RouteMetadata} 路由元數據
 */
export function createRouteMeta(options) {
  const {
    title,
    icon,
    breadcrumb = [],
    status = RouteStatus.ACTIVE,
    requiresAuth = true,
    roles = [ROLES.ADMIN],
    group,
    description,
    permissions,
    showInNav = true,
    order = 0,
    redirect,
    cache
  } = options

  return {
    title,
    icon,
    breadcrumb,
    status,
    requiresAuth,
    roles,
    group,
    description,
    permissions,
    showInNav,
    order,
    redirect,
    cache
  }
}

/**
 * 統一的路由結構定義
 * 
 * 按照業務邏輯分組，每個分組包含相關的功能路由
 */
export const RouteStructure = {
  /**
   * 儀表板分組
   */
  [RouteGroups.DASHBOARD]: {
    basePath: RoutePathConvention.generatePath('dashboard'),
    routes: [
      {
        name: RouteNamingConvention.generateName('dashboard', ''),
        path: '',
        meta: createRouteMeta({
          title: '管理儀表板',
          icon: 'fas fa-chart-line',
          breadcrumb: ['儀表板', '管理儀表板'],
          group: RouteGroups.DASHBOARD,
          description: '系統總覽和關鍵指標'
        })
      }
    ]
  },

  /**
   * 用戶管理分組
   */
  [RouteGroups.USERS]: {
    basePath: RoutePathConvention.generatePath('users'),
    routes: [
      {
        name: RouteNamingConvention.generateName('user', 'management'),
        path: '',
        meta: createRouteMeta({
          title: '用戶管理',
          icon: 'fas fa-users',
          breadcrumb: ['用戶管理', '用戶管理'],
          group: RouteGroups.USERS,
          description: '統一管理系統用戶和會員'
        })
      },
      {
        name: RouteNamingConvention.generateName('user', 'roles'),
        path: 'roles',
        meta: createRouteMeta({
          title: '角色權限管理',
          icon: 'fas fa-user-shield',
          breadcrumb: ['用戶管理', '角色權限管理'],
          group: RouteGroups.USERS,
          description: '管理用戶角色和權限'
        })
      },
      {
        name: RouteNamingConvention.generateName('user', 'detail'),
        path: ':id',
        meta: createRouteMeta({
          title: '用戶詳情',
          breadcrumb: ['用戶管理', '用戶詳情'],
          group: RouteGroups.USERS,
          showInNav: false,
          description: '查看和編輯用戶詳細資訊'
        })
      },
      {
        name: RouteNamingConvention.generateName('user', 'permissions'),
        path: ':id/permissions',
        meta: createRouteMeta({
          title: '權限設定',
          breadcrumb: ['用戶管理', '權限設定'],
          group: RouteGroups.USERS,
          showInNav: false,
          description: '設定用戶權限'
        })
      }
    ]
  },

  /**
   * 餐廳管理分組
   */
  [RouteGroups.RESTAURANTS]: {
    basePath: RoutePathConvention.generatePath('restaurants'),
    routes: [
      {
        name: RouteNamingConvention.generateName('restaurant', 'management'),
        path: '',
        meta: createRouteMeta({
          title: '餐廳列表',
          icon: 'fas fa-store',
          breadcrumb: ['餐廳管理', '餐廳列表'],
          group: RouteGroups.RESTAURANTS,
          description: '管理餐廳資訊'
        })
      },
      {
        name: RouteNamingConvention.generateName('restaurant', 'approval'),
        path: 'approvals',
        meta: createRouteMeta({
          title: '餐廳審核',
          icon: 'fas fa-clipboard-check',
          breadcrumb: ['餐廳管理', '餐廳審核'],
          group: RouteGroups.RESTAURANTS,
          description: '審核餐廳申請'
        })
      },
      {
        name: RouteNamingConvention.generateName('restaurant', 'detail'),
        path: ':id',
        meta: createRouteMeta({
          title: '餐廳詳情',
          breadcrumb: ['餐廳管理', '餐廳詳情'],
          group: RouteGroups.RESTAURANTS,
          showInNav: false,
          description: '查看和編輯餐廳詳細資訊'
        })
      }
    ]
  },

  /**
   * 營運管理分組
   */
  [RouteGroups.OPERATIONS]: {
    basePath: RoutePathConvention.generatePath('operations'),
    routes: [
      {
        name: RouteNamingConvention.generateName('reservation', 'management'),
        path: 'reservations',
        meta: createRouteMeta({
          title: '預約管理',
          icon: 'fas fa-calendar-alt',
          breadcrumb: ['營運管理', '預約管理'],
          group: RouteGroups.OPERATIONS,
          description: '管理餐廳預約'
        })
      },
      {
        name: RouteNamingConvention.generateName('comment', 'management'),
        path: 'comments',
        meta: createRouteMeta({
          title: '評論管理',
          icon: 'fas fa-comments',
          breadcrumb: ['營運管理', '評論管理'],
          group: RouteGroups.OPERATIONS,
          description: '管理用戶評論'
        })
      },
      {
        name: RouteNamingConvention.generateName('order', 'management'),
        path: 'orders',
        meta: createRouteMeta({
          title: '訂單管理',
          icon: 'fas fa-shopping-cart',
          breadcrumb: ['營運管理', '訂單管理'],
          group: RouteGroups.OPERATIONS,
          status: RouteStatus.HIDDEN,
          description: '管理訂單（開發中）'
        })
      }
    ]
  },

  /**
   * 通知管理分組
   */
  [RouteGroups.NOTIFICATIONS]: {
    basePath: RoutePathConvention.generatePath('notifications'),
    routes: [
      {
        name: RouteNamingConvention.generateName('notification', 'management'),
        path: '',
        meta: createRouteMeta({
          title: '通知管理',
          icon: 'fas fa-bell',
          breadcrumb: ['通知管理', '通知管理'],
          group: RouteGroups.NOTIFICATIONS,
          description: '統一管理系統通知和通知模板'
        })
      },
      {
        name: RouteNamingConvention.generateName('notification', 'templates'),
        path: 'templates',
        meta: createRouteMeta({
          title: '通知模板',
          icon: 'fas fa-file-alt',
          breadcrumb: ['通知管理', '通知模板'],
          group: RouteGroups.NOTIFICATIONS,
          status: RouteStatus.DEVELOPMENT,
          description: '管理通知模板（未來啟用）'
        })
      }
    ]
  },

  /**
   * 報表統計分組
   */
  [RouteGroups.REPORTS]: {
    basePath: RoutePathConvention.generatePath('reports'),
    routes: [
      {
        name: RouteNamingConvention.generateName('user', 'reports'),
        path: 'users',
        meta: createRouteMeta({
          title: '用戶報表',
          icon: 'fas fa-users',
          breadcrumb: ['報表統計', '用戶報表'],
          group: RouteGroups.REPORTS,
          description: '用戶統計報表'
        })
      },
      {
        name: RouteNamingConvention.generateName('reservation', 'reports'),
        path: 'reservations',
        meta: createRouteMeta({
          title: '預約報表',
          icon: 'fas fa-chart-line',
          breadcrumb: ['報表統計', '預約報表'],
          group: RouteGroups.REPORTS,
          status: RouteStatus.HIDDEN,
          description: '預約統計報表（開發中）'
        })
      },
      {
        name: RouteNamingConvention.generateName('revenue', 'reports'),
        path: 'revenue',
        meta: createRouteMeta({
          title: '營收報表',
          icon: 'fas fa-chart-bar',
          breadcrumb: ['報表統計', '營收報表'],
          group: RouteGroups.REPORTS,
          status: RouteStatus.HIDDEN,
          description: '營收統計報表（開發中）'
        })
      },
      {
        name: RouteNamingConvention.generateName('system', 'reports'),
        path: 'system',
        meta: createRouteMeta({
          title: '系統報表',
          icon: 'fas fa-chart-pie',
          breadcrumb: ['報表統計', '系統報表'],
          group: RouteGroups.REPORTS,
          description: '系統統計報表'
        })
      }
    ]
  },

  /**
   * 系統管理分組
   */
  [RouteGroups.SYSTEM]: {
    basePath: RoutePathConvention.generatePath('system'),
    routes: [
      {
        name: RouteNamingConvention.generateName('system', 'settings'),
        path: 'settings',
        meta: createRouteMeta({
          title: '系統設定',
          icon: 'fas fa-cog',
          breadcrumb: ['系統管理', '系統設定'],
          group: RouteGroups.SYSTEM,
          status: RouteStatus.HIDDEN,
          description: '系統配置設定（開發中）'
        })
      },
      {
        name: RouteNamingConvention.generateName('system', 'logs'),
        path: 'logs',
        meta: createRouteMeta({
          title: '操作日誌',
          icon: 'fas fa-file-alt',
          breadcrumb: ['系統管理', '操作日誌'],
          group: RouteGroups.SYSTEM,
          description: '系統操作日誌'
        })
      },
      {
        name: RouteNamingConvention.generateName('system', 'monitoring'),
        path: 'monitoring',
        meta: createRouteMeta({
          title: '系統監控',
          icon: 'fas fa-desktop',
          breadcrumb: ['系統管理', '系統監控'],
          group: RouteGroups.SYSTEM,
          description: '系統性能監控'
        })
      }
    ]
  }
}

/**
 * 路由重定向策略
 * 
 * 為了保持向後相容性，定義舊路由到新路由的重定向規則
 */
export const RouteRedirects = {
  // 舊的通知管理路由重定向
  '/admin/notifications/list': '/admin/notifications',
  '/admin/notifications/templates': '/admin/notifications',
  
  // 舊的用戶管理路由重定向（如果有的話）
  '/admin/member-management': '/admin/users',
  '/admin/user-management': '/admin/users',
  
  // 舊的系統管理路由重定向
  '/admin/system/notification-management': '/admin/notifications',
  '/admin/system/reservation-management': '/admin/operations/reservations',
  
  // 其他可能的舊路由重定向
  '/admin/reservations': '/admin/operations/reservations',
  '/admin/comments': '/admin/operations/comments',
  '/admin/orders': '/admin/operations/orders'
}

/**
 * 生成完整的路由配置
 * @returns {Object} Vue Router 路由配置
 */
export function generateRouteConfig() {
  const routes = []
  
  // 為每個分組生成路由
  Object.entries(RouteStructure).forEach(([groupKey, groupConfig]) => {
    const { basePath, routes: groupRoutes } = groupConfig
    
    // 如果分組有多個路由，創建父路由
    if (groupRoutes.length > 1) {
      const parentRoute = {
        path: basePath,
        meta: {
          title: getGroupTitle(groupKey),
          group: groupKey
        },
        children: groupRoutes.map(route => ({
          path: route.path,
          name: route.name,
          meta: route.meta
        }))
      }
      routes.push(parentRoute)
    } else {
      // 單個路由直接添加
      const route = groupRoutes[0]
      routes.push({
        path: basePath + (route.path ? `/${route.path}` : ''),
        name: route.name,
        meta: route.meta
      })
    }
  })
  
  return routes
}

/**
 * 獲取分組標題
 * @param {string} groupKey - 分組鍵
 * @returns {string} 分組標題
 */
function getGroupTitle(groupKey) {
  const titles = {
    [RouteGroups.DASHBOARD]: '儀表板',
    [RouteGroups.USERS]: '用戶管理',
    [RouteGroups.RESTAURANTS]: '餐廳管理',
    [RouteGroups.OPERATIONS]: '營運管理',
    [RouteGroups.NOTIFICATIONS]: '通知管理',
    [RouteGroups.REPORTS]: '報表統計',
    [RouteGroups.SYSTEM]: '系統管理'
  }
  return titles[groupKey] || groupKey
}

/**
 * 驗證路由結構
 * @returns {boolean} 是否有效
 */
export function validateRouteStructure() {
  const routeNames = new Set()
  const routePaths = new Set()
  
  Object.values(RouteStructure).forEach(group => {
    group.routes.forEach(route => {
      // 檢查路由名稱唯一性
      if (routeNames.has(route.name)) {
        console.error(`Duplicate route name: ${route.name}`)
        return false
      }
      routeNames.add(route.name)
      
      // 檢查路由路徑唯一性
      const fullPath = `${group.basePath}/${route.path}`.replace(/\/+/g, '/')
      if (routePaths.has(fullPath)) {
        console.error(`Duplicate route path: ${fullPath}`)
        return false
      }
      routePaths.add(fullPath)
      
      // 檢查必需的元數據
      if (!route.meta.title) {
        console.error(`Route ${route.name} missing title`)
        return false
      }
      
      if (!route.meta.group) {
        console.error(`Route ${route.name} missing group`)
        return false
      }
    })
  })
  
  return true
}

/**
 * 獲取路由統計資訊
 * @returns {Object} 統計資訊
 */
export function getRouteStatistics() {
  let totalRoutes = 0
  let activeRoutes = 0
  let hiddenRoutes = 0
  let developmentRoutes = 0
  
  Object.values(RouteStructure).forEach(group => {
    group.routes.forEach(route => {
      totalRoutes++
      
      switch (route.meta.status) {
        case RouteStatus.ACTIVE:
          activeRoutes++
          break
        case RouteStatus.HIDDEN:
          hiddenRoutes++
          break
        case RouteStatus.DEVELOPMENT:
          developmentRoutes++
          break
      }
    })
  })
  
  return {
    totalRoutes,
    activeRoutes,
    hiddenRoutes,
    developmentRoutes,
    groups: Object.keys(RouteStructure).length
  }
}