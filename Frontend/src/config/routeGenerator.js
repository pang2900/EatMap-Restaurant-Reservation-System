/**
 * 路由配置生成器
 * 
 * 根據路由結構設計生成完整的 Vue Router 配置
 * 整合路由元數據、重定向策略和遷移配置
 */

import { 
  RouteStructure, 
  RouteGroups, 
  RouteStatus,
  RouteRedirects,
  RouteNamingConvention,
  RoutePathConvention
} from '@/config/routeStructure'

import {
  createBasicRouteMeta,
  createDetailRouteMeta,
  createManagementRouteMeta,
  createReportRouteMeta,
  createSettingsRouteMeta,
  createRedirectRoutes
} from '../utils/routeMetadata.js'

import { ROLES } from '../utils/permissions.js'

// 動態導入組件
const AdminLayout = () => import('@/views/admin/AdminLayout.vue')
const AdminDashboard = () => import('@/views/admin/dashboard/Dashboard.vue')

// 用戶管理組件
const UnifiedUserManagement = () => import('@/views/admin/users/UnifiedUserManagement.vue')
const RoleManagement = () => import('@/views/admin/users/RoleManagement.vue')
const UserDetail = () => import('@/views/admin/users/UserDetail.vue')
const UserPermissions = () => import('@/views/admin/users/UserPermissions.vue')

// 餐廳管理組件
const RestaurantManagement = () => import('@/views/admin/restaurants/RestaurantManagement.vue')
const RestaurantApproval = () => import('@/views/admin/restaurants/RestaurantApproval.vue')
const RestaurantDetail = () => import('@/views/admin/restaurants/RestaurantDetail.vue')

// 營運管理組件
const ReservationManagement = () => import('@/views/admin/operations/ReservationManagement.vue')
const CommentManagement = () => import('@/views/admin/system/CommentManagement.vue')
const OrderManagement = () => import('@/views/admin/system/OrderManagement.vue')

// 通知管理組件
const UnifiedNotificationManagement = () => import('@/views/admin/notifications/UnifiedNotificationManagement.vue')

// 報表統計組件
const UserReports = () => import('@/views/admin/reports/UserReports.vue')
const ReservationReports = () => import('@/views/admin/reports/ReservationReports.vue')
const RevenueReports = () => import('@/views/admin/reports/RevenueReports.vue')
const SystemReports = () => import('@/views/admin/reports/SystemReports.vue')

// 系統管理組件
const SystemSettings = () => import('@/views/admin/system/SystemSettings.vue')
const SystemLogs = () => import('@/views/admin/system/SystemLogs.vue')
const SystemMonitoring = () => import('@/views/admin/system/SystemMonitoring.vue')

// 佔位頁面組件
const PlaceholderPage = () => import('@/components/admin/PlaceholderPage.vue')

/**
 * 組件映射表
 * 將路由名稱映射到對應的組件
 */
const ComponentMap = {
  // 儀表板
  'AdminDashboard': AdminDashboard,
  
  // 用戶管理
  'AdminUserManagement': UnifiedUserManagement,
  'AdminUserRoles': RoleManagement,
  'AdminUserDetail': UserDetail,
  'AdminUserPermissions': UserPermissions,
  
  // 餐廳管理
  'AdminRestaurantManagement': RestaurantManagement,
  'AdminRestaurantApproval': RestaurantApproval,
  'AdminRestaurantDetail': RestaurantDetail,
  
  // 營運管理
  'AdminReservationManagement': ReservationManagement,
  'AdminCommentManagement': CommentManagement,
  'AdminOrderManagement': OrderManagement,
  
  // 通知管理
  'AdminNotificationManagement': UnifiedNotificationManagement,
  
  // 報表統計
  'AdminUserReports': UserReports,
  'AdminReservationReports': ReservationReports,
  'AdminRevenueReports': RevenueReports,
  'AdminSystemReports': SystemReports,
  
  // 系統管理
  'AdminSystemSettings': SystemSettings,
  'AdminSystemLogs': SystemLogs,
  'AdminSystemMonitoring': SystemMonitoring
}

/**
 * 獲取路由組件
 * @param {string} routeName - 路由名稱
 * @param {Object} routeMeta - 路由元數據
 * @returns {Function} 組件函數
 */
function getRouteComponent(routeName, routeMeta) {
  // 如果路由被隱藏且沒有對應組件，使用佔位頁面
  if (routeMeta.status === RouteStatus.HIDDEN && !ComponentMap[routeName]) {
    return PlaceholderPage
  }
  
  // 返回對應組件或佔位頁面
  return ComponentMap[routeName] || PlaceholderPage
}

/**
 * 創建路由元數據工廠
 * @param {string} group - 分組
 * @param {string} type - 路由類型
 * @returns {Function} 元數據創建函數
 */
function createRouteMetaFactory(group, type) {
  const factories = {
    'management': createManagementRouteMeta,
    'detail': createDetailRouteMeta,
    'report': createReportRouteMeta,
    'settings': createSettingsRouteMeta,
    'basic': createBasicRouteMeta
  }
  
  return factories[type] || createBasicRouteMeta
}

/**
 * 生成單個路由配置
 * @param {Object} routeConfig - 路由配置
 * @param {string} groupKey - 分組鍵
 * @param {string} basePath - 基礎路徑
 * @returns {Object} Vue Router 路由配置
 */
function generateSingleRoute(routeConfig, groupKey, basePath) {
  const { name, path, meta } = routeConfig
  const fullPath = path ? `${basePath}/${path}`.replace(/\/+/g, '/') : basePath
  
  // 確定路由類型
  let routeType = 'basic'
  if (name.includes('Detail')) routeType = 'detail'
  else if (name.includes('Management')) routeType = 'management'
  else if (name.includes('Reports')) routeType = 'report'
  else if (name.includes('Settings')) routeType = 'settings'
  
  // 創建元數據
  const metaFactory = createRouteMetaFactory(groupKey, routeType)
  const routeMeta = metaFactory({
    ...meta,
    group: groupKey
  })
  
  return {
    path: fullPath,
    name,
    component: getRouteComponent(name, routeMeta),
    meta: routeMeta,
    props: path.includes(':id') // 如果路徑包含參數，啟用 props
  }
}

/**
 * 生成分組路由配置
 * @param {string} groupKey - 分組鍵
 * @param {Object} groupConfig - 分組配置
 * @returns {Object} 分組路由配置
 */
function generateGroupRoutes(groupKey, groupConfig) {
  const { basePath, routes } = groupConfig
  
  // 如果只有一個路由，直接返回
  if (routes.length === 1) {
    return generateSingleRoute(routes[0], groupKey, basePath)
  }
  
  // 多個路由，創建父子結構
  const children = routes.map(route => ({
    path: route.path,
    name: route.name,
    component: getRouteComponent(route.name, route.meta),
    meta: {
      ...route.meta,
      group: groupKey
    },
    props: route.path.includes(':id')
  }))
  
  return {
    path: basePath,
    meta: {
      title: getGroupTitle(groupKey),
      group: groupKey,
      requiresAuth: true,
      roles: [ROLES.ADMIN]
    },
    children
  }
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
 * 生成完整的管理員路由配置
 * @returns {Object} 完整的路由配置
 */
export function generateAdminRoutes() {
  const routes = []
  
  // 生成各分組路由
  Object.entries(RouteStructure).forEach(([groupKey, groupConfig]) => {
    const groupRoute = generateGroupRoutes(groupKey, groupConfig)
    routes.push(groupRoute)
  })
  
  // 生成重定向路由
  const redirectRoutes = createRedirectRoutes(RouteRedirects)
  routes.push(...redirectRoutes)
  
  // 創建主路由配置
  const adminRoutes = {
    path: '/admin',
    component: AdminLayout,
    meta: {
      requiresAuth: true,
      role: ROLES.ADMIN,
      title: '系統管理',
      icon: 'fas fa-cogs'
    },
    children: [
      // 預設重定向到儀表板
      {
        path: '',
        redirect: { name: 'AdminDashboard' }
      },
      ...routes
    ]
  }
  
  return adminRoutes
}

/**
 * 生成路由名稱列表
 * @returns {string[]} 路由名稱列表
 */
export function getRouteNames() {
  const names = []
  
  Object.values(RouteStructure).forEach(group => {
    group.routes.forEach(route => {
      names.push(route.name)
    })
  })
  
  return names.sort()
}

/**
 * 生成路由路徑映射
 * @returns {Object} 路由名稱到路徑的映射
 */
export function getRoutePathMap() {
  const pathMap = {}
  
  Object.entries(RouteStructure).forEach(([groupKey, groupConfig]) => {
    const { basePath, routes } = groupConfig
    
    routes.forEach(route => {
      const fullPath = route.path 
        ? `${basePath}/${route.path}`.replace(/\/+/g, '/')
        : basePath
      pathMap[route.name] = fullPath
    })
  })
  
  return pathMap
}

/**
 * 獲取分組路由統計
 * @returns {Object} 統計資訊
 */
export function getRouteStatistics() {
  const stats = {
    totalRoutes: 0,
    routesByGroup: {},
    routesByStatus: {
      [RouteStatus.ACTIVE]: 0,
      [RouteStatus.HIDDEN]: 0,
      [RouteStatus.DEVELOPMENT]: 0
    }
  }
  
  Object.entries(RouteStructure).forEach(([groupKey, groupConfig]) => {
    stats.routesByGroup[groupKey] = groupConfig.routes.length
    stats.totalRoutes += groupConfig.routes.length
    
    groupConfig.routes.forEach(route => {
      const status = route.meta.status || RouteStatus.ACTIVE
      stats.routesByStatus[status]++
    })
  })
  
  return stats
}

/**
 * 驗證路由配置
 * @returns {Object} 驗證結果
 */
export function validateRouteConfiguration() {
  const errors = []
  const warnings = []
  const routeNames = new Set()
  const routePaths = new Set()
  
  Object.entries(RouteStructure).forEach(([groupKey, groupConfig]) => {
    // 檢查分組配置
    if (!groupConfig.basePath) {
      errors.push(`Group ${groupKey}: missing basePath`)
    }
    
    if (!Array.isArray(groupConfig.routes)) {
      errors.push(`Group ${groupKey}: routes must be an array`)
      return
    }
    
    // 檢查路由配置
    groupConfig.routes.forEach((route, index) => {
      // 檢查必需字段
      if (!route.name) {
        errors.push(`Group ${groupKey}, route ${index}: missing name`)
      } else {
        // 檢查名稱唯一性
        if (routeNames.has(route.name)) {
          errors.push(`Duplicate route name: ${route.name}`)
        }
        routeNames.add(route.name)
        
        // 檢查組件映射
        if (!ComponentMap[route.name] && route.meta?.status !== RouteStatus.HIDDEN) {
          warnings.push(`Route ${route.name}: no component mapping found`)
        }
      }
      
      // 檢查路徑唯一性
      const fullPath = route.path 
        ? `${groupConfig.basePath}/${route.path}`.replace(/\/+/g, '/')
        : groupConfig.basePath
      
      if (routePaths.has(fullPath)) {
        errors.push(`Duplicate route path: ${fullPath}`)
      }
      routePaths.add(fullPath)
      
      // 檢查元數據
      if (!route.meta) {
        warnings.push(`Route ${route.name}: missing meta`)
      } else {
        if (!route.meta.title) {
          errors.push(`Route ${route.name}: missing meta.title`)
        }
        
        if (!route.meta.breadcrumb || !Array.isArray(route.meta.breadcrumb)) {
          warnings.push(`Route ${route.name}: missing or invalid breadcrumb`)
        }
      }
    })
  })
  
  return {
    isValid: errors.length === 0,
    errors,
    warnings,
    statistics: {
      totalRoutes: routeNames.size,
      totalPaths: routePaths.size,
      groups: Object.keys(RouteStructure).length
    }
  }
}

/**
 * 生成路由文檔
 * @returns {Object} 路由文檔
 */
export function generateRouteDocumentation() {
  const documentation = {
    overview: {
      description: '管理員系統路由結構文檔',
      totalGroups: Object.keys(RouteStructure).length,
      namingConvention: 'Admin{Group}{Feature}[{Action}]',
      pathConvention: '/admin/{group}[/{feature}][/{action}][/{id}]',
      generatedAt: new Date().toISOString()
    },
    groups: {},
    redirects: RouteRedirects,
    statistics: getRouteStatistics()
  }
  
  Object.entries(RouteStructure).forEach(([groupKey, groupConfig]) => {
    documentation.groups[groupKey] = {
      title: getGroupTitle(groupKey),
      basePath: groupConfig.basePath,
      routeCount: groupConfig.routes.length,
      routes: groupConfig.routes.map(route => ({
        name: route.name,
        path: route.path,
        title: route.meta.title,
        status: route.meta.status || RouteStatus.ACTIVE,
        description: route.meta.description,
        showInNav: route.meta.showInNav !== false,
        requiresAuth: route.meta.requiresAuth !== false,
        roles: route.meta.roles || [ROLES.ADMIN]
      }))
    }
  })
  
  return documentation
}

/**
 * 導出路由配置為 JSON
 * @returns {string} JSON 字符串
 */
export function exportRouteConfig() {
  const config = {
    structure: RouteStructure,
    redirects: RouteRedirects,
    components: Object.keys(ComponentMap),
    statistics: getRouteStatistics(),
    validation: validateRouteConfiguration(),
    exportedAt: new Date().toISOString()
  }
  
  return JSON.stringify(config, null, 2)
}

// 預設導出生成的路由配置
export default generateAdminRoutes()