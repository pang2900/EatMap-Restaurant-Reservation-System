import { createRouter, createWebHistory } from 'vue-router'
// import { setupRouterGuards } from './guards'
import PaymentResult from '@/views/shared/payment/PaymentResult.vue'

// 導入路由模組
import { adminRoutes } from './modules/admin'
import { restaurantAdminRoutes } from './modules/restaurantAdmin'
import { memberRoutes, authRoutes, memberBlogRoutes } from './modules/member'
import { customerRoutes, legacyRoutes } from './modules/customer'
import { sharedRoutes } from './modules/shared'

// 組合所有路由
const routes = [
  // 訪客路由 (公開頁面)
  ...customerRoutes,

  // 認證相關路由
  ...authRoutes,

  // 會員路由
  memberRoutes,

  // 會員網誌路由 (獨立路由，不使用 MemberLayout)
  memberBlogRoutes,

  // 餐廳管理者路由
  restaurantAdminRoutes,

  // 系統管理員路由
  adminRoutes,

  // 支付相關路由
  {
    path: '/payment/result',
    name: 'PaymentResult',
    component: PaymentResult,
    meta: {
      title: '支付結果',
      requiresAuth: true
    }
  },

  // 舊路由兼容性
  ...legacyRoutes,

  // 共用路由 (錯誤頁面、維護頁面等)
  ...sharedRoutes
]

// 創建路由器實例
const router = createRouter({
  history: createWebHistory(import.meta.env.BASE_URL),
  routes,

  // 滾動行為
  scrollBehavior(to, from, savedPosition) {
    // 如果有保存的位置 (瀏覽器前進/後退)
    if (savedPosition) {
      return savedPosition
    }

    // 如果有錨點
    if (to.hash) {
      return {
        el: to.hash,
        behavior: 'smooth'
      }
    }

    // 預設回到頂部
    return { top: 0 }
  },

  // 嚴格模式 (開發環境)
  strict: process.env.NODE_ENV === 'development'
})

// 設定路由守衛
import { setupRouterGuards } from './guards'
setupRouterGuards(router)

// 路由器配置
router.options = {
  // 路由模式
  mode: 'history',

  // 基礎路徑
  base: import.meta.env.BASE_URL,

  // 路由匹配規則
  caseSensitive: false,

  // 尾隨斜線處理
  strict: false
}

// 開發環境下的路由調試
if (process.env.NODE_ENV === 'development') {
  // 路由變化日誌
  router.beforeEach((to, from) => {
    console.log(`路由變化: ${from.path} -> ${to.path}`)
  })

  // 路由錯誤日誌
  router.onError((error) => {
    console.error('路由錯誤:', error)
  })
  
  // 載入路由調試工具
  import('@/utils/debugRouteGuards').then(module => {
    console.log('🔧 路由調試工具已載入')
    // 延遲執行自動診斷，確保用戶狀態已初始化
    setTimeout(() => {
      if (window.location.pathname === '/' || window.location.pathname.includes('/error/')) {
        console.log('🏥 檢測到可能的路由問題，執行自動診斷...')
        module.autodiagnoseRouteIssues()
      }
    }, 3000)
  })
}

// 導出路由器和相關工具
export default router

// 導出路由配置 (供其他模組使用)
export { routes }

// 導出路由工具函數
export const getRouteByName = (name) => {
  return router.resolve({ name }).route
}

export const getRoutesByRole = (role) => {
  return routes.filter(route => {
    if (!route.meta?.role) return true
    return route.meta.role === role
  })
}

export const isRouteAccessible = (route, userRoles) => {
  if (!route.meta?.role) return true
  return userRoles.includes(route.meta.role)
}

// 路由常數
export const ROUTE_NAMES = {
  // 公開頁面
  HOME: 'Home',
  RESTAURANT_LIST: 'RestaurantList',
  RESTAURANT_DETAIL: 'RestaurantDetail',
  SEARCH: 'SearchPage',

  // 認證
  LOGIN: 'Login',
  REGISTER: 'Register',
  FORGOT_PASSWORD: 'ForgotPassword',

  // 會員
  MEMBER_DASHBOARD: 'MemberDashboard',
  MEMBER_PROFILE: 'MemberProfile',
  MEMBER_RESERVATIONS: 'MyReservations',
  MEMBER_POINTS: 'MemberPoints',

  // 餐廳管理
  RESTAURANT_DASHBOARD: 'RestaurantDashboard',
  RESTAURANT_RESERVATIONS: 'RestaurantReservationManagement',
  RESTAURANT_TABLES: 'RestaurantTableManagement',
  RESTAURANT_MENU: 'RestaurantMenuManagement',

  // 系統管理
  ADMIN_DASHBOARD: 'AdminDashboard',
  ADMIN_USERS: 'AdminUserManagement',
  ADMIN_RESTAURANTS: 'AdminRestaurantManagement',
  ADMIN_RESERVATIONS: 'AdminReservationManagement',

  // 錯誤頁面
  NOT_FOUND: 'NotFound',
  UNAUTHORIZED: 'Unauthorized',
  SERVER_ERROR: 'ServerError',
  MAINTENANCE: 'MaintenancePage'
}

// 路由元資料常數
export const ROUTE_META = {
  REQUIRES_AUTH: 'requiresAuth',
  ROLE: 'role',
  TITLE: 'title',
  BREADCRUMB: 'breadcrumb',
  HIDE_NAVIGATION: 'hideNavigation',
  HIDE_BREADCRUMB: 'hideBreadcrumb',
  GUEST: 'guest'
}