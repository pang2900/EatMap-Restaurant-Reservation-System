<script setup>
import { ref, onMounted, onUnmounted, computed } from 'vue'
import { useRoute, useRouter } from 'vue-router'
import CustomerComments from '@/components/customer/CustomerComments.vue'
import AddComment from '@/components/customer/AddComment.vue'
import ReservationComponent from '@/components/common/reservation/ReservationComponent.vue'
import RestaurantInfoComponent from '@/components/customer/RestaurantInfoComponent.vue'
import FloatingWeatherWidget from '@/components/common/FloatingWeatherWidget.vue'
import { useRestaurantStore } from '@/stores/restaurant'
import commentAPI from '@/api/comment.js'

const imgUrl = ref('/src/assets/restaurants/')

const handleTabClick = (tab) => {
  const el = document.getElementById(tab.paneName)
  if (el) {
    el.scrollIntoView({ behavior: 'smooth', block: 'start' })
  }
}

const scrollTo = (id) => {
  const el = document.getElementById(id)
  if (el) {
    el.scrollIntoView({ behavior: 'smooth', block: 'start' })
  }
}

// 使用 restaurant store
const restaurantStore = useRestaurantStore()
const restaurant = computed(() => restaurantStore.currentRestaurant)
const isLoading = computed(() => restaurantStore.loading)
const errorMsg = computed(() => restaurantStore.error)

const route = useRoute()
const router = useRouter()
const customerComments = ref([])


// 處理來自 ReservationComponent 的事件
const handleProceed = (formData) => {
  if (!restaurant.value) return;

  router.push({
    path: '/reservation',
    query: {
      restaurantId: restaurant.value.restaurantId,
      date: formData.date,
      people: formData.people,
    },
  });
};

// 重新加載餐廳資料
const retryLoadRestaurant = () => {
  const id = Number(route.params.id)
  loadRestaurantData(id)
}

// 返回上一頁
const goBack = () => {
  router.back()
}

// 載入餐廳資料
const loadRestaurantData = async (id) => {
  try {
    // 檢查ID是否有效
    if (!id || isNaN(id)) {
      restaurantStore.handleRestaurantNotFound(id);
      return;
    }

    // 檢查是否已有餐廳詳情
    if (restaurantStore.currentRestaurant &&
      restaurantStore.currentRestaurant.restaurantId === id) {
      console.log('已有餐廳詳情，無需重新獲取');
      return;
    }

    // 調用 API 獲取餐廳詳情
    await restaurantStore.getRestaurantDetails(id);
    console.log('取得餐廳資料:', restaurantStore.currentRestaurant);
  } catch (err) {
    console.error('載入餐廳詳情失敗:', err);
    // 錯誤已經在 store 中處理，這裡不需要額外處理
  }
}

// 載入評論資料
async function loadCustomerComments(id) {
  try {
    // 獲取正常評論（已通過和待審核）
    const normalRes = await commentAPI.getCommentsByRestaurantId(id)
    // 獲取已下架評論（違反規定）
    const rejectedRes = await commentAPI.getRejectedCommentsByRestaurantId(id)
    
    let normalComments = []
    let rejectedComments = []
    
    if (normalRes.status === 200) {
      normalComments = normalRes.data || []
    }
    if (rejectedRes.status === 200) {
      rejectedComments = rejectedRes.data || []
    }
    
    // 合併所有評論
    customerComments.value = [...normalComments, ...rejectedComments]
  } catch (e) {
    console.error('載入評論失敗:', e)
    customerComments.value = []
  }
}

// 處理評論新增事件
const handleCommentAdded = () => {
  // 重新載入評論資料
  const id = Number(route.params.id)
  loadCustomerComments(id)
}

// 路由監聽器
let unwatch = null;

onMounted(() => {
  // 清除之前的餐廳資料
  restaurantStore.clearCurrentRestaurant()

  // 從路由參數獲取餐廳 ID
  const id = Number(route.params.id)

  // 載入餐廳資料
  loadRestaurantData(id)
  loadCustomerComments(id)

  // 監聽路由變化，當用戶在不同餐廳詳情頁面之間導航時重新加載資料
  unwatch = router.afterEach((to, from) => {
    if (to.name === 'RestaurantDetail' && to.params.id !== from.params.id) {
      const newId = Number(to.params.id);
      restaurantStore.clearCurrentRestaurant();
      loadRestaurantData(newId);
      loadCustomerComments(newId)
    }
  });
})

// 組件卸載時移除監聽器
onUnmounted(() => {
  if (unwatch) {
    unwatch();
  }
})
</script>

<template>
  <div class="detail-bg">
    <!-- 加載狀態顯示 -->
    <div v-if="isLoading" class="loading-container">
      <div class="spinner-border text-primary" role="status">
        <span class="visually-hidden">載入中...</span>
      </div>
      <p class="loading-text mt-3">正在載入餐廳資訊...</p>
    </div>

    <!-- 錯誤狀態顯示 -->
    <div v-else-if="errorMsg" class="error-container">
      <div class="alert alert-danger">
        <h4 class="alert-heading">載入失敗</h4>
        <p>{{ errorMsg }}</p>
        <hr>
        <div class="d-flex justify-content-center gap-3">
          <button class="btn btn-primary" @click="retryLoadRestaurant">
            <i class="bi bi-arrow-clockwise me-1"></i> 重新載入
          </button>
          <button class="btn btn-outline-secondary" @click="goBack">
            <i class="bi bi-arrow-left me-1"></i> 返回上一頁
          </button>
        </div>
      </div>
    </div>

    <!-- 餐廳詳情顯示 -->
    <div v-else-if="restaurant && restaurant.restaurantId" class="detail-main">
      <!-- 餐廳大圖與基本資料（頂部） -->
      <RestaurantInfoComponent :restaurant="restaurant" :isLoading="isLoading" :errorMsg="errorMsg">
      </RestaurantInfoComponent>

      <!-- 分頁導航（移到餐廳資訊下方，並美化） -->
      <div class="fixed-bottom">
        <div class="bg-white shadow-sm border-top custom-tabs">
          <ul class="nav nav-tabs justify-content-center align-items-center h-100" id="bottomTabs">
            <li class="nav-item">
              <a class="nav-link active" href="#top" @click.prevent="scrollTo('top')">頂部</a>
            </li>
            <li class="nav-item">
              <a class="nav-link" href="#seat" @click.prevent="scrollTo('seat')">座位</a>
            </li>
            <li class="nav-item">
              <a class="nav-link" href="#menu" @click.prevent="scrollTo('menu')">菜單/菜餚</a>
            </li>
            <li class="nav-item">
              <a class="nav-link" href="#photo" @click.prevent="scrollTo('photo')">照片</a>
            </li>
            <li class="nav-item">
              <a class="nav-link" href="#comment" @click.prevent="scrollTo('comment')">評論</a>
            </li>
            <li class="nav-item">
              <a class="nav-link" href="#coupon" @click.prevent="scrollTo('coupon')">優惠券和地圖</a>
            </li>
            <li class="nav-item">
              <a class="nav-link" href="#nearby" @click.prevent="scrollTo('nearby')">附近推薦</a>
            </li>
          </ul>
        </div>
      </div>

      <!-- 內容區塊 -->
      <div id="seat" style="padding: 32px; text-align: center; color: #888;">
        座位資訊暫無資料
      </div>
      <el-card class="section-card" shadow="never" id="menu">
        <template #header>
          <div class="section-title">菜單</div>
        </template>
        <div class="menu-list">
          <div v-if="restaurant.menuItems && restaurant.menuItems.length > 0">
            <div v-for="item in restaurant.menuItems" :key="item.menuItemId" class="menu-item">
              <img :src="imgUrl + item.imageUrl" class="menu-img"
                @error="$event.target.src = 'src/images/default.jpg'" />
              <div class="menu-info">
                <div class="menu-name">{{ item.name }}</div>
                <div class="menu-price">{{ item.price }}</div>
              </div>
            </div>
          </div>
          <div v-else class="no-data-message">
            此餐廳尚未提供菜單資訊
          </div>
        </div>
      </el-card>
      <div id="photo" style="padding: 32px; text-align: center; color: #888;">照片區塊暫無資料</div>
      <el-card class="section-card" shadow="never" id="comment">
        <template #header>
          <div class="section-title">評論</div>
        </template>
        <AddComment 
          :restaurant-id="restaurant.restaurantId" 
          :restaurant-name="restaurant.name"
          @comment-added="handleCommentAdded"
        />
        <CustomerComments :comments="customerComments || []" />
      </el-card>
      <div id="coupon" style="padding: 32px; text-align: center; color: #888;">優惠券和地圖區塊暫無資料</div>
      <el-card class="section-card" shadow="never" id="nearby">
        <template #header>
          <div class="section-title">附近推薦</div>
        </template>
        <div class="nearby-list">
          <div v-if="restaurant.nearbyRestaurants && restaurant.nearbyRestaurants.length > 0">
            <el-card v-for="near in restaurant.nearbyRestaurants" :key="near.restaurantId" class="nearby-card"
              shadow="hover">
              <img :src="imgUrl + near.imageUrl" class="nearby-img"
                @error="$event.target.src = 'src/images/default.jpg'" />
              <div class="nearby-info">
                <div class="nearby-name">{{ near.name }}</div>
                <el-rate :model-value="near.star" disabled size="small" />
                <div class="nearby-price">均消 {{ near.averageCost }}</div>
              </div>
            </el-card>
          </div>
          <div v-else class="no-data-message">
            附近暫無推薦餐廳
          </div>
        </div>
      </el-card>
    </div>
    <div v-else class="no-restaurant-found">
      <div class="alert alert-warning">
        <h4 class="alert-heading">找不到餐廳</h4>
        <p>無法找到該餐廳資訊，可能是餐廳不存在或已被移除。</p>
        <hr>
        <div class="d-flex justify-content-center">
          <button class="btn btn-outline-secondary" @click="goBack">
            <i class="bi bi-arrow-left me-1"></i> 返回上一頁
          </button>
        </div>
      </div>
    </div>
    <div class="floating-reservation" v-if="restaurant && restaurant.restaurantId">
      <ReservationComponent :restaurantId="restaurant.restaurantId" @proceed="handleProceed" />
    </div>
    
    <!-- 浮動天氣小工具 -->
    <FloatingWeatherWidget />
  </div>
</template>

<style scoped>
.detail-bg {
  min-height: 100vh;
  background: linear-gradient(135deg, #f5f5f5 0%, #e0eafc 100%);
  padding: 0 0 40px 0;
}

.detail-main {
  max-width: 1000px;
  margin: 0 auto;
  background: #fff;
  border-radius: 16px;
  box-shadow: 0 4px 24px rgba(0, 0, 0, 0.08);
  padding-bottom: 32px;
}

.detail-hero-img {
  width: 100%;
  height: 320px;
  object-fit: cover;
  border-radius: 16px 16px 0 0;
}

.detail-header {
  display: flex;
  justify-content: space-between;
  padding: 32px 32px 0 32px;
  gap: 32px;
}

.header-info {
  flex: 2;
}

.header-meta {
  display: flex;
  align-items: center;
  gap: 12px;
  margin: 8px 0 12px 0;
}

.comment-count {
  color: #888;
  font-size: 14px;
}

.tag {
  margin-left: 4px;
}

.header-desc {
  color: #555;
  margin-bottom: 8px;
}

.header-side {
  flex: 1;
  min-width: 220px;
}

.section-card {
  margin: 32px 32px 0 32px;
}

.section-title {
  font-size: 20px;
  font-weight: bold;
}

.menu-list {
  display: flex;
  gap: 24px;
  overflow-x: auto;
  padding: 8px 0;
}

.menu-item {
  min-width: 140px;
  text-align: center;
}

.menu-img {
  width: 120px;
  height: 90px;
  object-fit: cover;
  border-radius: 8px;
  margin-bottom: 8px;
}

.menu-name {
  font-weight: bold;
}

.menu-price {
  color: #888;
  font-size: 14px;
}

.nearby-list {
  display: flex;
  gap: 24px;
  overflow-x: auto;
  padding: 8px 0;
}

.nearby-card {
  min-width: 180px;
  text-align: center;
  border-radius: 12px;
}

.nearby-img {
  width: 160px;
  height: 100px;
  object-fit: cover;
  border-radius: 8px;
  margin-bottom: 8px;
}

.nearby-info {
  margin-top: 4px;
}

.nearby-name {
  font-weight: bold;
  font-size: 16px;
}

.nearby-price {
  color: #888;
  font-size: 14px;
}

.custom-tabs {
  background: #fff;
  border-radius: 12px;
  box-shadow: 0 2px 12px rgba(0, 0, 0, 0.06);
  padding: 0 16px;
}

:deep(.el-tabs__nav) {
  border-radius: 8px 8px 0 0;
  overflow: hidden;
}

:deep(.el-tabs__item) {
  font-size: 18px;
  padding: 16px 32px;
}

:deep(.el-tabs__item.is-active) {
  color: #409eff;
  background: #f5faff;
  border-bottom: 2px solid #409eff;
}

.floating-reservation {
  position: fixed;
  top: 50%;
  right: 40px;
  transform: translateY(-50%);
  z-index: 1000;
  box-shadow: 0 4px 24px rgba(0, 0, 0, 0.12);
  border-radius: 16px;
  background: #fff;
}

@media (max-width: 900px) {
  .floating-reservation {
    position: static;
    transform: none;
    margin: 0 auto;
    box-shadow: none;
    background: transparent;
  }
}

.loading-container,
.error-container,
.no-restaurant-found {
  max-width: 800px;
  margin: 100px auto;
  text-align: center;
  padding: 32px;
}

.loading-container {
  display: flex;
  flex-direction: column;
  align-items: center;
  justify-content: center;
  min-height: 300px;
}

.loading-text {
  font-size: 18px;
  color: #555;
  margin-top: 16px;
}

.spinner-border {
  width: 4rem;
  height: 4rem;
  color: #409eff;
}

.error-container .alert,
.no-restaurant-found .alert {
  max-width: 600px;
  margin: 0 auto;
  box-shadow: 0 4px 12px rgba(0, 0, 0, 0.1);
}

.no-data-message {
  text-align: center;
  padding: 20px;
  color: #888;
  font-style: italic;
}
</style>