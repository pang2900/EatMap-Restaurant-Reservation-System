/**
 * 路由守衛調試工具
 * 
 * 用於調試路由守衛問題和權限檢查
 */

import { useAuthStore } from '@/stores/auth'
import { PermissionChecker, ROLES } from '@/utils/permissions'

/**
 * 調試當前用戶狀態
 */
export function debugUserStatus() {
  const authStore = useAuthStore()
  
  console.group('🔍 用戶狀態調試')
  console.log('isAuthenticated:', authStore.isAuthenticated)
  console.log('user:', authStore.user)
  
  if (authStore.user) {
    console.log('user.id:', authStore.user.id)
    console.log('user.name:', authStore.user.name)
    console.log('user.roles:', authStore.user.roles)
    console.log('user.token exists:', !!authStore.user.token)
    
    // 測試權限檢查
    console.group('權限檢查測試')
    console.log('hasPermission(customer):', PermissionChecker.hasPermission(authStore.user.roles, ROLES.CUSTOMER))
    console.log('hasPermission(member):', PermissionChecker.hasPermission(authStore.user.roles, ROLES.MEMBER))
    console.log('hasPermission(admin):', PermissionChecker.hasPermission(authStore.user.roles, ROLES.ADMIN))
    console.log('getHighestRoleLevel:', PermissionChecker.getHighestRoleLevel(authStore.user.roles))
    console.log('getAccessibleRoles:', PermissionChecker.getAccessibleRoles(authStore.user.roles))
    console.groupEnd()
  }
  
  console.groupEnd()
}

/**
 * 調試路由權限
 */
export function debugRoutePermissions(routePath, routeMeta) {
  const authStore = useAuthStore()
  
  console.group(`🛣️ 路由權限調試: ${routePath}`)
  console.log('route meta:', routeMeta)
  
  if (routeMeta.requiresAuth) {
    console.log('需要認證:', routeMeta.requiresAuth)
    console.log('用戶已認證:', authStore.isAuthenticated)
  }
  
  if (routeMeta.role) {
    console.log('需要角色:', routeMeta.role)
    if (authStore.user?.roles) {
      console.log('用戶角色:', authStore.user.roles)
      console.log('權限檢查結果:', PermissionChecker.hasPermission(authStore.user.roles, routeMeta.role))
    }
  }
  
  if (routeMeta.guest) {
    console.log('訪客專用頁面:', routeMeta.guest)
    console.log('用戶已登入:', authStore.isAuthenticated)
  }
  
  console.groupEnd()
}

/**
 * 模擬路由導航測試
 */
export function simulateRouteNavigation(targetRoute) {
  const authStore = useAuthStore()
  
  console.group(`🧪 模擬路由導航: ${targetRoute.path}`)
  
  // 1. 檢查重定向
  console.log('1. 檢查重定向...')
  // 這裡可以調用重定向檢查邏輯
  
  // 2. 檢查認證
  console.log('2. 檢查認證...')
  if (targetRoute.meta?.requiresAuth && !authStore.isAuthenticated) {
    console.warn('❌ 認證失敗 - 需要登入')
    console.groupEnd()
    return { success: false, reason: 'authentication_required' }
  }
  
  // 3. 檢查權限
  console.log('3. 檢查權限...')
  if (targetRoute.meta?.role && authStore.isAuthenticated) {
    const hasPermission = PermissionChecker.hasPermission(
      authStore.user?.roles || [], 
      targetRoute.meta.role
    )
    
    if (!hasPermission) {
      console.warn('❌ 權限不足')
      console.groupEnd()
      return { success: false, reason: 'insufficient_permissions' }
    }
  }
  
  // 4. 檢查訪客頁面
  console.log('4. 檢查訪客頁面...')
  if (targetRoute.meta?.guest && authStore.isAuthenticated) {
    console.warn('⚠️ 已登入用戶訪問訪客頁面')
    console.groupEnd()
    return { success: false, reason: 'guest_only_page' }
  }
  
  console.log('✅ 導航成功')
  console.groupEnd()
  return { success: true }
}

/**
 * 檢查常見路由的訪問權限
 */
export function checkCommonRoutes() {
  const commonRoutes = [
    { path: '/', name: 'Home', meta: {} },
    { path: '/member/dashboard', name: 'MemberDashboard', meta: { requiresAuth: true, role: 'member' } },
    { path: '/admin/dashboard', name: 'AdminDashboard', meta: { requiresAuth: true, role: 'admin' } },
    { path: '/login', name: 'Login', meta: { guest: true } },
    { path: '/error/unauthorized', name: 'Unauthorized', meta: {} },
    { path: '/error/server', name: 'ServerError', meta: {} }
  ]
  
  console.group('🔍 常見路由訪問權限檢查')
  
  commonRoutes.forEach(route => {
    const result = simulateRouteNavigation(route)
    const status = result.success ? '✅' : '❌'
    console.log(`${status} ${route.path} (${route.name})`, result.reason || 'OK')
  })
  
  console.groupEnd()
}

/**
 * 分析路由循環問題
 */
export function analyzeRouteLoop() {
  const authStore = useAuthStore()
  
  console.group('🔄 路由循環分析')
  
  // 檢查用戶狀態
  console.log('用戶認證狀態:', authStore.isAuthenticated)
  console.log('用戶角色:', authStore.user?.roles)
  
  // 檢查首頁訪問
  const homeResult = simulateRouteNavigation({ 
    path: '/', 
    name: 'Home', 
    meta: {} 
  })
  console.log('首頁訪問結果:', homeResult)
  
  // 檢查錯誤頁面訪問
  const unauthorizedResult = simulateRouteNavigation({ 
    path: '/error/unauthorized', 
    name: 'Unauthorized', 
    meta: {} 
  })
  console.log('未授權頁面訪問結果:', unauthorizedResult)
  
  // 檢查會員儀表板訪問
  const memberDashboardResult = simulateRouteNavigation({ 
    path: '/member/dashboard', 
    name: 'MemberDashboard', 
    meta: { requiresAuth: true, role: 'member' } 
  })
  console.log('會員儀表板訪問結果:', memberDashboardResult)
  
  console.groupEnd()
}

/**
 * 自動診斷路由問題
 */
export function autodiagnoseRouteIssues() {
  console.group('🏥 路由問題自動診斷')
  
  try {
    // 1. 檢查用戶狀態
    debugUserStatus()
    
    // 2. 檢查常見路由
    checkCommonRoutes()
    
    // 3. 分析循環問題
    analyzeRouteLoop()
    
    console.log('✅ 診斷完成')
    
  } catch (error) {
    console.error('❌ 診斷過程中發生錯誤:', error)
  }
  
  console.groupEnd()
}

// 在開發環境下提供全域調試函數
if (process.env.NODE_ENV === 'development') {
  window.debugRouteGuards = {
    debugUserStatus,
    debugRoutePermissions,
    simulateRouteNavigation,
    checkCommonRoutes,
    analyzeRouteLoop,
    autodiagnoseRouteIssues
  }
  
  console.log('🔧 路由調試工具已載入，使用 window.debugRouteGuards 訪問')
}

export default {
  debugUserStatus,
  debugRoutePermissions,
  simulateRouteNavigation,
  checkCommonRoutes,
  analyzeRouteLoop,
  autodiagnoseRouteIssues
}