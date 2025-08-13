<template>
  <div class="search-page">
    <!-- 搜尋標題區 -->
    <div class="search-header">
      <div class="search-hero">
        <h1 class="search-title">探索美食世界</h1>
        <p class="search-subtitle">找到您心儀的餐廳和美食</p>
      </div>
      
      <!-- 主搜尋框 -->
      <div class="main-search">
        <div class="search-input-container">
          <div class="search-input-wrapper">
            <i class="fas fa-search search-icon"></i>
            <input
              v-model="searchQuery"
              type="text"
              class="search-input"
              placeholder="搜尋餐廳名稱、菜系、地點..."
              @keyup.enter="performSearch"
              @input="handleSearchInput"
            />
            <button 
              v-if="searchQuery"
              class="clear-search"
              @click="clearSearch"
            >
              <i class="fas fa-times"></i>
            </button>
          </div>
          
          <button class="search-button" @click="performSearch">
            <i class="fas fa-search"></i>
            搜尋
          </button>
        </div>

        <!-- 搜尋建議 -->
        <div v-if="searchSuggestions.length > 0 && showSuggestions" class="search-suggestions">
          <div 
            v-for="suggestion in searchSuggestions" 
            :key="suggestion.id"
            class="suggestion-item"
            @click="selectSuggestion(suggestion)"
          >
            <i :class="getSuggestionIcon(suggestion.type)"></i>
            <div class="suggestion-content">
              <div class="suggestion-text">{{ suggestion.text }}</div>
              <div class="suggestion-type">{{ getSuggestionTypeText(suggestion.type) }}</div>
            </div>
          </div>
        </div>
      </div>

      <!-- 快速搜尋標籤 -->
      <div class="quick-search-tags">
        <span class="tags-label">熱門搜尋：</span>
        <el-tag 
          v-for="tag in popularTags" 
          :key="tag"
          class="quick-tag"
          @click="quickSearch(tag)"
        >
          {{ tag }}
        </el-tag>
      </div>
    </div>

    <!-- 搜尋篩選器 -->
    <div class="search-filters">
      <SearchFilters 
        v-model:filters="searchFilters"
        @filter-change="handleFilterChange"
      />
    </div>

    <!-- 搜尋結果 -->
    <div class="search-results">
      <!-- 結果統計 -->
      <div v-if="hasSearched" class="results-header">
        <div class="results-info">
          <h2 class="results-title">
            搜尋結果
            <span v-if="searchQuery" class="search-term">"{{ searchQuery }}"</span>
          </h2>
          <p class="results-count">
            找到 {{ searchResults.length }} 個結果
            <span v-if="searchTime" class="search-time">({{ searchTime }}秒)</span>
          </p>
        </div>

        <div class="results-actions">
          <el-select v-model="sortBy" placeholder="排序方式" style="width: 150px">
            <el-option label="相關性" value="relevance" />
            <el-option label="評分最高" value="rating" />
            <el-option label="距離最近" value="distance" />
            <el-option label="價格最低" value="price" />
          </el-select>

          <div class="view-toggle">
            <el-button-group>
              <el-button 
                :type="viewMode === 'grid' ? 'primary' : ''"
                @click="viewMode = 'grid'"
              >
                <i class="fas fa-th"></i>
              </el-button>
              <el-button 
                :type="viewMode === 'list' ? 'primary' : ''"
                @click="viewMode = 'list'"
              >
                <i class="fas fa-list"></i>
              </el-button>
            </el-button-group>
          </div>
        </div>
      </div>

      <!-- 搜尋結果內容 -->
      <SearchResults 
        v-if="hasSearched"
        :results="sortedResults"
        :view-mode="viewMode"
        :loading="isSearching"
        @restaurant-click="viewRestaurant"
        @favorite-click="handleFavorite"
        @reservation-click="handleReservation"
      />

      <!-- 無搜尋時的推薦內容 -->
      <div v-if="!hasSearched" class="search-recommendations">
        <!-- 熱門餐廳 -->
        <div class="recommendation-section">
          <h3 class="section-title">
            <i class="fas fa-fire me-2"></i>
            熱門餐廳
          </h3>
          <div class="restaurants-grid">
            <RestaurantCard
              v-for="restaurant in popularRestaurants"
              :key="restaurant.id"
              :restaurant="restaurant"
              @click="viewRestaurant"
              @favorite="handleFavorite"
              @reservation="handleReservation"
            />
          </div>
        </div>

        <!-- 菜系分類 -->
        <div class="recommendation-section">
          <h3 class="section-title">
            <i class="fas fa-utensils me-2"></i>
            熱門菜系
          </h3>
          <div class="cuisine-categories">
            <div 
              v-for="cuisine in cuisineCategories" 
              :key="cuisine.id"
              class="cuisine-card"
              @click="searchByCuisine(cuisine)"
            >
              <div class="cuisine-image">
                <img :src="cuisine.image" :alt="cuisine.name" />
              </div>
              <div class="cuisine-info">
                <h4 class="cuisine-name">{{ cuisine.name }}</h4>
                <p class="cuisine-count">{{ cuisine.restaurantCount }} 家餐廳</p>
              </div>
            </div>
          </div>
        </div>

        <!-- 附近餐廳 -->
        <div class="recommendation-section">
          <h3 class="section-title">
            <i class="fas fa-map-marker-alt me-2"></i>
            附近餐廳
          </h3>
          <div class="nearby-restaurants">
            <div 
              v-for="restaurant in nearbyRestaurants" 
              :key="restaurant.id"
              class="nearby-item"
              @click="viewRestaurant(restaurant)"
            >
              <div class="nearby-image">
                <img :src="restaurant.image" :alt="restaurant.name" />
              </div>
              <div class="nearby-info">
                <h4 class="nearby-name">{{ restaurant.name }}</h4>
                <div class="nearby-rating">
                  <el-rate :model-value="restaurant.rating" disabled size="small" />
                  <span class="rating-text">{{ restaurant.rating }}</span>
                </div>
                <p class="nearby-distance">
                  <i class="fas fa-location-arrow"></i>
                  {{ restaurant.distance }}km
                </p>
              </div>
            </div>
          </div>
        </div>
      </div>
    </div>

    <!-- 搜尋歷史 -->
    <div v-if="searchHistory.length > 0" class="search-history">
      <h4 class="history-title">最近搜尋</h4>
      <div class="history-items">
        <div 
          v-for="item in searchHistory" 
          :key="item.id"
          class="history-item"
          @click="searchFromHistory(item)"
        >
          <i class="fas fa-history"></i>
          <span class="history-text">{{ item.query }}</span>
          <button 
            class="remove-history"
            @click.stop="removeFromHistory(item.id)"
          >
            <i class="fas fa-times"></i>
          </button>
        </div>
      </div>
    </div>
  </div>
</template>

<script setup>
import { ref, computed, onMounted, watch } from 'vue';
import { useRouter, useRoute } from 'vue-router';
import { useAuthStore } from '@/stores/auth';
import { RestaurantCard } from '@/components/customer';
import SearchFilters from './SearchFilters.vue';
import SearchResults from './SearchResults.vue';
import { ElTag, ElSelect, ElOption, ElButton, ElButtonGroup, ElRate, ElMessage } from 'element-plus';

const router = useRouter();
const route = useRoute();
const authStore = useAuthStore();

// 響應式資料
const searchQuery = ref('');
const searchFilters = ref({});
const searchResults = ref([]);
const searchSuggestions = ref([]);
const showSuggestions = ref(false);
const hasSearched = ref(false);
const isSearching = ref(false);
const searchTime = ref(null);
const sortBy = ref('relevance');
const viewMode = ref('grid');

const popularTags = ref([
  '火鍋', '燒烤', '日式料理', '義大利麵', '牛排', '小籠包', '拉麵', '咖啡廳'
]);

const searchHistory = ref([
  { id: 1, query: '台北101附近餐廳', timestamp: new Date() },
  { id: 2, query: '日式拉麵', timestamp: new Date() }
]);

// 模擬資料
const popularRestaurants = ref([
  {
    id: 1,
    name: '鼎泰豐',
    rating: 4.8,
    image: '/images/restaurant1.jpg',
    cuisine: '中式料理',
    distance: 1.2
  },
  {
    id: 2,
    name: '添好運',
    rating: 4.5,
    image: '/images/restaurant2.jpg',
    cuisine: '港式茶餐廳',
    distance: 2.1
  }
]);

const cuisineCategories = ref([
  {
    id: 1,
    name: '中式料理',
    image: '/images/cuisine-chinese.jpg',
    restaurantCount: 245
  },
  {
    id: 2,
    name: '日式料理',
    image: '/images/cuisine-japanese.jpg',
    restaurantCount: 189
  },
  {
    id: 3,
    name: '韓式料理',
    image: '/images/cuisine-korean.jpg',
    restaurantCount: 156
  },
  {
    id: 4,
    name: '西式料理',
    image: '/images/cuisine-western.jpg',
    restaurantCount: 203
  }
]);

const nearbyRestaurants = ref([
  {
    id: 1,
    name: '台北101美食廣場',
    rating: 4.5,
    image: '/images/restaurant3.jpg',
    distance: 0.8
  },
  {
    id: 2,
    name: '信義威秀影城餐廳',
    rating: 4.2,
    image: '/images/restaurant4.jpg',
    distance: 1.5
  }
]);

// 計算屬性
const sortedResults = computed(() => {
  let results = [...searchResults.value];
  
  switch (sortBy.value) {
    case 'rating':
      results.sort((a, b) => b.rating - a.rating);
      break;
    case 'distance':
      results.sort((a, b) => a.distance - b.distance);
      break;
    case 'price':
      results.sort((a, b) => a.priceRange - b.priceRange);
      break;
    default:
      // 相關性排序（這裡簡化處理）
      break;
  }
  
  return results;
});

// 方法
const handleSearchInput = () => {
  if (searchQuery.value.length >= 2) {
    generateSearchSuggestions();
    showSuggestions.value = true;
  } else {
    showSuggestions.value = false;
  }
};

const generateSearchSuggestions = () => {
  // 模擬搜尋建議
  const suggestions = [
    { id: 1, text: '台北101美食廣場', type: 'restaurant' },
    { id: 2, text: '信義區', type: 'location' },
    { id: 3, text: '日式料理', type: 'cuisine' },
    { id: 4, text: '火鍋', type: 'food' }
  ];
  
  searchSuggestions.value = suggestions.filter(s => 
    s.text.toLowerCase().includes(searchQuery.value.toLowerCase())
  );
};

const getSuggestionIcon = (type) => {
  const icons = {
    restaurant: 'fas fa-store',
    location: 'fas fa-map-marker-alt',
    cuisine: 'fas fa-utensils',
    food: 'fas fa-hamburger'
  };
  return icons[type] || 'fas fa-search';
};

const getSuggestionTypeText = (type) => {
  const types = {
    restaurant: '餐廳',
    location: '地點',
    cuisine: '菜系',
    food: '美食'
  };
  return types[type] || '';
};

const selectSuggestion = (suggestion) => {
  searchQuery.value = suggestion.text;
  showSuggestions.value = false;
  performSearch();
};

const clearSearch = () => {
  searchQuery.value = '';
  showSuggestions.value = false;
};

const quickSearch = (tag) => {
  searchQuery.value = tag;
  performSearch();
};

const performSearch = async () => {
  if (!searchQuery.value.trim()) return;
  
  isSearching.value = true;
  const startTime = Date.now();
  
  try {
    // 模擬搜尋 API 調用
    await new Promise(resolve => setTimeout(resolve, 800));
    
    // 模擬搜尋結果
    searchResults.value = [
      {
        id: 1,
        name: '鼎泰豐',
        rating: 4.8,
        reviewCount: 2100,
        priceRange: 3,
        cuisine: '中式料理',
        address: '台北市大安區忠孝東路四段218號',
        image: '/images/restaurant1.jpg',
        distance: 1.2,
        isOpen: true
      },
      {
        id: 2,
        name: '添好運',
        rating: 4.5,
        reviewCount: 1580,
        priceRange: 2,
        cuisine: '港式茶餐廳',
        address: '台北市信義區松壽路12號',
        image: '/images/restaurant2.jpg',
        distance: 2.1,
        isOpen: true
      }
    ];
    
    hasSearched.value = true;
    searchTime.value = ((Date.now() - startTime) / 1000).toFixed(2);
    
    // 添加到搜尋歷史
    addToSearchHistory(searchQuery.value);
    
  } catch (error) {
    ElMessage.error('搜尋失敗，請稍後再試');
  } finally {
    isSearching.value = false;
  }
};

const handleFilterChange = (filters) => {
  searchFilters.value = filters;
  if (hasSearched.value) {
    performSearch();
  }
};

const searchByCuisine = (cuisine) => {
  searchQuery.value = cuisine.name;
  performSearch();
};

const viewRestaurant = (restaurant) => {
  router.push(`/restaurants/${restaurant.id}`);
};

const handleFavorite = (restaurant) => {
  if (!authStore.isAuthenticated) {
    ElMessage.info('請先登入以使用收藏功能');
    return;
  }
  
  ElMessage.success('已加入收藏');
};

const handleReservation = (restaurant) => {
  if (!authStore.isAuthenticated) {
    router.push({
      name: 'Login',
      query: { redirect: `/reservation/${restaurant.id}` }
    });
    return;
  }
  
  router.push(`/reservation/${restaurant.id}`);
};

const addToSearchHistory = (query) => {
  const existingIndex = searchHistory.value.findIndex(item => item.query === query);
  
  if (existingIndex > -1) {
    // 如果已存在，移到最前面
    const item = searchHistory.value.splice(existingIndex, 1)[0];
    item.timestamp = new Date();
    searchHistory.value.unshift(item);
  } else {
    // 新增到最前面
    searchHistory.value.unshift({
      id: Date.now(),
      query,
      timestamp: new Date()
    });
  }
  
  // 限制歷史記錄數量
  if (searchHistory.value.length > 10) {
    searchHistory.value = searchHistory.value.slice(0, 10);
  }
};

const searchFromHistory = (item) => {
  searchQuery.value = item.query;
  performSearch();
};

const removeFromHistory = (id) => {
  searchHistory.value = searchHistory.value.filter(item => item.id !== id);
};

// 監聽器
watch(() => route.query.q, (newQuery) => {
  if (newQuery) {
    searchQuery.value = newQuery;
    performSearch();
  }
});

// 生命週期
onMounted(() => {
  // 檢查 URL 參數中是否有搜尋關鍵字
  if (route.query.q) {
    searchQuery.value = route.query.q;
    performSearch();
  }
  
  // 點擊外部關閉建議
  document.addEventListener('click', (e) => {
    if (!e.target.closest('.main-search')) {
      showSuggestions.value = false;
    }
  });
});
</script>

<style scoped>
.search-page {
  padding: 24px;
  background-color: #f5f7fa;
  min-height: 100vh;
}

.search-header {
  background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
  color: white;
  padding: 48px 32px;
  border-radius: 16px;
  margin-bottom: 32px;
  text-align: center;
}

.search-hero {
  margin-bottom: 32px;
}

.search-title {
  font-size: 36px;
  font-weight: 700;
  margin-bottom: 8px;
}

.search-subtitle {
  font-size: 18px;
  opacity: 0.9;
  margin: 0;
}

.main-search {
  position: relative;
  max-width: 600px;
  margin: 0 auto 24px;
}

.search-input-container {
  display: flex;
  background: white;
  border-radius: 12px;
  overflow: hidden;
  box-shadow: 0 4px 20px rgba(0, 0, 0, 0.1);
}

.search-input-wrapper {
  flex: 1;
  position: relative;
  display: flex;
  align-items: center;
}

.search-icon {
  position: absolute;
  left: 16px;
  color: #999;
  font-size: 16px;
}

.search-input {
  width: 100%;
  padding: 16px 16px 16px 48px;
  border: none;
  outline: none;
  font-size: 16px;
  color: #333;
}

.search-input::placeholder {
  color: #999;
}

.clear-search {
  position: absolute;
  right: 12px;
  background: none;
  border: none;
  color: #999;
  cursor: pointer;
  padding: 4px;
  border-radius: 4px;
}

.clear-search:hover {
  background: #f0f0f0;
}

.search-button {
  background: #409EFF;
  color: white;
  border: none;
  padding: 16px 24px;
  font-size: 16px;
  font-weight: 600;
  cursor: pointer;
  display: flex;
  align-items: center;
  gap: 8px;
  transition: background-color 0.2s ease;
}

.search-button:hover {
  background: #337ecc;
}

.search-suggestions {
  position: absolute;
  top: 100%;
  left: 0;
  right: 0;
  background: white;
  border-radius: 0 0 12px 12px;
  box-shadow: 0 4px 20px rgba(0, 0, 0, 0.1);
  z-index: 1000;
  max-height: 300px;
  overflow-y: auto;
}

.suggestion-item {
  display: flex;
  align-items: center;
  gap: 12px;
  padding: 12px 16px;
  cursor: pointer;
  border-bottom: 1px solid #f0f0f0;
  transition: background-color 0.2s ease;
}

.suggestion-item:hover {
  background: #f8f9fa;
}

.suggestion-item:last-child {
  border-bottom: none;
}

.suggestion-item i {
  color: #409EFF;
  width: 16px;
}

.suggestion-content {
  flex: 1;
}

.suggestion-text {
  color: #333;
  font-weight: 500;
}

.suggestion-type {
  color: #666;
  font-size: 12px;
}

.quick-search-tags {
  display: flex;
  align-items: center;
  justify-content: center;
  gap: 12px;
  flex-wrap: wrap;
}

.tags-label {
  color: rgba(255, 255, 255, 0.8);
  font-weight: 500;
}

.quick-tag {
  background: rgba(255, 255, 255, 0.2);
  border: 1px solid rgba(255, 255, 255, 0.3);
  color: white;
  cursor: pointer;
  transition: all 0.2s ease;
}

.quick-tag:hover {
  background: rgba(255, 255, 255, 0.3);
  transform: translateY(-1px);
}

.search-filters {
  margin-bottom: 24px;
}

.results-header {
  display: flex;
  justify-content: space-between;
  align-items: center;
  background: white;
  padding: 24px;
  border-radius: 12px;
  box-shadow: 0 2px 8px rgba(0, 0, 0, 0.1);
  margin-bottom: 24px;
}

.results-title {
  font-size: 24px;
  font-weight: 600;
  color: #333;
  margin-bottom: 4px;
}

.search-term {
  color: #409EFF;
}

.results-count {
  color: #666;
  margin: 0;
}

.search-time {
  color: #999;
}

.results-actions {
  display: flex;
  gap: 16px;
  align-items: center;
}

.search-recommendations {
  display: flex;
  flex-direction: column;
  gap: 32px;
}

.recommendation-section {
  background: white;
  padding: 24px;
  border-radius: 12px;
  box-shadow: 0 2px 8px rgba(0, 0, 0, 0.1);
}

.section-title {
  font-size: 20px;
  font-weight: 600;
  color: #333;
  margin-bottom: 20px;
  display: flex;
  align-items: center;
}

.restaurants-grid {
  display: grid;
  grid-template-columns: repeat(auto-fill, minmax(280px, 1fr));
  gap: 20px;
}

.cuisine-categories {
  display: grid;
  grid-template-columns: repeat(auto-fill, minmax(200px, 1fr));
  gap: 16px;
}

.cuisine-card {
  display: flex;
  align-items: center;
  gap: 12px;
  padding: 16px;
  background: #f8f9fa;
  border-radius: 8px;
  cursor: pointer;
  transition: all 0.2s ease;
}

.cuisine-card:hover {
  background: #e9ecef;
  transform: translateY(-2px);
}

.cuisine-image {
  width: 60px;
  height: 60px;
  border-radius: 8px;
  overflow: hidden;
}

.cuisine-image img {
  width: 100%;
  height: 100%;
  object-fit: cover;
}

.cuisine-name {
  font-size: 16px;
  font-weight: 600;
  color: #333;
  margin-bottom: 4px;
}

.cuisine-count {
  color: #666;
  font-size: 14px;
  margin: 0;
}

.nearby-restaurants {
  display: grid;
  grid-template-columns: repeat(auto-fill, minmax(250px, 1fr));
  gap: 16px;
}

.nearby-item {
  display: flex;
  align-items: center;
  gap: 12px;
  padding: 16px;
  background: #f8f9fa;
  border-radius: 8px;
  cursor: pointer;
  transition: all 0.2s ease;
}

.nearby-item:hover {
  background: #e9ecef;
  transform: translateY(-2px);
}

.nearby-image {
  width: 50px;
  height: 50px;
  border-radius: 8px;
  overflow: hidden;
}

.nearby-image img {
  width: 100%;
  height: 100%;
  object-fit: cover;
}

.nearby-name {
  font-size: 14px;
  font-weight: 600;
  color: #333;
  margin-bottom: 4px;
}

.nearby-rating {
  display: flex;
  align-items: center;
  gap: 4px;
  margin-bottom: 4px;
}

.rating-text {
  font-size: 12px;
  color: #333;
}

.nearby-distance {
  color: #666;
  font-size: 12px;
  margin: 0;
  display: flex;
  align-items: center;
  gap: 4px;
}

.search-history {
  background: white;
  padding: 20px;
  border-radius: 12px;
  box-shadow: 0 2px 8px rgba(0, 0, 0, 0.1);
  margin-top: 24px;
}

.history-title {
  color: #333;
  margin-bottom: 16px;
  font-size: 16px;
}

.history-items {
  display: flex;
  flex-direction: column;
  gap: 8px;
}

.history-item {
  display: flex;
  align-items: center;
  gap: 12px;
  padding: 8px 12px;
  background: #f8f9fa;
  border-radius: 6px;
  cursor: pointer;
  transition: background-color 0.2s ease;
}

.history-item:hover {
  background: #e9ecef;
}

.history-item i {
  color: #666;
  width: 16px;
}

.history-text {
  flex: 1;
  color: #333;
}

.remove-history {
  background: none;
  border: none;
  color: #999;
  cursor: pointer;
  padding: 4px;
  border-radius: 4px;
}

.remove-history:hover {
  background: #ddd;
}

@media (max-width: 768px) {
  .search-page {
    padding: 16px;
  }
  
  .search-header {
    padding: 32px 20px;
  }
  
  .search-title {
    font-size: 28px;
  }
  
  .search-subtitle {
    font-size: 16px;
  }
  
  .search-input-container {
    flex-direction: column;
  }
  
  .search-button {
    border-radius: 0 0 12px 12px;
  }
  
  .results-header {
    flex-direction: column;
    gap: 16px;
    text-align: center;
  }
  
  .results-actions {
    flex-direction: column;
    width: 100%;
  }
  
  .quick-search-tags {
    flex-direction: column;
    gap: 8px;
  }
  
  .restaurants-grid,
  .cuisine-categories,
  .nearby-restaurants {
    grid-template-columns: 1fr;
  }
}
</style>