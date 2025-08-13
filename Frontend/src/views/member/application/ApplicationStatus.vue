<template>
  <div class="application-status">
    <!-- 頁面標題 -->
    <div class="page-header">
      <h1 class="page-title">申請狀態</h1>
      <p class="page-description">查看您的餐廳管理者申請進度</p>
    </div>

    <!-- 申請不存在提示 -->
    <div v-if="!hasApplication" class="no-application">
      <div class="empty-state">
        <i class="fas fa-file-alt"></i>
        <h3>尚未提交申請</h3>
        <p>您還沒有提交餐廳管理者申請</p>
        <el-button type="primary" @click="goToApplication">
          立即申請
        </el-button>
      </div>
    </div>

    <!-- 申請狀態內容 -->
    <div v-else class="status-content">
      <!-- 當前狀態卡片 -->
      <div class="status-card">
        <div class="status-header">
          <div class="status-info">
            <h2>申請編號：{{ application.id }}</h2>
            <div class="status-badge">
              <el-tag 
                :type="getStatusTagType(application.status)" 
                size="large"
                effect="dark"
              >
                {{ getStatusText(application.status) }}
              </el-tag>
            </div>
          </div>
          <div class="status-actions">
            <el-button 
              v-if="canEdit" 
              type="primary" 
              @click="editApplication"
            >
              修改申請
            </el-button>
            <el-button 
              v-if="canCancel" 
              type="danger" 
              @click="cancelApplication"
            >
              取消申請
            </el-button>
            <el-button @click="refreshStatus">
              <i class="fas fa-sync-alt me-2"></i>
              刷新狀態
            </el-button>
          </div>
        </div>
        
        <div class="status-details">
          <div class="detail-item">
            <label>申請時間：</label>
            <span>{{ formatDateTime(application.createdAt) }}</span>
          </div>
          <div class="detail-item">
            <label>最後更新：</label>
            <span>{{ formatDateTime(application.updatedAt) }}</span>
          </div>
          <div class="detail-item">
            <label>餐廳名稱：</label>
            <span>{{ application.restaurantName }}</span>
          </div>
          <div v-if="application.estimatedReviewTime" class="detail-item">
            <label>預計審核完成：</label>
            <span>{{ formatDateTime(application.estimatedReviewTime) }}</span>
          </div>
        </div>
      </div>

      <!-- 進度時間軸 -->
      <div class="progress-timeline">
        <h3>審核進度</h3>
        <el-timeline>
          <el-timeline-item
            v-for="step in timelineSteps"
            :key="step.status"
            :timestamp="step.timestamp"
            :type="step.type"
            :icon="step.icon"
            :color="step.color"
          >
            <div class="timeline-content">
              <h4>{{ step.title }}</h4>
              <p>{{ step.description }}</p>
              <div v-if="step.note" class="timeline-note">
                <i class="fas fa-info-circle"></i>
                {{ step.note }}
              </div>
            </div>
          </el-timeline-item>
        </el-timeline>
      </div>

      <!-- 審核意見 -->
      <div v-if="application.reviewComments && application.reviewComments.length > 0" class="review-comments">
        <h3>審核意見</h3>
        <div class="comments-list">
          <div 
            v-for="comment in application.reviewComments" 
            :key="comment.id"
            class="comment-item"
          >
            <div class="comment-header">
              <div class="reviewer-info">
                <i class="fas fa-user-tie"></i>
                <span class="reviewer-name">{{ comment.reviewerName }}</span>
                <span class="review-time">{{ formatDateTime(comment.createdAt) }}</span>
              </div>
              <el-tag :type="getCommentTagType(comment.type)" size="small">
                {{ getCommentTypeText(comment.type) }}
              </el-tag>
            </div>
            <div class="comment-content">
              {{ comment.content }}
            </div>
            <div v-if="comment.attachments && comment.attachments.length > 0" class="comment-attachments">
              <h5>相關附件：</h5>
              <div class="attachment-list">
                <el-link 
                  v-for="attachment in comment.attachments" 
                  :key="attachment.id"
                  :href="attachment.url" 
                  target="_blank"
                  class="attachment-link"
                >
                  <i class="fas fa-paperclip"></i>
                  {{ attachment.name }}
                </el-link>
              </div>
            </div>
          </div>
        </div>
      </div>

      <!-- 需要補充的資料 -->
      <div v-if="application.requiredDocuments && application.requiredDocuments.length > 0" class="required-documents">
        <h3>需要補充的資料</h3>
        <div class="documents-list">
          <div 
            v-for="doc in application.requiredDocuments" 
            :key="doc.id"
            class="document-item"
            :class="{ completed: doc.submitted }"
          >
            <div class="document-info">
              <i :class="doc.submitted ? 'fas fa-check-circle' : 'fas fa-exclamation-circle'"></i>
              <div class="document-details">
                <h4>{{ doc.title }}</h4>
                <p>{{ doc.description }}</p>
                <div v-if="doc.deadline" class="document-deadline">
                  截止時間：{{ formatDateTime(doc.deadline) }}
                </div>
              </div>
            </div>
            <div class="document-actions">
              <el-button 
                v-if="!doc.submitted" 
                type="primary" 
                size="small"
                @click="uploadDocument(doc)"
              >
                上傳文件
              </el-button>
              <el-tag v-else type="success" size="small">
                已提交
              </el-tag>
            </div>
          </div>
        </div>
      </div>

      <!-- 申請詳情 -->
      <div class="application-details">
        <h3>申請詳情</h3>
        <el-collapse v-model="activeCollapse">
          <el-collapse-item title="申請人資訊" name="applicant">
            <div class="info-grid">
              <div class="info-item">
                <label>姓名：</label>
                <span>{{ application.applicantName }}</span>
              </div>
              <div class="info-item">
                <label>聯絡電話：</label>
                <span>{{ application.phone }}</span>
              </div>
              <div class="info-item">
                <label>電子郵件：</label>
                <span>{{ application.email }}</span>
              </div>
              <div class="info-item">
                <label>聯絡地址：</label>
                <span>{{ application.address }}</span>
              </div>
            </div>
          </el-collapse-item>
          
          <el-collapse-item title="餐廳資訊" name="restaurant">
            <div class="info-grid">
              <div class="info-item">
                <label>餐廳名稱：</label>
                <span>{{ application.restaurantName }}</span>
              </div>
              <div class="info-item">
                <label>餐廳類型：</label>
                <span>{{ application.restaurantType }}</span>
              </div>
              <div class="info-item">
                <label>料理類型：</label>
                <span>{{ application.cuisineTypes?.join('、') }}</span>
              </div>
              <div class="info-item">
                <label>餐廳地址：</label>
                <span>{{ application.restaurantAddress }}</span>
              </div>
              <div class="info-item">
                <label>餐廳電話：</label>
                <span>{{ application.restaurantPhone }}</span>
              </div>
              <div class="info-item">
                <label>座位數量：</label>
                <span>{{ application.seatCount }}位</span>
              </div>
            </div>
          </el-collapse-item>
          
          <el-collapse-item title="上傳文件" name="documents">
            <div class="documents-grid">
              <div class="document-category">
                <h4>身份證明</h4>
                <div class="document-files">
                  <div 
                    v-for="doc in application.idDocuments" 
                    :key="doc.id"
                    class="file-item"
                  >
                    <i class="fas fa-file-image"></i>
                    <span>{{ doc.name }}</span>
                    <el-link @click="previewDocumentFile(doc)">預覽</el-link>
                  </div>
                </div>
              </div>
              
              <div class="document-category">
                <h4>營業執照</h4>
                <div class="document-files">
                  <div 
                    v-for="doc in application.businessLicenses" 
                    :key="doc.id"
                    class="file-item"
                  >
                    <i class="fas fa-file-pdf"></i>
                    <span>{{ doc.name }}</span>
                    <el-link @click="previewDocumentFile(doc)">預覽</el-link>
                  </div>
                </div>
              </div>
              
              <div v-if="application.restaurantPhotos && application.restaurantPhotos.length > 0" class="document-category">
                <h4>餐廳照片</h4>
                <div class="photo-gallery">
                  <img 
                    v-for="photo in application.restaurantPhotos" 
                    :key="photo.id"
                    :src="photo.thumbnail || photo.url" 
                    :alt="photo.name"
                    class="photo-thumbnail"
                    @click="previewDocumentFile(photo)"
                  />
                </div>
              </div>
            </div>
          </el-collapse-item>
        </el-collapse>
      </div>
    </div>

    <!-- 文件上傳對話框 -->
    <el-dialog
      v-model="showUploadDialog"
      title="上傳補充文件"
      width="500px"
    >
      <DocumentUploadForm 
        v-if="currentDocument"
        :document="currentDocument"
        :application-id="application.id"
        @success="handleUploadSuccess"
        @cancel="showUploadDialog = false"
      />
    </el-dialog>

    <!-- 文件預覽對話框 -->
    <el-dialog
      v-model="showPreviewDialog"
      :title="previewDocument?.name"
      width="80%"
    >
      <div class="document-preview">
        <img 
          v-if="isImage(previewDocument)"
          :src="previewDocument?.url" 
          :alt="previewDocument?.name"
          class="preview-image"
        />
        <iframe 
          v-else-if="isPdf(previewDocument)"
          :src="previewDocument?.url"
          class="preview-pdf"
        />
        <div v-else class="preview-unsupported">
          <i class="fas fa-file"></i>
          <p>無法預覽此檔案類型</p>
          <el-button type="primary" @click="downloadDocument(previewDocument)">
            下載檔案
          </el-button>
        </div>
      </div>
    </el-dialog>
  </div>
</template>

<script setup>
import { ref, computed, onMounted } from 'vue';
import { useRouter } from 'vue-router';
import { useAuthStore } from '@/stores/auth';
import { 
  ElButton, ElTag, ElTimeline, ElTimelineItem, ElLink, ElCollapse, 
  ElCollapseItem, ElDialog, ElMessage, ElMessageBox 
} from 'element-plus';
import DocumentUploadForm from '@/components/member/application/DocumentUploadForm.vue';

const router = useRouter();
const authStore = useAuthStore();

// 響應式資料
const hasApplication = ref(true);
const activeCollapse = ref(['applicant']);
const showUploadDialog = ref(false);
const showPreviewDialog = ref(false);
const currentDocument = ref(null);
const previewDocument = ref(null);

const application = ref({
  id: 'APP-2024-001',
  status: 'under_review',
  createdAt: new Date('2024-12-20 10:30:00'),
  updatedAt: new Date('2024-12-22 14:15:00'),
  estimatedReviewTime: new Date('2024-12-27 18:00:00'),
  
  // 申請人資訊
  applicantName: '張小明',
  phone: '0912345678',
  email: 'zhang@example.com',
  address: '台北市信義區信義路五段7號',
  
  // 餐廳資訊
  restaurantName: '美味小館',
  restaurantType: '休閒餐廳',
  cuisineTypes: ['中式料理', '台式料理'],
  restaurantAddress: '台北市大安區忠孝東路四段201號',
  restaurantPhone: '02-2721-8888',
  seatCount: 50,
  
  // 文件
  idDocuments: [
    { id: 1, name: '身份證正面.jpg', url: '/documents/id-front.jpg', type: 'image/jpeg' },
    { id: 2, name: '身份證反面.jpg', url: '/documents/id-back.jpg', type: 'image/jpeg' }
  ],
  businessLicenses: [
    { id: 3, name: '營業執照.pdf', url: '/documents/business-license.pdf', type: 'application/pdf' }
  ],
  restaurantPhotos: [
    { id: 4, name: '餐廳外觀.jpg', url: '/photos/exterior.jpg', thumbnail: '/photos/exterior-thumb.jpg', type: 'image/jpeg' },
    { id: 5, name: '用餐環境.jpg', url: '/photos/interior.jpg', thumbnail: '/photos/interior-thumb.jpg', type: 'image/jpeg' }
  ],
  
  // 審核意見
  reviewComments: [
    {
      id: 1,
      reviewerName: '審核專員 A',
      type: 'info',
      content: '您的申請已收到，我們將在3-7個工作日內完成初步審核。',
      createdAt: new Date('2024-12-20 11:00:00'),
      attachments: []
    },
    {
      id: 2,
      reviewerName: '審核專員 B',
      type: 'warning',
      content: '請補充營業執照的有效期限證明文件。',
      createdAt: new Date('2024-12-22 14:15:00'),
      attachments: [
        { id: 1, name: '補充文件說明.pdf', url: '/documents/supplement-guide.pdf' }
      ]
    }
  ],
  
  // 需要補充的文件
  requiredDocuments: [
    {
      id: 1,
      title: '營業執照有效期證明',
      description: '請提供營業執照的有效期限證明或最新的年檢記錄',
      deadline: new Date('2024-12-30 23:59:59'),
      submitted: false
    }
  ]
});

// 計算屬性
const canEdit = computed(() => {
  return ['pending', 'rejected'].includes(application.value.status);
});

const canCancel = computed(() => {
  return ['pending', 'under_review'].includes(application.value.status);
});

const timelineSteps = computed(() => {
  const steps = [
    {
      status: 'submitted',
      title: '申請已提交',
      description: '您的申請已成功提交，申請編號：' + application.value.id,
      timestamp: formatDateTime(application.value.createdAt),
      type: 'success',
      icon: 'el-icon-check',
      color: '#67C23A'
    }
  ];
  
  if (['under_review', 'approved', 'rejected'].includes(application.value.status)) {
    steps.push({
      status: 'under_review',
      title: '審核中',
      description: '我們正在審核您的申請資料',
      timestamp: formatDateTime(application.value.updatedAt),
      type: application.value.status === 'under_review' ? 'primary' : 'success',
      icon: 'el-icon-loading',
      color: application.value.status === 'under_review' ? '#409EFF' : '#67C23A',
      note: application.value.status === 'under_review' ? '預計完成時間：' + formatDateTime(application.value.estimatedReviewTime) : null
    });
  }
  
  if (application.value.status === 'approved') {
    steps.push({
      status: 'approved',
      title: '審核通過',
      description: '恭喜！您的申請已通過審核，餐廳管理權限已開通',
      timestamp: formatDateTime(application.value.updatedAt),
      type: 'success',
      icon: 'el-icon-success',
      color: '#67C23A'
    });
  } else if (application.value.status === 'rejected') {
    steps.push({
      status: 'rejected',
      title: '審核未通過',
      description: '很抱歉，您的申請未通過審核，請查看審核意見並重新申請',
      timestamp: formatDateTime(application.value.updatedAt),
      type: 'danger',
      icon: 'el-icon-error',
      color: '#F56C6C'
    });
  }
  
  return steps;
});

// 方法
const getStatusText = (status) => {
  const statusMap = {
    pending: '待審核',
    under_review: '審核中',
    approved: '已通過',
    rejected: '未通過',
    cancelled: '已取消'
  };
  return statusMap[status] || status;
};

const getStatusTagType = (status) => {
  const typeMap = {
    pending: 'warning',
    under_review: 'primary',
    approved: 'success',
    rejected: 'danger',
    cancelled: 'info'
  };
  return typeMap[status] || 'info';
};

const getCommentTypeText = (type) => {
  const typeMap = {
    info: '資訊',
    warning: '注意',
    error: '錯誤',
    success: '成功'
  };
  return typeMap[type] || type;
};

const getCommentTagType = (type) => {
  const typeMap = {
    info: 'info',
    warning: 'warning',
    error: 'danger',
    success: 'success'
  };
  return typeMap[type] || 'info';
};

const formatDateTime = (date) => {
  return new Date(date).toLocaleString('zh-TW');
};

const isImage = (document) => {
  return document?.type?.startsWith('image/');
};

const isPdf = (document) => {
  return document?.type === 'application/pdf';
};

const goToApplication = () => {
  router.push('/member/application/form');
};

const editApplication = () => {
  router.push('/member/application/edit');
};

const cancelApplication = async () => {
  try {
    await ElMessageBox.confirm(
      '確定要取消申請嗎？取消後需要重新提交申請。',
      '確認取消',
      {
        confirmButtonText: '確定取消',
        cancelButtonText: '保留申請',
        type: 'warning'
      }
    );
    
    // 調用取消申請 API
    await cancelApplicationApi();
    
    ElMessage.success('申請已取消');
    
    // 重新載入狀態
    await loadApplicationStatus();
    
  } catch (error) {
    if (error !== 'cancel') {
      console.error('取消申請失敗:', error);
      ElMessage.error('取消申請失敗，請重試');
    }
  }
};

const refreshStatus = async () => {
  try {
    await loadApplicationStatus();
    ElMessage.success('狀態已更新');
  } catch (error) {
    console.error('刷新狀態失敗:', error);
    ElMessage.error('刷新狀態失敗，請重試');
  }
};

const uploadDocument = (document) => {
  currentDocument.value = document;
  showUploadDialog.value = true;
};

const handleUploadSuccess = () => {
  showUploadDialog.value = false;
  currentDocument.value = null;
  
  // 重新載入申請狀態
  loadApplicationStatus();
  
  ElMessage.success('文件上傳成功');
};

const previewDocumentFile = (document) => {
  previewDocument.value = document;
  showPreviewDialog.value = true;
};

const previewPhoto = (photo) => {
  previewDocument.value = photo;
  showPreviewDialog.value = true;
};

const downloadDocument = (document) => {
  const link = document.createElement('a');
  link.href = document.url;
  link.download = document.name;
  link.click();
};

const loadApplicationStatus = async () => {
  try {
    // 這裡應該調用 API 載入申請狀態
    // const response = await applicationApi.getApplicationStatus();
    // application.value = response.data;
    // hasApplication.value = true;
  } catch (error) {
    console.error('載入申請狀態失敗:', error);
    hasApplication.value = false;
  }
};

const cancelApplicationApi = async () => {
  // 這裡應該調用實際的取消申請 API
  // const response = await applicationApi.cancelApplication(application.value.id);
  // return response.data;
  
  // 模擬 API 調用
  return new Promise((resolve) => {
    setTimeout(() => {
      application.value.status = 'cancelled';
      resolve();
    }, 1000);
  });
};

// 生命週期
onMounted(() => {
  loadApplicationStatus();
});
</script>

<style scoped>
.application-status {
  max-width: 1000px;
  margin: 0 auto;
  padding: 24px;
}

.page-header {
  text-align: center;
  margin-bottom: 32px;
}

.page-title {
  font-size: 28px;
  font-weight: 600;
  color: #333;
  margin-bottom: 8px;
}

.page-description {
  font-size: 16px;
  color: #666;
  margin: 0;
}

.no-application {
  display: flex;
  justify-content: center;
  align-items: center;
  min-height: 400px;
}

.empty-state {
  text-align: center;
  padding: 40px;
}

.empty-state i {
  font-size: 64px;
  color: #ddd;
  margin-bottom: 16px;
}

.empty-state h3 {
  font-size: 20px;
  color: #333;
  margin-bottom: 8px;
}

.empty-state p {
  color: #666;
  margin-bottom: 24px;
}

.status-content {
  display: flex;
  flex-direction: column;
  gap: 24px;
}

.status-card {
  background: white;
  border-radius: 12px;
  padding: 24px;
  box-shadow: 0 2px 12px rgba(0, 0, 0, 0.1);
}

.status-header {
  display: flex;
  justify-content: space-between;
  align-items: flex-start;
  margin-bottom: 20px;
}

.status-info h2 {
  font-size: 20px;
  font-weight: 600;
  color: #333;
  margin-bottom: 8px;
}

.status-badge {
  margin-bottom: 16px;
}

.status-actions {
  display: flex;
  gap: 12px;
  flex-wrap: wrap;
}

.status-details {
  display: grid;
  grid-template-columns: repeat(auto-fit, minmax(250px, 1fr));
  gap: 12px;
}

.detail-item {
  display: flex;
  align-items: center;
}

.detail-item label {
  font-weight: 500;
  color: #666;
  min-width: 100px;
}

.detail-item span {
  color: #333;
}

.progress-timeline,
.review-comments,
.required-documents,
.application-details {
  background: white;
  border-radius: 12px;
  padding: 24px;
  box-shadow: 0 2px 12px rgba(0, 0, 0, 0.1);
}

.progress-timeline h3,
.review-comments h3,
.required-documents h3,
.application-details h3 {
  font-size: 18px;
  font-weight: 600;
  color: #333;
  margin-bottom: 20px;
}

.timeline-content h4 {
  font-size: 16px;
  font-weight: 600;
  color: #333;
  margin-bottom: 4px;
}

.timeline-content p {
  color: #666;
  margin-bottom: 8px;
}

.timeline-note {
  display: flex;
  align-items: center;
  gap: 8px;
  padding: 8px 12px;
  background: #f0f9ff;
  border-radius: 6px;
  font-size: 14px;
  color: #0369a1;
}

.comments-list {
  display: flex;
  flex-direction: column;
  gap: 16px;
}

.comment-item {
  border: 1px solid #ebeef5;
  border-radius: 8px;
  padding: 16px;
}

.comment-header {
  display: flex;
  justify-content: space-between;
  align-items: center;
  margin-bottom: 12px;
}

.reviewer-info {
  display: flex;
  align-items: center;
  gap: 8px;
}

.reviewer-name {
  font-weight: 500;
  color: #333;
}

.review-time {
  font-size: 12px;
  color: #999;
}

.comment-content {
  color: #666;
  line-height: 1.6;
  margin-bottom: 12px;
}

.comment-attachments h5 {
  font-size: 14px;
  color: #333;
  margin-bottom: 8px;
}

.attachment-list {
  display: flex;
  flex-direction: column;
  gap: 4px;
}

.attachment-link {
  display: flex;
  align-items: center;
  gap: 8px;
  font-size: 14px;
}

.documents-list {
  display: flex;
  flex-direction: column;
  gap: 16px;
}

.document-item {
  display: flex;
  justify-content: space-between;
  align-items: flex-start;
  padding: 16px;
  border: 1px solid #ebeef5;
  border-radius: 8px;
}

.document-item.completed {
  background: #f0f9ff;
  border-color: #409EFF;
}

.document-info {
  display: flex;
  align-items: flex-start;
  gap: 12px;
  flex: 1;
}

.document-info i {
  font-size: 20px;
  margin-top: 4px;
}

.document-item:not(.completed) .document-info i {
  color: #E6A23C;
}

.document-item.completed .document-info i {
  color: #67C23A;
}

.document-details h4 {
  font-size: 16px;
  font-weight: 600;
  color: #333;
  margin-bottom: 4px;
}

.document-details p {
  color: #666;
  margin-bottom: 8px;
}

.document-deadline {
  font-size: 12px;
  color: #E6A23C;
}

.info-grid {
  display: grid;
  grid-template-columns: repeat(auto-fit, minmax(250px, 1fr));
  gap: 12px;
}

.info-item {
  display: flex;
  align-items: center;
}

.info-item label {
  font-weight: 500;
  color: #666;
  min-width: 80px;
}

.info-item span {
  color: #333;
}

.documents-grid {
  display: flex;
  flex-direction: column;
  gap: 20px;
}

.document-category h4 {
  font-size: 16px;
  font-weight: 600;
  color: #333;
  margin-bottom: 12px;
}

.document-files {
  display: flex;
  flex-direction: column;
  gap: 8px;
}

.file-item {
  display: flex;
  align-items: center;
  gap: 12px;
  padding: 8px 12px;
  background: #f8f9fa;
  border-radius: 6px;
}

.file-item i {
  color: #409EFF;
}

.photo-gallery {
  display: grid;
  grid-template-columns: repeat(auto-fill, minmax(100px, 1fr));
  gap: 12px;
}

.photo-thumbnail {
  width: 100px;
  height: 100px;
  object-fit: cover;
  border-radius: 8px;
  cursor: pointer;
  transition: transform 0.2s ease;
}

.photo-thumbnail:hover {
  transform: scale(1.05);
}

.document-preview {
  text-align: center;
}

.preview-image {
  max-width: 100%;
  max-height: 70vh;
  object-fit: contain;
}

.preview-pdf {
  width: 100%;
  height: 70vh;
  border: none;
}

.preview-unsupported {
  padding: 40px;
}

.preview-unsupported i {
  font-size: 48px;
  color: #ddd;
  margin-bottom: 16px;
}

.preview-unsupported p {
  color: #666;
  margin-bottom: 20px;
}

@media (max-width: 768px) {
  .application-status {
    padding: 16px;
  }
  
  .status-header {
    flex-direction: column;
    gap: 16px;
  }
  
  .status-actions {
    width: 100%;
    justify-content: stretch;
  }
  
  .status-actions .el-button {
    flex: 1;
  }
  
  .status-details {
    grid-template-columns: 1fr;
  }
  
  .info-grid {
    grid-template-columns: 1fr;
  }
  
  .document-item {
    flex-direction: column;
    gap: 12px;
  }
  
  .document-actions {
    width: 100%;
  }
  
  .photo-gallery {
    grid-template-columns: repeat(auto-fill, minmax(80px, 1fr));
  }
  
  .photo-thumbnail {
    width: 80px;
    height: 80px;
  }
}
</style>