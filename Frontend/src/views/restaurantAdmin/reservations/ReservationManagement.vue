<template>
  <div class="container">
    <h2 class="title">預約管理</h2>
    <p class="subtitle">管理餐廳的所有預約，包括確認、取消及狀態更新。</p>

    <el-card class="filter-card mb-4">
      <el-form :inline="!isMobile" class="filter-form" @submit.prevent="fetchReservations">
        <el-form-item label="日期區間">
          <el-date-picker v-model="dateRange" type="daterange" range-separator="至" start-placeholder="開始日期"
            end-placeholder="結束日期" :unlink-panels="true" @change="fetchReservations" class="filter-control" />
        </el-form-item>

        <el-form-item label="狀態">
          <el-select v-model="selectedStatus" placeholder="篩選狀態" clearable @change="fetchReservations"
            class="filter-control">
            <el-option v-for="status in statusOptions" :key="status.value" :label="status.label"
              :value="status.value" />
          </el-select>
        </el-form-item>

        <el-form-item>
          <el-button @click="resetFilters" :disabled="loading">重置</el-button>
        </el-form-item>
      </el-form>
    </el-card>



    <el-table :data="reservations" class="reservation-table" row-key="reservationId" stripe border fit
      v-loading="loading" element-loading-text="載入中..." element-loading-background="rgba(255, 255, 255, 0.6)">
      <el-table-column type="expand">
        <template #default="{ row }">
          <div class="expand-content">
            <p><strong>電話：</strong>{{ row.member.phone }}</p>
            <p><strong>特殊需求：</strong>{{ row.reserveNote || '無' }}</p>
            <p><strong>建立時間：</strong>{{ formatDate(row.createdDate) }}</p>
            <p><strong>更新時間：</strong>{{ formatDate(row.updatedDate) }}</p>
          </div>
        </template>
      </el-table-column>

      <el-table-column prop="member.nickname" label="顧客姓名" min-width="140">
        <template #default="scope">
          {{ scope.row.member?.nickname || '未知客戶' }}
        </template>
      </el-table-column>

      <el-table-column prop="reservationDate" label="預約日期" min-width="140" />
      <el-table-column prop="reservationTime" label="預約時間" min-width="120" />
      <el-table-column prop="reserveNumber" label="人數" min-width="90" align="center" />
      <el-table-column prop="reserveStatus" label="狀態" min-width="120">
        <template #default="scope">
          <el-tag :type="getStatusType(scope.row.reserveStatus)">
            {{ scope.row.reserveStatus }}
          </el-tag>
        </template>
      </el-table-column>

      <el-table-column v-if="!isMobile" prop="hasPayment" label="付款狀態" min-width="120">
        <template #default="scope">
          <el-tag :type="getPaymentStatusType(scope.row.hasPayment)">
            {{ scope.row.hasPayment }}
          </el-tag>
        </template>
      </el-table-column>

      <el-table-column label="操作" min-width="220" fixed="right">
        <template #default="scope">
          <el-button size="small" type="success" @click="confirmReservation(scope.row)"
            :disabled="scope.row.reserveStatus === '已確認' || scope.row.reserveStatus === '已完成'">
            確認
          </el-button>

          <el-dropdown @command="(command) => handleUpdateStatusCommand(command, scope.row)" class="ms-2">
            <el-button size="small">
              更新狀態 <el-icon class="el-icon--right"><arrow-down /></el-icon>
            </el-button>
            <template #dropdown>
              <el-dropdown-menu>
                <el-dropdown-item command="2">已完成</el-dropdown-item>
                <el-dropdown-item command="3">取消預約</el-dropdown-item>
              </el-dropdown-menu>
            </template>
          </el-dropdown>
        </template>
      </el-table-column>
    </el-table>

    <el-pagination background layout="prev, pager, next, total" :total="totalCount" :page-size="pageSize"
      :current-page="currentPage" @current-change="handlePageChange" :small="isMobile"
      :class="['mt-4', 'pagination', { 'is-disabled': loading }]" />
  </div>
</template>

<script setup>
import { ref, onMounted, onUnmounted } from 'vue';
import { ElMessage, ElMessageBox } from 'element-plus';
import { ArrowDown } from '@element-plus/icons-vue';
import reservationApi from '@/api/reservation';

const dateRange = ref([]);
const selectedStatus = ref('');
const reservations = ref([]);

const currentPage = ref(1);
const pageSize = ref(10);
const totalCount = ref(0);

const loading = ref(false);
const requestId = ref(0); // 防止競賽：僅採用最後一次請求

const statusOptions = ref([
  { value: '已確認', label: '已確認' },
  { value: '已完成', label: '已完成' },
  { value: '已取消', label: '已取消' },
]);

const isMobile = ref(typeof window !== 'undefined' ? window.innerWidth <= 768 : false);
const handleResize = () => {
  isMobile.value = window.innerWidth <= 768;
};

onMounted(() => {
  fetchReservations();
  window.addEventListener('resize', handleResize);
});

onUnmounted(() => {
  window.removeEventListener('resize', handleResize);
});

const fetchReservations = async () => {
  if (loading.value) return; // 載入中直接忽略新的請求
  loading.value = true;

  const started = Date.now();
  const minDuration = 400; // 最少顯示 400ms
  const myReqId = ++requestId.value;

  try {
    const params = {
      page: currentPage.value,
      pageSize: pageSize.value,
    };

    if (dateRange.value?.[0]) {
      params.startDate = new Date(dateRange.value[0]).toISOString().split('T')[0];
    }
    if (dateRange.value?.[1]) {
      params.endDate = new Date(dateRange.value[1]).toISOString().split('T')[0];
    }
    if (selectedStatus.value) {
      params.status = selectedStatus.value;
    }
    console.log('Fetching reservations with params:', params);

    const response = await reservationApi.restaurant.getReservations(params);

    // 只採用最後一次請求的結果
    if (myReqId === requestId.value && response?.data) {
      reservations.value = response.data.reservations || [];
      totalCount.value = response.data.pagination?.totalCount || 0;
    }
  } catch (error) {
    // 若這不是最後一次請求，錯誤可忽略；否則提示
    if (myReqId === requestId.value) {
      console.error('獲取預約失敗:', error);
      ElMessage.error('獲取預約失敗，請稍後再試。');
    }
  } finally {
    const elapsed = Date.now() - started;
    const remain = Math.max(0, minDuration - elapsed);
    setTimeout(() => {
      // 只有當前請求仍是最後一次時，關閉 loading
      if (myReqId === requestId.value) {
        loading.value = false;
      }
    }, remain);
  }
};

const resetFilters = () => {
  if (loading.value) return;
  dateRange.value = [];
  selectedStatus.value = '';
  currentPage.value = 1;
  fetchReservations();
};
const handlePageChange = (page) => {
  if (loading.value) return; // 載入中時忽略分頁點擊
  currentPage.value = page;
  fetchReservations();
};

const confirmReservation = async (row) => {
  try {
    const customerName = row.member?.nickname || '未知客戶';
    await ElMessageBox.confirm(`確定要確認 ${customerName} 的預約嗎？`, '確認預約', {
      confirmButtonText: '確定',
      cancelButtonText: '取消',
      type: 'info',
    });

    await reservationApi.restaurant.confirmReservation(row.reservationId);
    ElMessage.success('預約已確認');
    fetchReservations();
  } catch (error) {
    if (error !== 'cancel') {
      console.error('確認預約失敗:', error);
      ElMessage.error('確認預約失敗，請稍後再試。');
    }
  }
};

const handleUpdateStatusCommand = (command, row) => {
  updateReservationStatus(row, parseInt(command));
};

const updateReservationStatus = async (row, statusCode) => {
  const statusText = getStatusText(statusCode);
  const customerName = row.member?.nickname || '未知客戶';

  try {
    await ElMessageBox.confirm(
      `確定要將 ${customerName} 的預約狀態更新為「${statusText}」嗎？`,
      '更新狀態',
      {
        confirmButtonText: '確定',
        cancelButtonText: '取消',
        type: 'warning',
      }
    );

    await reservationApi.restaurant.updateReservationStatus(row.reservationId, { status: statusCode });
    ElMessage.success('預約狀態已更新');
    fetchReservations();
  } catch (error) {
    if (error !== 'cancel') {
      console.error('更新狀態失敗:', error);
      ElMessage.error('更新狀態失敗，請稍後再試。');
    }
  }
};

const getStatusType = (status) => {
  switch (status) {
    case '已確認': return 'primary';
    case '已完成': return 'success';
    case '已取消': return 'danger';
    default: return 'info';
  }
};

const getPaymentStatusType = (status) => {
  switch (status) {
    case '已付款': return 'success';
    case '待付款': return 'warning';
    case '付款失敗': return 'danger';
    case '已退款': return 'info';
    case '無需付款': return '';
    default: return 'info';
  }
};

const getStatusText = (statusCode) => {
  switch (statusCode) {
    case 1: return '已確認';
    case 2: return '已完成';
    case 3: return '已取消';
    default: return '未知狀態';
  }
};

function formatDate(dateStr) {
  const date = new Date(dateStr);
  return date.toLocaleString('zh-TW', {
    year: 'numeric',
    month: '2-digit',
    day: '2-digit',
    hour: '2-digit',
    minute: '2-digit',
    hour12: false
  });
}

</script>

<style scoped>
.container {
  padding: 1rem;
  background-color: #f5f7fa;
  min-height: 100vh;
}

.title {
  font-size: clamp(1.5rem, 5vw, 1.8rem);
  font-weight: bold;
  color: #303133;
  margin-bottom: 0.25rem;
}

.subtitle {
  color: #606266;
  margin-bottom: 1rem;
  font-size: clamp(0.9rem, 3vw, 1rem);
}

.filter-card {
  border-radius: 8px;
  box-shadow: 0 2px 8px rgba(0, 0, 0, 0.1);
}

.filter-form {
  display: grid;
  grid-template-columns: repeat(3, auto);
  align-items: end;
  gap: 0.75rem 1rem;
}

.filter-control {
  width: 260px;
}

.reservation-table {
  margin-top: 1rem;
  margin-bottom: 2rem;
  border-radius: 8px;
  background-color: #fff;
  box-shadow: 0 2px 8px rgba(0, 0, 0, 0.05);
}

.el-table__row {
  height: 48px;
}

.el-table td {
  padding: 12px 8px;
  color: #606266;
}

.el-table th {
  background-color: #fafafa;
  font-weight: 600;
  color: #303133;
}

.expand-content {
  padding: 1rem 1.5rem;
  background-color: #f9f9f9;
  border-radius: 4px;
  margin: 0 1rem;
  line-height: 1.8;
}

.pagination {
  display: flex;
  justify-content: center;
  margin-top: 1.5rem;
}

.pagination.is-disabled {
  pointer-events: none;
  opacity: 0.6;
  cursor: not-allowed;
}

@media (max-width: 992px) {
  .filter-form {
    grid-template-columns: 1fr 1fr;
  }

  .filter-control {
    width: 100%;
  }
}

@media (max-width: 768px) {
  .container {
    padding: 0.5rem;
  }

  .filter-form {
    grid-template-columns: 1fr;
  }

  .reservation-table {
    font-size: 0.9rem;
  }
}

@media (max-width: 576px) {
  .reservation-table {
    font-size: 0.85rem;
  }
}
</style>