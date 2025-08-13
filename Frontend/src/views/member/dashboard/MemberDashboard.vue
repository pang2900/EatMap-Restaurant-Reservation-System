<template>
  <div class="member-dashboard-container">
    <!-- 歡迎區域 -->
    <div class="welcome-section">
      <h1 class="dashboard-title">歡迎回來，{{ userInfo.name || '會員' }}！</h1>
      <p class="dashboard-subtitle">今天是個美好的用餐日子</p>

      <!-- 快速操作 -->
      <div class="quick-actions">
        <el-button type="primary" size="large" @click="goToRestaurants" class="action-btn">
          <i class="fas fa-search"></i>
          尋找餐廳
        </el-button>
        <el-button type="success" size="large" @click="goToReservation" class="action-btn">
          <i class="fas fa-plus"></i>
          新增預約
        </el-button>
        <el-button v-if="!isRestaurantOwner" type="warning" size="large" @click="goToRestaurantApplication"
          class="action-btn">
          <i class="fas fa-store"></i>
          申請餐廳管理員
        </el-button>
      </div>
    </div>

    <!-- 統計卡片區域 -->
    <div class="stats-section">
      <div class="stats-grid">
        <!-- 載入中顯示骨架屏 -->
        <template v-if="getLoadingState('stats')">
          <div v-for="n in 3" :key="`skeleton-${n}`" class="stat-card skeleton">
            <div class="stat-icon skeleton-icon"></div>
            <div class="stat-content">
              <div class="skeleton-title"></div>
              <div class="skeleton-value"></div>
            </div>
          </div>
        </template>

        <!-- 正常統計卡片 -->
        <template v-else-if="!sectionErrors.stats">
          <div class="stat-card">
            <div class="stat-icon primary">
              <i class="fas fa-calendar-alt"></i>
            </div>
            <div class="stat-content">
              <div class="stat-title">總預約次數</div>
              <div class="stat-value">{{ formatNumber(stats.totalReservations) }}</div>
            </div>
          </div>

          <div class="stat-card">
            <div class="stat-icon success">
              <i class="fas fa-heart"></i>
            </div>
            <div class="stat-content">
              <div class="stat-title">收藏餐廳</div>
              <div class="stat-value">{{ formatNumber(stats.favoriteRestaurants) }}</div>
            </div>
          </div>

          <div class="stat-card">
            <div class="stat-icon warning">
              <i class="fas fa-star"></i>
            </div>
            <div class="stat-content">
              <div class="stat-title">評價次數</div>
              <div class="stat-value">{{ formatNumber(stats.totalReviews) }}</div>
            </div>
          </div>
        </template>

        <!-- 統計資料錯誤狀態 -->
        <div v-else class="error-card">
          <div class="error-content">
            <i class="fas fa-exclamation-triangle error-icon"></i>
            <h4>統計資料載入失敗</h4>
            <p>{{ sectionErrors.stats.message }}</p>
            <div class="error-actions">
              <el-button type="primary" size="small" :loading="getLoadingState('stats')" @click="retrySection('stats')">
                <i class="fas fa-redo-alt"></i>
                重試
              </el-button>
            </div>
          </div>
        </div>
      </div>
    </div>

    <!-- 主要內容區域 -->
    <div class="content-section">
      <div class="content-grid">
        <!-- 近期預約 -->
        <div class="content-card">
          <div class="card-header">
            <h3 class="card-title">近期預約</h3>
            <el-button v-if="!sectionErrors.reservations && !getLoadingState('reservations')" link
              @click="goToReservations">
              查看全部
            </el-button>
          </div>

          <!-- 載入中骨架屏 -->
          <div v-if="getLoadingState('reservations')" class="loading-skeleton">
            <div v-for="n in 3" :key="`reservation-skeleton-${n}`" class="skeleton-item">
              <div class="skeleton-content">
                <div class="skeleton-title"></div>
                <div class="skeleton-subtitle"></div>
                <div class="skeleton-meta"></div>
              </div>
              <div class="skeleton-status"></div>
            </div>
          </div>

          <!-- 錯誤狀態 -->
          <div v-else-if="sectionErrors.reservations" class="error-content">
            <i class="fas fa-exclamation-triangle error-icon"></i>
            <h4>預約資料載入失敗</h4>
            <p>{{ sectionErrors.reservations.message }}</p>
            <el-button type="primary" size="small" @click="retrySection('reservations')">
              重試
            </el-button>
          </div>

          <!-- 正常內容 -->
          <template v-else>
            <div v-if="recentReservations.length === 0" class="empty-state">
              <i class="fas fa-calendar-times empty-icon"></i>
              <h4>暫無預約記錄</h4>
              <p>開始您的美食之旅吧！</p>
              <el-button type="primary" @click="goToReservation">立即預約</el-button>
            </div>

            <div v-else class="reservation-list">
              <div v-for="reservation in recentReservations" :key="reservation.id" class="list-item"
                @click="viewReservation(reservation.id)">
                <div class="item-info">
                  <h4>{{ reservation.restaurantName }}</h4>
                  <p>{{ formatDate(reservation.dateTime, 'datetime') }}</p>
                  <p>{{ reservation.guests }}人</p>
                </div>
                <div class="item-status">
                  <el-tag :type="getReservationStatusType(reservation.status)">
                    {{ reservation.status }}
                  </el-tag>
                </div>
              </div>
            </div>
          </template>
        </div>

        <!-- 推薦餐廳 -->
        <div class="content-card">
          <div class="card-header">
            <h3 class="card-title">推薦餐廳</h3>
            <div class="header-actions">
              <el-button size="small" @click="refreshRecommendations" :loading="getLoadingState('restaurants')"
                class="refresh-btn">
                <i class="fas fa-sync-alt"></i>
                換一批
              </el-button>
              <el-button v-if="!sectionErrors.restaurants && !getLoadingState('restaurants')" link
                @click="goToRestaurants">
                查看更多
              </el-button>
            </div>
          </div>

          <!-- 載入中骨架屏 -->
          <div v-if="getLoadingState('restaurants')" class="loading-skeleton">
            <div v-for="n in 3" :key="`restaurant-skeleton-${n}`" class="skeleton-item restaurant-skeleton">
              <div class="skeleton-image"></div>
              <div class="skeleton-content">
                <div class="skeleton-title"></div>
                <div class="skeleton-subtitle"></div>
                <div class="skeleton-rating"></div>
              </div>
            </div>
          </div>

          <!-- 錯誤狀態 -->
          <div v-else-if="sectionErrors.restaurants" class="error-content">
            <i class="fas fa-exclamation-triangle error-icon"></i>
            <h4>推薦餐廳載入失敗</h4>
            <p>{{ sectionErrors.restaurants.message }}</p>
            <el-button type="primary" size="small" @click="retrySection('restaurants')">
              重試
            </el-button>
          </div>

          <!-- 正常內容 -->
          <template v-else>
            <div v-if="recommendedRestaurants.length === 0" class="empty-state">
              <i class="fas fa-utensils empty-icon"></i>
              <h4>暫無推薦餐廳</h4>
              <p>探索更多美食選擇</p>
              <el-button type="primary" @click="goToRestaurants">瀏覽餐廳</el-button>
            </div>

            <div v-else class="restaurant-list">
              <div v-for="restaurant in recommendedRestaurants" :key="restaurant.id" class="restaurant-item"
                @click="viewRestaurant(restaurant.id)">
                <div class="restaurant-image">
                  <img :src="getRestaurantImageUrl(restaurant)" :alt="restaurant.name" @error="handleImageError"
                    loading="lazy" />
                </div>
                <div class="restaurant-info">
                  <h4>{{ restaurant.name }}</h4>
                  <p class="restaurant-category">{{ restaurant.categoryName }}</p>
                  <p class="restaurant-address">{{ restaurant.address }}</p>
                  <div class="restaurant-rating">
                    <el-rate :model-value="restaurant.averageRating || 0" disabled show-score text-color="#ff9900"
                      :score-template="`${restaurant.averageRating || 0}`" />
                  </div>
                </div>
              </div>
            </div>
          </template>
        </div>
      </div>
    </div>

    <!-- 通知中心 -->
    <div class="notifications-section">
      <div class="content-card">
        <div class="card-header">
          <h3 class="card-title">最新通知</h3>
          <el-button v-if="!sectionErrors.notifications && !getLoadingState('notifications')" link
            @click="goToNotifications">
            查看全部
          </el-button>
        </div>

        <!-- 載入中骨架屏 -->
        <div v-if="getLoadingState('notifications')" class="loading-skeleton">
          <div v-for="n in 3" :key="`notification-skeleton-${n}`" class="skeleton-item">
            <div class="skeleton-icon"></div>
            <div class="skeleton-content">
              <div class="skeleton-title"></div>
              <div class="skeleton-message"></div>
              <div class="skeleton-time"></div>
            </div>
          </div>
        </div>

        <!-- 錯誤狀態 -->
        <div v-else-if="sectionErrors.notifications" class="error-content">
          <i class="fas fa-exclamation-triangle error-icon"></i>
          <h4>通知載入失敗</h4>
          <p>{{ sectionErrors.notifications.message }}</p>
          <el-button type="primary" size="small" @click="retrySection('notifications')">
            重試
          </el-button>
        </div>

        <!-- 正常內容 -->
        <template v-else>
          <div v-if="notifications.length === 0" class="empty-state">
            <i class="fas fa-bell-slash empty-icon"></i>
            <h4>暫無新通知</h4>
            <p>所有通知都已查看完畢</p>
          </div>

          <div v-else class="notification-list">
            <div v-for="notification in notifications" :key="notification.id" class="notification-item"
              :class="{ unread: !notification.read }" @click="markNotificationAsRead(notification.id)">
              <div class="notification-icon">
                <i :class="getNotificationIcon(notification.type)"></i>
              </div>
              <div class="notification-content">
                <h4>{{ notification.title }}</h4>
                <p>{{ notification.message }}</p>
                <span class="notification-time">{{ formatDate(notification.createdAt, 'relative') }}</span>
              </div>
              <div v-if="!notification.read" class="unread-indicator"></div>
            </div>
          </div>
        </template>
      </div>
    </div>
  </div>
</template>

<script>
import { ref, reactive, onMounted, computed } from 'vue'
import { useRouter } from 'vue-router'
import { useAuthStore } from '@/stores/auth'
import { fetchRestaurants } from '@/api/restaurant'
import reservationApi from '@/api/reservation'
import notificationApi from '@/api/notification'

export default {
  name: 'MemberDashboard',
  setup() {
    const router = useRouter()
    const authStore = useAuthStore()

    // 響應式資料
    const loadingStates = ref({
      stats: false,
      reservations: false,
      restaurants: false,
      notifications: false
    })

    const sectionErrors = ref({
      stats: null,
      reservations: null,
      restaurants: null,
      notifications: null
    })

    const userInfo = computed(() => ({
      name: authStore.user?.nickname || authStore.user?.name || '會員'
    }))

    // 檢查是否為餐廳管理員
    const isRestaurantOwner = computed(() => {
      return authStore.user?.roles?.includes('RestaurantAdmin') || false
    })

    const stats = reactive({
      totalReservations: 0,
      favoriteRestaurants: 0,
      totalReviews: 0
    })

    const recentReservations = ref([])
    const recommendedRestaurants = ref([])
    const notifications = ref([])

    // 工具方法
    const getLoadingState = (section) => loadingStates.value[section]

    const setLoadingState = (section, loading) => {
      loadingStates.value[section] = loading
    }

    const formatNumber = (num) => {
      return num?.toLocaleString() || '0'
    }

    const formatDate = (date, format = 'datetime') => {
      if (!date) return ''

      // 處理各種日期格式
      let d
      if (date instanceof Date) {
        d = date
      } else if (typeof date === 'string') {
        // 處理 ISO 字串或其他格式
        d = new Date(date)
      } else {
        d = new Date(date)
      }

      // 檢查日期是否有效
      if (isNaN(d.getTime())) {
        return '無效日期'
      }

      if (format === 'datetime') {
        return d.toLocaleString('zh-TW', {
          year: 'numeric',
          month: '2-digit',
          day: '2-digit',
          hour: '2-digit',
          minute: '2-digit'
        })
      } else if (format === 'relative') {
        // 使用與通知中心相同的邏輯
        const now = new Date()
        const diffInHours = (now - d) / (1000 * 60 * 60)

        if (diffInHours < 1) {
          return '剛剛'
        } else if (diffInHours < 24) {
          return `${Math.floor(diffInHours)} 小時前`
        } else if (diffInHours < 48) {
          return '昨天'
        } else {
          return d.toLocaleDateString('zh-TW')
        }
      }

      return d.toLocaleDateString('zh-TW', {
        year: 'numeric',
        month: '2-digit',
        day: '2-digit'
      })
    }

    // 載入統計資料
    const loadStats = async () => {
      setLoadingState('stats', true)
      sectionErrors.value.stats = null

      try {
        // 模擬 API 調用
        await new Promise(resolve => setTimeout(resolve, 800))

        stats.totalReservations = 15
        stats.favoriteRestaurants = 8
        stats.totalReviews = 12
      } catch (error) {
        sectionErrors.value.stats = error
      } finally {
        setLoadingState('stats', false)
      }
    }

    // 載入近期預約
    const loadRecentReservations = async () => {
      setLoadingState('reservations', true)
      sectionErrors.value.reservations = null

      try {
        // 調用真實 API 獲取預約列表
        const response = await reservationApi.getMyReservations({
          page: 1,
          pageSize: 5,
          sortBy: 'reservationDate',
          sortOrder: 'desc'
        })

        // 檢查 API 回應格式
        let reservations = []
        if (response.data?.success && response.data?.data) {
          if (Array.isArray(response.data.data)) {
            reservations = response.data.data
          } else if (response.data.data.reservations && Array.isArray(response.data.data.reservations)) {
            reservations = response.data.data.reservations
          } else if (response.data.data.items && Array.isArray(response.data.data.items)) {
            reservations = response.data.data.items
          }
        } else if (response.data && Array.isArray(response.data)) {
          reservations = response.data
        }

        // 只取最近的 3 筆預約
        recentReservations.value = reservations.slice(0, 3).map(reservation => {
          // 處理日期時間格式
          let dateTime = reservation.dateTime
          if (reservation.reservationDate && reservation.reservationTime) {
            dateTime = `${reservation.reservationDate}T${reservation.reservationTime}:00`
          } else if (reservation.reserveDate && reservation.reserveTime) {
            dateTime = `${reservation.reserveDate}T${reservation.reserveTime}:00`
          }

          return {
            id: reservation.id || reservation.reservationId,
            restaurantName: reservation.restaurantName || '未知餐廳',
            dateTime: dateTime || new Date().toISOString(),
            guests: reservation.partySize || reservation.guests || 1,
            status: getReservationStatusText(reservation.status || reservation.reservationStatus)
          }
        })

      } catch (error) {
        console.error('載入近期預約失敗:', error)
        sectionErrors.value.reservations = error
        recentReservations.value = []
      } finally {
        setLoadingState('reservations', false)
      }
    }

    // 載入推薦餐廳
    const loadRecommendedRestaurants = async () => {
      setLoadingState('restaurants', true)
      sectionErrors.value.restaurants = null

      try {
        // 調用真實 API 獲取餐廳列表
        const response = await fetchRestaurants({ page: 1, limit: 20 })

        // 檢查 API 回應格式
        let restaurants = []
        if (response.data?.success && response.data?.data && Array.isArray(response.data.data)) {
          restaurants = response.data.data
        } else if (response.data && Array.isArray(response.data)) {
          restaurants = response.data
        } else {
          throw new Error('API 回應格式不正確')
        }

        // 隨機選擇 3 家餐廳
        if (restaurants.length > 0) {
          const shuffled = [...restaurants].sort(() => 0.5 - Math.random())
          recommendedRestaurants.value = shuffled.slice(0, 3)
        } else {
          recommendedRestaurants.value = []
        }

      } catch (error) {
        console.error('載入推薦餐廳失敗:', error)
        sectionErrors.value.restaurants = error
        recommendedRestaurants.value = []
      } finally {
        setLoadingState('restaurants', false)
      }
    }

    // 載入通知
    const loadNotifications = async () => {
      setLoadingState('notifications', true)
      sectionErrors.value.notifications = null

      try {
        // 調用真實 API 獲取通知列表
        const response = await notificationApi.getNotifications()

        // 檢查 API 回應格式
        let notificationList = []
        if (response.data?.success && response.data?.data && Array.isArray(response.data.data)) {
          notificationList = response.data.data
        } else if (response.data && Array.isArray(response.data)) {
          notificationList = response.data
        }

        // 只取最新的 5 筆通知，並按時間排序
        notifications.value = notificationList
          .sort((a, b) => new Date(b.createdAt || b.createTime) - new Date(a.createdAt || a.createTime))
          .slice(0, 5)
          .map(notification => ({
            id: notification.id || notification.notificationId,
            type: getNotificationType(notification.type || notification.notificationType),
            title: notification.title || notification.subject || '系統通知',
            message: notification.message || notification.content || notification.body,
            read: notification.isRead || notification.read || false,
            createdAt: notification.createdAt || notification.createTime || new Date().toISOString()
          }))

      } catch (error) {
        console.error('載入通知失敗:', error)
        sectionErrors.value.notifications = error
        notifications.value = []
      } finally {
        setLoadingState('notifications', false)
      }
    }

    // 重新整理推薦餐廳
    const refreshRecommendations = async () => {
      await loadRecommendedRestaurants()
    }

    // 重試特定區塊的資料載入
    const retrySection = async (section) => {
      const loaders = {
        stats: loadStats,
        reservations: loadRecentReservations,
        restaurants: loadRecommendedRestaurants,
        notifications: loadNotifications
      }

      const loader = loaders[section]
      if (loader) {
        await loader()
      }
    }

    // 獲取餐廳圖片 URL
    const getRestaurantImageUrl = (restaurant) => {
      // 如果有主圖片 URL，使用主圖片
      if (restaurant.mainImageUrl && restaurant.mainImageUrl.trim()) {
        return restaurant.mainImageUrl
      }

      // 如果有其他圖片，使用第一張
      if (restaurant.imageUrl && restaurant.imageUrl.trim()) {
        return restaurant.imageUrl
      }

      // 使用 SVG 預設圖片，避免載入外部檔案失敗
      return 'data:image/svg+xml;base64,PHN2ZyB3aWR0aD0iODAiIGhlaWdodD0iODAiIHZpZXdCb3g9IjAgMCA4MCA4MCIgZmlsbD0ibm9uZSIgeG1sbnM9Imh0dHA6Ly93d3cudzMub3JnLzIwMDAvc3ZnIj4KPHJlY3Qgd2lkdGg9IjgwIiBoZWlnaHQ9IjgwIiBmaWxsPSIjRjVGN0ZBIi8+CjxwYXRoIGQ9Ik00MCAyNUM0My4zMTM3IDI1IDQ2IDI3LjY4NjMgNDYgMzFDNDYgMzQuMzEzNyA0My4zMTM3IDM3IDQwIDM3QzM2LjY4NjMgMzcgMzQgMzQuMzEzNyAzNCAzMUMzNCAyNy42ODYzIDM2LjY4NjMgMjUgNDAgMjVaIiBmaWxsPSIjQzBDNEM4Ii8+CjxwYXRoIGQ9Ik0yNSA1NUwyNS4wMDAxIDQ1TDM1IDM1TDQ1IDQ1TDU1IDM1TDU1IDU1SDI1WiIgZmlsbD0iI0MwQzRDOCIvPgo8L3N2Zz4K'
    }

    // 處理圖片載入錯誤
    const handleImageError = (event) => {
      // 防止無限循環，只設置一次預設圖片
      if (!event.target.dataset.errorHandled) {
        event.target.dataset.errorHandled = 'true'
        // 使用內嵌 SVG 作為預設圖片，確保不會再次載入失敗
        event.target.src = 'data:image/svg+xml;base64,PHN2ZyB3aWR0aD0iODAiIGhlaWdodD0iODAiIHZpZXdCb3g9IjAgMCA4MCA4MCIgZmlsbD0ibm9uZSIgeG1sbnM9Imh0dHA6Ly93d3cudzMub3JnLzIwMDAvc3ZnIj4KPHJlY3Qgd2lkdGg9IjgwIiBoZWlnaHQ9IjgwIiBmaWxsPSIjRjVGN0ZBIi8+CjxwYXRoIGQ9Ik00MCAyNUM0My4zMTM3IDI1IDQ2IDI3LjY4NjMgNDYgMzFDNDYgMzQuMzEzNyA0My4zMTM3IDM3IDQwIDM3QzM2LjY4NjMgMzcgMzQgMzQuMzEzNyAzNCAzMUMzNCAyNy42ODYzIDM2LjY4NjMgMjUgNDAgMjVaIiBmaWxsPSIjQzBDNEM4Ii8+CjxwYXRoIGQ9Ik0yNSA1NUwyNS4wMDAxIDQ1TDM1IDM1TDQ1IDQ1TDU1IDM1TDU1IDU1SDI1WiIgZmlsbD0iI0MwQzRDOCIvPgo8L3N2Zz4K'
        event.target.onerror = null
      }
    }

    // 標記通知為已讀
    const markNotificationAsRead = async (notificationId) => {
      const notification = notifications.value.find(n => n.id === notificationId)
      if (notification && !notification.read) {
        try {
          // 調用 API 標記為已讀
          await notificationApi.markNotificationAsRead(notificationId)
          // 更新本地狀態
          notification.read = true
        } catch (error) {
          console.error('標記通知為已讀失敗:', error)
          // 即使 API 失敗，也更新本地狀態以提供更好的用戶體驗
          notification.read = true
        }
      }
    }

    // 導航方法
    const goToReservation = () => {
      router.push('/restaurants')
    }

    const goToRestaurants = () => {
      router.push('/restaurants')
    }

    const goToReservations = () => {
      router.push({ name: 'MyReservations' })
    }

    const goToNotifications = () => {
      router.push({ name: 'MemberNotificationCenter' })
    }

    const viewReservation = (id) => {
      router.push({ name: 'MemberReservationDetail', params: { id } })
    }

    const viewRestaurant = (id) => {
      router.push({ name: 'RestaurantDetail', params: { id } })
    }

    const goToRestaurantApplication = () => {
      router.push({ name: 'MemberApplicationForm' })
    }

    // 工具方法
    const getReservationStatusType = (status) => {
      const types = {
        '已確認': 'success',
        '待確認': 'warning',
        '已取消': 'danger',
        'Confirmed': 'success',
        'Pending': 'warning',
        'Cancelled': 'danger',
        'Completed': 'success'
      }
      return types[status] || 'info'
    }

    const getReservationStatusText = (status) => {
      const statusMap = {
        'Confirmed': '已確認',
        'Pending': '待確認',
        'Cancelled': '已取消',
        'Completed': '已完成',
        'NoShow': '未到場'
      }
      return statusMap[status] || status || '未知狀態'
    }

    const getNotificationType = (type) => {
      const typeMap = {
        'Reservation': 'reservation',
        'System': 'system',
        'Point': 'points',
        'Promotion': 'promotion'
      }
      return typeMap[type] || 'system'
    }

    const getNotificationIcon = (type) => {
      const icons = {
        reservation: 'fas fa-calendar-check',
        points: 'fas fa-coins',
        system: 'fas fa-info-circle',
        promotion: 'fas fa-gift'
      }
      return icons[type] || 'fas fa-bell'
    }

    // 載入所有儀表板資料
    const loadDashboardData = async () => {
      await Promise.allSettled([
        loadStats(),
        loadRecentReservations(),
        loadRecommendedRestaurants(),
        loadNotifications()
      ])
    }

    onMounted(() => {
      loadDashboardData()
    })

    return {
      userInfo,
      isRestaurantOwner,
      stats,
      recentReservations,
      recommendedRestaurants,
      notifications,
      sectionErrors,
      getLoadingState,
      formatNumber,
      formatDate,
      retrySection,
      refreshRecommendations,
      goToReservation,
      goToRestaurants,
      goToReservations,
      goToNotifications,
      goToRestaurantApplication,
      viewReservation,
      viewRestaurant,
      getReservationStatusType,
      getReservationStatusText,
      getNotificationType,
      getNotificationIcon,
      getRestaurantImageUrl,
      handleImageError,
      markNotificationAsRead
    }
  }
}
</script>

<style scoped>
.member-dashboard-container {
  max-width: 1200px;
  margin: 0 auto;
  padding: 32px 24px;
  display: flex;
  flex-direction: column;
  gap: 32px;
}

/* 歡迎區域 */
.welcome-section {
  text-align: center;
  padding: 40px 20px;
  background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
  border-radius: 20px;
  color: white;
  margin-bottom: 8px;
}

.dashboard-title {
  margin: 0 0 12px 0;
  font-size: 32px;
  font-weight: 700;
  line-height: 1.2;
}

.dashboard-subtitle {
  margin: 0 0 32px 0;
  font-size: 18px;
  opacity: 0.9;
}

.quick-actions {
  display: flex;
  gap: 16px;
  justify-content: center;
  flex-wrap: wrap;
}

.action-btn {
  min-width: 140px;
  height: 48px;
  font-size: 16px;
  font-weight: 600;
  border-radius: 24px;
  box-shadow: 0 4px 12px rgba(0, 0, 0, 0.15);
  transition: all 0.3s ease;
}

.action-btn:hover {
  transform: translateY(-2px);
  box-shadow: 0 6px 20px rgba(0, 0, 0, 0.2);
}

/* 統計區域 */
.stats-section {
  margin-bottom: 8px;
}

.stats-grid {
  display: grid;
  grid-template-columns: repeat(auto-fit, minmax(280px, 1fr));
  gap: 24px;
}

.stat-card {
  background: white;
  border-radius: 16px;
  padding: 24px;
  display: flex;
  align-items: center;
  gap: 20px;
  box-shadow: 0 4px 12px rgba(0, 0, 0, 0.08);
  transition: all 0.3s ease;
}

.stat-card:hover {
  transform: translateY(-4px);
  box-shadow: 0 8px 25px rgba(0, 0, 0, 0.12);
}

.stat-icon {
  width: 64px;
  height: 64px;
  border-radius: 16px;
  display: flex;
  align-items: center;
  justify-content: center;
  font-size: 24px;
  color: white;
  flex-shrink: 0;
}

.stat-icon.primary {
  background: linear-gradient(135deg, #409eff, #66b1ff);
}

.stat-icon.success {
  background: linear-gradient(135deg, #67c23a, #85ce61);
}

.stat-icon.warning {
  background: linear-gradient(135deg, #e6a23c, #ebb563);
}

.stat-content {
  flex: 1;
}

.stat-title {
  font-size: 14px;
  color: #909399;
  margin-bottom: 8px;
  font-weight: 500;
}

.stat-value {
  font-size: 28px;
  font-weight: 700;
  color: #303133;
  line-height: 1;
}

/* 內容區域 */
.content-section {
  margin-bottom: 8px;
}

.content-grid {
  display: grid;
  grid-template-columns: repeat(auto-fit, minmax(400px, 1fr));
  gap: 24px;
}

.content-card {
  background: white;
  border-radius: 16px;
  padding: 24px;
  box-shadow: 0 4px 12px rgba(0, 0, 0, 0.08);
}

.card-header {
  display: flex;
  justify-content: space-between;
  align-items: center;
  margin-bottom: 20px;
  padding-bottom: 16px;
  border-bottom: 1px solid #f0f0f0;
}

.card-title {
  margin: 0;
  font-size: 20px;
  font-weight: 600;
  color: #303133;
}

.header-actions {
  display: flex;
  gap: 12px;
  align-items: center;
}

.refresh-btn {
  border-radius: 20px;
}

/* 列表樣式 */
.list-item,
.restaurant-item,
.notification-item {
  display: flex;
  align-items: center;
  padding: 16px;
  border-radius: 12px;
  margin-bottom: 12px;
  cursor: pointer;
  transition: all 0.2s ease;
  border: 1px solid transparent;
}

.list-item:hover,
.restaurant-item:hover,
.notification-item:hover {
  background-color: #f8f9fa;
  border-color: #e4e7ed;
  transform: translateX(4px);
}

.list-item:last-child,
.restaurant-item:last-child,
.notification-item:last-child {
  margin-bottom: 0;
}

.item-info,
.restaurant-info,
.notification-content {
  flex: 1;
  min-width: 0;
}

.item-info h4,
.restaurant-info h4,
.notification-content h4 {
  margin: 0 0 6px 0;
  font-size: 16px;
  font-weight: 600;
  color: #303133;
  overflow: hidden;
  text-overflow: ellipsis;
  white-space: nowrap;
}

.item-info p,
.restaurant-info p,
.notification-content p {
  margin: 0 0 4px 0;
  color: #606266;
  font-size: 14px;
}

.item-status {
  flex-shrink: 0;
  margin-left: 16px;
}

/* 餐廳圖片 */
.restaurant-image {
  width: 80px;
  height: 80px;
  border-radius: 12px;
  overflow: hidden;
  margin-right: 16px;
  flex-shrink: 0;
  background-color: #f5f7fa;
  position: relative;
}

.restaurant-image img {
  width: 100%;
  height: 100%;
  object-fit: cover;
  transition: all 0.3s ease;
  opacity: 0;
  animation: fadeIn 0.3s ease forwards;
}

.restaurant-image img[data-error-handled="true"] {
  opacity: 1;
  animation: none;
}

.restaurant-item:hover .restaurant-image img {
  transform: scale(1.05);
}

@keyframes fadeIn {
  from {
    opacity: 0;
  }

  to {
    opacity: 1;
  }
}

.restaurant-category {
  color: #409eff !important;
  font-weight: 500;
}

.restaurant-address {
  font-size: 13px !important;
  color: #909399 !important;
}

.restaurant-rating {
  margin-top: 8px;
}

/* 通知樣式 */
.notifications-section {
  margin-bottom: 0;
}

.notification-icon {
  width: 44px;
  height: 44px;
  border-radius: 50%;
  background: #f5f7fa;
  display: flex;
  align-items: center;
  justify-content: center;
  margin-right: 16px;
  color: #606266;
  flex-shrink: 0;
  font-size: 18px;
}

.notification-item.unread {
  background-color: #f0f9ff;
  border-color: #bfdbfe;
}

.notification-item.unread .notification-icon {
  background: #3b82f6;
  color: #fff;
}

.notification-time {
  font-size: 12px;
  color: #909399;
  margin-top: 4px;
  display: block;
}

.unread-indicator {
  width: 8px;
  height: 8px;
  background: #409eff;
  border-radius: 50%;
  flex-shrink: 0;
  margin-left: 8px;
}

/* 空狀態 */
.empty-state {
  text-align: center;
  padding: 40px 20px;
  color: #909399;
}

.empty-icon {
  font-size: 48px;
  margin-bottom: 16px;
  opacity: 0.5;
}

.empty-state h4 {
  margin: 0 0 8px 0;
  font-size: 18px;
  color: #606266;
}

.empty-state p {
  margin: 0 0 20px 0;
  font-size: 14px;
}

/* 錯誤狀態 */
.error-card,
.error-content {
  text-align: center;
  padding: 40px 20px;
  color: #f56c6c;
}

.error-icon {
  font-size: 48px;
  margin-bottom: 16px;
  opacity: 0.8;
}

.error-content h4 {
  margin: 0 0 8px 0;
  font-size: 18px;
  color: #f56c6c;
}

.error-content p {
  margin: 0 0 20px 0;
  font-size: 14px;
  color: #909399;
}

.error-actions {
  display: flex;
  gap: 12px;
  justify-content: center;
}

/* 骨架屏 */
.skeleton {
  animation: pulse 1.5s ease-in-out infinite;
}

.skeleton-icon,
.skeleton-image {
  background: linear-gradient(90deg, #f0f0f0 25%, #e0e0e0 50%, #f0f0f0 75%);
  background-size: 200% 100%;
  animation: shimmer 1.5s infinite;
}

.skeleton-title,
.skeleton-value,
.skeleton-subtitle,
.skeleton-meta,
.skeleton-status,
.skeleton-message,
.skeleton-time,
.skeleton-rating {
  height: 16px;
  background: linear-gradient(90deg, #f0f0f0 25%, #e0e0e0 50%, #f0f0f0 75%);
  background-size: 200% 100%;
  border-radius: 4px;
  margin-bottom: 8px;
  animation: shimmer 1.5s infinite;
}

.skeleton-value {
  height: 24px;
  width: 80%;
}

.skeleton-title {
  width: 60%;
}

.skeleton-subtitle {
  width: 70%;
}

.skeleton-meta {
  width: 50%;
}

.skeleton-status {
  width: 60px;
  height: 24px;
}

.skeleton-image {
  width: 80px;
  height: 80px;
  border-radius: 12px;
  margin-right: 16px;
}

.skeleton-item {
  display: flex;
  align-items: center;
  padding: 16px;
  margin-bottom: 12px;
}

.skeleton-content {
  flex: 1;
}

.restaurant-skeleton .skeleton-image {
  flex-shrink: 0;
}

@keyframes pulse {

  0%,
  100% {
    opacity: 1;
  }

  50% {
    opacity: 0.5;
  }
}

@keyframes shimmer {
  0% {
    background-position: -200% 0;
  }

  100% {
    background-position: 200% 0;
  }
}

/* 響應式設計 */
@media (max-width: 1200px) {
  .member-dashboard-container {
    padding: 24px 20px;
    gap: 24px;
  }
}

@media (max-width: 768px) {
  .member-dashboard-container {
    padding: 20px 16px;
    gap: 20px;
  }

  .dashboard-title {
    font-size: 24px;
  }

  .dashboard-subtitle {
    font-size: 16px;
  }

  .stats-grid {
    grid-template-columns: 1fr;
    gap: 16px;
  }

  .content-grid {
    grid-template-columns: 1fr;
    gap: 16px;
  }

  .stat-card {
    padding: 20px;
  }

  .stat-icon {
    width: 56px;
    height: 56px;
    font-size: 20px;
  }

  .stat-value {
    font-size: 24px;
  }

  .content-card {
    padding: 20px;
  }

  .restaurant-image {
    width: 60px;
    height: 60px;
  }

  .action-btn {
    min-width: 120px;
    height: 44px;
    font-size: 14px;
  }
}

@media (max-width: 480px) {
  .member-dashboard-container {
    padding: 16px 12px;
    gap: 16px;
  }

  .welcome-section {
    padding: 32px 16px;
  }

  .dashboard-title {
    font-size: 20px;
  }

  .dashboard-subtitle {
    font-size: 14px;
  }

  .quick-actions {
    flex-direction: column;
    align-items: center;
  }

  .action-btn {
    width: 100%;
    max-width: 200px;
  }

  .stat-card {
    padding: 16px;
    gap: 16px;
  }

  .stat-icon {
    width: 48px;
    height: 48px;
    font-size: 18px;
  }

  .stat-value {
    font-size: 20px;
  }

  .content-card {
    padding: 16px;
  }

  .card-header {
    flex-direction: column;
    align-items: flex-start;
    gap: 12px;
  }

  .header-actions {
    width: 100%;
    justify-content: space-between;
  }

  .restaurant-image {
    width: 50px;
    height: 50px;
    margin-right: 12px;
  }

  .notification-icon {
    width: 36px;
    height: 36px;
    margin-right: 12px;
    font-size: 16px;
  }
}
</style>