<template>
  <div class="restaurant-photos">
    <div class="photos-container">
      <!-- 照片網格 -->
      <div class="photos-grid">
        <div v-for="(photo, index) in photos" :key="index" class="photo-item" :class="{ 'featured': index === 0 }"
          @click="openLightbox(index)">
          <img :src="photo.url" :alt="photo.alt || `${restaurant.name} 照片 ${index + 1}`" class="photo-image" />
          <div class="photo-overlay">
            <i class="fas fa-search-plus"></i>
          </div>
          <div v-if="photo.category" class="photo-category">
            {{ photo.category }}
          </div>
        </div>
      </div>

      <!-- 照片分類篩選 -->
      <div class="photo-filters">
        <el-button-group>
          <el-button :type="selectedCategory === 'all' ? 'primary' : ''" @click="filterByCategory('all')">
            全部 ({{ totalPhotos }})
          </el-button>
          <el-button v-for="category in categories" :key="category.key"
            :type="selectedCategory === category.key ? 'primary' : ''" @click="filterByCategory(category.key)">
            {{ category.name }} ({{ category.count }})
          </el-button>
        </el-button-group>
      </div>

      <!-- 上傳照片按鈕 (會員功能) -->
      <div v-if="canUpload" class="upload-section">
        <el-button type="primary" @click="showUploadDialog = true">
          <i class="fas fa-camera me-2"></i>
          上傳照片
        </el-button>
      </div>
    </div>

    <!-- 照片燈箱 -->
    <el-dialog v-model="showLightbox" :show-close="false" :modal="true" width="90%" class="photo-lightbox"
      @close="closeLightbox">
      <div class="lightbox-content">
        <div class="lightbox-header">
          <div class="photo-info">
            <h3>{{ currentPhoto?.title || `照片 ${currentPhotoIndex + 1}` }}</h3>
            <p v-if="currentPhoto?.description">{{ currentPhoto.description }}</p>
            <div class="photo-meta">
              <span v-if="currentPhoto?.category" class="category">
                {{ getCategoryName(currentPhoto.category) }}
              </span>
              <span v-if="currentPhoto?.uploadedBy" class="uploader">
                由 {{ currentPhoto.uploadedBy }} 上傳
              </span>
              <span v-if="currentPhoto?.uploadedAt" class="upload-date">
                {{ formatDate(currentPhoto.uploadedAt) }}
              </span>
            </div>
          </div>
          <div class="lightbox-controls">
            <el-button circle @click="previousPhoto">
              <i class="fas fa-chevron-left"></i>
            </el-button>
            <span class="photo-counter">
              {{ currentPhotoIndex + 1 }} / {{ filteredPhotos.length }}
            </span>
            <el-button circle @click="nextPhoto">
              <i class="fas fa-chevron-right"></i>
            </el-button>
            <el-button circle @click="closeLightbox">
              <i class="fas fa-times"></i>
            </el-button>
          </div>
        </div>

        <div class="lightbox-image-container">
          <img :src="currentPhoto?.url" :alt="currentPhoto?.alt" class="lightbox-image" />
        </div>

        <div class="lightbox-thumbnails">
          <div v-for="(photo, index) in filteredPhotos" :key="index" class="thumbnail"
            :class="{ active: index === currentPhotoIndex }" @click="currentPhotoIndex = index">
            <img :src="photo.thumbnail || photo.url" :alt="photo.alt" />
          </div>
        </div>
      </div>
    </el-dialog>

    <!-- 上傳照片對話框 -->
    <el-dialog v-model="showUploadDialog" title="上傳照片" width="500px">
      <PhotoUploadForm :restaurant-id="restaurant.id" @success="handleUploadSuccess"
        @cancel="showUploadDialog = false" />
    </el-dialog>
  </div>
</template>

<script setup>
import { ref, computed, onMounted } from 'vue';
import { useAuthStore } from '@/stores/auth';
import { ElButton, ElButtonGroup, ElDialog, ElMessage } from 'element-plus';
import PhotoUploadForm from '@/components/customer/photo/PhotoUploadForm.vue';

const props = defineProps({
  restaurant: {
    type: Object,
    required: true
  }
});

const authStore = useAuthStore();

// 響應式資料
const selectedCategory = ref('all');
const showLightbox = ref(false);
const showUploadDialog = ref(false);
const currentPhotoIndex = ref(0);

const allPhotos = ref([
  {
    id: 1,
    url: '/images/restaurant/exterior1.jpg',
    thumbnail: '/images/restaurant/exterior1_thumb.jpg',
    alt: '餐廳外觀',
    category: 'exterior',
    title: '餐廳外觀',
    description: '位於台北101的餐廳入口',
    uploadedBy: '餐廳管理員',
    uploadedAt: new Date('2024-01-15')
  },
  {
    id: 2,
    url: '/images/restaurant/interior1.jpg',
    thumbnail: '/images/restaurant/interior1_thumb.jpg',
    alt: '用餐環境',
    category: 'interior',
    title: '用餐環境',
    description: '寬敞舒適的用餐空間',
    uploadedBy: '會員A',
    uploadedAt: new Date('2024-02-10')
  },
  {
    id: 3,
    url: '/images/restaurant/food1.jpg',
    thumbnail: '/images/restaurant/food1_thumb.jpg',
    alt: '招牌料理',
    category: 'food',
    title: '招牌牛排',
    description: '精選澳洲和牛，口感鮮嫩',
    uploadedBy: '會員B',
    uploadedAt: new Date('2024-02-20')
  },
  {
    id: 4,
    url: '/images/restaurant/food2.jpg',
    thumbnail: '/images/restaurant/food2_thumb.jpg',
    alt: '甜點',
    category: 'food',
    title: '手工甜點',
    description: '主廚特製提拉米蘇',
    uploadedBy: '會員C',
    uploadedAt: new Date('2024-03-01')
  },
  {
    id: 5,
    url: '/images/restaurant/interior2.jpg',
    thumbnail: '/images/restaurant/interior2_thumb.jpg',
    alt: '包廂環境',
    category: 'interior',
    title: 'VIP包廂',
    description: '適合商務聚餐的私人包廂',
    uploadedBy: '餐廳管理員',
    uploadedAt: new Date('2024-03-05')
  }
]);

const categories = ref([
  { key: 'exterior', name: '外觀', count: 0 },
  { key: 'interior', name: '環境', count: 0 },
  { key: 'food', name: '料理', count: 0 },
  { key: 'menu', name: '菜單', count: 0 }
]);

// 計算屬性
const photos = computed(() => {
  return selectedCategory.value === 'all'
    ? allPhotos.value
    : allPhotos.value.filter(photo => photo.category === selectedCategory.value);
});

const filteredPhotos = computed(() => photos.value);

const totalPhotos = computed(() => allPhotos.value.length);

const currentPhoto = computed(() => filteredPhotos.value[currentPhotoIndex.value]);

const canUpload = computed(() => authStore.isAuthenticated);

// 方法
const filterByCategory = (category) => {
  selectedCategory.value = category;
  currentPhotoIndex.value = 0;
};

const openLightbox = (index) => {
  currentPhotoIndex.value = index;
  showLightbox.value = true;
};

const closeLightbox = () => {
  showLightbox.value = false;
};

const previousPhoto = () => {
  if (currentPhotoIndex.value > 0) {
    currentPhotoIndex.value--;
  } else {
    currentPhotoIndex.value = filteredPhotos.value.length - 1;
  }
};

const nextPhoto = () => {
  if (currentPhotoIndex.value < filteredPhotos.value.length - 1) {
    currentPhotoIndex.value++;
  } else {
    currentPhotoIndex.value = 0;
  }
};

const getCategoryName = (categoryKey) => {
  const category = categories.value.find(cat => cat.key === categoryKey);
  return category ? category.name : categoryKey;
};

const formatDate = (date) => {
  return new Date(date).toLocaleDateString('zh-TW');
};

const handleUploadSuccess = () => {
  showUploadDialog.value = false;
  ElMessage.success('照片上傳成功！');
  // 重新載入照片列表
  loadPhotos();
};

const loadPhotos = async () => {
  try {
    // 這裡應該調用 API 載入照片
    // const response = await photoApi.getRestaurantPhotos(props.restaurant.id);
    // allPhotos.value = response.data;

    // 更新分類計數
    updateCategoryCounts();
  } catch (error) {
    console.error('載入照片失敗:', error);
  }
};

const updateCategoryCounts = () => {
  categories.value.forEach(category => {
    category.count = allPhotos.value.filter(photo => photo.category === category.key).length;
  });
};

// 鍵盤事件處理
const handleKeydown = (event) => {
  if (!showLightbox.value) return;

  switch (event.key) {
    case 'ArrowLeft':
      previousPhoto();
      break;
    case 'ArrowRight':
      nextPhoto();
      break;
    case 'Escape':
      closeLightbox();
      break;
  }
};

// 生命週期
onMounted(() => {
  loadPhotos();

  // 添加鍵盤事件監聽
  document.addEventListener('keydown', handleKeydown);
});

// 清理事件監聽
onUnmounted(() => {
  document.removeEventListener('keydown', handleKeydown);
});
</script>

<style scoped>
.restaurant-photos {
  padding: 40px;
  background: white;
}

.photos-grid {
  display: grid;
  grid-template-columns: repeat(auto-fill, minmax(300px, 1fr));
  gap: 20px;
  margin-bottom: 30px;
}

.photo-item {
  position: relative;
  aspect-ratio: 4/3;
  border-radius: 12px;
  overflow: hidden;
  cursor: pointer;
  transition: all 0.3s ease;
}

.photo-item:hover {
  transform: translateY(-4px);
  box-shadow: 0 8px 25px rgba(0, 0, 0, 0.15);
}

.photo-item.featured {
  grid-column: span 2;
  grid-row: span 2;
}

.photo-image {
  width: 100%;
  height: 100%;
  object-fit: cover;
  transition: transform 0.3s ease;
}

.photo-item:hover .photo-image {
  transform: scale(1.05);
}

.photo-overlay {
  position: absolute;
  top: 0;
  left: 0;
  right: 0;
  bottom: 0;
  background: rgba(0, 0, 0, 0.5);
  display: flex;
  align-items: center;
  justify-content: center;
  opacity: 0;
  transition: opacity 0.3s ease;
  color: white;
  font-size: 24px;
}

.photo-item:hover .photo-overlay {
  opacity: 1;
}

.photo-category {
  position: absolute;
  top: 12px;
  left: 12px;
  background: rgba(0, 0, 0, 0.7);
  color: white;
  padding: 4px 8px;
  border-radius: 4px;
  font-size: 12px;
}

.photo-filters {
  display: flex;
  justify-content: center;
  margin-bottom: 30px;
}

.upload-section {
  text-align: center;
  padding: 20px;
  border: 2px dashed #dcdfe6;
  border-radius: 8px;
  background: #fafafa;
}

/* 燈箱樣式 */
.photo-lightbox :deep(.el-dialog) {
  background: #000;
  border-radius: 0;
}

.photo-lightbox :deep(.el-dialog__body) {
  padding: 0;
}

.lightbox-content {
  height: 90vh;
  display: flex;
  flex-direction: column;
}

.lightbox-header {
  display: flex;
  justify-content: space-between;
  align-items: center;
  padding: 20px;
  background: rgba(0, 0, 0, 0.8);
  color: white;
}

.photo-info h3 {
  margin: 0 0 8px 0;
  font-size: 18px;
}

.photo-info p {
  margin: 0 0 8px 0;
  opacity: 0.8;
}

.photo-meta {
  display: flex;
  gap: 16px;
  font-size: 12px;
  opacity: 0.6;
}

.lightbox-controls {
  display: flex;
  align-items: center;
  gap: 12px;
}

.photo-counter {
  color: white;
  font-size: 14px;
}

.lightbox-image-container {
  flex: 1;
  display: flex;
  align-items: center;
  justify-content: center;
  padding: 20px;
}

.lightbox-image {
  max-width: 100%;
  max-height: 100%;
  object-fit: contain;
}

.lightbox-thumbnails {
  display: flex;
  gap: 8px;
  padding: 20px;
  background: rgba(0, 0, 0, 0.8);
  overflow-x: auto;
  justify-content: center;
}

.thumbnail {
  width: 60px;
  height: 45px;
  border-radius: 4px;
  overflow: hidden;
  cursor: pointer;
  opacity: 0.6;
  transition: opacity 0.3s ease;
  border: 2px solid transparent;
}

.thumbnail:hover,
.thumbnail.active {
  opacity: 1;
  border-color: #409EFF;
}

.thumbnail img {
  width: 100%;
  height: 100%;
  object-fit: cover;
}

@media (max-width: 768px) {
  .restaurant-photos {
    padding: 20px;
  }

  .photos-grid {
    grid-template-columns: repeat(auto-fill, minmax(250px, 1fr));
    gap: 15px;
  }

  .photo-item.featured {
    grid-column: span 1;
    grid-row: span 1;
  }

  .lightbox-header {
    flex-direction: column;
    align-items: flex-start;
    gap: 16px;
  }

  .lightbox-thumbnails {
    padding: 10px;
  }

  .thumbnail {
    width: 50px;
    height: 38px;
  }
}
</style>