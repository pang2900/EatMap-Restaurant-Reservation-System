// 訪客路由模組
import { ROLES } from '@/utils/permissions'

// 訪客頁面組件
const Home = () => import('@/views/Home.vue')
const ChopsticksDemo = () => import('@/views/ChopsticksDemo.vue')
const CursorTest = () => import('@/views/CursorTest.vue')

// 瀏覽功能
const RestaurantList = () => import('@/views/customer/browse/RestaurantList.vue')
const RestaurantGrid = () => import('@/views/customer/browse/RestaurantGrid.vue')
const RestaurantMap = () => import('@/views/customer/browse/RestaurantMap.vue')

// 搜尋功能
const SearchPage = () => import('@/views/customer/search/SearchPage.vue')
const SearchFilters = () => import('@/views/customer/search/SearchFilters.vue')
const SearchResults = () => import('@/views/customer/search/SearchResults.vue')

// 餐廳詳情
const RestaurantDetail = () => import('@/views/customer/restaurant-detail/RestaurantDetail.vue')
const RestaurantInfo = () => import('@/views/customer/restaurant-detail/RestaurantInfo.vue')
const RestaurantMenu = () => import('@/views/customer/restaurant-detail/RestaurantMenu.vue')
const RestaurantReviews = () => import('@/views/customer/restaurant-detail/RestaurantReviews.vue')
const RestaurantPhotos = () => import('@/views/customer/restaurant-detail/RestaurantPhotos.vue')

// 認證引導
const LoginPrompt = () => import('@/views/customer/auth/LoginPrompt.vue')
const RegisterPrompt = () => import('@/views/customer/auth/RegisterPrompt.vue')
const AuthBenefits = () => import('@/views/customer/auth/AuthBenefits.vue')

// 預約相關 (需要引導登入)
const Reservation = () => import('@/views/shared/reservation/Reservation.vue')

export const customerRoutes = [
  // 首頁
  {
    path: '/',
    name: 'Home',
    component: Home,
    meta: {
      title: 'EatMap - 美食地圖'
      // 移除 role 要求，讓所有用戶都能訪問首頁
    }
  },

  // 筷子游標演示頁面
  {
    path: '/chopsticks-demo',
    name: 'ChopsticksDemo',
    component: ChopsticksDemo,
    meta: {
      title: '筷子游標體驗',
      role: ROLES.CUSTOMER,
      breadcrumb: ['筷子游標體驗']
    }
  },

  // 游標測試頁面
  {
    path: '/cursor-test',
    name: 'CursorTest',
    component: CursorTest,
    meta: {
      title: '游標測試',
      role: ROLES.CUSTOMER,
      breadcrumb: ['游標測試']
    }
  },

  // 餐廳瀏覽
  {
    path: '/restaurants',
    name: 'RestaurantList',
    component: RestaurantList,
    meta: {
      title: '餐廳列表',
      role: ROLES.CUSTOMER,
      breadcrumb: ['餐廳瀏覽']
    }
  },
  {
    path: '/restaurants/grid',
    name: 'RestaurantGrid',
    component: RestaurantGrid,
    meta: {
      title: '餐廳網格',
      role: ROLES.CUSTOMER,
      breadcrumb: ['餐廳瀏覽', '網格視圖']
    }
  },
  {
    path: '/restaurants/map',
    name: 'RestaurantMap',
    component: RestaurantMap,
    meta: {
      title: '餐廳地圖',
      role: ROLES.CUSTOMER,
      breadcrumb: ['餐廳瀏覽', '地圖視圖']
    }
  },

  // 搜尋功能
  {
    path: '/search',
    name: 'SearchPage',
    component: SearchPage,
    meta: {
      title: '搜尋餐廳',
      role: ROLES.CUSTOMER,
      breadcrumb: ['搜尋']
    }
  },
  {
    path: '/search/results',
    name: 'SearchResults',
    component: SearchResults,
    meta: {
      title: '搜尋結果',
      role: ROLES.CUSTOMER,
      breadcrumb: ['搜尋', '搜尋結果']
    }
  },

  // 餐廳詳情
  {
    path: '/restaurants/:id',
    name: 'RestaurantDetailMain',
    component: RestaurantDetail,
    props: true,
    meta: {
      title: '餐廳詳情',
      breadcrumb: ['餐廳瀏覽', '餐廳詳情']
    },
    children: [
      {
        path: '',
        name: 'RestaurantDetailDefault',
        redirect: 'info'
      },
      {
        path: 'info',
        name: 'RestaurantInfo',
        component: RestaurantInfo,
        meta: {
          title: '餐廳資訊',
          breadcrumb: ['餐廳瀏覽', '餐廳詳情', '餐廳資訊']
        }
      },
      {
        path: 'menu',
        name: 'RestaurantMenu',
        component: RestaurantMenu,
        meta: {
          title: '菜單',
          breadcrumb: ['餐廳瀏覽', '餐廳詳情', '菜單']
        }
      },
      {
        path: 'reviews',
        name: 'RestaurantReviews',
        component: RestaurantReviews,
        meta: {
          title: '評價',
          breadcrumb: ['餐廳瀏覽', '餐廳詳情', '評價']
        }
      },
      {
        path: 'photos',
        name: 'RestaurantPhotos',
        component: RestaurantPhotos,
        meta: {
          title: '照片',
          breadcrumb: ['餐廳瀏覽', '餐廳詳情', '照片']
        }
      }
    ]
  },

  // 預約 (支援會員和非會員)
  {
    path: '/reservation/:restaurantId',
    name: 'Reservation',
    component: Reservation,
    props: true,
    meta: {
      title: '預約餐廳',
      requiresAuth: false, // 改為不需要登入
      role: ROLES.CUSTOMER, // 改為訪客角色
      breadcrumb: ['預約餐廳']
    }
  },

  // 認證引導頁面
  {
    path: '/auth/benefits',
    name: 'AuthBenefits',
    component: AuthBenefits,
    meta: {
      title: '會員優惠',
      guest: true,
      breadcrumb: ['會員優惠']
    }
  },
  {
    path: '/auth/login-prompt',
    name: 'LoginPrompt',
    component: LoginPrompt,
    meta: {
      title: '登入提示',
      guest: true,
      breadcrumb: ['登入提示']
    }
  },
  {
    path: '/auth/register-prompt',
    name: 'RegisterPrompt',
    component: RegisterPrompt,
    meta: {
      title: '註冊提示',
      guest: true
    }
  }
]

// 舊路由兼容性映射
export const legacyRoutes = [
  // 舊的餐廳路由重定向
  {
    path: '/restaurantsMap',
    redirect: '/restaurants/map'
  },
  {
    path: '/browse/restaurants',
    redirect: '/restaurants'
  },
  {
    path: '/browse/search',
    redirect: '/search'
  },
  {
    path: '/browse/restaurant/:id',
    redirect: to => `/restaurants/${to.params.id}`
  }
]