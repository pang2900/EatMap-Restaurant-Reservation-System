// 共用路由模組 (錯誤頁面、維護頁面等)

// 錯誤頁面
const NotFound = () => import('@/views/shared/error/NotFound.vue')
const Unauthorized = () => import('@/views/shared/error/Unauthorized.vue')
const ServerError = () => import('@/views/shared/error/ServerError.vue')

// 載入頁面
const PageLoading = () => import('@/views/shared/loading/PageLoading.vue')

// 維護頁面
const MaintenancePage = () => import('@/views/shared/maintenance/MaintenancePage.vue')

export const sharedRoutes = [
  // 錯誤頁面
  {
    path: '/error/404',
    name: 'NotFound',
    component: NotFound,
    meta: {
      title: '頁面不存在',
      hideNavigation: true
    }
  },
  {
    path: '/error/unauthorized',
    name: 'Unauthorized',
    component: Unauthorized,
    meta: {
      title: '權限不足',
      hideNavigation: true
    }
  },
  {
    path: '/error/server',
    name: 'ServerError',
    component: ServerError,
    meta: {
      title: '伺服器錯誤',
      hideNavigation: true
    }
  },
  
  // 載入頁面
  {
    path: '/loading',
    name: 'PageLoading',
    component: PageLoading,
    meta: {
      title: '載入中',
      hideNavigation: true
    }
  },
  
  // 維護頁面
  {
    path: '/maintenance',
    name: 'MaintenancePage',
    component: MaintenancePage,
    meta: {
      title: '系統維護中',
      hideNavigation: true
    }
  },
  
  // 404 萬用路由 (必須放在最後)
  {
    path: '/:pathMatch(.*)*',
    redirect: '/error/404'
  }
]