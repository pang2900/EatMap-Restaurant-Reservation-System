<template>
  <div class="application-history">
    <!-- 頁面標題 -->
    <div class="page-header">
      <h1 class="page-title">申請歷史</h1>
      <p class="page-description">查看您的所有餐廳管理者申請記錄</p>
    </div>

    <!-- 篩選器 -->
    <div class="filters-section">
      <div class="filters-left">
        <el-select v-model="statusFilter" placeholder="篩選狀態" style="width: 150px">
          <el-option label="全部狀態" value="" />
          <el-option label="待審核" value="pending" />
          <el-option label="審核中" value="under_review" />
          <el-option label="已通過" value="approved" />
          <el-option label="未通過" value="rejected" />
          <el-option label="已取消" value="cancelled" />
        </el-select>
        
        <el-date-picker
          v-model="dateRange"
          type="daterange"
          range-separator="至"
          start-placeholder="開始日期"
          end-placeholder="結束日期"
          style="width: 240px"
        />
      </div>
      
      <div class="filters-right">
        <el-input
          v-model="searchQuery"
          placeholder="搜尋餐廳名稱..."
          prefix-icon="el-icon-search"
          style="width: 300px"
        />
      </div>
    </div>

    <!-- 申請列表 -->
    <div class="applications-container">
      <!-- 空狀態 -->
      <div v-if="filteredApplications.length === 0" class="empty-state">
        <i class="fas fa-history"></i>
        <h3>暫無申請記錄</h3>
        <p v-if="hasFilters">沒有符合篩選條件的申請記錄</p>
        <p v-else>您還沒有提交過餐廳管理者申請</p>
        <el-button v-if="!hasFilters" type="primary" @click="goToApplication">
          立即申請
        </el-button>
        <el-button v-else @click="clearFilters">
          清除篩選
        </el-button>
      </div>

      <!-- 申請卡片列表 -->
      <div v-else class="applications-list">
        <div 
          v-for="application in paginatedApplications" 
          :key="application.id"
          class="application-card"
          :class="application.status"
        >
          <div class="card-header">
            <div class="application-info">
              <h3 class="application-title">{{ application.restaurantName }}</h3>
              <div class="application-meta">
                <span class="application-id">申請編號：{{ application.id }}</span>
                <span class="application-date">{{ formatDate(application.createdAt) }}</span>
              </div>
            </div>
            <div class="application-status">
              <el-tag :type="getStatusTagType(application.status)" size="large">
                {{ getStatusText(application.status) }}
              </el-tag>
            </div>
          </div>
          
          <div class="card-content">
            <div class="application-details">
              <div class="detail-row">
                <div class="detail-item">
                  <i class="fas fa-user"></i>
                  <span>申請人：{{ application.applicantName }}</span>
                </div>
                <div class="detail-item">
                  <i class="fas fa-map-marker-alt"></i>
                  <span>地址：{{ application.restaurantAddress }}</span>
                </div>
              </div>
              <div class="detail-row">
                <div class="detail-item">
                  <i class="fas fa-utensils"></i>
                  <span>類型：{{ application.restaurantType }}</span>
                </div>
                <div class="detail-item">
                  <i class="fas fa-chair"></i>
                  <span>座位：{{ application.seatCount }}位</span>
                </div>
              </div>
            </div>
            
            <!-- 進度指示器 -->
            <div class="progress-indicator">
              <div class="progress-steps">
                <div 
                  class="progress-step"
                  :class="{ 
                    active: getStepStatus(application.status, 'submitted') === 'active',
                    completed: getStepStatus(application.status, 'submitted') === 'completed'
                  }"
                >
                  <i class="fas fa-paper-plane"></i>
                  <span>已提交</span>
                </div>
                <div 
                  class="progress-step"
                  :class="{ 
                    active: getStepStatus(application.status, 'review') === 'active',
                    completed: getStepStatus(application.status, 'review') === 'completed'
                  }"
                >
                  <i class="fas fa-search"></i>
                  <span>審核中</span>
                </div>
                <div 
                  class="progress-step"
                  :class="{ 
                    active: getStepStatus(application.status, 'result') === 'active',
                    completed: getStepStatus(application.status, 'result') === 'completed'
                  }"
                >
                  <i :class="getResultIcon(application.status)"></i>
                  <span>{{ getResultText(application.status) }}</span>
                </div>
              </div>
              <div class="progress-line">
                <div 
                  class="progress-fill"
                  :style="{ width: getProgressWidth(application.status) }"
                ></div>
              </div>
            </div>
            
            <!-- 最新更新 -->
            <div v-if="application.lastUpdate" class="last-update">
              <div class="update-info">
                <i class="fas fa-clock"></i>
                <span>最後更新：{{ formatDateTime(application.lastUpdate.time) }}</span>
              </div>
              <div class="update-content">
                {{ application.lastUpdate.content }}
              </div>
            </div>
          </div>
          
          <div class="card-actions">
            <el-button 
              link
              @click="viewApplication(application)"
            >
              查看詳情
            </el-button>
            
            <el-button 
              v-if="canEdit(application)"
              link
              @click="editApplication(application)"
            >
              修改申請
            </el-button>
            
            <el-button 
              v-if="canReapply(application)"
              link
              @click="reapplyApplication(application)"
            >
              重新申請
            </el-button>
            
            <el-button 
              v-if="canCancel(application)"
              link
              @click="cancelApplication(application)"
              class="cancel-btn"
            >
              取消申請
            </el-button>
            
            <el-dropdown v-if="hasMoreActions(application)" trigger="click">
              <el-button type="primary" link>
                更多 <i class="el-icon-arrow-down el-icon--right"></i>
              </el-button>
              <template #dropdown>
                <el-dropdown-menu>
                  <el-dropdown-item @click="downloadApplication(application)">
                    <i class="fas fa-download me-2"></i>
                    下載申請表
                  </el-dropdown-item>
                  <el-dropdown-item @click="copyApplicationId(application)">
                    <i class="fas fa-copy me-2"></i>
                    複製申請編號
                  </el-dropdown-item>
                  <el-dropdown-item 
                    v-if="application.status === 'rejected'"
                    @click="viewRejectionReason(application)"
                  >
                    <i class="fas fa-exclamation-triangle me-2"></i>
                    查看拒絕原因
                  </el-dropdown-item>
                </el-dropdown-menu>
              </template>
            </el-dropdown>
          </div>
        </div>
      </div>
      
      <!-- 分頁 -->
      <div v-if="totalApplications > pageSize" class="pagination-container">
        <el-pagination
          v-model:current-page="currentPage"
          v-model:page-size="pageSize"
          :page-sizes="[5, 10, 20]"
          :total="totalApplications"
          layout="total, sizes, prev, pager, next, jumper"
        />
      </div>
    </div>

    <!-- 統計資訊 -->
    <div class="statistics-section">
      <h3>申請統計</h3>
      <div class="stats-grid">
        <div class="stat-card total">
          <div class="stat-icon">
            <i class="fas fa-file-alt"></i>
          </div>
          <div class="stat-content">
            <div class="stat-number">{{ statistics.total }}</div>
            <div class="stat-label">總申請數</div>
          </div>
        </div>
        
        <div class="stat-card approved">
          <div class="stat-icon">
            <i class="fas fa-check-circle"></i>
          </div>
          <div class="stat-content">
            <div class="stat-number">{{ statistics.approved }}</div>
            <div class="stat-label">已通過</div>
          </div>
        </div>
        
        <div class="stat-card pending">
          <div class="stat-icon">
            <i class="fas fa-clock"></i>
          </div>
          <div class="stat-content">
            <div class="stat-number">{{ statistics.pending }}</div>
            <div class="stat-label">處理中</div>
          </div>
        </div>
        
        <div class="stat-card rejected">
          <div class="stat-icon">
            <i class="fas fa-times-circle"></i>
          </div>
          <div class="stat-content">
            <div class="stat-number">{{ statistics.rejected }}</div>
            <div class="stat-label">未通過</div>
          </div>
        </div>
      </div>
    </div>

    <!-- 拒絕原因對話框 -->
    <el-dialog
      v-model="showRejectionDialog"
      title="申請拒絕原因"
      width="600px"
    >
      <div v-if="currentRejection" class="rejection-content">
        <div class="rejection-header">
          <h4>{{ currentRejection.restaurantName }}</h4>
          <el-tag type="danger">申請未通過</el-tag>
        </div>
        
        <div class="rejection-details">
          <div class="detail-item">
            <label>拒絕時間：</label>
            <span>{{ formatDateTime(currentRejection.rejectedAt) }}</span>
          </div>
          <div class="detail-item">
            <label>審核人員：</label>
            <span>{{ currentRejection.reviewer }}</span>
          </div>
        </div>
        
        <div class="rejection-reasons">
          <h5>拒絕原因：</h5>
          <ul>
            <li v-for="reason in currentRejection.reasons" :key="reason">
              {{ reason }}
            </li>
          </ul>
        </div>
        
        <div v-if="currentRejection.suggestions" class="rejection-suggestions">
          <h5>改進建議：</h5>
          <p>{{ currentRejection.suggestions }}</p>
        </div>
      </div>
      
      <template #footer>
        <div class="dialog-footer">
          <el-button @click="showRejectionDialog = false">關閉</el-button>
          <el-button type="primary" @click="reapplyFromRejection">
            重新申請
          </el-button>
        </div>
      </template>
    </el-dialog>
  </div>
</template>

<script setup>
import { ref, computed, onMounted } from 'vue';
import { useRouter } from 'vue-router';
import { 
  ElSelect, ElOption, ElDatePicker, ElInput, ElButton, ElTag, 
  ElPagination, ElDropdown, ElDropdownMenu, ElDropdownItem, 
  ElDialog, ElMessage 
} from 'element-plus';

const router = useRouter();

// 響應式資料
const statusFilter = ref('');
const dateRange = ref([]);
const searchQuery = ref('');
const currentPage = ref(1);
const pageSize = ref(10);
const showRejectionDialog = ref(false);
const currentRejection = ref(null);

const applications = ref([
  {
    id: 'APP-2024-001',
    restaurantName: '美味小館',
    applicantName: '張小明',
    restaurantType: '休閒餐廳',
    restaurantAddress: '台北市大安區忠孝東路四段201號',
    seatCount: 50,
    status: 'approved',
    createdAt: new Date('2024-12-01 10:30:00'),
    updatedAt: new Date('2024-12-05 16:20:00'),
    lastUpdate: {
      time: new Date('2024-12-05 16:20:00'),
      content: '恭喜！您的申請已通過審核，餐廳管理權限已開通'
    }
  },
  {
    id: 'APP-2024-002',
    restaurantName: '咖啡時光',
    applicantName: '張小明',
    restaurantType: '咖啡廳',
    restaurantAddress: '台北市信義區信義路五段7號',
    seatCount: 30,
    status: 'under_review',
    createdAt: new Date('2024-12-20 14:15:00'),
    updatedAt: new Date('2024-12-22 09:30:00'),
    lastUpdate: {
      time: new Date('2024-12-22 09:30:00'),
      content: '審核人員正在檢查您提交的營業執照文件'
    }
  },
  {
    id: 'APP-2024-003',
    restaurantName: '港式茶餐廳',
    applicantName: '張小明',
    restaurantType: '茶餐廳',
    restaurantAddress: '台北市中山區南京東路二段100號',
    seatCount: 40,
    status: 'rejected',
    createdAt: new Date('2024-11-15 11:20:00'),
    updatedAt: new Date('2024-11-20 15:45:00'),
    lastUpdate: {
      time: new Date('2024-11-20 15:45:00'),
      content: '很抱歉，您的申請未通過審核，請查看詳細原因'
    },
    rejectionDetails: {
      rejectedAt: new Date('2024-11-20 15:45:00'),
      reviewer: '審核專員 A',
      reasons: [
        '營業執照有效期已過期',
        '餐廳地址與營業執照地址不符',
        '缺少食品業登記證'
      ],
      suggestions: '請更新營業執照並確保所有證件齊全有效，地址資訊需保持一致。'
    }
  }
]);

// 計算屬性
const filteredApplications = computed(() => {
  let filtered = applications.value;
  
  if (statusFilter.value) {
    filtered = filtered.filter(app => app.status === statusFilter.value);
  }
  
  if (searchQuery.value) {
    filtered = filtered.filter(app => 
      app.restaurantName.includes(searchQuery.value) ||
      app.id.includes(searchQuery.value)
    );
  }
  
  if (dateRange.value && dateRange.value.length === 2) {
    const [startDate, endDate] = dateRange.value;
    filtered = filtered.filter(app => {
      const appDate = new Date(app.createdAt);
      return appDate >= startDate && appDate <= endDate;
    });
  }
  
  return filtered.sort((a, b) => new Date(b.createdAt) - new Date(a.createdAt));
});

const paginatedApplications = computed(() => {
  const start = (currentPage.value - 1) * pageSize.value;
  const end = start + pageSize.value;
  return filteredApplications.value.slice(start, end);
});

const totalApplications = computed(() => filteredApplications.value.length);

const hasFilters = computed(() => {
  return statusFilter.value || searchQuery.value || (dateRange.value && dateRange.value.length > 0);
});

const statistics = computed(() => {
  const stats = {
    total: applications.value.length,
    approved: 0,
    pending: 0,
    rejected: 0
  };
  
  applications.value.forEach(app => {
    if (app.status === 'approved') {
      stats.approved++;
    } else if (['pending', 'under_review'].includes(app.status)) {
      stats.pending++;
    } else if (app.status === 'rejected') {
      stats.rejected++;
    }
  });
  
  return stats;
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

const getStepStatus = (appStatus, step) => {
  const statusFlow = {
    pending: ['submitted'],
    under_review: ['submitted', 'review'],
    approved: ['submitted', 'review', 'result'],
    rejected: ['submitted', 'review', 'result'],
    cancelled: ['submitted']
  };
  
  const activeSteps = statusFlow[appStatus] || [];
  const stepIndex = ['submitted', 'review', 'result'].indexOf(step);
  const activeIndex = activeSteps.length - 1;
  
  if (stepIndex < activeIndex) return 'completed';
  if (stepIndex === activeIndex) return 'active';
  return 'inactive';
};

const getResultIcon = (status) => {
  if (status === 'approved') return 'fas fa-check';
  if (status === 'rejected') return 'fas fa-times';
  return 'fas fa-hourglass-half';
};

const getResultText = (status) => {
  if (status === 'approved') return '已通過';
  if (status === 'rejected') return '未通過';
  return '待結果';
};

const getProgressWidth = (status) => {
  const widthMap = {
    pending: '33%',
    under_review: '66%',
    approved: '100%',
    rejected: '100%',
    cancelled: '33%'
  };
  return widthMap[status] || '0%';
};

const formatDate = (date) => {
  return new Date(date).toLocaleDateString('zh-TW');
};

const formatDateTime = (date) => {
  return new Date(date).toLocaleString('zh-TW');
};

const canEdit = (application) => {
  return ['pending', 'rejected'].includes(application.status);
};

const canReapply = (application) => {
  return application.status === 'rejected';
};

const canCancel = (application) => {
  return ['pending', 'under_review'].includes(application.status);
};

const hasMoreActions = (application) => {
  return true; // 總是顯示更多選項
};

const clearFilters = () => {
  statusFilter.value = '';
  dateRange.value = [];
  searchQuery.value = '';
  currentPage.value = 1;
};

const goToApplication = () => {
  router.push('/member/application/form');
};

const viewApplication = (application) => {
  router.push(`/member/application/status?id=${application.id}`);
};

const editApplication = (application) => {
  router.push(`/member/application/edit?id=${application.id}`);
};

const reapplyApplication = (application) => {
  router.push(`/member/application/form?reapply=${application.id}`);
};

const cancelApplication = async (application) => {
  try {
    await ElMessageBox.confirm(
      '確定要取消這個申請嗎？',
      '確認取消',
      {
        confirmButtonText: '確定取消',
        cancelButtonText: '保留申請',
        type: 'warning'
      }
    );
    
    // 調用取消申請 API
    application.status = 'cancelled';
    application.lastUpdate = {
      time: new Date(),
      content: '申請已被取消'
    };
    
    ElMessage.success('申請已取消');
    
  } catch (error) {
    if (error !== 'cancel') {
      console.error('取消申請失敗:', error);
      ElMessage.error('取消申請失敗，請重試');
    }
  }
};

const downloadApplication = (application) => {
  // 實作下載申請表邏輯
  ElMessage.info('下載功能開發中...');
};

const copyApplicationId = (application) => {
  navigator.clipboard.writeText(application.id);
  ElMessage.success('申請編號已複製到剪貼板');
};

const viewRejectionReason = (application) => {
  currentRejection.value = {
    ...application,
    ...application.rejectionDetails
  };
  showRejectionDialog.value = true;
};

const reapplyFromRejection = () => {
  showRejectionDialog.value = false;
  if (currentRejection.value) {
    reapplyApplication(currentRejection.value);
  }
};

// 生命週期
onMounted(() => {
  // 載入申請歷史
});
</script>

<style scoped>
.application-history {
  max-width: 1200px;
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

.filters-section {
  display: flex;
  justify-content: space-between;
  align-items: center;
  margin-bottom: 24px;
  padding: 20px;
  background: white;
  border-radius: 12px;
  box-shadow: 0 2px 8px rgba(0, 0, 0, 0.1);
}

.filters-left {
  display: flex;
  gap: 16px;
  align-items: center;
}

.applications-container {
  margin-bottom: 32px;
}

.empty-state {
  text-align: center;
  padding: 60px 20px;
  background: white;
  border-radius: 12px;
  box-shadow: 0 2px 8px rgba(0, 0, 0, 0.1);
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

.applications-list {
  display: flex;
  flex-direction: column;
  gap: 20px;
}

.application-card {
  background: white;
  border-radius: 12px;
  padding: 24px;
  box-shadow: 0 2px 8px rgba(0, 0, 0, 0.1);
  transition: all 0.3s ease;
}

.application-card:hover {
  transform: translateY(-2px);
  box-shadow: 0 4px 16px rgba(0, 0, 0, 0.15);
}

.card-header {
  display: flex;
  justify-content: space-between;
  align-items: flex-start;
  margin-bottom: 20px;
}

.application-title {
  font-size: 20px;
  font-weight: 600;
  color: #333;
  margin-bottom: 8px;
}

.application-meta {
  display: flex;
  gap: 16px;
  font-size: 14px;
  color: #666;
}

.application-details {
  margin-bottom: 20px;
}

.detail-row {
  display: flex;
  gap: 32px;
  margin-bottom: 8px;
}

.detail-item {
  display: flex;
  align-items: center;
  gap: 8px;
  font-size: 14px;
  color: #666;
}

.detail-item i {
  color: #409EFF;
  width: 16px;
}

.progress-indicator {
  position: relative;
  margin-bottom: 20px;
}

.progress-steps {
  display: flex;
  justify-content: space-between;
  position: relative;
  z-index: 2;
}

.progress-step {
  display: flex;
  flex-direction: column;
  align-items: center;
  gap: 8px;
  padding: 12px;
  border-radius: 8px;
  background: white;
  transition: all 0.3s ease;
}

.progress-step.completed {
  color: #67C23A;
  background: #f0f9ff;
}

.progress-step.active {
  color: #409EFF;
  background: #e3f2fd;
}

.progress-step i {
  font-size: 20px;
}

.progress-step span {
  font-size: 12px;
  font-weight: 500;
}

.progress-line {
  position: absolute;
  top: 50%;
  left: 0;
  right: 0;
  height: 2px;
  background: #ebeef5;
  z-index: 1;
}

.progress-fill {
  height: 100%;
  background: #409EFF;
  transition: width 0.3s ease;
}

.last-update {
  padding: 16px;
  background: #f8f9fa;
  border-radius: 8px;
  margin-bottom: 16px;
}

.update-info {
  display: flex;
  align-items: center;
  gap: 8px;
  font-size: 12px;
  color: #666;
  margin-bottom: 8px;
}

.update-content {
  font-size: 14px;
  color: #333;
}

.card-actions {
  display: flex;
  gap: 16px;
  align-items: center;
  padding-top: 16px;
  border-top: 1px solid #ebeef5;
}

.cancel-btn {
  color: #f56c6c;
}

.pagination-container {
  display: flex;
  justify-content: center;
  margin-top: 24px;
}

.statistics-section {
  background: white;
  border-radius: 12px;
  padding: 24px;
  box-shadow: 0 2px 8px rgba(0, 0, 0, 0.1);
}

.statistics-section h3 {
  font-size: 18px;
  font-weight: 600;
  color: #333;
  margin-bottom: 20px;
}

.stats-grid {
  display: grid;
  grid-template-columns: repeat(auto-fit, minmax(200px, 1fr));
  gap: 20px;
}

.stat-card {
  display: flex;
  align-items: center;
  gap: 16px;
  padding: 20px;
  border-radius: 8px;
  background: #f8f9fa;
}

.stat-icon {
  width: 50px;
  height: 50px;
  border-radius: 8px;
  display: flex;
  align-items: center;
  justify-content: center;
  color: white;
  font-size: 20px;
}

.stat-card.total .stat-icon {
  background: #909399;
}

.stat-card.approved .stat-icon {
  background: #67C23A;
}

.stat-card.pending .stat-icon {
  background: #409EFF;
}

.stat-card.rejected .stat-icon {
  background: #F56C6C;
}

.stat-number {
  font-size: 24px;
  font-weight: 700;
  color: #333;
}

.stat-label {
  font-size: 14px;
  color: #666;
}

.rejection-content {
  padding: 16px 0;
}

.rejection-header {
  display: flex;
  justify-content: space-between;
  align-items: center;
  margin-bottom: 20px;
}

.rejection-header h4 {
  font-size: 18px;
  color: #333;
  margin: 0;
}

.rejection-details {
  display: flex;
  flex-direction: column;
  gap: 8px;
  margin-bottom: 20px;
}

.rejection-details .detail-item {
  display: flex;
  align-items: center;
}

.rejection-details label {
  font-weight: 500;
  color: #666;
  min-width: 80px;
}

.rejection-reasons,
.rejection-suggestions {
  margin-bottom: 20px;
}

.rejection-reasons h5,
.rejection-suggestions h5 {
  font-size: 16px;
  color: #333;
  margin-bottom: 12px;
}

.rejection-reasons ul {
  list-style: none;
  padding: 0;
  margin: 0;
}

.rejection-reasons li {
  padding: 8px 0;
  border-bottom: 1px solid #ebeef5;
  color: #666;
}

.rejection-reasons li::before {
  content: '•';
  color: #f56c6c;
  font-weight: bold;
  margin-right: 8px;
}

.rejection-suggestions p {
  color: #666;
  line-height: 1.6;
  margin: 0;
}

.dialog-footer {
  display: flex;
  justify-content: flex-end;
  gap: 12px;
}

@media (max-width: 768px) {
  .application-history {
    padding: 16px;
  }
  
  .filters-section {
    flex-direction: column;
    gap: 16px;
    align-items: stretch;
  }
  
  .filters-left {
    flex-direction: column;
    gap: 12px;
  }
  
  .filters-left .el-select,
  .filters-left .el-date-picker,
  .filters-right .el-input {
    width: 100% !important;
  }
  
  .card-header {
    flex-direction: column;
    gap: 12px;
    align-items: flex-start;
  }
  
  .detail-row {
    flex-direction: column;
    gap: 8px;
  }
  
  .progress-steps {
    flex-direction: column;
    gap: 12px;
  }
  
  .progress-line {
    display: none;
  }
  
  .card-actions {
    flex-wrap: wrap;
    gap: 8px;
  }
  
  .stats-grid {
    grid-template-columns: 1fr;
  }
  
  .rejection-header {
    flex-direction: column;
    gap: 12px;
    align-items: flex-start;
  }
  
  .dialog-footer {
    flex-direction: column-reverse;
  }
  
  .dialog-footer .el-button {
    width: 100%;
  }
}
</style>