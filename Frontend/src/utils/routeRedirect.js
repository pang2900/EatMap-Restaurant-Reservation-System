// 智能重定向邏輯
import { ROLES, PermissionChecker } from './permissions'
import { ROUTE_NAMES } from '@/router'

// 角色對應的預設儀表板
const ROLE_DASHBOARDS = {
  [ROLES.ADMIN]: ROUTE_NAMES.ADMIN_DASHBOARD,
  [ROLES.RESTAURANT_ADMIN]: ROUTE_NAMES.RESTAURANT_DASHBOARD,
  [ROLES.MEMBER]: ROUTE_NAMES.MEMBER_DASHBOARD,
  [ROLES.CUSTOMER]: ROUTE_NAMES.HOME
}

// 角色對應的預設路徑
const ROLE_PATHS = {
  [ROLES.ADMIN]: '/admin/dashboard',
  [ROLES.RESTAURANT_ADMIN]: '/restaurant-admin/dashboard',
  [ROLES.MEMBER]: '/member/dashboard',
  [ROLES.CUSTOMER]: '/'
}

// 受保護路由的角色要求
const PROTECTED_ROUTES = {
  '/admin': ROLES.ADMIN,
  '/restaurant-admin': ROLES.RESTAURANT_ADMIN,
  '/member': ROLES.MEMBER
}

/**
 * 智能重定向類別
 */
export class SmartRedirect {
  constructor(router, authStore) {
    this.router = router
    this.authStore = authStore
    this.redirectHistory = []
    this.maxHistorySize = 10
  }

  /**
   * 根據用戶角色獲取適當的重定向目標
   * @param {Array} userRoles - 用戶角色列表
   * @param {string} targetPath - 目標路徑 (可選)
   * @param {Object} options - 重定向選項
   * @returns {Object} 重定向目標
   */
  getRedirectTarget(userRoles = [], targetPath = null, options = {}) {
    const {
      preferSavedRedirect = true,
      fallbackToHome = true,
      respectRoleHierarchy = true
    } = options

    // 1. 如果有指定目標路徑且用戶有權限訪問
    if (targetPath && this.canAccessPath(targetPath, userRoles)) {
      return { path: targetPath }
    }

    // 2. 檢查是否有保存的重定向路徑
    if (preferSavedRedirect) {
      const savedRedirect = this.getSavedRedirect()
      if (savedRedirect && this.canAccessPath(savedRedirect, userRoles)) {
        this.clearSavedRedirect()
        return { path: savedRedirect }
      }
    }

    // 3. 根據角色層級重定向
    if (respectRoleHierarchy && userRoles.length > 0) {
      const highestRole = PermissionChecker.getHighestRoleLevel(userRoles)
      const dashboardRoute = ROLE_DASHBOARDS[highestRole]
      const dashboardPath = ROLE_PATHS[highestRole]
      
      if (dashboardRoute) {
        return { name: dashboardRoute }
      } else if (dashboardPath) {
        return { path: dashboardPath }
      }
    }

    // 4. 回退到首頁
    if (fallbackToHome) {
      return { name: ROUTE_NAMES.HOME }
    }

    // 5. 最後回退
    return { path: '/' }
  }

  /**
   * 執行智能重定向
   * @param {Array} userRoles - 用戶角色列表
   * @param {string} targetPath - 目標路徑 (可選)
   * @param {Object} options - 重定向選項
   */
  async redirect(userRoles = [], targetPath = null, options = {}) {
    const target = this.getRedirectTarget(userRoles, targetPath, options)
    
    try {
      // 記錄重定向歷史
      this.addToHistory({
        from: this.router.currentRoute.value.path,
        to: target.path || target.name,
        timestamp: new Date().toISOString(),
        userRoles: [...userRoles]
      })

      await this.router.push(target)
      return true
    } catch (error) {
      console.error('重定向失敗:', error)
      return false
    }
  }

  /**
   * 檢查用戶是否可以訪問指定路徑
   * @param {string} path - 路徑
   * @param {Array} userRoles - 用戶角色列表
   * @returns {boolean}
   */
  canAccessPath(path, userRoles) {
    // 檢查受保護路由
    for (const [protectedPath, requiredRole] of Object.entries(PROTECTED_ROUTES)) {
      if (path.startsWith(protectedPath)) {
        return PermissionChecker.hasPermission(userRoles, requiredRole)
      }
    }

    // 公開路由默認可訪問
    return true
  }

  /**
   * 保存重定向路徑
   * @param {string} path - 要保存的路徑
   */
  saveRedirect(path) {
    if (path && path !== '/') {
      localStorage.setItem('redirectAfterLogin', path)
    }
  }

  /**
   * 獲取保存的重定向路徑
   * @returns {string|null}
   */
  getSavedRedirect() {
    return localStorage.getItem('redirectAfterLogin')
  }

  /**
   * 清除保存的重定向路徑
   */
  clearSavedRedirect() {
    localStorage.removeItem('redirectAfterLogin')
  }

  /**
   * 根據當前路由和用戶角色進行條件重定向
   * @param {Object} currentRoute - 當前路由
   * @param {Array} userRoles - 用戶角色列表
   */
  async conditionalRedirect(currentRoute, userRoles) {
    const currentPath = currentRoute.path

    // 如果用戶在登入頁面但已經登入
    if (currentPath === '/login' && userRoles.length > 0) {
      await this.redirect(userRoles)
      return
    }

    // 如果用戶訪問了沒有權限的頁面
    if (!this.canAccessPath(currentPath, userRoles)) {
      if (userRoles.length === 0) {
        // 未登入用戶，保存目標路徑並重定向到登入頁
        this.saveRedirect(currentPath)
        await this.router.push({ name: ROUTE_NAMES.LOGIN })
      } else {
        // 已登入但權限不足，重定向到適當的頁面
        await this.redirect(userRoles)
      }
      return
    }

    // 如果用戶訪問根路徑，重定向到適當的儀表板
    if (currentPath === '/' && userRoles.length > 0) {
      const highestRole = PermissionChecker.getHighestRoleLevel(userRoles)
      if (highestRole !== ROLES.CUSTOMER) {
        await this.redirect(userRoles)
        return
      }
    }
  }

  /**
   * 處理角色切換後的重定向
   * @param {string} newRole - 新角色
   * @param {string} oldRole - 舊角色
   */
  async handleRoleSwitch(newRole, oldRole) {
    const targetPath = ROLE_PATHS[newRole]
    
    if (targetPath) {
      // 記錄角色切換
      this.addToHistory({
        type: 'role_switch',
        from: oldRole,
        to: newRole,
        targetPath,
        timestamp: new Date().toISOString()
      })

      await this.router.push({ path: targetPath })
    }
  }

  /**
   * 獲取用戶可訪問的路由列表
   * @param {Array} userRoles - 用戶角色列表
   * @returns {Array} 可訪問的路由列表
   */
  getAccessibleRoutes(userRoles) {
    const accessibleRoutes = []

    // 公開路由
    accessibleRoutes.push(
      { name: ROUTE_NAMES.HOME, path: '/', label: '首頁' },
      { name: ROUTE_NAMES.RESTAURANT_LIST, path: '/restaurants', label: '餐廳列表' },
      { name: ROUTE_NAMES.SEARCH, path: '/search', label: '搜尋' }
    )

    // 會員路由
    if (PermissionChecker.hasPermission(userRoles, ROLES.MEMBER)) {
      accessibleRoutes.push(
        { name: ROUTE_NAMES.MEMBER_DASHBOARD, path: '/member/dashboard', label: '會員中心' },
        { name: ROUTE_NAMES.MEMBER_PROFILE, path: '/member/profile', label: '個人資料' },
        { name: ROUTE_NAMES.MEMBER_RESERVATIONS, path: '/member/reservations', label: '我的預約' },
        // { name: ROUTE_NAMES.MEMBER_POINTS, path: '/member/points', label: '我的積分' }
      )
    }

    // 餐廳管理路由
    if (PermissionChecker.hasPermission(userRoles, ROLES.RESTAURANT_ADMIN)) {
      accessibleRoutes.push(
        { name: ROUTE_NAMES.RESTAURANT_DASHBOARD, path: '/restaurant-admin/dashboard', label: '餐廳管理' },
        { name: ROUTE_NAMES.RESTAURANT_RESERVATIONS, path: '/restaurant-admin/reservations', label: '預約管理' },
        { name: ROUTE_NAMES.RESTAURANT_TABLES, path: '/restaurant-admin/tables', label: '桌位管理' },
        { name: ROUTE_NAMES.RESTAURANT_MENU, path: '/restaurant-admin/menu', label: '菜單管理' }
      )
    }

    // 系統管理路由
    if (PermissionChecker.hasPermission(userRoles, ROLES.ADMIN)) {
      accessibleRoutes.push(
        { name: ROUTE_NAMES.ADMIN_DASHBOARD, path: '/admin/dashboard', label: '系統管理' },
        { name: ROUTE_NAMES.ADMIN_USERS, path: '/admin/users', label: '用戶管理' },
        { name: ROUTE_NAMES.ADMIN_RESTAURANTS, path: '/admin/restaurants', label: '餐廳管理' }
      )
    }

    return accessibleRoutes
  }

  /**
   * 添加到重定向歷史
   * @param {Object} record - 重定向記錄
   */
  addToHistory(record) {
    this.redirectHistory.unshift(record)
    
    // 限制歷史記錄大小
    if (this.redirectHistory.length > this.maxHistorySize) {
      this.redirectHistory = this.redirectHistory.slice(0, this.maxHistorySize)
    }
  }

  /**
   * 獲取重定向歷史
   * @returns {Array} 重定向歷史記錄
   */
  getHistory() {
    return [...this.redirectHistory]
  }

  /**
   * 清除重定向歷史
   */
  clearHistory() {
    this.redirectHistory = []
  }

  /**
   * 獲取建議的導航項目
   * @param {Array} userRoles - 用戶角色列表
   * @param {string} currentPath - 當前路徑
   * @returns {Array} 建議的導航項目
   */
  getSuggestedNavigation(userRoles, currentPath) {
    const suggestions = []
    const accessibleRoutes = this.getAccessibleRoutes(userRoles)

    // 根據當前路徑提供相關建議
    if (currentPath.startsWith('/member')) {
      suggestions.push(...accessibleRoutes.filter(route => 
        route.path.startsWith('/member') && route.path !== currentPath
      ))
    } else if (currentPath.startsWith('/restaurant-admin')) {
      suggestions.push(...accessibleRoutes.filter(route => 
        route.path.startsWith('/restaurant-admin') && route.path !== currentPath
      ))
    } else if (currentPath.startsWith('/admin')) {
      suggestions.push(...accessibleRoutes.filter(route => 
        route.path.startsWith('/admin') && route.path !== currentPath
      ))
    } else {
      // 公開頁面，建議主要功能
      suggestions.push(...accessibleRoutes.filter(route => 
        ['/restaurants', '/search', '/member/dashboard'].includes(route.path)
      ))
    }

    return suggestions.slice(0, 5) // 限制建議數量
  }
}

// 創建全域實例
let smartRedirectInstance = null

/**
 * 初始化智能重定向系統
 * @param {Object} router - Vue Router 實例
 * @param {Object} authStore - 認證 Store
 * @returns {SmartRedirect} 智能重定向實例
 */
export const initSmartRedirect = (router, authStore) => {
  smartRedirectInstance = new SmartRedirect(router, authStore)
  return smartRedirectInstance
}

/**
 * 獲取智能重定向實例
 * @returns {SmartRedirect|null}
 */
export const getSmartRedirect = () => {
  return smartRedirectInstance
}

// 便利函數
export const redirectByRole = async (userRoles, targetPath = null, options = {}) => {
  if (smartRedirectInstance) {
    return await smartRedirectInstance.redirect(userRoles, targetPath, options)
  }
  return false
}

export const saveRedirectPath = (path) => {
  if (smartRedirectInstance) {
    smartRedirectInstance.saveRedirect(path)
  }
}

export const getAccessibleRoutes = (userRoles) => {
  if (smartRedirectInstance) {
    return smartRedirectInstance.getAccessibleRoutes(userRoles)
  }
  return []
}

export const canAccessPath = (path, userRoles) => {
  if (smartRedirectInstance) {
    return smartRedirectInstance.canAccessPath(path, userRoles)
  }
  return true
}

export default {
  SmartRedirect,
  initSmartRedirect,
  getSmartRedirect,
  redirectByRole,
  saveRedirectPath,
  getAccessibleRoutes,
  canAccessPath,
  ROLE_DASHBOARDS,
  ROLE_PATHS,
  PROTECTED_ROUTES
}