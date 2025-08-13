<template>
  <div class="admin-application-review-container">
    <el-card class="box-card">
      <template #header>
        <div class="card-header">
          <h2>餐廳管理員申請審核</h2>
          <p>審核待處理的餐廳管理員申請</p>
        </div>
      </template>

      <el-table :data="pendingApplications" v-loading="loading" style="width: 100%">
        <el-table-column prop="applicationId" label="申請ID" width="80"></el-table-column>
        <el-table-column prop="restaurantName" label="餐廳名稱"></el-table-column>
        <el-table-column prop="address" label="地址"></el-table-column>
        <el-table-column prop="phone" label="聯絡電話"></el-table-column>
        <el-table-column prop="submittedAt" label="申請時間" width="180">
          <template #default="scope">
            {{ new Date(scope.row.submittedAt).toLocaleString() }}
          </template>
        </el-table-column>
        <el-table-column prop="status" label="狀態" width="100">
          <template #default="scope">
            <el-tag :type="getStatusTagType(scope.row.status)">{{ scope.row.status }}</el-tag>
          </template>
        </el-table-column>
        <el-table-column label="操作" width="180">
          <template #default="scope">
            <el-button size="small" type="success" @click="reviewApplication(scope.row.applicationId, 'Approved')">批准</el-button>
            <el-button size="small" type="danger" @click="reviewApplication(scope.row.applicationId, 'Rejected')">拒絕</el-button>
          </template>
        </el-table-column>
      </el-table>

      <el-empty v-if="!loading && pendingApplications.length === 0" description="目前沒有待審核的申請"></el-empty>
    </el-card>

    <!-- Debug Panel (開發時使用) -->
    <div v-if="showDebugPanel" class="mt-4">
      <RestaurantApprovalDebug />
    </div>
  </div>
</template>

<script setup>
import { ref, onMounted } from 'vue';
import { ElMessage, ElMessageBox } from 'element-plus';
import { fetchRestaurantApplications, reviewRestaurantApplication } from '@/api/restaurant';
import { useAdminStore } from '@/stores/admin';
import RestaurantApprovalDebug from '@/components/debug/RestaurantApprovalDebug.vue';

const pendingApplications = ref([]);
const loading = ref(false);
const adminStore = useAdminStore();
const showDebugPanel = ref(import.meta.env.DEV); // 只在開發環境顯示

const getStatusTagType = (status) => {
  switch (status) {
    case 'Pending':
      return 'info';
    case 'Approved':
      return 'success';
    case 'Rejected':
      return 'danger';
    default:
      return '';
  }
};

const loadApplications = async () => {
  loading.value = true;
  try {
    console.log('🔍 正在載入待審核餐廳申請...');
    const response = await fetchRestaurantApplications('Pending'); // 獲取待審核的申請
    
    console.log('📊 API 回應:', response);
    
    if (response.data && Array.isArray(response.data)) {
      pendingApplications.value = response.data;
      console.log(`✅ 成功載入 ${response.data.length} 個待審核申請`);
    } else if (response.data && response.data.data && Array.isArray(response.data.data)) {
      // 處理包裝在 data 屬性中的回應
      pendingApplications.value = response.data.data;
      console.log(`✅ 成功載入 ${response.data.data.length} 個待審核申請 (包裝格式)`);
    } else {
      pendingApplications.value = [];
      console.log('ℹ️ 沒有待審核的申請');
    }
  } catch (error) {
    console.error('❌ 載入餐廳申請失敗:', error);
    ElMessage.error('載入申請失敗，請稍後再試。');
    pendingApplications.value = [];
  } finally {
    loading.value = false;
  }
};

const reviewApplication = async (applicationId, status) => {
  let rejectReason = null;
  if (status === 'Rejected') {
    try {
      const { value } = await ElMessageBox.prompt('請輸入拒絕原因', '拒絕申請', {
        confirmButtonText: '確定',
        cancelButtonText: '取消',
        inputPattern: /\S/,
        inputErrorMessage: '拒絕原因不能為空',
      });
      rejectReason = value;
    } catch {
      ElMessage.info('已取消拒絕操作');
      return;
    }
  }

  try {
    const response = await reviewRestaurantApplication(applicationId, { status, rejectReason });
    if (response.status >= 200 && response.status < 300) {
      ElMessage.success(`申請已${status === 'Approved' ? '批准' : '拒絕'}！`);
      
      // 更新側邊欄的待審核數量
      adminStore.decrementPendingCount();
      
      // 重新載入列表
      loadApplications();
    } else {
      ElMessage.error(response.data.message || `操作失敗，請稍後再試。`);
    }
  } catch (error) {
    console.error('審核申請失敗:', error);
    ElMessage.error('審核過程中發生錯誤，請稍後再試。');
  }
};

onMounted(() => {
  loadApplications();
});
</script>

<style scoped>
.admin-application-review-container {
  padding: 20px;
  background-color: #f0f2f5;
  min-height: calc(100vh - 60px); /* 假設導航欄高60px */
}

.box-card {
  max-width: 1200px;
  margin: 0 auto;
  border-radius: 8px;
  box-shadow: 0 2px 12px 0 rgba(0, 0, 0, 0.1);
}

.card-header {
  display: flex;
  justify-content: space-between;
  align-items: center;
  padding-bottom: 15px;
  border-bottom: 1px solid #ebeef5;
  margin-bottom: 20px;
}

.card-header h2 {
  margin: 0;
  font-size: 24px;
  color: #303133;
}

.card-header p {
  margin: 0;
  font-size: 14px;
  color: #909399;
}

.el-table {
  margin-top: 20px;
}

.el-empty {
  margin-top: 50px;
}
</style>