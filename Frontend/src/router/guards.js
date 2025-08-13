/**
 * 路由守衛配置
 * 
 * 處理路由導航守衛，包括：
 * - 身份驗證檢查
 * - 權限驗證
 * - 路由重定向
 * - 頁面標題設定
 * - 載入狀態管理
 */

import { useAuthStore } from '@/stores/auth'
import { redirectManager } from '@/utils/routeRedirectManager'
import { logMigrationEvent } from '@/utils/routeMigration'

/**
 * 設定路由守衛
 * @param {Object} router - Vue Router 實例
 */
export function setupRouterGuards(router) {
  // 初始化重定向管理器（僅設定清理任務和日誌）
  if (process.env.NODE_ENV === 'development') {
    const stats = redirectManager.getStats()
    console.info('Route Redirect Manager initialized:', {
      totalConfigurations: stats.totalConfigurations,
      activeRedirects: stats.activeRedirects
    })
  }
  
  // 定期清理過期配置
  setInterval(() => {
    redirectManager.cleanupExpiredRedirects()
  }, 24 * 60 * 60 * 1000) // 每天檢查一次
  
  // 全域前置守衛
  router.beforeEach(async (to, from, next) => {
    try {
      // 1. 處理路由重定向
      const redirectResult = await handleRouteRedirectGuard(to, from, next)
      if (redirectResult !== true) {
        return // 已處理重定向，停止後續處理
      }
      
      // 2. 處理身份驗證
      const authResult = await handleAuthGuard(to, from, next)
      if (authResult !== true) {
        return // 已處理身份驗證，停止後續處理
      }
      
      // 3. 處理權限檢查
      const permissionResult = await handlePermissionGuard(to, from, next)
      if (permissionResult !== true) {
        return // 已處理權限檢查，停止後續處理
      }
      
      // 4. 記錄路由導航
      logRouteNavigation(to, from)
      
      // 5. 繼續導航
      next()
      
    } catch (error) {
      console.error('路由守衛錯誤:', error)
      
      // 記錄錯誤
      logMigrationEvent({
        action: 'route_guard_error',
        error: error.message,
        fromPath: from.fullPath,
        toPath: to.fullPath,
        stack: error.stack
      })
      
      // 導向錯誤頁面
      next({ name: 'ServerError' })
    }
  })
  
  // 全域後置守衛
  router.afterEach((to, from) => {
    // 設定頁面標題
    setPageTitle(to)
    
    // 記錄頁面瀏覽
    logPageView(to, from)
    
    // 清理載入狀態
    clearLoadingState()
  })
  
  // 路由錯誤處理
  router.onError((error) => {
    console.error('路由錯誤:', error)
    
    // 記錄路由錯誤
    logMigrationEvent({
      action: 'route_error',
      error: error.message,
      stack: error.stack,
      timestamp: new Date().toISOString()
    })
  })
}

/**
 * 處理路由重定向守衛
 * @param {Object} to - 目標路由
 * @param {Object} from - 來源路由
 * @param {Function} next - 導航守衛回調
 * @returns {boolean|void} 是否繼續處理
 */
async function handleRouteRedirectGuard(to, from, next) {
  // 檢查是否需要重定向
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
    
    return false // 停止後續處理
  }
  
  return true // 繼續處理
}

/**
 * 處理身份驗證守衛
 * @param {Object} to - 目標路由
 * @param {Object} from - 來源路由
 * @param {Function} next - 導航守衛回調
 * @returns {boolean} 是否繼續處理
 */
async function handleAuthGuard(to, from, next) {
  const authStore = useAuthStore()
  
  // 檢查是否需要身份驗證
  if (to.meta.requiresAuth) {
    // 檢查用戶是否已登入
    if (!authStore.isAuthenticated) {
      // 記錄未授權訪問
      logMigrationEvent({
        action: 'unauthorized_access',
        targetPath: to.fullPath,
        fromPath: from.fullPath,
        reason: 'not_authenticated'
      })
      
      // 重定向到登入頁面
      next({
        name: 'Login',
        query: { redirect: to.fullPath }
      })
      return false
    }
    
    // 檢查 token 是否有效
    if (authStore.user?.token) {
      try {
        // 簡單檢查 token 格式和過期時間
        const token = authStore.user.token
        const tokenParts = token.split('.')
        if (tokenParts.length !== 3) {
          throw new Error('Invalid token format')
        }
        
        // 解碼 token 檢查過期時間
        const payload = JSON.parse(atob(tokenParts[1]))
        const currentTime = Math.floor(Date.now() / 1000)
        
        if (payload.exp && payload.exp < currentTime) {
          // Token 已過期，重定向到登入頁面
          logMigrationEvent({
            action: 'token_expired',
            targetPath: to.fullPath,
            expiredAt: new Date(payload.exp * 1000).toISOString()
          })
          
          authStore.logout()
          next({
            name: 'Login',
            query: { redirect: to.fullPath }
          })
          return false
        }
      } catch (error) {
        // Token 無效，重定向到登入頁面
        logMigrationEvent({
          action: 'invalid_token',
          error: error.message,
          targetPath: to.fullPath
        })
        
        authStore.logout()
        next({
          name: 'Login',
          query: { redirect: to.fullPath }
        })
        return false
      }
    }
  }
  
  // 檢查是否為訪客專用頁面
  if (to.meta.guest && authStore.isAuthenticated) {
    // 已登入用戶訪問訪客頁面，重定向到儀表板
    const redirectPath = getUserDashboard(authStore.user)
    next(redirectPath)
    return false
  }
  
  return true
}

/**
 * 處理權限檢查守衛
 * @param {Object} to - 目標路由
 * @param {Object} from - 來源路由
 * @param {Function} next - 導航守衛回調
 * @returns {boolean} 是否繼續處理
 */
async function handlePermissionGuard(to, from, next) {
  const authStore = useAuthStore()
  
  // 跳過錯誤頁面的權限檢查，避免無限循環
  if (to.name === 'Unauthorized' || to.name === 'ServerError' || to.name === 'NotFound') {
    return true
  }
  
  // 檢查角色權限
  if (to.meta.role && authStore.isAuthenticated) {
    const userRoles = authStore.user?.roles || []
    const requiredRole = to.meta.role
    
    // 使用階層式權限檢查，而不是簡單的角色匹配
    const { PermissionChecker } = await import('@/utils/permissions')
    
    if (!PermissionChecker.hasPermission(userRoles, requiredRole)) {
      // 記錄權限不足
      logMigrationEvent({
        action: 'insufficient_permissions',
        targetPath: to.fullPath,
        requiredRole,
        userRoles,
        userId: authStore.user?.id
      })
      
      // 重定向到未授權頁面
      next({ name: 'Unauthorized' })
      return false
    }
  }
  
  // 檢查特定權限
  if (to.meta.permissions && authStore.isAuthenticated) {
    const userPermissions = authStore.user?.permissions || []
    const requiredPermissions = Array.isArray(to.meta.permissions) 
      ? to.meta.permissions 
      : [to.meta.permissions]
    
    const hasPermission = requiredPermissions.every(permission => 
      userPermissions.includes(permission)
    )
    
    if (!hasPermission) {
      // 記錄權限不足
      logMigrationEvent({
        action: 'insufficient_permissions',
        targetPath: to.fullPath,
        requiredPermissions,
        userPermissions,
        userId: authStore.user?.id
      })
      
      // 重定向到未授權頁面
      next({ name: 'Unauthorized' })
      return false
    }
  }
  
  return true
}

/**
 * 記錄路由導航
 * @param {Object} to - 目標路由
 * @param {Object} from - 來源路由
 */
function logRouteNavigation(to, from) {
  // 只在開發環境記錄詳細導航日誌
  if (process.env.NODE_ENV === 'development') {
    console.log(`路由導航: ${from.path} -> ${to.path}`, {
      toName: to.name,
      fromName: from.name,
      meta: to.meta
    })
  }
  
  // 記錄重要的路由變化
  if (to.meta.trackNavigation !== false) {
    logMigrationEvent({
      action: 'route_navigation',
      fromPath: from.fullPath,
      toPath: to.fullPath,
      fromName: from.name,
      toName: to.name,
      meta: {
        requiresAuth: to.meta.requiresAuth,
        role: to.meta.role,
        group: to.meta.group
      }
    })
  }
}

/**
 * 設定頁面標題
 * @param {Object} to - 目標路由
 */
function setPageTitle(to) {
  const baseTitle = 'EatMap'
  let title = baseTitle
  
  if (to.meta.title) {
    title = `${to.meta.title} - ${baseTitle}`
  } else if (to.name) {
    // 從路由名稱生成標題
    const routeTitle = to.name.replace(/([A-Z])/g, ' $1').trim()
    title = `${routeTitle} - ${baseTitle}`
  }
  
  document.title = title
}

/**
 * 記錄頁面瀏覽
 * @param {Object} to - 目標路由
 * @param {Object} from - 來源路由
 */
function logPageView(to, from) {
  // 記錄頁面瀏覽事件
  logMigrationEvent({
    action: 'page_view',
    path: to.fullPath,
    name: to.name,
    title: to.meta.title,
    referrer: from.fullPath,
    timestamp: new Date().toISOString()
  })
  
  // 可以在這裡集成 Google Analytics 或其他分析工具
  // gtag('config', 'GA_MEASUREMENT_ID', {
  //   page_title: to.meta.title,
  //   page_location: window.location.href
  // })
}

/**
 * 清理載入狀態
 */
function clearLoadingState() {
  // 清理全域載入狀態
  const loadingElement = document.querySelector('.global-loading')
  if (loadingElement) {
    loadingElement.style.display = 'none'
  }
  
  // 清理頁面載入指示器
  const pageLoader = document.querySelector('.page-loader')
  if (pageLoader) {
    pageLoader.remove()
  }
}

/**
 * 獲取用戶儀表板路徑
 * @param {Object} user - 用戶資訊
 * @returns {string} 儀表板路徑
 */
function getUserDashboard(user) {
  if (!user || !user.roles) {
    return '/member/dashboard'
  }
  
  // 根據用戶角色決定儀表板
  if (user.roles.includes('admin')) {
    return '/admin/dashboard'
  } else if (user.roles.includes('restaurant_admin')) {
    return '/restaurant/dashboard'
  } else {
    return '/member/dashboard'
  }
}

/**
 * 檢查路由是否可訪問
 * @param {Object} route - 路由對象
 * @param {Object} user - 用戶資訊
 * @returns {boolean} 是否可訪問
 */
export function isRouteAccessible(route, user) {
  // 檢查身份驗證
  if (route.meta.requiresAuth && !user) {
    return false
  }
  
  // 檢查角色權限
  if (route.meta.role && user) {
    const userRoles = user.roles || []
    if (!userRoles.includes(route.meta.role)) {
      return false
    }
  }
  
  // 檢查特定權限
  if (route.meta.permissions && user) {
    const userPermissions = user.permissions || []
    const requiredPermissions = Array.isArray(route.meta.permissions) 
      ? route.meta.permissions 
      : [route.meta.permissions]
    
    const hasPermission = requiredPermissions.every(permission => 
      userPermissions.includes(permission)
    )
    
    if (!hasPermission) {
      return false
    }
  }
  
  return true
}

/**
 * 獲取用戶可訪問的路由
 * @param {Array} routes - 路由列表
 * @param {Object} user - 用戶資訊
 * @returns {Array} 可訪問的路由列表
 */
export function getAccessibleRoutes(routes, user) {
  return routes.filter(route => isRouteAccessible(route, user))
}

/**
 * 路由守衛統計資訊
 */
export const routeGuardStats = {
  totalNavigations: 0,
  redirections: 0,
  authBlocks: 0,
  permissionBlocks: 0,
  errors: 0,
  
  increment(type) {
    this[type] = (this[type] || 0) + 1
    this.totalNavigations++
  },
  
  getStats() {
    return {
      totalNavigations: this.totalNavigations,
      redirections: this.redirections,
      authBlocks: this.authBlocks,
      permissionBlocks: this.permissionBlocks,
      errors: this.errors,
      successRate: this.totalNavigations > 0 
        ? ((this.totalNavigations - this.errors) / this.totalNavigations * 100).toFixed(2)
        : 0
    }
  },
  
  reset() {
    this.totalNavigations = 0
    this.redirections = 0
    this.authBlocks = 0
    this.permissionBlocks = 0
    this.errors = 0
  }
}