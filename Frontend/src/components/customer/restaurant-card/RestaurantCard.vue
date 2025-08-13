<template>
  <div class="restaurant-card" @click="handleClick">
    <div class="card-image-container">
      <img 
        :src="restaurant.image || defaultImage" 
        :alt="restaurant.name"
        class="card-image"
        @error="handleImageError"
      />
      <div class="card-overlay">
        <div class="rating-badge">
          <i class="fas fa-star"></i>
          {{ restaurant.rating || 'N/A' }}
        </div>
        <div class="category-badge">
          {{ restaurant.category }}
        </div>
      </div>
    </div>
    
    <div class="card-content">
      <h5 class="restaurant-name">{{ restaurant.name }}</h5>
      
      <div class="restaurant-info">
        <div class="info-item" v-if="restaurant.address">
          <i class="fas fa-map-marker-alt"></i>
          <span>{{ truncateAddress(restaurant.address) }}</span>
        </div>
        
        <div class="info-item" v-if="restaurant.phone">
          <i class="fas fa-phone"></i>
          <span>{{ restaurant.phone }}</span>
        </div>
        
        <div class="info-item" v-if="restaurant.priceRange">
          <i class="fas fa-dollar-sign"></i>
          <span>{{ getPriceRangeText(restaurant.priceRange) }}</span>
        </div>
      </div>
      
      <div class="restaurant-features" v-if="restaurant.features && restaurant.features.length > 0">
        <span 
          v-for="feature in restaurant.features.slice(0, 3)" 
          :key="feature"
          class="feature-tag"
        >
          {{ feature }}
        </span>
      </div>
      
      <div class="card-actions">
        <button class="btn btn-primary btn-sm" @click.stop="viewDetails">
          <i class="fas fa-eye"></i>
          查看詳情
        </button>
        
        <button 
          class="btn btn-outline-primary btn-sm" 
          @click.stop="makeReservation"
          v-if="restaurant.acceptsReservations !== false"
        >
          <i class="fas fa-calendar-plus"></i>
          立即預約
        </button>
        
        <button 
          class="btn btn-outline-secondary btn-sm favorite-btn" 
          @click.stop="toggleFavorite"
          :class="{ 'favorited': isFavorited }"
        >
          <i :class="isFavorited ? 'fas fa-heart' : 'far fa-heart'"></i>
        </button>
      </div>
    </div>
  </div>
</template>

<script setup>
import { ref, computed } from 'vue';
import { useRouter } from 'vue-router';
import { useAuthStore } from '@/stores/auth';

const props = defineProps({
  restaurant: {
    type: Object,
    required: true
  }
});

const emit = defineEmits(['click', 'favorite', 'reservation']);

const router = useRouter();
const authStore = useAuthStore();

const defaultImage = '/images/default-restaurant.jpg';
const isFavorited = ref(false); // 這裡應該從用戶收藏列表中獲取

// 計算屬性
const truncateAddress = (address) => {
  if (!address) return '';
  return address.length > 30 ? address.substring(0, 30) + '...' : address;
};

const getPriceRangeText = (priceRange) => {
  const ranges = {
    1: '$',
    2: '$$',
    3: '$$$',
    4: '$$$$'
  };
  return ranges[priceRange] || '價格未定';
};

// 方法
const handleClick = () => {
  emit('click', props.restaurant);
};

const handleImageError = (event) => {
  event.target.src = defaultImage;
};

const viewDetails = () => {
  router.push(`/restaurants/${props.restaurant.id}`);
};

const makeReservation = () => {
  if (!authStore.isAuthenticated) {
    // 未登入用戶提示登入
    router.push({
      name: 'Login',
      query: { redirect: `/reservation/${props.restaurant.id}` }
    });
    return;
  }
  
  router.push(`/reservation/${props.restaurant.id}`);
  emit('reservation', props.restaurant);
};

const toggleFavorite = () => {
  if (!authStore.isAuthenticated) {
    // 未登入用戶提示登入
    router.push({ name: 'Login' });
    return;
  }
  
  isFavorited.value = !isFavorited.value;
  emit('favorite', {
    restaurant: props.restaurant,
    isFavorited: isFavorited.value
  });
};
</script>

<style scoped>
.restaurant-card {
  background: #fff;
  border-radius: 12px;
  overflow: hidden;
  box-shadow: 0 4px 12px rgba(0, 0, 0, 0.1);
  transition: all 0.3s ease;
  cursor: pointer;
  height: 100%;
  display: flex;
  flex-direction: column;
}

.restaurant-card:hover {
  transform: translateY(-4px);
  box-shadow: 0 8px 25px rgba(0, 0, 0, 0.15);
}

.card-image-container {
  position: relative;
  height: 200px;
  overflow: hidden;
}

.card-image {
  width: 100%;
  height: 100%;
  object-fit: cover;
  transition: transform 0.3s ease;
}

.restaurant-card:hover .card-image {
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

.rating-badge {
  background: rgba(255, 193, 7, 0.9);
  color: #fff;
  padding: 4px 8px;
  border-radius: 12px;
  font-size: 0.85rem;
  font-weight: bold;
  display: flex;
  align-items: center;
  gap: 4px;
}

.category-badge {
  background: rgba(0, 123, 255, 0.9);
  color: #fff;
  padding: 4px 8px;
  border-radius: 12px;
  font-size: 0.8rem;
  font-weight: 500;
}

.card-content {
  padding: 16px;
  flex: 1;
  display: flex;
  flex-direction: column;
}

.restaurant-name {
  font-size: 1.2rem;
  font-weight: 600;
  margin-bottom: 12px;
  color: #333;
  line-height: 1.3;
}

.restaurant-info {
  margin-bottom: 12px;
}

.info-item {
  display: flex;
  align-items: center;
  gap: 8px;
  margin-bottom: 6px;
  font-size: 0.9rem;
  color: #666;
}

.info-item i {
  width: 14px;
  color: #007bff;
}

.restaurant-features {
  display: flex;
  flex-wrap: wrap;
  gap: 6px;
  margin-bottom: 16px;
}

.feature-tag {
  background: #f8f9fa;
  color: #495057;
  padding: 4px 8px;
  border-radius: 8px;
  font-size: 0.75rem;
  font-weight: 500;
}

.card-actions {
  display: flex;
  gap: 8px;
  margin-top: auto;
  flex-wrap: wrap;
}

.btn {
  flex: 1;
  min-width: 0;
  font-size: 0.85rem;
  padding: 6px 12px;
  border-radius: 6px;
  transition: all 0.2s ease;
}

.favorite-btn {
  flex: 0 0 auto;
  width: 36px;
  padding: 6px;
  display: flex;
  align-items: center;
  justify-content: center;
}

.favorite-btn.favorited {
  background-color: #dc3545;
  border-color: #dc3545;
  color: #fff;
}

.favorite-btn.favorited:hover {
  background-color: #c82333;
  border-color: #bd2130;
}

.btn-primary {
  background: linear-gradient(45deg, #007bff, #0056b3);
  border: none;
}

.btn-primary:hover {
  background: linear-gradient(45deg, #0056b3, #004085);
  transform: translateY(-1px);
}

.btn-outline-primary:hover {
  transform: translateY(-1px);
}

@media (max-width: 768px) {
  .card-image-container {
    height: 160px;
  }
  
  .restaurant-name {
    font-size: 1.1rem;
  }
  
  .card-actions {
    flex-direction: column;
  }
  
  .btn {
    flex: none;
  }
  
  .favorite-btn {
    align-self: flex-end;
    width: auto;
    padding: 6px 12px;
  }
}

@media (max-width: 576px) {
  .card-content {
    padding: 12px;
  }
  
  .restaurant-name {
    font-size: 1rem;
  }
  
  .info-item {
    font-size: 0.85rem;
  }
}
</style>