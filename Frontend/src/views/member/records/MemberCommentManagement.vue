<template>
    <div class="comment-management-content">
      <!-- 頁面標題區域 -->
      <div class="page-hero">
        <div class="hero-content">
          <div class="hero-icon">
            <el-icon size="48" color="#409EFF"><ChatDotRound /></el-icon>
          </div>
          <div class="hero-text">
            <h1 class="hero-title">我的評論管理</h1>
            <p class="hero-subtitle">管理您發布的所有餐廳評論，分享美食體驗</p>
          </div>
          <div class="hero-stats" v-if="!loading && comments && comments.length > 0">
            <div class="stat-item">
              <span class="stat-number">{{ comments.length }}</span>
              <span class="stat-label">總評論數</span>
            </div>
            <div class="stat-item">
              <span class="stat-number">{{ approvedCommentsCount }}</span>
              <span class="stat-label">已通過</span>
            </div>
          </div>
        </div>
      </div>

      <el-card class="page-card responsive-card" shadow="hover">
        <template #header>
          <div class="page-header">
            <div class="header-left">
              <h2>評論列表</h2>
              <p class="page-description">查看和管理您的所有評論</p>
            </div>
            <div class="header-actions" v-if="!loading && comments && comments.length > 0">
              <el-button type="primary" :icon="Refresh" @click="fetchMyComments" :loading="loading">
                重新整理
              </el-button>
            </div>
          </div>
        </template>

        <!-- 載入狀態 -->
        <div v-if="loading" class="loading-container">
          <el-skeleton :rows="3" animated />
          <div class="loading-text">
            <el-icon class="is-loading"><Loading /></el-icon>
            <span>載入中...</span>
          </div>
        </div>

        <!-- 錯誤狀態 -->
        <div v-else-if="error" class="error-container">
          <el-result icon="error" :title="error" :sub-title="'請稍後再試或聯繫客服'">
            <template #extra>
              <el-button type="primary" @click="fetchMyComments">重新載入</el-button>
            </template>
          </el-result>
        </div>

        <!-- 空狀態 -->
        <div v-else-if="!comments || comments.length === 0" class="empty-container">
          <el-empty description="尚無評論紀錄" :image-size="120">
            <template #image>
              <el-icon size="120" color="var(--el-color-info)"><ChatDotRound /></el-icon>
            </template>
            <template #description>
              <p>您還沒有發布任何評論</p>
              <p class="empty-tip">快去餐廳用餐並分享您的體驗吧！</p>
            </template>
          </el-empty>
        </div>

        <!-- 評論列表 -->
        <div v-else class="comments-list">
          <el-card 
            v-for="comment in comments" 
            :key="comment.commentId" 
            class="comment-card"
            shadow="hover"
          >
            <div class="comment-header">
              <div class="restaurant-info">
                <div class="restaurant-badge">
                  <el-icon><Shop /></el-icon>
                  <span>{{ comment.restaurantName || '未知餐廳' }}</span>
                </div>
                <h3 class="comment-title">{{ comment.title }}</h3>
              </div>
              <div class="comment-actions">
                <el-button 
                  type="primary" 
                  size="small" 
                  :icon="Edit"
                  @click="editComment(comment)"
                  class="action-btn edit-btn"
                >
                  編輯
                </el-button>
                <el-button 
                  type="danger" 
                  size="small" 
                  :icon="Delete"
                  @click="handleDeleteComment(comment.commentId)"
                  class="action-btn delete-btn"
                >
                  刪除
                </el-button>
              </div>
            </div>

            <div class="comment-content">
              <div class="content-text">
                <p>{{ comment.content }}</p>
              </div>
            </div>
            
            <div v-if="comment.photos && comment.photos.length" class="comment-photos">
              <div class="photos-header">
                <el-icon><Picture /></el-icon>
                <span>評論圖片 ({{ comment.photos.length }})</span>
              </div>
              <div class="photos-grid">
                <el-image
                  v-for="(photo, idx) in comment.photos"
                  :key="idx"
                  :src="photo.photoUrl"
                  :preview-src-list="comment.photos.map(p => p.photoUrl)"
                  :initial-index="idx"
                  fit="cover"
                  class="comment-photo"
                  lazy
                />
              </div>
            </div>

            <div class="comment-ratings">
              <div class="ratings-header">
                <el-icon><Star /></el-icon>
                <span>評分詳情</span>
              </div>
              <div class="ratings-grid">
                <div class="rating-item">
                  <div class="rating-label">
                    <el-icon><House /></el-icon>
                    <span>環境</span>
                  </div>
                  <el-rate 
                    v-model="comment.environmentStar" 
                    disabled 
                    size="small"
                    show-score
                    class="rating-stars"
                  />
                </div>
                <div class="rating-item">
                  <div class="rating-label">
                    <el-icon><Food /></el-icon>
                    <span>餐點</span>
                  </div>
                  <el-rate 
                    v-model="comment.foodStar" 
                    disabled 
                    size="small"
                    show-score
                    class="rating-stars"
                  />
                </div>
                <div class="rating-item">
                  <div class="rating-label">
                    <el-icon><Service /></el-icon>
                    <span>服務</span>
                  </div>
                  <el-rate 
                    v-model="comment.serviceStar" 
                    disabled 
                    size="small"
                    show-score
                    class="rating-stars"
                  />
                </div>
              </div>
            </div>

            <!-- 審核狀態顯示 -->
            <div class="review-status-section" :class="getReviewStatusClass(comment.state)">
              <div class="review-status">
                <el-tag 
                  :type="getReviewStatusType(comment.state)" 
                  size="small"
                  class="status-tag"
                >
                  {{ getReviewStatusText(comment.state) }}
                </el-tag>
              </div>
              <div v-if="comment.stateReason" class="review-reason-container">
                <div class="reason-icon">
                  <el-icon><UserFilled /></el-icon>
                </div>
                <div class="reason-content">
                  <div class="reason-label">審核理由</div>
                  <div class="reason-text">{{ comment.stateReason }}</div>
                </div>
              </div>
            </div>

            <div class="comment-footer">
              <div class="comment-date">
                <el-icon><Calendar /></el-icon>
                <span>{{ formatDate(comment.commentDate) }}</span>
              </div>
            </div>
          </el-card>
        </div>
      </el-card>
    </div>

    <!-- 編輯評論對話框 (預留功能) -->
    <el-dialog
      v-model="editDialogVisible"
      title="編輯評論"
      width="600px"
      :before-close="handleEditDialogClose"
    >
      <!-- 下架評論編輯提示 -->
      <div v-if="editingComment.state === false" class="edit-notice">
        <el-alert
          title="重新提交審核"
          type="info"
          :closable="false"
          show-icon
        >
          <template #default>
            此評論因「{{ editingComment.stateReason }}」被下架。修改後將重新提交審核。
          </template>
        </el-alert>
      </div>
      <el-form
        ref="editFormRef"
        :model="editingComment"
        :rules="editFormRules"
        label-width="80px"
      >
        <el-form-item label="標題" prop="title">
          <el-input v-model="editingComment.title" placeholder="請輸入評論標題" />
        </el-form-item>
        
        <el-form-item label="內容" prop="content">
          <el-input
            v-model="editingComment.content"
            type="textarea"
            :rows="4"
            placeholder="請輸入評論內容"
          />
        </el-form-item>

        <el-form-item label="環境" prop="environmentStar">
          <el-rate v-model="editingComment.environmentStar" show-score />
        </el-form-item>

        <el-form-item label="餐點" prop="foodStar">
          <el-rate v-model="editingComment.foodStar" show-score />
        </el-form-item>

        <el-form-item label="服務" prop="serviceStar">
          <el-rate v-model="editingComment.serviceStar" show-score />
        </el-form-item>

        <!-- 圖片管理區域 -->
        <el-form-item label="圖片" prop="photos">
          <div class="edit-photos-section">
            <!-- 現有圖片顯示 -->
            <div v-if="editingComment.photos && editingComment.photos.length > 0" class="current-photos">
              <div class="photos-header">
                <el-icon><Picture /></el-icon>
                <span>現有圖片 ({{ editingComment.photos.length }})</span>
              </div>
              <div class="photos-grid">
                <div 
                  v-for="(photo, index) in editingComment.photos" 
                  :key="index"
                  class="photo-item"
                >
                  <el-image
                    :src="photo.photoUrl"
                    fit="cover"
                    class="edit-photo"
                    :preview-src-list="editingComment.photos.map(p => p.photoUrl)"
                    :initial-index="index"
                  />
                  <div class="photo-actions">
                    <el-button 
                      type="danger" 
                      size="small" 
                      circle
                      @click="removePhoto(index)"
                      class="remove-photo-btn"
                    >
                      <el-icon><Delete /></el-icon>
                    </el-button>
                  </div>
                </div>
              </div>
            </div>

            <!-- 新增圖片上傳 -->
            <div class="upload-section">
              <el-upload
                ref="uploadRef"
                :action="uploadAction"
                :headers="uploadHeaders"
                :data="uploadData"
                :before-upload="beforeUpload"
                :on-success="onUploadSuccess"
                :on-error="onUploadError"
                :show-file-list="false"
                accept="image/*"
                multiple
                class="photo-upload"
              >
                <div class="upload-trigger">
                  <el-icon size="32"><Plus /></el-icon>
                </div>
              </el-upload>
            </div>

            <!-- 圖片提示 -->
            <div class="upload-tips">
              <el-alert
                title="圖片上傳提示"
                type="info"
                :closable="false"
                show-icon
              >
                <template #default>
                  <ul>
                    <li>最多可上傳 5 張圖片</li>
                    <li>圖片將重新提交審核</li>
                    <li>請確保圖片內容符合規範</li>
                  </ul>
                </template>
              </el-alert>
            </div>
          </div>
        </el-form-item>
      </el-form>

      <template #footer>
        <div class="dialog-footer">
          <el-button @click="editDialogVisible = false">取消</el-button>
          <el-button type="primary" @click="saveCommentChanges" :loading="saving">
            儲存
          </el-button>
        </div>
      </template>
    </el-dialog>
</template>

<script setup>
import { ref, onMounted, computed } from 'vue';
import { ElMessage, ElMessageBox } from 'element-plus';
import { 
  Loading, 
  ChatDotRound, 
  Delete, 
  Clock, 
  Edit,
  UserFilled,
  Refresh,
  Shop,
  Picture,
  Star,
  House,
  Food,
  Service,
  Plus,
  Calendar
} from '@element-plus/icons-vue';
import commentApi from '@/api/comment';
import { useAuthStore } from '@/stores/auth';
import ResponsiveMemberLayout from '@/components/member/layout/ResponsiveMemberLayout.vue';

const comments = ref([]); // 初始化為空陣列，避免 undefined 錯誤
const loading = ref(true);
const error = ref(null);
const editingComment = ref({});
const editDialogVisible = ref(false);
const saving = ref(false);
const editFormRef = ref();
const uploadRef = ref();

// 圖片上傳相關
const uploadAction = '/api/member/comments/upload-photo';
const uploadHeaders = computed(() => ({
  Authorization: `Bearer ${authStore.user?.token || authStore.token}`
}));
const uploadData = computed(() => ({
  commentId: editingComment.value.commentId
}));

const authStore = useAuthStore();

// 計算屬性
const approvedCommentsCount = computed(() => {
  if (!comments.value || !Array.isArray(comments.value)) {
    return 0;
  }
  return comments.value.filter(comment => comment.state === null || comment.state === 'null' || comment.state === undefined).length;
});

// 表單驗證規則
const editFormRules = {
  title: [
    { required: true, message: '請輸入評論標題', trigger: 'blur' },
    { min: 2, max: 50, message: '標題長度應在 2 到 50 個字符之間', trigger: 'blur' }
  ],
  content: [
    { required: true, message: '請輸入評論內容', trigger: 'blur' },
    { min: 10, max: 500, message: '內容長度應在 10 到 500 個字符之間', trigger: 'blur' }
  ],
  environmentStar: [
    { required: true, message: '請選擇環境評分', trigger: 'change' },
    { type: 'number', min: 1, max: 5, message: '評分應在 1 到 5 之間', trigger: 'change' }
  ],
  foodStar: [
    { required: true, message: '請選擇餐點評分', trigger: 'change' },
    { type: 'number', min: 1, max: 5, message: '評分應在 1 到 5 之間', trigger: 'change' }
  ],
  serviceStar: [
    { required: true, message: '請選擇服務評分', trigger: 'change' },
    { type: 'number', min: 1, max: 5, message: '評分應在 1 到 5 之間', trigger: 'change' }
  ]
};

const fetchMyComments = async () => {
  loading.value = true;
  error.value = null;
  try {
    const response = await commentApi.getMyComments();
    console.log('API 響應:', response);
    
    // 直接使用 response.data，因為後端返回的是陣列
    comments.value = response.data || [];
    
    // 記錄載入的評論狀態，用於調試
    console.log('載入的評論數據:', comments.value);
    comments.value.forEach(comment => {
      console.log(`評論ID ${comment.commentId}: state = ${comment.state}, type = ${typeof comment.state}`);
    });
  } catch (err) {
    console.error('載入我的評論失敗:', err);
    error.value = '載入我的評論失敗，請稍後再試';
    comments.value = []; // 確保設置為空陣列而不是 undefined
  } finally {
    loading.value = false;
  }
};

const editComment = (comment) => {
  editingComment.value = { ...comment };
  editDialogVisible.value = true;
};

const handleEditDialogClose = (done) => {
  if (saving.value) {
    ElMessage.warning('正在儲存中，請稍候...');
    return;
  }
  
  editingComment.value = {};
  done();
};

// 圖片管理方法
const removePhoto = (index) => {
  ElMessageBox.confirm(
    '確定要刪除這張圖片嗎？',
    '確認刪除',
    {
      confirmButtonText: '確定',
      cancelButtonText: '取消',
      type: 'warning'
    }
  ).then(() => {
    editingComment.value.photos.splice(index, 1);
    ElMessage.success('圖片已刪除');
  }).catch(() => {
    // 用戶取消
  });
};

const beforeUpload = (file) => {
  // 檢查文件大小 (5MB)
  const isLt5M = file.size / 1024 / 1024 < 5;
  if (!isLt5M) {
    ElMessage.error('圖片大小不能超過 5MB!');
    return false;
  }

  // 檢查文件類型
  const isImage = file.type.startsWith('image/');
  if (!isImage) {
    ElMessage.error('只能上傳圖片文件!');
    return false;
  }

  // 檢查圖片數量限制
  const currentPhotos = editingComment.value.photos || [];
  if (currentPhotos.length >= 5) {
    ElMessage.error('最多只能上傳 5 張圖片!');
    return false;
  }

  return true;
};

const onUploadSuccess = (response, file) => {
  if (response.success) {
    // 確保 photos 陣列存在
    if (!editingComment.value.photos) {
      editingComment.value.photos = [];
    }
    
    // 添加新圖片到陣列
    editingComment.value.photos.push({
      photoUrl: response.data.photoUrl,
      isPrimary: editingComment.value.photos.length === 0 // 第一張照片設為主圖
    });
    
    ElMessage.success('圖片上傳成功');
  } else {
    ElMessage.error(response.message || '圖片上傳失敗');
  }
};

const onUploadError = (error) => {
  console.error('圖片上傳失敗:', error);
  ElMessage.error('圖片上傳失敗，請稍後再試');
};

const saveCommentChanges = async () => {
  if (!editFormRef.value) return;
  try {
    const valid = await editFormRef.value.validate();
    if (!valid) return;
    saving.value = true;
    
    const payload = {
      Title: editingComment.value.title,
      Content: editingComment.value.content,
      EnvironmentStar: editingComment.value.environmentStar,
      FoodStar: editingComment.value.foodStar,
      ServiceStar: editingComment.value.serviceStar,
      Photos: (editingComment.value.photos || []).map(photo => ({
        photoUrl: photo.photoUrl,
        isPrimary: photo.isPrimary || false
      }))
      // 移除 RestaurantName，後端不需要這個欄位
      // 移除 State，讓後端自己處理狀態邏輯
    };
    
    console.log('編輯評論 - commentId:', editingComment.value.commentId);
    console.log('編輯評論 - commentId 類型:', typeof editingComment.value.commentId);
    console.log('編輯評論 - 原始狀態:', editingComment.value.state);
    console.log('編輯評論 - 傳送 payload:', payload);
    
    const response = await commentApi.updateComment(editingComment.value.commentId, payload);
    
    console.log('編輯評論 - 後端回應:', response);
    
    // 更新本地數據
    const index = comments.value.findIndex(c => c.commentId === editingComment.value.commentId);
    if (index !== -1) {
      comments.value[index] = { 
        ...comments.value[index], 
        ...payload,
        // 使用後端返回的狀態
        state: response.data?.state ?? comments.value[index].state,
        stateReason: response.data?.stateReason ?? comments.value[index].stateReason
      };
    }
    
    editDialogVisible.value = false;
    
    // 顯示後端返回的成功訊息
    ElMessage.success(response.data?.message || '評論更新成功！');
    
    // 重新載入評論數據以確保狀態同步
    await fetchMyComments();
  } catch (err) {
    console.error('更新評論失敗:', err);
    ElMessage.error('更新評論失敗，請稍後再試');
  } finally {
    saving.value = false;
  }
};

const handleDeleteComment = async (commentId) => {
  try {
    await ElMessageBox.confirm(
      '刪除後將無法恢復，確定要刪除這條評論嗎？',
      '確認刪除',
      {
        confirmButtonText: '確定刪除',
        cancelButtonText: '取消',
        type: 'warning',
        confirmButtonClass: 'el-button--danger'
      }
    );
    
    await commentApi.deleteMyComment(commentId);
    comments.value = comments.value.filter(c => c.commentId !== commentId);
    ElMessage.success('評論刪除成功！');
    
  } catch (err) {
    if (err === 'cancel') {
      return; // 用戶取消操作
    }
    console.error('刪除評論失敗:', err);
    ElMessage.error('刪除評論失敗，請稍後再試');
  }
};

const formatDate = (date) => {
  if (!date) return '';
  return new Date(date).toLocaleDateString('zh-TW', {
    year: 'numeric',
    month: 'long',
    day: 'numeric'
  });
};

// 審核狀態相關函數
const getReviewStatusType = (state) => {
  // 添加調試日誌
  console.log('getReviewStatusType 接收到的 state:', state, '類型:', typeof state);
  
  // 統一狀態判斷邏輯，與管理員端保持一致
  if (state === null || state === 'null' || state === undefined) return 'success' // 通過審核 - 綠色
  if (state === false || state === 'false') return 'danger' // 未過審核 - 紅色
  if (state === true || state === 'true') return 'warning' // 待判定 - 橙色
  return 'info' // 其他情況 - 藍色
};

const getReviewStatusText = (state) => {
  // 添加調試日誌
  console.log('getReviewStatusText 接收到的 state:', state, '類型:', typeof state);
  
  // 統一狀態文字顯示，與管理員端保持一致
  if (state === null || state === 'null' || state === undefined) return '✓ 已通過審核'
  if (state === false || state === 'false') return '✗ 未通過審核'
  if (state === true || state === 'true') return '? 待審核判定'
  return '! 狀態未知'
};

const getReviewStatusClass = (state) => {
  // 統一狀態樣式類別，與管理員端保持一致
  if (state === null || state === 'null' || state === undefined) return 'status-approved'
  if (state === false || state === 'false') return 'status-rejected'
  if (state === true || state === 'true') return 'status-pending'
  return 'status-unknown'
};

onMounted(() => {
  fetchMyComments();
});
</script>

<style lang="scss" scoped>
@use '@/styles/variables' as vars;
@use '@/styles/mixins' as mx;
@use '@/styles/responsive' as resp;

.comment-management-content {
  max-width: 1200px;
  margin: 0 auto;
  padding: 0 20px;
}

// 頁面英雄區域
.page-hero {
  background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
  border-radius: 16px;
  margin-bottom: 24px;
  padding: 32px;
  color: white;
  box-shadow: 0 8px 32px rgba(102, 126, 234, 0.3);

  .hero-content {
    display: flex;
    align-items: center;
    gap: 24px;
    flex-wrap: wrap;

    .hero-icon {
      flex-shrink: 0;
      display: flex;
      align-items: center;
      justify-content: center;
      width: 80px;
      height: 80px;
      background: rgba(255, 255, 255, 0.2);
      border-radius: 50%;
      backdrop-filter: blur(10px);
      border: 2px solid rgba(255, 255, 255, 0.3);
    }

    .hero-text {
      flex: 1;
      min-width: 0;

      .hero-title {
        margin: 0 0 8px 0;
        font-size: 28px;
        font-weight: 700;
        line-height: 1.2;
      }

      .hero-subtitle {
        margin: 0;
        font-size: 16px;
        opacity: 0.9;
        line-height: 1.5;
      }
    }

    .hero-stats {
      display: flex;
      gap: 24px;
      flex-shrink: 0;

      .stat-item {
        text-align: center;
        padding: 16px 20px;
        background: rgba(255, 255, 255, 0.15);
        border-radius: 12px;
        backdrop-filter: blur(10px);
        border: 1px solid rgba(255, 255, 255, 0.2);

        .stat-number {
          display: block;
          font-size: 24px;
          font-weight: 700;
          margin-bottom: 4px;
        }

        .stat-label {
          font-size: 14px;
          opacity: 0.8;
        }
      }
    }
  }

  @media (max-width: 768px) {
    padding: 24px 20px;

    .hero-content {
      flex-direction: column;
      text-align: center;
      gap: 20px;

      .hero-stats {
        width: 100%;
        justify-content: center;
      }
    }
  }
}

.page-card {
  @include resp.responsive-card();
}

.page-header {
  display: flex;
  justify-content: space-between;
  align-items: center;
  flex-wrap: wrap;
  gap: 16px;
  
  .header-left {
    h2 {
      margin: 0 0 8px 0;
      color: #2c3e50;
      font-size: 24px;
      font-weight: 600;
      
      @include mx.media-down(md) {
        font-size: 20px;
      }
    }
    
    .page-description {
      margin: 0;
      color: #6c757d;
      font-size: 14px;
      line-height: 1.5;
    }
  }

  .header-actions {
    display: flex;
    gap: 12px;
  }

  @include mx.media-down(sm) {
    flex-direction: column;
    align-items: flex-start;
    
    .header-actions {
      width: 100%;
      justify-content: flex-start;
    }
  }
}

.loading-container {
  padding: var(--spacing-xxl) 0;
  text-align: center;
  
  .loading-text {
    margin-top: var(--spacing-lg);
    display: flex;
    align-items: center;
    justify-content: center;
    gap: var(--spacing-sm);
    color: var(--el-text-color-secondary);
    font-size: var(--font-size-base);
  }
}

.error-container {
  padding: var(--spacing-lg) 0;
}

.empty-container {
  padding: var(--spacing-xxl) 0;
  
  .empty-tip {
    color: var(--el-text-color-placeholder);
    font-size: var(--font-size-sm);
    margin-top: var(--spacing-xs);
  }
}

.comments-list {
  display: flex;
  flex-direction: column;
  gap: var(--spacing-lg);
}

.comment-card {
  border-radius: 16px;
  border: 1px solid #e9ecef;
  transition: all 0.3s ease;
  overflow: hidden;
  
  &:hover {
    transform: translateY(-4px);
    box-shadow: 0 12px 32px rgba(0, 0, 0, 0.1);
    border-color: #409eff;
  }
  
  :deep(.el-card__body) {
    padding: 24px;
  }
}

.comment-header {
  display: flex;
  justify-content: space-between;
  align-items: flex-start;
  margin-bottom: 20px;
  gap: 16px;
  
  @include mx.media-down(md) {
    flex-direction: column;
    gap: 16px;
  }
  
  .restaurant-info {
    flex: 1;
    min-width: 0;
    
    .restaurant-badge {
      display: inline-flex;
      align-items: center;
      gap: 6px;
      padding: 6px 12px;
      background: linear-gradient(135deg, #f8f9fa 0%, #e9ecef 100%);
      border: 1px solid #dee2e6;
      border-radius: 20px;
      font-size: 12px;
      color: #6c757d;
      font-weight: 500;
      margin-bottom: 8px;
      
      .el-icon {
        font-size: 14px;
        color: #495057;
      }
    }
    
    .comment-title {
      margin: 0;
      font-size: 18px;
      font-weight: 600;
      color: #2c3e50;
      line-height: 1.4;
      
      @include mx.media-down(sm) {
        font-size: 16px;
      }
    }
  }
  
  .comment-actions {
    flex-shrink: 0;
    display: flex;
    gap: 8px;
    
    .action-btn {
      border-radius: 8px;
      font-weight: 500;
      transition: all 0.2s ease;
      
      &.edit-btn {
        background: linear-gradient(135deg, #409eff 0%, #337ecc 100%);
        border: none;
        
        &:hover {
          transform: translateY(-1px);
          box-shadow: 0 4px 12px rgba(64, 158, 255, 0.3);
        }
      }
      
      &.delete-btn {
        background: linear-gradient(135deg, #f56c6c 0%, #e74c3c 100%);
        border: none;
        
        &:hover {
          transform: translateY(-1px);
          box-shadow: 0 4px 12px rgba(245, 108, 108, 0.3);
        }
      }
    }
    
    @include mx.media-down(md) {
      align-self: flex-end;
    }
    
    .el-button {
      @include resp.touch-friendly-button();
    }
  }
}

.comment-content {
  margin-bottom: 20px;
  
  .content-text {
    background: #f8f9fa;
    padding: 16px;
    border-radius: 12px;
    border-left: 4px solid #409eff;
    
    p {
      margin: 0;
      color: #495057;
      line-height: 1.6;
      font-size: 14px;
      
      @include mx.media-down(sm) {
        font-size: 13px;
      }
    }
  }
}

.comment-photos {
  margin-bottom: 20px;
  
  .photos-header {
    display: flex;
    align-items: center;
    gap: 8px;
    margin-bottom: 12px;
    color: #6c757d;
    font-size: 14px;
    font-weight: 500;
    
    .el-icon {
      color: #409eff;
    }
  }
  
  .photos-grid {
    display: grid;
    grid-template-columns: repeat(auto-fill, minmax(80px, 1fr));
    gap: 8px;
    
    .comment-photo {
      width: 80px;
      height: 80px;
      border-radius: 8px;
      object-fit: cover;
      border: 2px solid #e9ecef;
      transition: all 0.2s ease;
      
      &:hover {
        transform: scale(1.05);
        border-color: #409eff;
        box-shadow: 0 4px 12px rgba(64, 158, 255, 0.2);
      }
    }
  }
}

.comment-ratings {
  margin-bottom: 20px;
  
  .ratings-header {
    display: flex;
    align-items: center;
    gap: 8px;
    margin-bottom: 16px;
    color: #6c757d;
    font-size: 14px;
    font-weight: 500;
    
    .el-icon {
      color: #ffc107;
    }
  }
  
  .ratings-grid {
    display: grid;
    grid-template-columns: repeat(auto-fit, minmax(200px, 1fr));
    gap: 16px;
    padding: 16px;
    background: linear-gradient(135deg, #f8f9fa 0%, #e9ecef 100%);
    border-radius: 12px;
    border: 1px solid #dee2e6;
    
    @include mx.media-down(md) {
      grid-template-columns: 1fr;
      gap: 12px;
    }
    
    .rating-item {
      display: flex;
      align-items: center;
      justify-content: space-between;
      padding: 12px 16px;
      background: white;
      border-radius: 8px;
      box-shadow: 0 2px 4px rgba(0, 0, 0, 0.05);
      transition: all 0.2s ease;
      
      &:hover {
        transform: translateY(-1px);
        box-shadow: 0 4px 8px rgba(0, 0, 0, 0.1);
      }
      
      .rating-label {
        display: flex;
        align-items: center;
        gap: 6px;
        font-size: 14px;
        color: #495057;
        font-weight: 500;
        
        .el-icon {
          color: #409eff;
        }
      }
      
      .rating-stars {
        flex-shrink: 0;
      }
    }
  }
}

.review-status-section {
  margin-bottom: var(--spacing-md);
  padding: var(--spacing-md);
  background-color: var(--el-fill-color-lighter);
  border-radius: var(--border-radius-base);
  border-left: 4px solid var(--el-color-primary);
  
  &.status-approved {
    background-color: var(--el-color-success-light-9);
    border-left-color: var(--el-color-success);
  }
  
  &.status-rejected {
    background-color: var(--el-color-danger-light-9);
    border-left-color: var(--el-color-danger);
  }
  
  &.status-pending {
    background-color: var(--el-color-warning-light-9);
    border-left-color: var(--el-color-warning);
  }
  
  .review-status {
    display: flex;
    justify-content: center;
    margin-bottom: var(--spacing-sm);
    
    .status-tag {
      font-weight: var(--font-weight-medium);
      font-size: var(--font-size-sm);
      padding: 6px 12px;
      border-radius: 20px;
      box-shadow: 0 2px 4px rgba(0, 0, 0, 0.1);
    }
  }
  
  .review-reason-container {
    display: flex;
    align-items: flex-start;
    gap: var(--spacing-sm);
    padding: var(--spacing-sm);
    background-color: rgba(255, 255, 255, 0.7);
    border-radius: var(--border-radius-base);
    border: 1px solid rgba(0, 0, 0, 0.05);
    
    .reason-icon {
      flex-shrink: 0;
      display: flex;
      align-items: center;
      justify-content: center;
      width: 28px;
      height: 28px;
      background: linear-gradient(135deg, var(--el-color-primary) 0%, var(--el-color-primary-light-3) 100%);
      color: white;
      border-radius: 50%;
      box-shadow: 0 2px 6px rgba(64, 158, 255, 0.3);
      border: 2px solid rgba(255, 255, 255, 0.8);
      
      .el-icon {
        font-size: 14px;
      }
    }
    
    .reason-content {
      flex: 1;
      min-width: 0;
      
      .reason-label {
        font-size: var(--font-size-xs);
        color: var(--el-text-color-secondary);
        font-weight: var(--font-weight-medium);
        text-transform: uppercase;
        letter-spacing: 0.5px;
        margin-bottom: 2px;
      }
      
      .reason-text {
        color: var(--el-text-color-regular);
        font-size: var(--font-size-sm);
        line-height: 1.5;
        word-break: break-word;
        
        @include mx.media-down(sm) {
          font-size: var(--font-size-xs);
        }
      }
    }
  }
}

.comment-footer {
  display: flex;
  justify-content: flex-end;
  align-items: center;
  padding-top: 16px;
  border-top: 1px solid #e9ecef;
  margin-top: 16px;
  
  .comment-date {
    display: flex;
    align-items: center;
    gap: 6px;
    color: #6c757d;
    font-size: 13px;
    padding: 6px 12px;
    background: #f8f9fa;
    border-radius: 20px;
    border: 1px solid #e9ecef;
    
    .el-icon {
      color: #409eff;
      font-size: 14px;
    }
  }
}

.edit-notice {
  margin-bottom: var(--spacing-lg);
}

// 編輯對話框中的圖片管理樣式
.edit-photos-section {
  .current-photos {
    margin-bottom: 20px;
    
    .photos-header {
      display: flex;
      align-items: center;
      gap: 8px;
      margin-bottom: 12px;
      color: #6c757d;
      font-size: 14px;
      font-weight: 500;
      
      .el-icon {
        color: #409eff;
      }
    }
    
    .photos-grid {
      display: grid;
      grid-template-columns: repeat(auto-fill, minmax(100px, 1fr));
      gap: 12px;
      
      .photo-item {
        position: relative;
        border-radius: 8px;
        overflow: hidden;
        border: 2px solid #e9ecef;
        transition: all 0.2s ease;
        
        &:hover {
          border-color: #409eff;
          box-shadow: 0 4px 12px rgba(64, 158, 255, 0.2);
          
          .photo-actions {
            opacity: 1;
          }
        }
        
        .edit-photo {
          width: 100px;
          height: 100px;
          object-fit: cover;
        }
        
        .photo-actions {
          position: absolute;
          top: 4px;
          right: 4px;
          opacity: 0;
          transition: opacity 0.2s ease;
          
          .remove-photo-btn {
            width: 24px;
            height: 24px;
            padding: 0;
            background: rgba(245, 108, 108, 0.9);
            border: none;
            
            &:hover {
              background: #f56c6c;
            }
            
            .el-icon {
              font-size: 12px;
            }
          }
        }
      }
    }
  }
  
  .upload-section {
    margin-bottom: 16px;
    
    .photo-upload {
      .upload-trigger {
        display: flex;
        align-items: center;
        justify-content: center;
        width: 100px;
        height: 100px;
        border: 2px dashed #d9d9d9;
        border-radius: 8px;
        background: #fafafa;
        color: #8c8c8c;
        cursor: pointer;
        transition: all 0.2s ease;
        
        &:hover {
          border-color: #409eff;
          color: #409eff;
          background: #f0f8ff;
        }
        
        .el-icon {
          font-size: 32px;
        }
      }
    }
  }
  
  .upload-tips {
    margin-top: 16px;
    
    :deep(.el-alert__content) {
      ul {
        margin: 8px 0 0 0;
        padding-left: 16px;
        
        li {
          margin-bottom: 4px;
          font-size: 12px;
          color: #6c757d;
        }
      }
    }
  }
}

.dialog-footer {
  display: flex;
  justify-content: flex-end;
  gap: var(--spacing-sm);
}

// 響應式對話框
@include resp.responsive-dialog();

// 載入和空狀態響應式調整
.loading-container,
.empty-container {
  padding: vars.$spacing-xxl 0;
  
  @include mx.media-down(md) {
    padding: vars.$spacing-xl 0;
  }
  
  @include mx.media-down(sm) {
    padding: vars.$spacing-lg 0;
  }
}

/* Element Plus 組件自定義樣式 */
:deep(.el-card__body) {
  padding: var(--spacing-lg);
}

:deep(.el-card__header) {
  padding: var(--spacing-lg);
}

:deep(.el-rate) {
  --el-rate-icon-size: 16px;
}

:deep(.el-rate__text) {
  font-size: var(--font-size-sm);
  color: var(--el-text-color-secondary);
}

:deep(.el-button--small) {
  padding: 6px 12px;
  font-size: var(--font-size-sm);
}

:deep(.el-dialog__body) {
  padding: var(--spacing-lg);
}

:deep(.el-form-item__label) {
  font-weight: var(--font-weight-medium);
  color: var(--el-text-color-primary);
}

:deep(.el-skeleton__item) {
  background: linear-gradient(90deg, var(--el-skeleton-color) 25%, var(--el-skeleton-to-color) 37%, var(--el-skeleton-color) 63%);
}
</style>