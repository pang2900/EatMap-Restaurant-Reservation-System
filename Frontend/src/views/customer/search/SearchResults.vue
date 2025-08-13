<template>
  <div class="search-results">
    <!-- 載入狀態 -->
    <div v-if="loading" class="loading-container">
      <div class="loading-grid" v-if="viewMode === 'grid'">
        <div v-for="i in 6" :key="i" class="loading-card">
          <el-skeleton animated>
            <template #template>
              <el-skeleton-item variant="image" style="width: 100%; height: 200px;" />
              <div style="padding: 16px;">
                <el-skeleton-item variant="h3" style="width: 80%;" />
                <el-skeleton-item variant="text" style="width: 60%; margin-top: 8px;" />
                <el-skeleton-item variant="text" style="width: 40%; margin-top: 8px;" />
              </div>
            </template>
          </el-skeleton>
        </div>
      </div>
      
      <div v-else class="loading-list">
        <div v-for="i in 4" :key="i" class="loading-list-item">
          <el-skeleton animated>
            <template #template>
              <div style="display: flex; gap: 16px;">
                <el-skeleton-item variant="image" style="width: 150px; height: 100px;" />
                <div style="flex: 1;">
                  <el-skeleton-item variant="h3" style="width: 60%;" />
                  <el-skeleton-item variant="text" style="width: 80%; margin-top: 8px;" />
                  <el-skeleton-item variant="text" style="width: 40%; margin-top: 8px;" />
                </div>
              </div>
            </template>
          </el-skeleton>
        </div>
      </div>
    </div>

    <!-- 搜尋結果內容 -->
    <div v-else-if="results.length > 0" class="results-content">
      <!-- 網格視圖 -->
      <div v-if="viewMode === 'grid'" class="results-grid">
        <div 
          v-for="restaurant in results" 
          :key="restaurant.id"
          class="result-card"
          @click="$emit('restaurant-click', restaurant)"
        >
          <div class="card-image">
            <img 
              :src="restaurant.image || '/images/default-restaurant.jpg'" 
              :alt="restaurant.name"
              @error="handleImageError"
            />
            <div class="card-overlay">
              <div class="restaurant-status" :class="restaurant.isOpen ? 'open' : 'closed'">
                {{ restaurant.isOpen ? '營業中' : '休息中' }}
              </div>
              <button 
                class="favorite-btn"
                @click.stop="$emit('favorite-click', restaurant)"
              >
                <i :class="restaurant.isFavorited ? 'fas fa-heart' : 'far fa-heart'"></i>
              </button>
            </div>
          </div>

          <div class="card-content">
            <div class="restaurant-header">
              <h3 class="restaurant-name">{{ restaurant.name }}</h3>
              <div class="restaurant-rating">
                <el-rate 
                  :model-value="restaurant.rating" 
                  disabled 
                  size="small"
                />
                <span class="rating-text">{{ restaurant.rating }}</span>
              </div>
            </div>

            <div class="restaurant-info">
              <div class="info-item">
                <i class="fas fa-utensils"></i>
                <span>{{ restaurant.cuisine }}</span>
              </div>
              <div class="info-item">
                <i class="fas fa-map-marker-alt"></i>
                <span>{{ truncateAddress(restaurant.address) }}</span>
              </div>
              <div class="info-item">
                <i class="fas fa-dollar-sign"></i>
                <span>{{ getPriceRangeText(restaurant.priceRange) }}</span>
              </div>
              <div class="info-item" v-if="restaurant.distance">
                <i class="fas fa-location-arrow"></i>
                <span>{{ restaurant.distance }}km</span>
              </div>
            </div>

            <div class="restaurant-features" v-if="restaurant.features">
              <el-tag 
                v-for="feature in restaurant.features.slice(0, 2)" 
                :key="feature"
                size="small"
                class="feature-tag"
              >
                {{ feature }}
              </el-tag>
            </div>

            <div class="card-actions">
              <el-button 
                type="primary" 
                size="small"
                @click.stop="$emit('reservation-click', restaurant)"
                :disabled="!restaurant.isOpen"
              >
                立即預約
              </el-button>
              <el-button 
                size="small"
                @click.stop="$emit('restaurant-click', restaurant)"
              >
                查看詳情
              </el-button>
            </div>
          </div>
        </div>
      </div>

      <!-- 列表視圖 -->
      <div v-else class="results-list">
        <div 
          v-for="restaurant in results" 
          :key="restaurant.id"
          class="result-list-item"
          @click="$emit('restaurant-click', restaurant)"
        >
          <div class="list-image">
            <img 
              :src="restaurant.image || '/images/default-restaurant.jpg'" 
              :alt="restaurant.name"
              @error="handleImageError"
            />
            <div class="restaurant-status" :class="restaurant.isOpen ? 'open' : 'closed'">
              {{ restaurant.isOpen ? '營業中' : '休息中' }}
            </div>
          </div>

          <div class="list-content">
            <div class="content-header">
              <div class="restaurant-main">
                <h3 class="restaurant-name">{{ restaurant.name }}</h3>
                <div class="restaurant-meta">
                  <div class="restaurant-rating">
                    <el-rate 
                      :model-value="restaurant.rating" 
                      disabled 
                      size="small"
                    />
                    <span class="rating-text">{{ restaurant.rating }}</span>
                    <span class="review-count">({{ restaurant.reviewCount || 0 }})</span>
                  </div>
                  <div class="restaurant-cuisine">{{ restaurant.cuisine }}</div>
                </div>
              </div>

              <div class="restaurant-actions">
                <button 
                  class="favorite-btn"
                  @click.stop="$emit('favorite-click', restaurant)"
                >
                  <i :class="restaurant.isFavorited ? 'fas fa-heart' : 'far fa-heart'"></i>
                </button>
              </div>
            </div>

            <div class="restaurant-details">
              <div class="detail-row">
                <i class="fas fa-map-marker-alt"></i>
                <span>{{ restaurant.address }}</span>
                <span v-if="restaurant.distance" class="distance">{{ restaurant.distance }}km</span>
              </div>
              
              <div class="detail-row">
                <i class="fas fa-dollar-sign"></i>
                <span>{{ getPriceRangeText(restaurant.priceRange) }}</span>
                <span v-if="restaurant.deliveryTime" class="delivery-time">
                  <i class="fas fa-clock"></i>
                  {{ restaurant.deliveryTime }}分鐘
                </span>
              </div>
            </div>

            <div class="restaurant-features" v-if="restaurant.features">
              <el-tag 
                v-for="feature in restaurant.features.slice(0, 4)" 
                :key="feature"
                size="small"
                class="feature-tag"
              >
                {{ feature }}
              </el-tag>
            </div>

            <div class="restaurant-description" v-if="restaurant.description">
              {{ truncateDescription(restaurant.description) }}
            </div>
          </div>

          <div class="list-actions">
            <div class="action-buttons">
              <el-button 
                type="primary"
                @click.stop="$emit('reservation-click', restaurant)"
                :disabled="!restaurant.isOpen"
              >
                <i class="fas fa-calendar-plus me-2"></i>
                立即預約
              </el-button>
              
              <el-button 
                @click.stop="$emit('restaurant-click', restaurant)"
              >
                <i class="fas fa-eye me-2"></i>
                查看詳情
              </el-button>
            </div>

            <div class="price-info" v-if="restaurant.avgPrice">
              <div class="avg-price">
                平均消費 NT$ {{ restaurant.avgPrice }}
              </div>
            </div>
          </div>
        </div>
      </div>
    </div>

    <!-- 無結果 -->
    <div v-else class="no-results">
      <div class="no-results-content">
        <i class="fas fa-search fa-3x"></i>
        <h3>找不到符合條件的餐廳</h3>
        <p>試試以下建議：</p>
        <ul class="suggestions-list">
          <li>檢查拼字是否正確</li>
          <li>嘗試使用更通用的關鍵字</li>
          <li>減少篩選條件</li>
          <li>擴大搜尋範圍</li>
        </ul>
      </div>
    </div>

    <!-- 搜尋提示 -->
    <div v-if="!loading && results.length > 0" class="search-tips">
      <div class="tips-content">
        <i class="fas fa-lightbulb"></i>
        <span>小提示：點擊餐廳卡片查看詳細資訊，或直接預約您喜歡的餐廳</span>
      </div>
    </div>
  </div>
</template>

<script setup>
import { ElRate, ElTag, ElButton, ElSkeleton, ElSkeletonItem } from 'element-plus';

const props = defineProps({
  results: {
    type: Array,
    default: () => []
  },
  viewMode: {
    type: String,
    default: 'grid'
  },
  loading: {
    type: Boolean,
    default: false
  }
});

const emit = defineEmits(['restaurant-click', 'favorite-click', 'reservation-click']);

// 方法
const handleImageError = (event) => {
  event.target.src = '/images/default-restaurant.jpg';
};

const getPriceRangeText = (range) => {
  const ranges = {
    1: '$ 經濟實惠',
    2: '$$ 中等價位',
    3: '$$$ 高檔消費',
    4: '$$$$ 奢華體驗'
  };
  return ranges[range] || '價格未定';
};

const truncateAddress = (address) => {
  if (!address) return '';
  return address.length > 30 ? address.substring(0, 30) + '...' : address;
};

const truncateDescription = (description) => {
  if (!description) return '';
  return description.length > 100 ? description.substring(0, 100) + '...' : description;
};
</script>

<style scoped>
.search-results {
  min-height: 400px;
}

.loading-container {
  background: white;
  border-radius: 12px;
  padding: 24px;
  box-shadow: 0 2px 8px rgba(0, 0, 0, 0.1);
}

.loading-grid {
  display: grid;
  grid-template-columns: repeat(auto-fill, minmax(300px, 1fr));
  gap: 20px;
}

.loading-card {
  border-radius: 12px;
  overflow: hidden;
}

.loading-list {
  display: flex;
  flex-direction: column;
  gap: 16px;
}

.loading-list-item {
  padding: 16px;
  border-radius: 8px;
  background: #f8f9fa;
}

.results-content {
  background: white;
  border-radius: 12px;
  padding: 24px;
  box-shadow: 0 2px 8px rgba(0, 0, 0, 0.1);
}

.results-grid {
  display: grid;
  grid-template-columns: repeat(auto-fill, minmax(320px, 1fr));
  gap: 24px;
}

.result-card {
  background: white;
  border-radius: 12px;
  overflow: hidden;
  box-shadow: 0 4px 12px rgba(0, 0, 0, 0.1);
  cursor: pointer;
  transition: all 0.3s ease;
}

.result-card:hover {
  transform: translateY(-4px);
  box-shadow: 0 8px 25px rgba(0, 0, 0, 0.15);
}

.card-image {
  position: relative;
  height: 200px;
  overflow: hidden;
}

.card-image img {
  width: 100%;
  height: 100%;
  object-fit: cover;
  transition: transform 0.3s ease;
}

.result-card:hover .card-image img {
  transform: scale(1.05);
}

.card-overlay {
  position: absolute;
  top: 0;
  left: 0;
  right: 0;
  bottom: 0;
  background: linear-gradient(to bottom, rgba(0,0,0,0.3) 0%, transparent 50%, rgba(0,0,0,0.3) 100%);
  display: flex;
  justify-content: space-between;
  align-items: flex-start;
  padding: 12px;
}

.restaurant-status {
  padding: 4px 8px;
  border-radius: 12px;
  font-size: 12px;
  font-weight: 600;
  color: white;
}

.restaurant-status.open {
  background: rgba(103, 194, 58, 0.9);
}

.restaurant-status.closed {
  background: rgba(245, 108, 108, 0.9);
}

.favorite-btn {
  background: rgba(255, 255, 255, 0.9);
  border: none;
  width: 32px;
  height: 32px;
  border-radius: 50%;
  display: flex;
  align-items: center;
  justify-content: center;
  cursor: pointer;
  transition: all 0.2s ease;
}

.favorite-btn:hover {
  background: white;
  transform: scale(1.1);
}

.favorite-btn .fas {
  color: #F56C6C;
}

.favorite-btn .far {
  color: #999;
}

.card-content {
  padding: 16px;
}

.restaurant-header {
  display: flex;
  justify-content: space-between;
  align-items: flex-start;
  margin-bottom: 12px;
}

.restaurant-name {
  font-size: 18px;
  font-weight: 600;
  color: #333;
  margin: 0;
  line-height: 1.3;
}

.restaurant-rating {
  display: flex;
  align-items: center;
  gap: 4px;
}

.rating-text {
  font-weight: 600;
  color: #333;
  font-size: 14px;
}

.restaurant-info {
  display: flex;
  flex-direction: column;
  gap: 6px;
  margin-bottom: 12px;
}

.info-item {
  display: flex;
  align-items: center;
  gap: 8px;
  color: #666;
  font-size: 14px;
}

.info-item i {
  width: 14px;
  color: #409EFF;
}

.restaurant-features {
  display: flex;
  gap: 6px;
  flex-wrap: wrap;
  margin-bottom: 16px;
}

.feature-tag {
  background: #f0f9ff;
  border-color: #409EFF;
  color: #409EFF;
}

.card-actions {
  display: flex;
  gap: 8px;
}

.card-actions .el-button {
  flex: 1;
}

.results-list {
  display: flex;
  flex-direction: column;
  gap: 20px;
}

.result-list-item {
  display: flex;
  background: #f8f9fa;
  border-radius: 12px;
  overflow: hidden;
  cursor: pointer;
  transition: all 0.2s ease;
}

.result-list-item:hover {
  background: #e9ecef;
  transform: translateY(-2px);
}

.list-image {
  position: relative;
  width: 180px;
  height: 140px;
  flex-shrink: 0;
}

.list-image img {
  width: 100%;
  height: 100%;
  object-fit: cover;
}

.list-image .restaurant-status {
  position: absolute;
  top: 8px;
  left: 8px;
}

.list-content {
  flex: 1;
  padding: 20px;
  display: flex;
  flex-direction: column;
}

.content-header {
  display: flex;
  justify-content: space-between;
  align-items: flex-start;
  margin-bottom: 12px;
}

.restaurant-main {
  flex: 1;
}

.restaurant-meta {
  display: flex;
  align-items: center;
  gap: 16px;
  margin-top: 4px;
}

.review-count {
  color: #666;
  font-size: 12px;
}

.restaurant-cuisine {
  color: #666;
  font-size: 14px;
}

.restaurant-actions .favorite-btn {
  background: white;
  border: 1px solid #ddd;
}

.restaurant-details {
  display: flex;
  flex-direction: column;
  gap: 8px;
  margin-bottom: 12px;
}

.detail-row {
  display: flex;
  align-items: center;
  gap: 8px;
  color: #666;
  font-size: 14px;
}

.detail-row i {
  width: 14px;
  color: #409EFF;
}

.distance,
.delivery-time {
  margin-left: auto;
  color: #999;
  font-size: 12px;
}

.delivery-time {
  display: flex;
  align-items: center;
  gap: 4px;
}

.restaurant-description {
  color: #666;
  font-size: 14px;
  line-height: 1.5;
  margin-bottom: 12px;
}

.list-actions {
  width: 200px;
  padding: 20px;
  display: flex;
  flex-direction: column;
  justify-content: space-between;
  border-left: 1px solid #e0e0e0;
}

.action-buttons {
  display: flex;
  flex-direction: column;
  gap: 8px;
}

.price-info {
  margin-top: 12px;
  text-align: center;
}

.avg-price {
  color: #666;
  font-size: 14px;
  font-weight: 500;
}

.no-results {
  background: white;
  border-radius: 12px;
  padding: 60px 24px;
  text-align: center;
  box-shadow: 0 2px 8px rgba(0, 0, 0, 0.1);
}

.no-results-content i {
  color: #ddd;
  margin-bottom: 16px;
}

.no-results-content h3 {
  color: #333;
  margin-bottom: 8px;
}

.no-results-content p {
  color: #666;
  margin-bottom: 16px;
}

.suggestions-list {
  text-align: left;
  display: inline-block;
  color: #666;
}

.suggestions-list li {
  margin-bottom: 4px;
}

.search-tips {
  background: #f0f9ff;
  border: 1px solid #409EFF;
  border-radius: 8px;
  padding: 12px 16px;
  margin-top: 16px;
}

.tips-content {
  display: flex;
  align-items: center;
  gap: 8px;
  color: #409EFF;
  font-size: 14px;
}

.tips-content i {
  color: #E6A23C;
}

@media (max-width: 768px) {
  .results-grid {
    grid-template-columns: 1fr;
  }
  
  .result-list-item {
    flex-direction: column;
  }
  
  .list-image {
    width: 100%;
    height: 200px;
  }
  
  .list-actions {
    width: 100%;
    padding: 16px 20px;
    border-left: none;
    border-top: 1px solid #e0e0e0;
  }
  
  .action-buttons {
    flex-direction: row;
  }
  
  .restaurant-meta {
    flex-direction: column;
    align-items: flex-start;
    gap: 4px;
  }
  
  .detail-row {
    flex-wrap: wrap;
  }
  
  .distance,
  .delivery-time {
    margin-left: 0;
  }
}
</style>