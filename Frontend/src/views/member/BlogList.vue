<template>
  <div class="blog-profile-page">
    <!-- 背景和個人資訊區塊 -->
    <div class="profile-header">
      <div class="profile-background">
        <div class="profile-overlay">
          <div class="profile-content">
            <div class="profile-avatar">
              <el-avatar :size="120" :src="userProfile.avatar || '/images/default-avatar.jpg'" />
            </div>
            <div class="profile-info">
              <h1 class="profile-name">{{ userProfile.nickname || '美食獵人' }}</h1>
              <p class="profile-title">{{ userProfile.title || '美食獵人吃喝巡邏' }}</p>
              <div class="profile-stats">
                <span class="stat-item">
                  <i class="fas fa-comment"></i>
                  {{ userProfile.commentCount || 0 }} 則評論
                </span>
                <span class="stat-item">
                  <i class="fas fa-eye"></i>
                  {{ userProfile.viewCount || 0 }} 次瀏覽
                </span>
                <span class="stat-item">
                  <i class="fas fa-heart"></i>
                  {{ userProfile.likeCount || 0 }} 個讚
                </span>
              </div>
            </div>
          </div>
        </div>
      </div>
    </div>

    <!-- 主要內容區塊 -->
    <div class="main-content">
      <div class="content-grid">
        <!-- 左側：統計和圖表 -->
        <div class="left-panel">
          <!-- 餐廳類型圓餅圖 -->
          <el-card class="chart-card" shadow="hover">
            <template #header>
              <div class="card-header">
                <h3>最喜歡的餐廳類型</h3>
              </div>
            </template>
            <div class="chart-container">
              <div class="pie-chart">
                <div class="chart-item" v-for="(item, index) in restaurantTypes" :key="index">
                  <div class="chart-color" :style="{ backgroundColor: item.color }"></div>
                  <div class="chart-info">
                    <span class="chart-label">{{ item.name }}</span>
                    <span class="chart-value">{{ item.count }} 間</span>
                  </div>
                </div>
              </div>
            </div>
          </el-card>
        </div>

        <!-- 右側：過往評論列表 -->
        <div class="right-panel">
          <el-card class="blog-list-card" shadow="hover">
            <template #header>
              <div class="card-header">
                <h3>過往評論</h3>
              </div>
            </template>
            
            <div v-if="loading" class="loading-container">
              <el-skeleton :rows="3" animated />
            </div>
            <div v-else-if="error" class="error-container">
              <el-result icon="error" :title="error" :sub-title="'請稍後再試或聯繫客服'">
                <template #extra>
                  <el-button type="primary" @click="fetchBlogs">重新載入</el-button>
                </template>
              </el-result>
            </div>
            <div v-else-if="blogs.length === 0" class="empty-container">
              <el-empty description="尚無評論紀錄" :image-size="120" />
            </div>
            <div v-else class="blogs-list">
              <div v-for="blog in blogs" :key="blog.id" class="blog-item">
                <div class="blog-header">
                  <h4 class="blog-title">{{ blog.title }}</h4>
                  <span class="blog-date">{{ formatDate(blog.date) }}</span>
                </div>
                <div class="blog-restaurant">
                  <i class="fas fa-utensils"></i>
                  {{ blog.restaurantName }}
                </div>
                <div class="blog-rating">
                  <el-rate v-model="blog.rating" disabled size="small" />
                  <span class="rating-text">{{ blog.rating }} 分</span>
                </div>
                <div class="blog-summary">{{ blog.summary }}</div>
                <div class="blog-actions">
                  <el-button type="primary" size="small" @click="goToBlog(blog)">
                    <i class="fas fa-external-link-alt"></i>
                    查看餐廳
                  </el-button>
                </div>
              </div>
            </div>
          </el-card>
        </div>
      </div>
    </div>
  </div>
</template>

<script setup>
import { ref, onMounted } from 'vue';
import { ElMessage } from 'element-plus';
import { useRouter } from 'vue-router';
import commentApi from '@/api/comment';
import { useAuthStore } from '@/stores/auth';

const router = useRouter();
const authStore = useAuthStore();

// 用戶資料
const userProfile = ref({
  nickname: '美食獵人',
  title: '美食獵人吃喝巡邏',
  avatar: '/images/default-avatar.jpg',
  commentCount: 0,
  viewCount: 0,
  likeCount: 0
});

// 餐廳類型統計
const restaurantTypes = ref([
  { name: '居酒屋', count: 45, color: '#FF6B6B' },
  { name: '咖啡店', count: 32, color: '#4ECDC4' },
  { name: '拉麵', count: 28, color: '#45B7D1' },
  { name: '義大利料理', count: 22, color: '#96CEB4' },
  { name: '海鮮', count: 18, color: '#FFEAA7' },
  { name: '其他', count: 35, color: '#DDA0DD' }
]);

// 過往評論（使用評論數據）
const blogs = ref([]);

const loading = ref(false);
const error = ref(null);

// 載入評論數據
const fetchBlogs = async () => {
  loading.value = true;
  error.value = null;
  
  try {
    const response = await commentApi.getMyComments();
    const comments = response.data || [];
    
    // 過濾掉下架的評論，只顯示已通過審核和待審核的評論
    const filteredComments = comments.filter(comment => comment.state !== false);
    
    // 更新用戶統計數據（只計算顯示的評論）
    userProfile.value.commentCount = filteredComments.length;
    userProfile.value.viewCount = filteredComments.reduce((sum, comment) => sum + (comment.good || 0), 0);
    userProfile.value.likeCount = filteredComments.reduce((sum, comment) => sum + (comment.good || 0), 0);
    
    // 轉換評論為顯示格式
    blogs.value = filteredComments.map(comment => ({
      id: comment.commentId,
      title: comment.title,
      summary: comment.content.length > 100 ? comment.content.substring(0, 100) + '...' : comment.content,
      date: comment.commentDate,
      restaurantName: comment.restaurantName,
      restaurantId: comment.restaurantId,
      rating: Math.round((comment.environmentStar + comment.foodStar + comment.serviceStar) / 3),
      state: comment.state,
      stateReason: comment.stateReason,
      photos: comment.photos || []
    }));
    

    
  } catch (err) {
    console.error('載入評論失敗:', err);
    error.value = '載入評論失敗，請稍後再試';
    ElMessage.error('載入評論失敗');
  } finally {
    loading.value = false;
  }
};

const goToBlog = (blog) => {
  // 導向餐廳詳情頁面，顯示該評論
  router.push(`/restaurants/${blog.restaurantId}#comment`);
};

const formatDate = (date) => {
  if (!date) return '';
  return new Date(date).toLocaleDateString('zh-TW', {
    year: 'numeric',
    month: 'long',
    day: 'numeric'
  });
};

onMounted(() => {
  fetchBlogs();
});
</script>

<style scoped>
.blog-profile-page {
  min-height: 100vh;
  background-color: #f5f5f5;
  margin-top: 60px; /* 為頂部導覽列留出空間 */
  padding-top: 0px; /* 增加上方間距，避免覆蓋 */
}

/* 個人資料區塊 */
.profile-header {
  position: relative;
  height: 300px;
  overflow: hidden;
}

.profile-background {
  width: 100%;
  height: 100%;
  background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
  position: relative;
}

.profile-overlay {
  position: absolute;
  top: 0;
  left: 0;
  right: 0;
  bottom: 0;
  background: rgba(0, 0, 0, 0.3);
  display: flex;
  align-items: center;
  justify-content: center;
}

.profile-content {
  text-align: center;
  color: white;
}

.profile-avatar {
  margin-bottom: 20px;
}

.profile-name {
  font-size: 2.5rem;
  font-weight: bold;
  margin: 0 0 10px 0;
  text-shadow: 2px 2px 4px rgba(0, 0, 0, 0.5);
}

.profile-title {
  font-size: 1.2rem;
  margin: 0 0 20px 0;
  opacity: 0.9;
}

.profile-stats {
  display: flex;
  justify-content: center;
  gap: 30px;
}

.stat-item {
  display: flex;
  align-items: center;
  gap: 8px;
  font-size: 1rem;
}

.stat-item i {
  font-size: 1.2rem;
}

/* 主要內容區塊 */
.main-content {
  max-width: 1200px;
  margin: 30px auto 0; /* 改為正值，讓內容往下推 */
  padding: 0 20px;
  position: relative;
  z-index: 10;
}

.content-grid {
  display: grid;
  grid-template-columns: 1fr 2fr;
  gap: 30px;
}

/* 左側面板 */
.left-panel {
  display: flex;
  flex-direction: column;
  gap: 20px;
}

.chart-card {
  border-radius: 12px;
}

.card-header h3 {
  margin: 0;
  font-size: 1.2rem;
  font-weight: 600;
  color: #2d3a4b;
}

/* 圓餅圖樣式 */
.chart-container {
  padding: 20px 0;
}

.pie-chart {
  display: flex;
  flex-direction: column;
  gap: 12px;
}

.chart-item {
  display: flex;
  align-items: center;
  gap: 12px;
  padding: 8px 0;
}

.chart-color {
  width: 20px;
  height: 20px;
  border-radius: 50%;
  flex-shrink: 0;
}

.chart-info {
  display: flex;
  justify-content: space-between;
  align-items: center;
  flex: 1;
}

.chart-label {
  font-weight: 500;
  color: #2d3a4b;
}

.chart-value {
  color: #666;
  font-size: 0.9rem;
}



/* 右側面板 */
.right-panel {
  display: flex;
  flex-direction: column;
}

.blog-list-card {
  border-radius: 12px;
}

.blogs-list {
  display: flex;
  flex-direction: column;
  gap: 20px;
}

.blog-item {
  padding: 20px;
  border: 1px solid #e8e8e8;
  border-radius: 8px;
  background-color: white;
  transition: box-shadow 0.2s ease;
}

.blog-item:hover {
  box-shadow: 0 4px 12px rgba(0, 0, 0, 0.1);
}

.blog-header {
  display: flex;
  justify-content: space-between;
  align-items: center;
  margin-bottom: 10px;
}

.blog-title {
  font-size: 1.3rem;
  font-weight: 600;
  color: #2d3a4b;
  margin: 0;
}

.blog-date {
  color: #888;
  font-size: 0.9rem;
}

.blog-restaurant {
  color: #666;
  font-size: 0.9rem;
  margin-bottom: 8px;
  display: flex;
  align-items: center;
  gap: 5px;
}

.blog-restaurant i {
  color: #ff6b6b;
}

.blog-rating {
  display: flex;
  align-items: center;
  gap: 8px;
  margin-bottom: 10px;
}

.rating-text {
  color: #666;
  font-size: 0.9rem;
}

.blog-summary {
  color: #555;
  font-size: 0.95rem;
  line-height: 1.5;
  margin-bottom: 15px;
}

.blog-actions {
  text-align: right;
}

/* 審核狀態樣式 */
.review-status {
  margin-top: 10px;
  margin-bottom: 10px;
}

.status-item {
  display: flex;
  align-items: center;
  gap: 10px;
}

.review-reason {
  color: #f56c6c;
  font-size: 0.9rem;
  font-style: italic;
}

/* 響應式設計 */
@media (max-width: 768px) {
  .content-grid {
    grid-template-columns: 1fr;
  }
  
  .profile-name {
    font-size: 2rem;
  }
  
  .profile-stats {
    flex-direction: column;
    gap: 15px;
  }
  
  .main-content {
    margin-top: -30px;
    padding: 0 15px;
  }
}

/* 載入和錯誤狀態 */
.loading-container,
.error-container,
.empty-container {
  padding: 40px 20px;
  text-align: center;
}
</style> 