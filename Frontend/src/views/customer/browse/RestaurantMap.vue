<script setup>
import { ref, computed, onMounted } from 'vue'
import { useRouter } from 'vue-router'

import { fetchAllCategories } from '@/api/restaurant';
import { mapRestaurantList } from '@/api/maptiler';

import { Swiper, SwiperSlide } from 'swiper/vue';

// Import Swiper styles
import 'swiper/css';

import 'swiper/css/navigation';
import 'swiper/css/free-mode';

// import required modules
import { FreeMode, Navigation } from 'swiper/modules';
import MaptilerComponent from '@/components/common/map/MaptilerComponent.vue';
import SearchLocationComponent from '@/components/customer/search-filters/SearchLocationComponent.vue';

const modules = [FreeMode, Navigation]

const router = useRouter()

const locationReady = ref(false);
const coords = ref(null);

const searchQuery = ref('')
const selectedCategory = ref('全部')

// 餐廳類別
const categories = ref(['全部'])

// 餐廳數據
const restaurants = ref([])

const mapRef = ref(); // 綁定地圖元件

// 計算屬性：過濾後的餐廳列表
const filteredRestaurants = computed(() => {
  let filtered = restaurants.value

  // 類別篩選
  if (selectedCategory.value !== '全部') {
    filtered = filtered.filter(restaurant =>
      restaurant.categories.includes(selectedCategory.value)
    )
  }

  // 搜尋篩選
  if (searchQuery.value.trim()) {
    const query = searchQuery.value.toLowerCase()
    filtered = filtered.filter(restaurant =>
      restaurant.name.toLowerCase().includes(query) ||
      restaurant.address.toLowerCase().includes(query)
    )
  }

  return filtered
})

onMounted(() => {
  navigator.geolocation.getCurrentPosition(
    async (pos) => {
      try {
        await loadInitialData(pos.coords.longitude, pos.coords.latitude);
        locationReady.value = true; // 確保定位成功後設置為 true
        console.log('地圖頁面應顯示，locationReady:', locationReady.value);
      } catch (err) {
        console.error('載入初始數據失敗，但定位成功', err);
        coords.value = [pos.coords.longitude, pos.coords.latitude];
        locationReady.value = true; // 即使 API 失敗，仍顯示地圖
      }
    },
    (err) => {
      console.warn('定位失敗', err);
      locationReady.value = false;
    },
    { enableHighAccuracy: true }
  );
})

// 方法
const selectCategory = (category) => {
  selectedCategory.value = category
}

// 前往餐廳詳細頁面
const goToRestaurant = (id) => {
  console.log('前往餐廳詳細頁面，ID:', id);
  router.push({ name: 'RestaurantDetailMain', params: { id: id } })
}

const loadInitialData = async (lng, lat) => {
  try {
    const categoriesList = await fetchAllCategories();
    categories.value = categories.value.concat(categoriesList.data);

    const res = await mapRestaurantList(lng, lat);
    restaurants.value = res.data;
    coords.value = [lng, lat];
    locationReady.value = true;
  } catch (err) {
    console.error('loadInitialData 錯誤：', err);
    throw err; // 拋出錯誤讓 onMounted 處理
  }
};

// 滾動到指定餐廳卡片（僅在 restaurant-list-container 內）
const scrollToRestaurant = (restaurantId) => {
  const container = document.querySelector('.restaurant-list-container');
  const card = document.querySelector(`.restaurant-card[data-restaurant-id="${restaurantId}"]`);
  if (container && card) {
    const cardTop = card.offsetTop - container.offsetTop;
    container.scrollTo({ top: cardTop, behavior: 'smooth' });
  } else {
    console.warn(`未找到容器或餐廳卡片：${restaurantId}`);
  }
};
</script>

<template>
  <div class="container-fluid p-0" v-if="locationReady">
    <div class="row g-0">
      <!-- 頂部預留空間 -->
      <div class="top-space"></div>
      <!-- 左側餐廳列表 -->
      <div class="col-12 col-lg-5 col-xl-5 col-xxl-4">
        <div class="left-panel">
          <!-- 搜尋區塊 - 固定在上方 -->
          <div class="search-section rounded shadow p-3 pb-1">
            <!-- 搜尋框 -->
            <div class="mb-2">
              <div class="input-group">
                <span class="input-group-text">
                  <i class="fas fa-search"></i>
                </span>
                <input type="text" class="form-control" placeholder="搜尋餐廳名稱或地址..." v-model="searchQuery" />
              </div>
            </div>

            <!-- 類別篩選 -->
            <div>
              <label class="fw-bold">餐廳類別</label>
              <div class="category-filter d-flex flex-wrap">
                <swiper :navigation="{
                  nextEl: '.custom-next',
                  prevEl: '.custom-prev'
                }" :freeMode="true" :breakpoints="{
                  300: {
                    slidesPerView: 3
                  },
                  400: {
                    slidesPerView: 5
                  }
                }" :slidesPerView="2" :space-between="1" :modules="modules" grabCursor class="mySwiper">
                  <swiper-slide v-for="category in categories" :key="category">
                    <button class="btn btn-sm category-btn" :class="{ active: selectedCategory === category }"
                      @click="selectCategory(category)">
                      {{ category }}
                    </button>
                  </swiper-slide>
                </swiper>
                <button class="custom-prev"><i class="bi bi-chevron-compact-left"></i></button>
                <button class="custom-next"><i class="bi bi-chevron-compact-right"></i></button>
              </div>
            </div>

            <!-- 篩選結果計數 -->
            <div class="text-muted">
              <small>共找到 {{ filteredRestaurants.length }} 間餐廳</small>
            </div>
          </div>

          <!-- 餐廳列表 - 可滾動區域 -->
          <div class="restaurant-list-container">
            <div v-for="restaurant in filteredRestaurants" :key="restaurant.restaurantId"
              class="card restaurant-card mb-2 container-fluid bg-light" :data-restaurant-id="restaurant.restaurantId"
              @click="goToRestaurant(restaurant.restaurantId)"
              @mouseenter="mapRef?.highlightMarker(restaurant.restaurantId)"
              @mouseleave="mapRef?.resetMarker(restaurant.restaurantId)">
              <div class="row">
                <div class="w-100 image-box" :style="{ backgroundImage: `url(${restaurant.imageUrl})` }">
                </div>
                <div class="card-body col-8">
                  <div class="justify-content-between align-items-start mb-2">
                    <h6 class="card-title mb-1">{{ restaurant.name }}</h6>
                    <span class="badge bg-primary me-1 category-badge" v-for="category in restaurant.categories">
                      {{ category }}
                    </span>
                  </div>

                  <div class="restaurant-info">
                    <i class="fas fa-map-marker-alt"></i>
                    {{ restaurant.address }}
                  </div>

                  <div>
                    <div class="rating-stars me-2">
                      <i v-for="n in 5" :key="n" class="fas fa-star"
                        :class="{ 'text-warning': n <= restaurant.sumOfRatings, 'text-muted': n > restaurant.sumOfRatings }"></i>
                      <span class="text-muted ms-1">({{ restaurant.sumOfRatings }})</span>
                    </div>
                    <small class="text-success me-2">
                      <i class="fas fa-phone me-1"></i>{{ restaurant.phone }}
                    </small>
                    <small class="text-muted me-2">{{ restaurant.serviceMode }}</small>
                    <small class="text-muted"><i class="fa-solid fa-person-walking"></i> {{ restaurant.distanceMeters
                      >=
                      1000
                      ? (restaurant.distanceMeters / 1000).toFixed(1) + ' km'
                      : restaurant.distanceMeters + ' m' }}</small>
                  </div>
                </div>
              </div>
            </div>
            <div v-if="filteredRestaurants.length < 1" class="empty-state">
              <div class="text-muted text-center py-4">
                <i class="bi bi-search-x fs-3 mb-2"></i>
                <div class="fs-3">找不到符合條件的餐廳喔 🍽️</div>
                <button class="btn btn-success mt-1" @click="selectCategory('全部')">重整類別</button>
              </div>
            </div>
          </div>
        </div>
      </div>

      <!-- 右側地圖 -->
      <div class="d-none d-lg-block col-lg-7 col-xl-7 col-xxl-8">
        <MaptilerComponent :coords="coords" :RestData="filteredRestaurants" ref="mapRef"
          @select-restaurant="scrollToRestaurant"></MaptilerComponent>
      </div>
    </div>
  </div>
  <SearchLocationComponent v-else @locationSelected="loadInitialData"></SearchLocationComponent>
</template>

<style scoped>
.top-space {
  height: 50px;
  background-color: #f8f9fa;
}

.left-panel {
  height: calc(100vh - 50px);
  display: flex;
  flex-direction: column;
  background-color: #ffffff;
}

.search-section {
  flex-shrink: 0;
  background-color: rgba(12, 46, 100, 0.407);
  border-bottom: 1px solid #dee2e6;
}

.restaurant-list-container {
  flex: 1;
  overflow-y: auto;
  padding: 0.2rem;
  background-color: #08398238;
  font-family: Avenir, Helvetica, Arial, sans-serif;
  -webkit-font-smoothing: antialiased;
  -moz-osx-font-smoothing: grayscale;
  text-align: center;
  color: #2c3e50;
}

.restaurant-list {
  height: 100vh;
  background-color: #ffffff;
}

.restaurant-card {
  transition: transform 0.2s, box-shadow 0.2s;
  cursor: pointer;
}

.restaurant-card:hover {
  transform: translateY(-2px);
  box-shadow: 0 4px 8px rgba(0, 0, 0, 0.1);
}

.category-badge {
  font-size: 0.75rem;
}

.rating-stars {
  color: #ffc107;
}

.category-filter {
  gap: 0.5rem;
  position: relative;
}

.category-btn {
  border: 2px solid #dee2e6;
  background-color: #d6d1bc9a;
  transition: all 0.2s;
  margin-right: 0.5rem;
}

.category-btn.active {
  background-color: #0d6efd;
  color: white;
  border-color: #083982;
}

.restaurant-info {
  font-size: 0.9rem;
  color: #6c757d;
}

.image-box {
  width: 300px;
  height: 200px;
  background-size: cover;
  background-position: center;
  border-radius: 5px;
  position: relative;
}

.empty-state {
  min-height: 200px;
  /* 避免整區塊塌陷 */
  display: flex;
  align-items: center;
  justify-content: center;
  color: #888;
}

/* swiper.js */
.swiper {
  width: 100%;
  /* height: 100%; */
}

.swiper-slide {
  text-align: center;
  font-size: 18px;
  max-width: 100px;

  /* Center slide text vertically */
  display: flex;
  justify-content: center;
  align-items: center;
}

.custom-prev,
.custom-next {
  position: absolute;
  top: 50%;
  transform: translateY(-50%);
  z-index: 10;
  width: 20px;
  height: 100%;
  font-size: 24px;
  background-image: rgba(0, 0, 0, 0.751);
  color: rgb(0, 0, 0);
  border: #6c757d3c solid 1px;
  cursor: pointer;
  display: flex;
  align-items: center;
  justify-content: center;
}

.custom-prev:hover {
  background-image: linear-gradient(to right, rgba(255, 255, 255, 1), rgba(0, 0, 0, 0));
  transition: background-color 0.3s ease;
}

.custom-next:hover {
  background-image: linear-gradient(to left, rgba(255, 255, 255, 1), rgba(0, 0, 0, 0));
  transition: background-color 0.3s ease;
}

.custom-prev {
  left: -15px;
}

.custom-next {
  right: -15px;
}
</style>