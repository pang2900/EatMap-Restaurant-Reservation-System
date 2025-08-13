/**
 * 管理員路由模組
 * 
 * 統一的路由結構，遵循設計規範：
 * - 路由命名：Admin{Group}{Feature}[{Action}]
 * - 路由路徑：/admin/{group}[/{feature}][/{action}][/{id}]
 * - 路由分組：按業務邏輯分為 7 個主要分組
 * - 元數據結構：統一的 meta 配置，包含分組、狀態、權限等資訊
 */

import { ROLES } from '@/utils/permissions'
import { 
  RouteGroups, 
  RouteStatus, 
  createRouteMeta 
} from '@/config/routeStructure'

// 管理員佈局組件
const AdminLayout = () => import('@/views/admin/AdminLayout.vue')

// 儀表板組件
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
const FeedbackDashboardPage = () => import('@/views/admin/system/FeedbackDashboardPage.vue')

// 統一監控中心組件
const UnifiedMonitoringCenter = () => import('@/views/admin/monitoring/UnifiedMonitoringCenter.vue')

// 佔位頁面組件（用於開發中或隱藏的功能）
const PlaceholderPage = () => import('@/components/admin/PlaceholderPage.vue')

/**
 * 管理員路由配置
 * 
 * 採用統一的路由結構和命名規範，確保：
 * 1. 路由結構與導覽結構保持一致
 * 2. 統一的元數據格式，包含分組、狀態、權限等資訊
 * 3. 清晰的路由分組，便於維護和擴展
 * 4. 向後相容的重定向策略
 */
export const adminRoutes = {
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
    
    // ==================== 儀表板分組 ====================
    {
      path: 'dashboard',
      name: 'AdminDashboard',
      component: AdminDashboard,
      meta: createRouteMeta({
        title: '管理儀表板',
        icon: 'fas fa-chart-line',
        breadcrumb: ['儀表板', '管理儀表板'],
        group: RouteGroups.DASHBOARD,
        description: '系統總覽和關鍵指標',
        status: RouteStatus.ACTIVE
      })
    },
    
    // ==================== 用戶管理分組 ====================
    {
      path: 'users',
      meta: createRouteMeta({
        title: '用戶管理',
        icon: 'fas fa-users',
        group: RouteGroups.USERS,
        breadcrumb: ['用戶管理'],
        showInNav: false // 父路由不在導覽中顯示
      }),
      children: [
        {
          path: '',
          name: 'AdminUserManagement',
          component: UnifiedUserManagement,
          meta: createRouteMeta({
            title: '用戶管理',
            icon: 'fas fa-users',
            breadcrumb: ['用戶管理', '用戶管理'],
            group: RouteGroups.USERS,
            description: '統一管理系統用戶和會員',
            status: RouteStatus.ACTIVE
          })
        },
        {
          path: 'roles',
          name: 'AdminRoleManagement',
          component: RoleManagement,
          meta: createRouteMeta({
            title: '角色權限管理',
            icon: 'fas fa-user-shield',
            breadcrumb: ['用戶管理', '角色權限管理'],
            group: RouteGroups.USERS,
            description: '管理用戶角色和權限',
            status: RouteStatus.ACTIVE
          })
        },
        {
          path: ':id',
          name: 'AdminUserDetail',
          component: UserDetail,
          props: true,
          meta: createRouteMeta({
            title: '用戶詳情',
            breadcrumb: ['用戶管理', '用戶詳情'],
            group: RouteGroups.USERS,
            description: '查看和編輯用戶詳細資訊',
            showInNav: false, // 詳情頁面不在導覽中顯示
            status: RouteStatus.ACTIVE
          })
        },
        {
          path: ':id/permissions',
          name: 'AdminUserPermissions',
          component: UserPermissions,
          props: true,
          meta: createRouteMeta({
            title: '權限設定',
            breadcrumb: ['用戶管理', '權限設定'],
            group: RouteGroups.USERS,
            description: '設定用戶權限',
            showInNav: false, // 設定頁面不在導覽中顯示
            status: RouteStatus.ACTIVE
          })
        }
      ]
    },
    
    // ==================== 餐廳管理分組 ====================
    {
      path: 'restaurants',
      meta: createRouteMeta({
        title: '餐廳管理',
        icon: 'fas fa-store',
        group: RouteGroups.RESTAURANTS,
        breadcrumb: ['餐廳管理'],
        showInNav: false // 父路由不在導覽中顯示
      }),
      children: [
        {
          path: '',
          name: 'AdminRestaurantManagement',
          component: RestaurantManagement,
          meta: createRouteMeta({
            title: '餐廳列表',
            icon: 'fas fa-store',
            breadcrumb: ['餐廳管理', '餐廳列表'],
            group: RouteGroups.RESTAURANTS,
            description: '管理餐廳資訊',
            status: RouteStatus.ACTIVE
          })
        },
        {
          path: 'approvals',
          name: 'AdminRestaurantApproval',
          component: RestaurantApproval,
          meta: createRouteMeta({
            title: '餐廳審核',
            icon: 'fas fa-clipboard-check',
            breadcrumb: ['餐廳管理', '餐廳審核'],
            group: RouteGroups.RESTAURANTS,
            description: '審核餐廳申請',
            status: RouteStatus.ACTIVE
          })
        },
        {
          path: ':id',
          name: 'AdminRestaurantDetail',
          component: RestaurantDetail,
          props: true,
          meta: createRouteMeta({
            title: '餐廳詳情',
            breadcrumb: ['餐廳管理', '餐廳詳情'],
            group: RouteGroups.RESTAURANTS,
            description: '查看和編輯餐廳詳細資訊',
            showInNav: false, // 詳情頁面不在導覽中顯示
            status: RouteStatus.ACTIVE
          })
        }
      ]
    },
    
    // ==================== 營運管理分組 ====================
    {
      path: 'operations',
      meta: createRouteMeta({
        title: '營運管理',
        icon: 'fas fa-cogs',
        group: RouteGroups.OPERATIONS,
        breadcrumb: ['營運管理'],
        showInNav: false // 父路由不在導覽中顯示
      }),
      children: [
        {
          path: 'reservations',
          name: 'AdminReservationManagement',
          component: ReservationManagement,
          meta: createRouteMeta({
            title: '預約管理',
            icon: 'fas fa-calendar-alt',
            breadcrumb: ['營運管理', '預約管理'],
            group: RouteGroups.OPERATIONS,
            description: '管理餐廳預約',
            status: RouteStatus.ACTIVE
          })
        },
        {
          path: 'comments',
          name: 'AdminCommentManagement',
          component: CommentManagement,
          meta: createRouteMeta({
            title: '評論管理',
            icon: 'fas fa-comments',
            breadcrumb: ['營運管理', '評論管理'],
            group: RouteGroups.OPERATIONS,
            description: '管理用戶評論',
            status: RouteStatus.ACTIVE
          })
        },
        {
          path: 'orders',
          name: 'AdminOrderManagement',
          component: PlaceholderPage,
          meta: createRouteMeta({
            title: '訂單管理',
            icon: 'fas fa-shopping-cart',
            breadcrumb: ['營運管理', '訂單管理'],
            group: RouteGroups.OPERATIONS,
            description: '管理訂單（開發中）',
            status: RouteStatus.HIDDEN // 暫時隱藏
          })
        }
      ]
    },
    
    // ==================== 通知管理分組 ====================
    {
      path: 'notifications',
      meta: createRouteMeta({
        title: '通知管理',
        icon: 'fas fa-bell',
        group: RouteGroups.NOTIFICATIONS,
        breadcrumb: ['通知管理'],
        showInNav: false // 父路由不在導覽中顯示
      }),
      children: [
        {
          path: '',
          name: 'AdminNotificationManagement',
          component: UnifiedNotificationManagement,
          meta: createRouteMeta({
            title: '通知管理',
            icon: 'fas fa-bell',
            breadcrumb: ['通知管理', '通知管理'],
            group: RouteGroups.NOTIFICATIONS,
            description: '統一管理系統通知和通知模板',
            status: RouteStatus.ACTIVE
          })
        },
        {
          path: 'templates',
          name: 'AdminNotificationTemplates',
          component: UnifiedNotificationManagement, // 重定向到統一管理頁面
          meta: createRouteMeta({
            title: '通知模板',
            icon: 'fas fa-file-alt',
            breadcrumb: ['通知管理', '通知模板'],
            group: RouteGroups.NOTIFICATIONS,
            description: '管理通知模板（未來啟用）',
            status: RouteStatus.DEVELOPMENT
          })
        },
        // 向後相容的重定向路由
        {
          path: 'list',
          redirect: { name: 'AdminNotificationManagement' }
        }
      ]
    },
    
    // ==================== 報表統計分組 ====================
    {
      path: 'reports',
      meta: createRouteMeta({
        title: '報表統計',
        icon: 'fas fa-chart-bar',
        group: RouteGroups.REPORTS,
        breadcrumb: ['報表統計'],
        showInNav: false // 父路由不在導覽中顯示
      }),
      children: [
        {
          path: 'users',
          name: 'AdminUserReports',
          component: UserReports,
          meta: createRouteMeta({
            title: '用戶報表',
            icon: 'fas fa-users',
            breadcrumb: ['報表統計', '用戶報表'],
            group: RouteGroups.REPORTS,
            description: '用戶統計報表',
            status: RouteStatus.ACTIVE
          })
        },
        {
          path: 'reservations',
          name: 'AdminReservationReports',
          component: PlaceholderPage,
          meta: createRouteMeta({
            title: '預約報表',
            icon: 'fas fa-chart-line',
            breadcrumb: ['報表統計', '預約報表'],
            group: RouteGroups.REPORTS,
            description: '預約統計報表（開發中）',
            status: RouteStatus.HIDDEN // 暫時隱藏
          })
        },
        {
          path: 'revenue',
          name: 'AdminRevenueReports',
          component: PlaceholderPage,
          meta: createRouteMeta({
            title: '營收報表',
            icon: 'fas fa-chart-bar',
            breadcrumb: ['報表統計', '營收報表'],
            group: RouteGroups.REPORTS,
            description: '營收統計報表（開發中）',
            status: RouteStatus.HIDDEN // 暫時隱藏
          })
        },
        {
          path: 'system',
          name: 'AdminSystemReports',
          component: SystemReports,
          meta: createRouteMeta({
            title: '系統報表',
            icon: 'fas fa-chart-pie',
            breadcrumb: ['報表統計', '系統報表'],
            group: RouteGroups.REPORTS,
            description: '系統統計報表',
            status: RouteStatus.ACTIVE
          })
        }
      ]
    },
    
    // ==================== 系統管理分組 ====================
    {
      path: 'system',
      meta: createRouteMeta({
        title: '系統管理',
        icon: 'fas fa-cog',
        group: RouteGroups.SYSTEM,
        breadcrumb: ['系統管理'],
        showInNav: false // 父路由不在導覽中顯示
      }),
      children: [
        {
          path: 'settings',
          name: 'AdminSystemSettings',
          component: PlaceholderPage,
          meta: createRouteMeta({
            title: '系統設定',
            icon: 'fas fa-cog',
            breadcrumb: ['系統管理', '系統設定'],
            group: RouteGroups.SYSTEM,
            description: '系統配置設定（開發中）',
            status: RouteStatus.HIDDEN // 暫時隱藏
          })
        },
        {
          path: 'logs',
          name: 'AdminSystemLogs',
          component: SystemLogs,
          meta: createRouteMeta({
            title: '操作日誌',
            icon: 'fas fa-file-alt',
            breadcrumb: ['系統管理', '操作日誌'],
            group: RouteGroups.SYSTEM,
            description: '系統操作日誌',
            status: RouteStatus.ACTIVE
          })
        },
        {
          path: 'monitoring',
          name: 'AdminSystemMonitoring',
          component: SystemMonitoring,
          meta: createRouteMeta({
            title: '系統監控',
            icon: 'fas fa-desktop',
            breadcrumb: ['系統管理', '系統監控'],
            group: RouteGroups.SYSTEM,
            description: '系統性能監控',
            status: RouteStatus.ACTIVE
          })
        },
        {
          path: 'feedback',
          name: 'AdminSystemFeedback',
          component: FeedbackDashboardPage,
          meta: createRouteMeta({
            title: '用戶反饋監控',
            icon: 'fas fa-chart-bar',
            breadcrumb: ['系統管理', '用戶反饋監控'],
            group: RouteGroups.SYSTEM,
            description: '系統使用統計與用戶反饋分析',
            status: RouteStatus.ACTIVE
          })
        },
        {
          path: 'unified-monitoring',
          name: 'AdminUnifiedMonitoring',
          component: UnifiedMonitoringCenter,
          meta: createRouteMeta({
            title: '統一監控中心',
            icon: 'fas fa-users-cog',
            breadcrumb: ['系統管理', '統一監控中心'],
            group: RouteGroups.SYSTEM,
            description: '基於真實數據的統一用戶行為分析與系統性能監控',
            status: RouteStatus.ACTIVE
          })
        }
      ]
    },
    
    // ==================== 開發和測試路由 ====================
    // 測試頁面（僅開發環境）
    {
      path: 'test',
      name: 'AdminRoutesTest',
      component: () => import('@/views/admin/test/AdminRoutesTest.vue'),
      meta: createRouteMeta({
        title: '路由測試',
        breadcrumb: ['系統管理', '路由測試'],
        group: RouteGroups.SYSTEM,
        description: '路由結構測試頁面',
        showInNav: false, // 不在導覽中顯示
        status: RouteStatus.DEVELOPMENT
      })
    },
    // 重定向測試頁面
    {
      path: 'test/redirects',
      name: 'AdminRouteRedirectTest',
      component: () => import('@/views/admin/test/RouteRedirectTest.vue'),
      meta: createRouteMeta({
        title: '路由重定向測試',
        breadcrumb: ['系統管理', '路由重定向測試'],
        group: RouteGroups.SYSTEM,
        description: '測試和驗證路由重定向功能',
        showInNav: false, // 不在導覽中顯示
        status: RouteStatus.DEVELOPMENT
      })
    },
    
    // ==================== 向後相容的重定向路由 ====================
    // 舊的通知管理路由重定向
    {
      path: 'system/notification-management',
      redirect: (to) => {
        console.info('Route redirect: /admin/system/notification-management -> /admin/notifications')
        return { name: 'AdminNotificationManagement' }
      }
    },
    {
      path: 'system/reservation-management',
      redirect: (to) => {
        console.info('Route redirect: /admin/system/reservation-management -> /admin/operations/reservations')
        return { name: 'AdminReservationManagement' }
      }
    },
    // 舊的用戶管理路由重定向
    {
      path: 'member-management',
      redirect: (to) => {
        console.info('Route redirect: /admin/member-management -> /admin/users')
        return { name: 'AdminUserManagement' }
      }
    },
    {
      path: 'user-management',
      redirect: (to) => {
        console.info('Route redirect: /admin/user-management -> /admin/users')
        return { name: 'AdminUserManagement' }
      }
    },
    // 舊的營運管理路由重定向
    {
      path: 'reservations',
      redirect: (to) => {
        console.info('Route redirect: /admin/reservations -> /admin/operations/reservations')
        return { name: 'AdminReservationManagement' }
      }
    },
    {
      path: 'comments',
      redirect: (to) => {
        console.info('Route redirect: /admin/comments -> /admin/operations/comments')
        return { name: 'AdminCommentManagement' }
      }
    },
    {
      path: 'orders',
      redirect: (to) => {
        console.info('Route redirect: /admin/orders -> /admin/operations/orders')
        return { name: 'AdminOrderManagement' }
      }
    },
    // 舊的報表路由重定向
    {
      path: 'user-reports',
      redirect: (to) => {
        console.info('Route redirect: /admin/user-reports -> /admin/reports/users')
        return { name: 'AdminUserReports' }
      }
    },
    {
      path: 'reservation-reports',
      redirect: (to) => {
        console.info('Route redirect: /admin/reservation-reports -> /admin/reports/reservations')
        return { name: 'AdminReservationReports' }
      }
    },
    {
      path: 'revenue-reports',
      redirect: (to) => {
        console.info('Route redirect: /admin/revenue-reports -> /admin/reports/revenue')
        return { name: 'AdminRevenueReports' }
      }
    },
    {
      path: 'system-reports',
      redirect: (to) => {
        console.info('Route redirect: /admin/system-reports -> /admin/reports/system')
        return { name: 'AdminSystemReports' }
      }
    },
    // 舊的系統管理路由重定向
    {
      path: 'settings',
      redirect: (to) => {
        console.info('Route redirect: /admin/settings -> /admin/system/settings')
        return { name: 'AdminSystemSettings' }
      }
    },
    {
      path: 'logs',
      redirect: (to) => {
        console.info('Route redirect: /admin/logs -> /admin/system/logs')
        return { name: 'AdminSystemLogs' }
      }
    },
    {
      path: 'monitoring',
      redirect: (to) => {
        console.info('Route redirect: /admin/monitoring -> /admin/system/monitoring')
        return { name: 'AdminSystemMonitoring' }
      }
    },
    // 舊的餐廳管理路由重定向
    {
      path: 'restaurant-list',
      redirect: (to) => {
        console.info('Route redirect: /admin/restaurant-list -> /admin/restaurants')
        return { name: 'AdminRestaurantManagement' }
      }
    },
    {
      path: 'restaurant-approval',
      redirect: (to) => {
        console.info('Route redirect: /admin/restaurant-approval -> /admin/restaurants/approvals')
        return { name: 'AdminRestaurantApproval' }
      }
    }
  ]
}
/**

 * 路由配置驗證和統計工具
 */

/**
 * 獲取所有管理員路由名稱
 * @returns {string[]} 路由名稱列表
 */
export function getAdminRouteNames() {
  const names = []
  
  function extractNames(routes) {
    routes.forEach(route => {
      if (route.name) {
        names.push(route.name)
      }
      if (route.children) {
        extractNames(route.children)
      }
    })
  }
  
  extractNames(adminRoutes.children)
  return names.sort()
}

/**
 * 獲取路由分組統計
 * @returns {Object} 分組統計資訊
 */
export function getRouteGroupStatistics() {
  const stats = {
    totalRoutes: 0,
    routesByGroup: {},
    routesByStatus: {
      [RouteStatus.ACTIVE]: 0,
      [RouteStatus.HIDDEN]: 0,
      [RouteStatus.DEVELOPMENT]: 0
    }
  }
  
  function analyzeRoutes(routes) {
    routes.forEach(route => {
      if (route.name && route.meta) {
        stats.totalRoutes++
        
        const group = route.meta.group || 'unknown'
        stats.routesByGroup[group] = (stats.routesByGroup[group] || 0) + 1
        
        const status = route.meta.status || RouteStatus.ACTIVE
        stats.routesByStatus[status]++
      }
      
      if (route.children) {
        analyzeRoutes(route.children)
      }
    })
  }
  
  analyzeRoutes(adminRoutes.children)
  return stats
}

/**
 * 驗證路由配置完整性
 * @returns {Object} 驗證結果
 */
export function validateAdminRoutes() {
  const errors = []
  const warnings = []
  const routeNames = new Set()
  const routePaths = new Set()
  
  function validateRoute(route, parentPath = '') {
    const fullPath = parentPath + '/' + (route.path || '')
    
    // 檢查路由名稱唯一性
    if (route.name) {
      if (routeNames.has(route.name)) {
        errors.push(`重複的路由名稱: ${route.name}`)
      }
      routeNames.add(route.name)
    }
    
    // 檢查路由路徑唯一性
    if (routePaths.has(fullPath)) {
      errors.push(`重複的路由路徑: ${fullPath}`)
    }
    routePaths.add(fullPath)
    
    // 檢查必需的元數據
    if (route.meta) {
      if (!route.meta.title) {
        errors.push(`路由 ${route.name || fullPath} 缺少標題`)
      }
      
      if (!route.meta.breadcrumb || !Array.isArray(route.meta.breadcrumb)) {
        warnings.push(`路由 ${route.name || fullPath} 缺少或無效的麵包屑`)
      }
      
      if (!route.meta.group) {
        warnings.push(`路由 ${route.name || fullPath} 缺少分組資訊`)
      }
    } else if (route.name) {
      warnings.push(`路由 ${route.name} 缺少元數據`)
    }
    
    // 遞歸檢查子路由
    if (route.children) {
      route.children.forEach(child => validateRoute(child, fullPath))
    }
  }
  
  adminRoutes.children.forEach(route => validateRoute(route, '/admin'))
  
  return {
    isValid: errors.length === 0,
    errors,
    warnings,
    statistics: {
      totalRoutes: routeNames.size,
      totalPaths: routePaths.size
    }
  }
}

/**
 * 生成路由結構文檔
 * @returns {string} Markdown 格式的路由文檔
 */
export function generateRouteDocumentation() {
  const stats = getRouteGroupStatistics()
  const validation = validateAdminRoutes()
  
  let doc = `# 管理員系統路由結構文檔\n\n`
  doc += `## 概覽\n\n`
  doc += `- 總路由數量: ${stats.totalRoutes}\n`
  doc += `- 活躍路由: ${stats.routesByStatus[RouteStatus.ACTIVE]}\n`
  doc += `- 隱藏路由: ${stats.routesByStatus[RouteStatus.HIDDEN]}\n`
  doc += `- 開發中路由: ${stats.routesByStatus[RouteStatus.DEVELOPMENT]}\n\n`
  
  doc += `## 路由分組\n\n`
  Object.entries(stats.routesByGroup).forEach(([group, count]) => {
    doc += `- ${group}: ${count} 個路由\n`
  })
  
  doc += `\n## 驗證結果\n\n`
  doc += `- 配置有效: ${validation.isValid ? '是' : '否'}\n`
  doc += `- 錯誤數量: ${validation.errors.length}\n`
  doc += `- 警告數量: ${validation.warnings.length}\n`
  
  if (validation.errors.length > 0) {
    doc += `\n### 錯誤\n\n`
    validation.errors.forEach(error => {
      doc += `- ${error}\n`
    })
  }
  
  if (validation.warnings.length > 0) {
    doc += `\n### 警告\n\n`
    validation.warnings.forEach(warning => {
      doc += `- ${warning}\n`
    })
  }
  
  doc += `\n## 路由結構\n\n`
  doc += `\`\`\`\n`
  doc += JSON.stringify(adminRoutes, null, 2)
  doc += `\n\`\`\`\n`
  
  return doc
}

/**
 * 導出路由配置為 JSON
 * @returns {string} JSON 格式的路由配置
 */
export function exportRouteConfig() {
  return JSON.stringify({
    routes: adminRoutes,
    statistics: getRouteGroupStatistics(),
    validation: validateAdminRoutes(),
    exportedAt: new Date().toISOString()
  }, null, 2)
}