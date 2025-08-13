<template>
    <div class="home-container">
        <div class="popular-div container-sm container-fluid py-4 mb-5">
            <!-- Header -->
            <div class="text-center mb-4 header">
                <h1 class="fw-bold">EatMap 美食地圖</h1>
                <p class="fs-5 mt-3">從超過 50,000 家精選餐廳中，探索您不知道的熱門美食</p>
            </div>

            <!-- Loading State -->
            <div v-if="loading" class="text-center text-white">
                <div class="spinner-border" role="status">
                    <span class="visually-hidden">載入中...</span>
                </div>
                <p class="mt-2">正在載入餐廳資料...</p>
            </div>

            <!-- Error State -->
            <div v-if="error" class="alert alert-danger text-center">
                <h5>載入失敗</h5>
                <p>{{ error }}</p>
                <button class="btn btn-outline-danger" @click="retryLoad">重新載入</button>
            </div>

            <!-- Restaurant Cards -->
            <div v-if="!loading && !error">
                <div class="d-flex justify-content-between align-items-center mb-3">
                    <h3 class="popular-title">熱門餐廳</h3>
                    <small class="text-light">共 {{ filteredRestaurants.length }} 間餐廳</small>
                </div>

                <!-- Search Info -->
                <div v-if="search" class="mb-3">
                    <div class="d-flex flex-wrap gap-2">
                        <span class="badge bg-info">
                            搜尋: {{ search }}
                            <button class="btn-close btn-close-white ms-1" @click="search = ''"
                                style="font-size: 0.7em;"></button>
                        </span>
                    </div>
                </div>

                <!-- No Results -->
                <div v-if="filteredRestaurants.length === 0" class="text-center text-white py-5">
                    <h4>找不到符合條件的餐廳</h4>
                    <p>請嘗試調整搜尋條件</p>
                    <button class="btn btn-outline-light" @click="search = ''">清除搜尋</button>
                </div>

                <!-- Swiper Container - 修復響應式和卡片問題 -->
                <div v-else class="swiper-wrapper-container">
                    <swiper :rewind="true" :navigation="true" :grid="{ rows: 1 }" :spaceBetween="20" :breakpoints="{
                        0: {
                            slidesPerView: 1,
                            spaceBetween: 15
                        },
                        576: {
                            slidesPerView: 1.2,
                            spaceBetween: 15
                        },
                        768: {
                            slidesPerView: 2,
                            spaceBetween: 20
                        },
                        992: {
                            slidesPerView: 2.5,
                            spaceBetween: 25
                        },
                        1200: {
                            slidesPerView: 3,
                            spaceBetween: 30
                        }
                    }" :pagination="{ clickable: true }" :autoplay="{ delay: 5000, disableOnInteraction: false }"
                        :modules="modules" class="mySwiper" :centeredSlides="false" :loop="false" :allowTouchMove="true"
                        :freeMode="true">
                        <swiper-slide v-for="r in filteredRestaurants" :key="r.restaurantId">
                            <div class="card h-100 shadow restaurant_card border border-3 p-2 rounded-3"
                                @click="goToRestaurant(r.restaurantId)" style="cursor: pointer;">
                                <img :src="r.imageUrl" class="card-img-top rounded-3 border border-2"
                                    :alt="r.name + ' 餐廳圖片'" @error="handleImageError" />
                                <div class="card-body d-flex flex-column">
                                    <h5 class="card-title bold">{{ r.name }}</h5>
                                    <p class="card-text text-truncate">{{ r.address }}</p>
                                    <!-- 類別換行顯示 -->
                                    <div class="categories-container mb-2">
                                        <small class="text-muted categories-text">{{ (r.categories || []).join(', ')
                                        }}</small>
                                    </div>
                                    <div class="mt-auto">
                                        <div class="mb-2 text-muted">
                                            {{ r.sumOfRatings }} ⭐
                                        </div>
                                        <div class="badge rounded-pill bg-warning">
                                            {{ r.serviceMode }}
                                        </div>
                                    </div>
                                </div>
                            </div>
                        </swiper-slide>
                    </swiper>
                </div>
            </div>
        </div>
    </div>
</template>

<script setup>
import { ref, computed, onMounted, watch } from 'vue'
import { useRouter } from 'vue-router'

// Swiper 相關引入
import { Swiper, SwiperSlide } from 'swiper/vue';
import 'swiper/css';
import 'swiper/css/grid';
import 'swiper/css/pagination';
import 'swiper/css/navigation';
import 'swiper/css/autoplay';
import { Grid, Pagination, Navigation, Autoplay } from 'swiper/modules';

// 預設圖片
import defaultImage from '@/images/default.jpg';

// 環境變數
const API_URL = import.meta.env.VITE_API_BASEURL

// 響應式資料
const restaurantsList = ref([])
const search = ref('')
const loading = ref(false)
const error = ref(null)

// Router
const router = useRouter()

// Swiper modules
const modules = [Grid, Pagination, Navigation, Autoplay]

// 隨機搜尋關鍵字庫
const randomKeywords = ref([
    '火鍋', '燒烤', '日式', '韓式', '中式', '義式', '美式', '泰式',
    '咖啡', '甜點', '早午餐', '夜市', '素食', '海鮮', '牛排', '拉麵',
    '壽司', '韓國烤肉', '義大利麵', '比薩', '漢堡', '炸雞', '小籠包',
    '麻辣鍋', '涮涮鍋', '燒肉', '居酒屋', '茶餐廳', '港式飲茶'
])

// 計算屬性 - 篩選後的餐廳
const filteredRestaurants = computed(() => {
    let list = restaurantsList.value

    // 搜尋篩選
    if (search.value) {
        const searchTerm = search.value.toLowerCase()
        list = list.filter(r =>
            r.name.toLowerCase().includes(searchTerm) ||
            r.address.toLowerCase().includes(searchTerm) ||
            (r.categories && r.categories.some(cat => cat.toLowerCase().includes(searchTerm)))
        )
    }

    return list
})

// 方法
const handleSearch = () => {
    if (search.value.trim()) {
        console.log('搜尋:', search.value)
    }
}

const randomSearch = () => {
    if (randomKeywords.value.length === 0) return
    const randomKeyword = randomKeywords.value[Math.floor(Math.random() * randomKeywords.value.length)]
    search.value = randomKeyword
    handleSearch()
}

const goToRestaurant = (id) => {
    router.push({ name: 'RestaurantDetailMain', params: { id: id } })
}

// 移除格式化類別函數，改為直接顯示所有類別

const handleImageError = (event) => {
    // 檢查是否已經嘗試過載入預設圖片
    if (event.target.dataset.fallbackAttempted) {
        console.error('預設圖片也載入失敗，停止進一步嘗試。');
        // 可以選擇設定一個極小的透明 GIF，避免再次觸發錯誤
        event.target.src = 'data:image/gif;base64,R0lGODlhAQABAAD/ACwAAAAAAQABAAACADs=';
        return;
    }
    // 設定一個標記，表示已經嘗試過載入預設圖片
    event.target.dataset.fallbackAttempted = 'true';
    // 嘗試載入預設圖片
    event.target.src = defaultImage;
}

const retryLoad = () => {
    error.value = null
    loadData()
}

// 載入資料
const loadData = async () => {
    loading.value = true
    error.value = null

    try {
        console.log(`🔍 正在載入資料，API URL: ${API_URL}`)

        const restaurantsRes = await fetch(`${API_URL}/customer/restaurants`, {
            method: 'GET',
            headers: {
                'Content-Type': 'application/json'
            }
        })

        console.log(`📊 餐廳 API 回應狀態: ${restaurantsRes.status}`)

        if (!restaurantsRes.ok) {
            const errorText = await restaurantsRes.text()
            console.error(`❌ 餐廳 API 錯誤: ${restaurantsRes.status} - ${errorText}`)
            throw new Error(`載入餐廳失敗: ${restaurantsRes.status} ${restaurantsRes.statusText}`)
        }

        const restaurantsData = await restaurantsRes.json()
        if (Array.isArray(restaurantsData)) {
            restaurantsList.value = restaurantsData
            console.log(`✅ 成功載入 ${restaurantsData.length} 家餐廳`)
        } else if (restaurantsData && typeof restaurantsData === 'object' && Array.isArray(restaurantsData.items)) {
            // 如果是分頁物件，取其 items 屬性
            restaurantsList.value = restaurantsData.items
            console.log(`✅ 成功載入 ${restaurantsData.items.length} 家餐廳 (分頁格式)`)
        } else {
            console.error("❌ API /Restaurants returned unexpected data format:", restaurantsData)
            error.value = '餐廳資料格式不正確，請稍後再試'
            restaurantsList.value = [] // Fallback to empty array
        }

    } catch (err) {
        console.error("❌ 載入資料時發生錯誤:", err)
        error.value = err.message || '載入資料失敗，請稍後再試'
        restaurantsList.value = []

        // 提供更詳細的錯誤信息
        if (err.message.includes('500')) {
            error.value += ' (伺服器內部錯誤，請檢查後端服務)'
        } else if (err.message.includes('Failed to fetch')) {
            error.value += ' (無法連接到伺服器，請檢查網路連接)'
        }
    } finally {
        loading.value = false
    }
}

// 監聽搜尋變化
watch(search, (newValue) => {
    if (!newValue) {
        console.log('搜尋已清除')
    }
})

// 組件掛載時載入資料
onMounted(() => {
    loadData()
})
</script>

<style scoped>
.home-container {
    min-height: 100vh;
    display: flex;
    align-items: center;
    justify-content: center;
    background: linear-gradient(rgba(0, 0, 0, 0.6), rgba(0, 0, 0, 0.8)),
        url('@/images/bg01.jpg') center center / cover no-repeat;
    background-attachment: fixed;
    transition: height 0.3s ease;
}

.home-container .popular-div {
    margin-top: 10vh;
    width: 100%;
}

.header h1 {
    background: linear-gradient(135deg, #c7dbfc 0%, #680a9e 100%);
    -webkit-background-clip: text;
    -webkit-text-fill-color: transparent;
    background-clip: text;
    padding-top: 10px;
    padding-bottom: 10px;
}

.header p {
    color: #ffffff;
    text-shadow: #230a31 0px 0px 10px;
}

.popular-title {
    color: #e2afff;
    font-weight: bold;
    text-shadow: 0 2px 4px rgba(0, 0, 0, 0.3);
}

.restaurant_card {
    background-image: linear-gradient(135deg, #9b9b9b 0%, #ebebeb 100%);
    transition: all 0.3s ease;
    width: 100% !important;
    max-width: 350px;
    /* 限制最大寬度 */
    min-height: 400px;
    /* 增加最小高度容納換行類別 */
    transform-origin: center;
    /* 確保縮放從中心開始 */
}

.restaurant_card:hover {
    transform: translateY(-8px) scale(1.02);
    /* 減少縮放比例避免被裁切 */
    z-index: 10;
    /* 確保hover時在最上層 */
    box-shadow: 0 10px 25px rgba(0, 0, 0, 0.3);
    /* 增加陰影效果 */
}

.restaurant_card img {
    box-shadow: #fff59e 0px 0px 10px;
    height: 200px;
    width: 100%;
    object-fit: cover;
    transition: transform 0.3s ease;
}

.restaurant_card:hover img {
    transform: scale(1.05);
}

/* 類別容器樣式 - 改為換行顯示 */
.categories-container {
    min-height: 40px;
    /* 增加高度容納換行 */
    display: flex;
    align-items: flex-start;
    /* 改為頂部對齊 */
}

.categories-text {
    display: block;
    /* 改為block讓文字能換行 */
    width: 100%;
    word-wrap: break-word;
    white-space: normal;
    /* 允許換行 */
    line-height: 1.4;
    overflow-wrap: break-word;
}

/* Swiper 容器修復 - 增加padding避免放大時被裁切 */
.swiper-wrapper-container {
    width: 100%;
    overflow: visible;
    /* 改為visible讓放大效果完整顯示 */
    padding: 20px 10px;
    /* 增加上下padding */
    margin: -20px -10px;
    /* 用負margin抵消padding */
}

/* Swiper 樣式修復 */
.swiper {
    width: 100% !important;
    height: auto;
    margin: 0 auto;
    padding-bottom: 70px;
    /* 增加底部padding */
    overflow: visible;
    /* 允許卡片放大溢出 */
}

.swiper-slide {
    text-align: center;
    font-size: 18px;
    display: flex !important;
    justify-content: center;
    align-items: stretch;
    border-radius: 16px;
    transition: all 0.3s ease;
    height: auto;
    padding: 10px;
    /* 給slide增加padding */
    margin: 0;
    /* 確保margin為0 */
}

/* 響應式設計加強 */
@media (max-width: 575px) {
    .home-container .popular-div {
        margin-top: 5vh;
        padding: 1rem 0.5rem;
    }

    .header h1 {
        font-size: 2rem;
    }

    .swiper-wrapper-container {
        padding: 25px 15px;
        /* 增加上下padding */
        margin: -25px -15px;
    }

    .restaurant_card {
        min-height: 380px;
        /* 小屏幕適當調整高度 */
        max-width: 100%;
    }

    /* 小屏幕時隱藏導航按鈕 */
    :deep(.swiper-button-next),
    :deep(.swiper-button-prev) {
        display: none;
    }
}

@media (min-width: 576px) and (max-width: 767px) {
    .swiper-wrapper-container {
        padding: 25px 20px;
        /* 增加上下padding */
        margin: -25px -20px;
    }

    .restaurant_card {
        max-width: 300px;
    }
}

@media (min-width: 768px) {
    .swiper-wrapper-container {
        padding: 30px 25px;
        /* 增加上下padding */
        margin: -30px -25px;
    }
}

/* 載入動畫 */
.spinner-border {
    width: 3rem;
    height: 3rem;
    border-width: 0.3em;
}

/* 分頁指示器樣式 */
:deep(.swiper-pagination) {
    bottom: 10px !important;
}

:deep(.swiper-pagination-bullet) {
    background: #ffffff;
    opacity: 0.5;
}

:deep(.swiper-pagination-bullet-active) {
    background: #c13aeb;
    opacity: 1;
}

/* 導航按鈕樣式改進 */
:deep(.swiper-button-next),
:deep(.swiper-button-prev) {
    color: #ffffff;
    background: rgba(0, 0, 0, 0.5);
    border-radius: 50%;
    width: 40px;
    height: 40px;
    margin-top: -20px;
}

:deep(.swiper-button-next):hover,
:deep(.swiper-button-prev):hover {
    background: rgba(193, 58, 235, 0.8);
}

/* 確保按鈕不會超出容器 */
:deep(.swiper-button-next) {
    right: 10px;
}

:deep(.swiper-button-prev) {
    left: 10px;
}

/* 修復 Swiper 容器溢出問題 */
:deep(.swiper-wrapper) {
    align-items: stretch;
    overflow: visible;
    /* 允許內容溢出 */
}

/* 確保swiper容器允許溢出 */
:deep(.swiper-container) {
    overflow: visible;
}
</style>