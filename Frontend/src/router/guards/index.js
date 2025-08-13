// 路由守衛系統
import { useAuthStore } from '@/stores/auth'
import { PermissionChecker, ROLES } from '@/utils/permissions'
import { handleError, ERROR_TYPES } from '@/utils/errorHandler'

// 認證守衛
export const authGuard = async (to, from, next) => {
  const authStore = useAuthStore()
  
  try {
    // 確保認證狀態已初始化
    if (!authStore.isInitialized) {
      await authStore.initAuth();
    }
    
    // 檢查是否需要認證
    if (to.meta.requiresAuth && !authStore.isAuthenticated) {
      // 保存原始目標路由
      localStorage.setItem('redirectAfterLogin', to.fullPath)
      
      // 重定向到登入頁面
      next({
        name: 'Login',
        query: { redirect: to.fullPath }
      })
      return
    }
    
    // 檢查訪客頁面 (已登入用戶不應該訪問)
    if (to.meta.guest && authStore.isAuthenticated) {
      next({ name: 'MemberDashboard' })
      return
    }
    
    next()
  } catch (error) {
    console.error('Auth guard error:', error)
    handleError(error, { guard: 'authGuard', route: to.path })
    
    // 只有在真正的伺服器錯誤時才重定向到 ServerError
    // 對於認證相關錯誤，重定向到登入頁面
    if (error.name === 'AuthenticationError' || error.message?.includes('token')) {
      next({ name: 'Login' })
    } else {
      next({ name: 'ServerError' })
    }
  }
}

// 權限守衛
export const permissionGuard = (to, from, next) => {
  const authStore = useAuthStore()
  
  try {
    // 如果路由不需要特定角色，直接通過
    if (!to.meta.role) {
      next()
      return
    }
    
    const user = authStore.user
    const requiredRole = to.meta.role
    
    // 檢查用戶是否有權限訪問
    if (!user || !user.hasPermission(requiredRole)) {
      // 記錄權限錯誤
      handleError(
        new Error(`權限不足: 需要 ${requiredRole} 權限`),
        { 
          guard: 'permissionGuard', 
          route: to.path,
          userRoles: user?.roles || [],
          requiredRole
        }
      )
      
      // 根據用戶角色重定向到適當的頁面
      const redirectRoute = getRedirectRouteByRole(user?.roles || [])
      next(redirectRoute)
      return
    }
    
    next()
  } catch (error) {
    handleError(error, { guard: 'permissionGuard', route: to.path })
    next({ name: 'ServerError' })
  }
}

// 角色切換守衛
export const roleSwitchGuard = (to, from, next) => {
  const authStore = useAuthStore()
  
  try {
    const user = authStore.user
    const targetRole = to.meta.role
    
    // 如果用戶有多個角色，檢查是否需要切換角色上下文
    if (user && user.roles.length > 1 && targetRole) {
      // 設定當前活動角色
      const switched = authStore.setActiveRole(targetRole)
      
      // 可以在這裡添加角色切換的日誌記錄
      if (switched) {
        console.log(`角色切換: ${user.activeRole} -> ${targetRole}`)
      }
    }
    
    next()
  } catch (error) {
    handleError(error, { guard: 'roleSwitchGuard', route: to.path })
    next()
  }
}

// 路由元資料守衛
export const metaGuard = (to, from, next) => {
  try {
    // 設定頁面標題
    if (to.meta.title) {
      document.title = `${to.meta.title} - EatMap`
    } else {
      document.title = 'EatMap - 美食地圖'
    }
    
    // 設定頁面描述 (SEO)
    if (to.meta.description) {
      const metaDescription = document.querySelector('meta[name=\"description\"]')
      if (metaDescription) {
        metaDescription.setAttribute('content', to.meta.description)
      }
    }
    
    // 設定頁面關鍵字 (SEO)
    if (to.meta.keywords) {
      const metaKeywords = document.querySelector('meta[name=\"keywords\"]')
      if (metaKeywords) {
        metaKeywords.setAttribute('content', to.meta.keywords.join(', '))
      }
    }
    
    next()
  } catch (error) {
    handleError(error, { guard: 'metaGuard', route: to.path })
    next()
  }
}

// 載入狀態守衛
export const loadingGuard = (to, from, next) => {
  try {
    // 顯示載入狀態
    // const loadingStore = useLoadingStore?.()
    // if (loadingStore) {
    //   loadingStore.setRouteLoading(true)
    // }
    
    next()
  } catch (error) {
    handleError(error, { guard: 'loadingGuard', route: to.path })
    next()
  }
}

// 導航完成後的清理守衛
export const afterEachGuard = (to, from) => {
  try {
    // 隱藏載入狀態
    // const loadingStore = useLoadingStore?.()
    // if (loadingStore) {
    //   loadingStore.setRouteLoading(false)
    // }
    
    // 記錄頁面訪問 (分析用途)
    if (process.env.NODE_ENV === 'production') {
      // 這裡可以添加頁面訪問統計
      console.log(`頁面訪問: ${to.path}`)
    }
    
    // 清除錯誤狀態
    // const errorStore = useErrorStore?.()
    // if (errorStore) {
    //   errorStore.clearRouteError()
    // }
  } catch (error) {
    handleError(error, { guard: 'afterEachGuard', route: to.path })
  }
}

// 根據用戶角色獲取重定向路由
const getRedirectRouteByRole = (userRoles) => {
  if (!userRoles || userRoles.length === 0) {
    return { name: 'Login' }
  }
  
  // 根據最高權限角色重定向
  const highestRoleLevel = PermissionChecker.getHighestRoleLevel(userRoles)
  console.log('getRedirectRouteByRole - userRoles:', userRoles)
  console.log('getRedirectRouteByRole - highestRoleLevel:', highestRoleLevel)
  
  if (highestRoleLevel >= 3) { // ADMIN
    console.log('Redirecting to AdminDashboard')
    return { name: 'AdminDashboard' }
  } else if (highestRoleLevel >= 2) { // RESTAURANT_ADMIN
    console.log('Redirecting to RestaurantDashboard')
    return { name: 'RestaurantDashboard' }
  } else if (highestRoleLevel >= 1) { // MEMBER
    console.log('Redirecting to MemberDashboard')
    return { name: 'MemberDashboard' }
  } else {
    console.log('Redirecting to Home')
    return { name: 'Home' }
  }
}

// 智能重定向邏輯
export const smartRedirect = (user, targetPath = null) => {
  // 如果有指定目標路徑，優先使用
  if (targetPath) {
    return { path: targetPath }
  }
  
  // 檢查是否有保存的重定向路徑
  const savedRedirect = localStorage.getItem('redirectAfterLogin')
  if (savedRedirect) {
    localStorage.removeItem('redirectAfterLogin')
    return { path: savedRedirect }
  }
  
  // 根據角色重定向到適當的儀表板
  return getRedirectRouteByRole(user?.roles || [])
}

// 組合所有守衛
export const setupRouterGuards = (router) => {
  // 前置守衛 (按順序執行)
  router.beforeEach(authGuard)
  router.beforeEach(permissionGuard)
  router.beforeEach(roleSwitchGuard)
  router.beforeEach(metaGuard)
  router.beforeEach(loadingGuard)
  
  // 後置守衛
  router.afterEach(afterEachGuard)
  
  // 錯誤處理
  router.onError((error) => {
    handleError(error, { context: 'router' })
  })
}

// 便利函數
export const checkRoutePermission = (route, user) => {
  if (!route.meta?.role) return true
  return user?.hasPermission(route.meta.role) || false
}

export const getAccessibleRoutes = (routes, user) => {
  return routes.filter(route => {
    // 檢查路由本身的權限
    if (!checkRoutePermission(route, user)) {
      return false
    }
    
    // 遞歸檢查子路由
    if (route.children) {
      route.children = getAccessibleRoutes(route.children, user)
    }
    
    return true
  })
}

export default {
  authGuard,
  permissionGuard,
  roleSwitchGuard,
  metaGuard,
  loadingGuard,
  afterEachGuard,
  setupRouterGuards,
  smartRedirect,
  checkRoutePermission,
  getAccessibleRoutes
}