/**
 * 路由守衛快速修復
 * 
 * 臨時修復路由循環問題的解決方案
 */

import { useAuthStore } from '@/stores/auth'

/**
 * 檢查路由是否應該跳過權限檢查
 * @param {Object} route - 路由對象
 * @returns {boolean} 是否跳過權限檢查
 */
export function shouldSkipPermissionCheck(route) {
  // 錯誤頁面永遠跳過權限檢查
  const errorPages = ['Unauthorized', 'ServerError', 'NotFound', 'MaintenancePage']
  if (errorPages.includes(route.name)) {
    return true
  }
  
  // 公開頁面跳過權限檢查
  const publicPages = ['Home', 'Login', 'Register', 'ForgotPassword']
  if (publicPages.includes(route.name)) {
    return true
  }
  
  // 首頁路徑跳過權限檢查
  if (route.path === '/' || route.path === '/home') {
    return true
  }
  
  // 靜態資源和 API 路徑跳過
  if (route.path.startsWith('/api/') || route.path.startsWith('/assets/')) {
    return true
  }
  
  return false
}

/**
 * 獲取用戶應該訪問的預設頁面
 * @param {Object} user - 用戶對象
 * @returns {string} 預設頁面路徑
 */
export function getUserDefaultPage(user) {
  if (!user || !user.roles || user.roles.length === 0) {
    return '/' // 未登入用戶返回首頁
  }
  
  // 根據最高權限角色決定預設頁面
  if (user.roles.includes('admin')) {
    return '/admin/dashboard'
  } else if (user.roles.includes('restaurantowner') || user.roles.includes('restaurant_admin')) {
    return '/restaurant/dashboard'
  } else if (user.roles.includes('member')) {
    return '/member/dashboard'
  } else {
    return '/' // 其他情況返回首頁
  }
}

/**
 * 檢查用戶是否可以訪問指定路由
 * @param {Object} route - 路由對象
 * @param {Object} user - 用戶對象
 * @returns {Object} 檢查結果
 */
export function checkRouteAccess(route, user) {
  // 跳過權限檢查的路由
  if (shouldSkipPermissionCheck(route)) {
    return { allowed: true, reason: 'public_route' }
  }
  
  // 需要認證的路由
  if (route.meta?.requiresAuth) {
    if (!user || !user.token) {
      return { 
        allowed: false, 
        reason: 'authentication_required',
        redirect: '/login'
      }
    }
  }
  
  // 訪客專用頁面
  if (route.meta?.guest) {
    if (user && user.token) {
      return { 
        allowed: false, 
        reason: 'guest_only',
        redirect: getUserDefaultPage(user)
      }
    }
  }
  
  // 角色權限檢查（簡化版）
  if (route.meta?.role && user && user.roles) {
    const requiredRole = route.meta.role
    const userRoles = user.roles
    
    // 簡單的角色匹配或階層檢查
    const roleHierarchy = {
      'customer': 0,
      'member': 1,
      'restaurantowner': 2,
      'restaurant_admin': 2,
      'admin': 3,
      'systemadmin': 4
    }
    
    const requiredLevel = roleHierarchy[requiredRole] || 0
    const userLevel = Math.max(...userRoles.map(role => roleHierarchy[role] || 0))
    
    if (userLevel < requiredLevel) {
      return { 
        allowed: false, 
        reason: 'insufficient_permissions',
        redirect: '/error/unauthorized'
      }
    }
  }
  
  return { allowed: true, reason: 'authorized' }
}

/**
 * 應用快速修復到路由守衛
 * @param {Object} router - Vue Router 實例
 */
export function applyQuickRouteGuardFix(router) {
  console.log('🔧 應用路由守衛快速修復...')
  
  // 移除現有的守衛（如果有的話）
  // 注意：這是一個臨時解決方案
  
  router.beforeEach(async (to, from, next) => {
    try {
      const authStore = useAuthStore()
      const user = authStore.user
      
      console.log(`🛣️ 路由導航: ${from.path} -> ${to.path}`)
      console.log('👤 用戶狀態:', {
        authenticated: authStore.isAuthenticated,
        roles: user?.roles
      })
      
      // 檢查路由訪問權限
      const accessCheck = checkRouteAccess(to, user)
      
      console.log('🔍 訪問檢查結果:', accessCheck)
      
      if (accessCheck.allowed) {
        next()
      } else {
        console.log(`🚫 訪問被拒絕: ${accessCheck.reason}`)
        if (accessCheck.redirect) {
          next(accessCheck.redirect)
        } else {
          next('/error/unauthorized')
        }
      }
      
    } catch (error) {
      console.error('❌ 路由守衛錯誤:', error)
      next('/error/server')
    }
  })
  
  console.log('✅ 路由守衛快速修復已應用')
}

/**
 * 診斷當前路由問題
 */
export function diagnoseCurrentIssue() {
  const authStore = useAuthStore()
  const currentPath = window.location.pathname
  
  console.group('🏥 當前路由問題診斷')
  console.log('當前路徑:', currentPath)
  console.log('用戶認證狀態:', authStore.isAuthenticated)
  console.log('用戶角色:', authStore.user?.roles)
  
  // 模擬路由檢查
  const mockRoute = {
    path: currentPath,
    name: 'Unknown',
    meta: currentPath === '/' ? {} : { requiresAuth: true }
  }
  
  const accessCheck = checkRouteAccess(mockRoute, authStore.user)
  console.log('訪問檢查結果:', accessCheck)
  
  if (!accessCheck.allowed) {
    console.log('🔧 建議的修復方案:')
    if (accessCheck.reason === 'authentication_required') {
      console.log('- 用戶需要登入')
    } else if (accessCheck.reason === 'insufficient_permissions') {
      console.log('- 用戶權限不足，檢查角色配置')
    } else if (accessCheck.reason === 'guest_only') {
      console.log('- 已登入用戶不應訪問訪客頁面')
    }
  }
  
  console.groupEnd()
}

// 在開發環境下提供全域函數
if (process.env.NODE_ENV === 'development') {
  window.quickRouteGuardFix = {
    applyQuickRouteGuardFix,
    diagnoseCurrentIssue,
    checkRouteAccess,
    shouldSkipPermissionCheck,
    getUserDefaultPage
  }
  
  console.log('🔧 路由守衛快速修復工具已載入')
}

export default {
  applyQuickRouteGuardFix,
  diagnoseCurrentIssue,
  checkRouteAccess,
  shouldSkipPermissionCheck,
  getUserDefaultPage
}