// 統一的 Store 索引文件
// 管理所有的狀態模組

// 核心 stores
export { useAuthStore } from './auth.js'
export { useMemberStore } from './member.js'
export { useNotificationStore } from './notification.js'
export { useReservationStore } from './reservation.js'
export { useRestaurantStore } from './restaurant.js'

// 管理員模組
export { useAdminUsersStore } from './modules/admin/users.js'
export { useAdminRestaurantsStore } from './modules/admin/restaurants.js'
export { useAdminSystemStore } from './modules/admin/system.js'

// 餐廳管理者模組
export { useRestaurantMenuStore } from './modules/restaurantAdmin/menu.js'
export { useRestaurantReservationsStore } from './modules/restaurantAdmin/reservations.js'
export { useRestaurantTablesStore } from './modules/restaurantAdmin/tables.js'
export { useRestaurantStaffStore } from './modules/restaurantAdmin/staff.js'
export { useRestaurantAnalyticsStore } from './modules/restaurantAdmin/analytics.js'

// 會員模組
export { useMemberApplicationsStore } from './modules/member/applications.js'

// 訪客模組
export { useCustomerBrowseStore } from './modules/customer/browse.js'
export { useCustomerBookingStore } from './modules/customer/booking.js'

// Store 工廠函數 - 根據用戶角色返回相關的 stores
export const getStoresByRole = (userRoles = []) => {
  const stores = {
    // 所有用戶都可以使用的基礎 stores
    auth: useAuthStore,
    notification: useNotificationStore,
    restaurant: useRestaurantStore,
    
    // 訪客 stores
    customerBrowse: useCustomerBrowseStore,
    customerBooking: useCustomerBookingStore
  }
  
  // 會員相關 stores
  if (userRoles.includes('member') || userRoles.includes('restaurant_admin') || userRoles.includes('admin')) {
    stores.member = useMemberStore
    stores.reservation = useReservationStore
    stores.memberApplications = useMemberApplicationsStore
  }
  
  // 餐廳管理者 stores
  if (userRoles.includes('restaurant_admin') || userRoles.includes('admin')) {
    stores.restaurantMenu = useRestaurantMenuStore
    stores.restaurantReservations = useRestaurantReservationsStore
    stores.restaurantTables = useRestaurantTablesStore
    stores.restaurantStaff = useRestaurantStaffStore
    stores.restaurantAnalytics = useRestaurantAnalyticsStore
  }
  
  // 系統管理員 stores
  if (userRoles.includes('admin')) {
    stores.adminUsers = useAdminUsersStore
    stores.adminRestaurants = useAdminRestaurantsStore
    stores.adminSystem = useAdminSystemStore
  }
  
  return stores
}

// Store 初始化函數
export const initializeStores = (userRoles = []) => {
  const stores = getStoresByRole(userRoles)
  
  // 初始化各個 store 實例
  const storeInstances = {}
  Object.keys(stores).forEach(key => {
    storeInstances[key] = stores[key]()
  })
  
  return storeInstances
}

// Store 清理函數 - 用於登出時清理狀態
export const clearAllStores = () => {
  const allStores = [
    useAuthStore,
    useMemberStore,
    useNotificationStore,
    useReservationStore,
    useRestaurantStore,
    useAdminUsersStore,
    useAdminRestaurantsStore,
    useAdminSystemStore,
    useRestaurantMenuStore,
    useRestaurantReservationsStore,
    useRestaurantTablesStore,
    useRestaurantStaffStore,
    useRestaurantAnalyticsStore,
    useMemberApplicationsStore,
    useCustomerBrowseStore,
    useCustomerBookingStore
  ]
  
  allStores.forEach(storeFactory => {
    const store = storeFactory()
    if (typeof store.resetStore === 'function') {
      store.resetStore()
    } else if (typeof store.$reset === 'function') {
      store.$reset()
    }
  })
}

// Store 狀態持久化配置
export const persistConfig = {
  // 需要持久化的 store 列表
  persistedStores: [
    'auth',
    'customerBrowse', // 保存搜尋歷史和偏好設定
    'memberApplications' // 保存申請表單草稿
  ],
  
  // 持久化選項
  options: {
    storage: localStorage,
    key: 'eatmap-store',
    whitelist: ['user', 'token', 'searchHistory', 'preferences', 'applicationForm']
  }
}

// Store 中間件配置
export const storeMiddleware = {
  // 錯誤處理中間件
  errorHandler: (error, storeName, actionName) => {
    console.error(`Store Error in ${storeName}.${actionName}:`, error)
    
    // 可以在這裡添加錯誤報告邏輯
    // 例如發送到錯誤監控服務
  },
  
  // 載入狀態中間件
  loadingHandler: (isLoading, storeName, actionName) => {
    // 可以在這裡處理全域載入狀態
    // 例如顯示/隱藏全域載入指示器
  },
  
  // 權限檢查中間件
  permissionChecker: (userRoles, requiredRole, storeName, actionName) => {
    // 檢查用戶是否有權限執行特定的 store 動作
    return userRoles.includes(requiredRole) || userRoles.includes('admin')
  }
}

// Store 工具函數
export const storeUtils = {
  // 獲取所有 store 的載入狀態
  getGlobalLoadingState: () => {
    const stores = initializeStores()
    return Object.values(stores).some(store => store.loading === true)
  },
  
  // 獲取所有 store 的錯誤狀態
  getGlobalErrorState: () => {
    const stores = initializeStores()
    const errors = {}
    
    Object.entries(stores).forEach(([key, store]) => {
      if (store.error) {
        errors[key] = store.error
      }
    })
    
    return errors
  },
  
  // 清除所有 store 的錯誤狀態
  clearAllErrors: () => {
    const stores = initializeStores()
    Object.values(stores).forEach(store => {
      if (typeof store.clearError === 'function') {
        store.clearError()
      }
    })
  }
}

export default {
  getStoresByRole,
  initializeStores,
  clearAllStores,
  persistConfig,
  storeMiddleware,
  storeUtils
}