<template>
  <div class="reservation-list-container" v-loading="loading">
    <!-- 篩選器 -->
    <div class="filter-section">
      <el-card class="filter-card">
        <el-form :model="localFilters" inline>
          <el-form-item label="狀態">
            <el-select v-model="localFilters.status" placeholder="全部狀態" clearable style="width: 140px"
              @change="handleFilterChange">
              <el-option v-for="status in availableStatuses" :key="status" :label="status" :value="status" />
            </el-select>
          </el-form-item>
          <el-form-item label="預約日期範圍">
            <el-date-picker v-model="localFilters.dateRange" type="daterange" range-separator="至"
              start-placeholder="開始日期" end-placeholder="結束日期" format="YYYY-MM-DD" value-format="YYYY-MM-DD"
              style="width: 280px" @change="handleFilterChange" :shortcuts="dateShortcuts" />
          </el-form-item>
          <el-form-item label="餐廳名稱">
            <el-input v-model="localFilters.restaurantName" placeholder="搜尋餐廳名稱" style="width: 180px" clearable
              @input="handleFilterChange" @clear="handleFilterChange">
              <template #prefix>
                <el-icon>
                  <Search />
                </el-icon>
              </template>
            </el-input>
          </el-form-item>
          <el-form-item>
            <el-button @click="resetFilters">
              <el-icon>
                <Refresh />
              </el-icon>
              重置
            </el-button>
          </el-form-item>
        </el-form>
      </el-card>
    </div>

    <!-- 統計資訊卡片 -->
    <div class="stats-section">
      <el-row :gutter="16">
        <el-col :xs="12" :sm="6" :md="6" :lg="6">
          <el-card class="stats-card stats-total">
            <div class="stats-content">
              <div class="stats-number">{{ statistics.total }}</div>
              <div class="stats-label">總預約數</div>
            </div>
            <el-icon class="stats-icon">
              <Calendar />
            </el-icon>
          </el-card>
        </el-col>
        <el-col :xs="12" :sm="6" :md="6" :lg="6">
          <el-card class="stats-card stats-completed">
            <div class="stats-content">
              <div class="stats-number">{{ statistics.completed }}</div>
              <div class="stats-label">已完成</div>
            </div>
            <el-icon class="stats-icon">
              <Check />
            </el-icon>
          </el-card>
        </el-col>
        <el-col :xs="12" :sm="6" :md="6" :lg="6">
          <el-card class="stats-card stats-confirmed">
            <div class="stats-content">
              <div class="stats-number">{{ statistics.confirmed }}</div>
              <div class="stats-label">已確認</div>
            </div>
            <el-icon class="stats-icon">
              <Clock />
            </el-icon>
          </el-card>
        </el-col>
        <el-col :xs="12" :sm="6" :md="6" :lg="6">
          <el-card class="stats-card stats-cancelled">
            <div class="stats-content">
              <div class="stats-number">{{ statistics.cancelled }}</div>
              <div class="stats-label">已取消</div>
            </div>
            <el-icon class="stats-icon">
              <Close />
            </el-icon>
          </el-card>
        </el-col>
      </el-row>
    </div>

    <!-- 預約列表 -->
    <div class="list-section">
      <el-empty v-if="!hasReservations && !loading" description="暫無預約記錄">
        <el-button type="primary" @click="$emit('create-reservation')">
          <el-icon>
            <Plus />
          </el-icon>
          立即預約
        </el-button>
      </el-empty>

      <template v-else>
        <div class="reservation-items">
          <el-card v-for="reservation in displayedReservations" :key="reservation.id" class="reservation-item"
            :class="{ 'reservation-cancelled': reservation.status === '已取消' }" shadow="hover">
            <div class="reservation-header">
              <div class="restaurant-info">
                <h3>{{ reservation.restaurantName }}</h3>
                <div class="tags-container">
                  <el-tag :type="getStatusTagType(reservation.status)" size="small">
                    {{ getStatusText(reservation.status) }}
                  </el-tag>
                  <el-tag v-if="reservation.status !== '已取消'" :type="getPaymentTagType(reservation.paymentStatus)"
                    size="small" class="payment-tag">
                    {{ reservation.paymentStatus }}
                  </el-tag>
                </div>
              </div>
              <div class="reservation-actions">
                <el-button type="primary" size="small" @click="$emit('view-details', reservation)">
                  <el-icon><Document /></el-icon>
                  查看詳情
                </el-button>
                <el-button-group v-if="!isReservationExpiredOrCancelled(reservation)">
                  <el-button v-if="canModifyReservation(reservation)" type="primary" size="small"
                    @click="$emit('edit-reservation', reservation)">
                    <el-icon>
                      <Edit />
                    </el-icon>
                    修改
                  </el-button>
                  <el-button v-if="canCancelReservation(reservation)" type="danger" size="small"
                    @click="$emit('cancel-reservation', reservation)">
                    <el-icon>
                      <Delete />
                    </el-icon>
                    取消
                  </el-button>
                  <el-button v-if="shouldShowPaymentButton(reservation)" type="warning" size="small"
                    @click="handlePayment(reservation)">
                    <el-icon>
                      <CreditCard />
                    </el-icon>
                    付款
                  </el-button>
                </el-button-group>
                <!-- 已取消或超過預約時間的訂單只顯示餐廳詳細 -->
                <el-button size="small" @click="goToRestaurant(reservation.restaurantId)">
                  <el-icon>
                    <View />
                  </el-icon>
                  餐廳詳細
                </el-button>
              </div>
            </div>

            <div class="reservation-details">
              <el-row :gutter="16">
                <el-col :span="12">
                  <div class="detail-row">
                    <el-icon class="detail-icon">
                      <User />
                    </el-icon>
                    <span class="label">預約人數：</span>
                    <span class="value">{{ reservation.partySize }}人</span>
                  </div>
                </el-col>
                <el-col :span="12">
                  <div class="detail-row">
                    <el-icon class="detail-icon">
                      <Calendar />
                    </el-icon>
                    <span class="label">預約日期：</span>
                    <span class="value">{{ formatDate(reservation.reservationDate) }}</span>
                  </div>
                </el-col>
                <el-col :span="12">
                  <div class="detail-row">
                    <el-icon class="detail-icon">
                      <Clock />
                    </el-icon>
                    <span class="label">預約時間：</span>
                    <span class="value">{{ formatDateTime(reservation.reservationTime) }}</span>
                  </div>
                </el-col>
                <el-col :span="12">
                  <div class="detail-row">
                    <el-icon class="detail-icon">
                      <Phone />
                    </el-icon>
                    <span class="label">餐廳電話：</span>
                    <span class="value">{{ reservation.restaurantPhone }}</span>
                  </div>
                </el-col>
                <el-col v-if="reservation.specialRequests" :span="24">
                  <div class="detail-row">
                    <el-icon class="detail-icon">
                      <Document />
                    </el-icon>
                    <span class="label">特殊需求：</span>
                    <span class="value">{{ reservation.specialRequests }}</span>
                  </div>
                </el-col>
                <el-col :span="24">
                  <div class="detail-row">
                    <el-icon class="detail-icon">
                      <Timer />
                    </el-icon>
                    <span class="label">建立時間：</span>
                    <span class="value">{{ formatDate(reservation.createdDate) }}</span>
                  </div>
                </el-col>
              </el-row>
            </div>
          </el-card>
        </div>

        <!-- 改進的分頁控制 -->
        <div class="pagination-container">
          <el-pagination v-model:current-page="currentPage" v-model:page-size="pageSize" :page-sizes="[5, 10, 20, 50]"
            :total="filteredReservations.length" :background="true" layout="total, sizes, prev, pager, next, jumper"
            @size-change="handleSizeChange" @current-change="handleCurrentChange" class="custom-pagination" />
        </div>
      </template>
    </div>
  </div>
</template>

<script setup>
import { ref, computed, watch, onMounted } from 'vue';
import { ElMessage } from 'element-plus';
import { useRouter } from 'vue-router';
import {
  Search, Refresh, Calendar, Check, Clock, Close, Plus, Edit, Delete,
  CreditCard, View, User, Phone, Document, Timer
} from '@element-plus/icons-vue';
import { useReservationStore } from '@/stores/reservation';
import { handleReservationError, handleLoadingError, handleNetworkErrorWithRetry, handleComponentError } from '@/utils/errorHandler';
import {
  getStatusText,
  getStatusTagType,
  formatDateTime,
  formatDate,
  canModifyReservation,
  canCancelReservation,
  getPaymentTagType,
  normalizeReservationData
} from '@/utils/reservationFormatter';

// Props
const props = defineProps({
  initialPage: {
    type: Number,
    default: 1
  },
  initialPageSize: {
    type: Number,
    default: 10
  },
  filters: {
    type: Object,
    default: () => ({
      status: null,
      startDate: null,
      endDate: null,
      restaurantName: null
    })
  }
});

// Emits
const emit = defineEmits([
  'create-reservation',
  'edit-reservation',
  'cancel-reservation',
  'pay-reservation',
  'view-details',
  'update:filters'
]);

// Store
const reservationStore = useReservationStore();

// Router
const router = useRouter();

// Reactive state
const loading = computed(() => reservationStore.loading);
const reservations = computed(() =>
  reservationStore.myReservations.map(reservation => normalizeReservationData(reservation))
);
const currentPage = ref(props.initialPage);
const pageSize = ref(props.initialPageSize);

// Local filters with enhanced options
const localFilters = ref({
  status: props.filters.status,
  dateRange: props.filters.startDate && props.filters.endDate
    ? [props.filters.startDate, props.filters.endDate]
    : null,
  restaurantName: props.filters.restaurantName
});

// Available statuses for dropdown
const availableStatuses = computed(() => {
  // 直接使用後端傳入的字串狀態值
  const actualStatuses = [...new Set(reservations.value.map(r => r.status))];
  return actualStatuses.filter(status => status); // 過濾掉空值
});

// Date shortcuts for quick selection
const dateShortcuts = [
  {
    text: '今天',
    value: () => {
      const today = new Date();
      return [today, today];
    }
  },
  {
    text: '最近一週',
    value: () => {
      const end = new Date();
      const start = new Date();
      start.setTime(start.getTime() - 3600 * 1000 * 24 * 7);
      return [start, end];
    }
  },
  {
    text: '最近一個月',
    value: () => {
      const end = new Date();
      const start = new Date();
      start.setTime(start.getTime() - 3600 * 1000 * 24 * 30);
      return [start, end];
    }
  },
  {
    text: '最近三個月',
    value: () => {
      const end = new Date();
      const start = new Date();
      start.setTime(start.getTime() - 3600 * 1000 * 24 * 90);
      return [start, end];
    }
  }
];

// Computed properties
const filteredReservations = computed(() => {
  let filtered = reservations.value;

  // 狀態篩選
  if (localFilters.value.status) {
    filtered = filtered.filter(r => r.status === localFilters.value.status);
  }

  // 日期範圍篩選（針對預約日期）
  if (localFilters.value.dateRange && localFilters.value.dateRange.length === 2) {
    const [startDate, endDate] = localFilters.value.dateRange;
    filtered = filtered.filter(r => {
      const reservationDate = r.reservationDate;
      return reservationDate >= startDate && reservationDate <= endDate;
    });
  }

  // 餐廳名稱篩選
  if (localFilters.value.restaurantName && localFilters.value.restaurantName.trim()) {
    const searchText = localFilters.value.restaurantName.trim().toLowerCase();
    filtered = filtered.filter(r =>
      r.restaurantName.toLowerCase().includes(searchText)
    );
  }

  return filtered;
});

const displayedReservations = computed(() => {
  const start = (currentPage.value - 1) * pageSize.value;
  const end = start + pageSize.value;
  return filteredReservations.value.slice(start, end);
});

const hasReservations = computed(() => {
  return filteredReservations.value.length > 0;
});

const totalPages = computed(() => {
  return Math.ceil(filteredReservations.value.length / pageSize.value);
});

// Statistics
const statistics = computed(() => {
  const total = filteredReservations.value.length;
  const completed = filteredReservations.value.filter(r => r.status === '已完成').length;
  const confirmed = filteredReservations.value.filter(r => r.status === '已確認').length;
  const cancelled = filteredReservations.value.filter(r => r.status === '已取消').length;

  return { total, completed, confirmed, cancelled };
});

// Methods
const loadReservations = async () => {
  try {
    await reservationStore.fetchMyReservations(currentPage.value, pageSize.value);
  } catch (error) {
    handleComponentError(error, '載入預約列表', {
      retryCallback: loadReservations
    });
  }
};

const handleFilterChange = () => {
  // 所有篩選條件都即時更新
  currentPage.value = 1; // 重置到第一頁
};

// 判斷訂單是否已取消或超過預約時間
const isReservationExpiredOrCancelled = (reservation) => {
  // 如果已取消，直接返回 true
  if (reservation.status === '已取消') {
    return true;
  }

  // 檢查是否超過預約時間
  try {
    const reservationDateTime = getReservationDateTime(reservation);
    if (!reservationDateTime) return false;

    const now = new Date();
    // 如果預約時間已過，返回 true
    return reservationDateTime.getTime() < now.getTime();
  } catch (error) {
    console.error('檢查預約時間時發生錯誤:', error);
    return false;
  }
};

// 獲取預約的完整日期時間對象
const getReservationDateTime = (reservation) => {
  try {
    let dateStr = '';
    let timeStr = '';

    // 獲取日期
    if (reservation.reservationDate) {
      dateStr = reservation.reservationDate;
    } else if (reservation.reserveDate) {
      dateStr = reservation.reserveDate;
    }

    // 獲取時間
    if (reservation.reservationTime) {
      timeStr = reservation.reservationTime;
    } else if (reservation.reserveTime) {
      timeStr = reservation.reserveTime;
    }

    if (dateStr && timeStr) {
      const dateTimeStr = `${dateStr}T${timeStr}:00`;
      const dateTime = new Date(dateTimeStr);

      if (!isNaN(dateTime.getTime())) {
        return dateTime;
      }
    }

    // 如果有完整的日期時間字段
    if (reservation.reservationDateTime) {
      const dateTime = new Date(reservation.reservationDateTime);
      if (!isNaN(dateTime.getTime())) {
        return dateTime;
      }
    }

    return null;
  } catch (error) {
    console.error('解析預約日期時間時發生錯誤:', error);
    return null;
  }
};

// 新增判斷是否顯示付款按鈕的方法
const shouldShowPaymentButton = (reservation) => {
  // 根據 paymentStatus 判斷是否顯示付款按鈕
  const paymentStatus = reservation.paymentStatus;

  // 只有待付款和付款失敗的狀態才顯示付款按鈕
  return paymentStatus === '待付款' || paymentStatus === '付款失敗';
};

// 跳轉到餐廳詳細頁面
const goToRestaurant = (id) => {
  router.push({ name: 'RestaurantDetailMain', params: { id: id } });
};

const applyFilters = async () => {
  try {
    // 將本地篩選條件轉換為API格式
    const apiFilters = {
      status: localFilters.value.status,
      startDate: localFilters.value.dateRange ? localFilters.value.dateRange[0] : null,
      endDate: localFilters.value.dateRange ? localFilters.value.dateRange[1] : null,
      restaurantName: localFilters.value.restaurantName
    };

    // 更新父組件的篩選條件
    emit('update:filters', apiFilters);

    // 應用篩選條件並重新載入數據
    await reservationStore.applyFilters(apiFilters);

    // 重置到第一頁
    currentPage.value = 1;

    ElMessage.success(`找到 ${filteredReservations.value.length} 筆符合條件的預約`);
  } catch (error) {
    handleComponentError(error, '應用篩選條件', {
      retryCallback: applyFilters
    });
  }
};

const resetFilters = async () => {
  // 重置本地篩選條件
  localFilters.value = {
    status: null,
    dateRange: null,
    restaurantName: null
  };

  try {
    await reservationStore.clearFilters();

    // 更新父組件的篩選條件
    emit('update:filters', {
      status: null,
      startDate: null,
      endDate: null,
      restaurantName: null
    });

    // 重置到第一頁
    currentPage.value = 1;

    ElMessage.info('篩選條件已重置');
  } catch (error) {
    handleComponentError(error, '重置篩選條件', {
      retryCallback: resetFilters,
      showUserFeedback: true
    });
  }
};

const handleSizeChange = async (size) => {
  pageSize.value = size;
  currentPage.value = 1; // 重置到第一頁
  try {
    await loadReservations();
  } catch (error) {
    handleComponentError(error, '變更頁面大小', {
      retryCallback: () => handleSizeChange(size)
    });
  }
};

const handleCurrentChange = async (page) => {
  currentPage.value = page;
  try {
    await loadReservations();
  } catch (error) {
    handleComponentError(error, '切換頁面', {
      retryCallback: () => handleCurrentChange(page)
    });
  }
};

const handlePayment = async (reservation) => {
  try {
    const baseUrl = window.location.origin;
    const response = await reservationStore.createPaymentOrder(reservation.reservationId, 100, baseUrl);
    const { redirectUrl } = response.data;

    if (redirectUrl) {
      const connector = redirectUrl.includes('?') ? '&' : '?';
      const fullUrl = `${baseUrl}${redirectUrl}${connector}returnBase=${encodeURIComponent(baseUrl)}`;
      window.location.href = fullUrl;
    } else {
      ElMessage.error('未取得付款跳轉連結');
    }
  } catch (error) {
    ElMessage.error('付款失敗');
    console.error(error);
  }
};

// Watch for external filter changes
watch(() => props.filters, (newFilters) => {
  localFilters.value = {
    status: newFilters.status,
    dateRange: newFilters.startDate && newFilters.endDate
      ? [newFilters.startDate, newFilters.endDate]
      : null,
    restaurantName: newFilters.restaurantName
  };
}, { deep: true });

// Initial load
onMounted(() => {
  loadReservations();
});
</script>

<style scoped>
.reservation-list-container {
  width: 100%;
}

.filter-section {
  margin-bottom: 20px;
}

.filter-card {
  padding: 6px;
  border-radius: 8px;
  box-shadow: 0 1px 8px rgba(0, 0, 0, 0.06);
  transition: all 0.3s ease;
}

.filter-card:hover {
  box-shadow: 0 2px 12px rgba(0, 0, 0, 0.1);
}

.stats-section {
  margin-bottom: 16px;
}

.stats-card {
  position: relative;
  padding: 12px 16px;
  border-radius: 8px;
  overflow: hidden;
  transition: all 0.3s ease;
  cursor: pointer;
}

.stats-card:hover {
  transform: translateY(-2px);
  box-shadow: 0 4px 15px rgba(0, 0, 0, 0.12);
}

.stats-card.stats-total {
  background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
  color: white;
}

.stats-card.stats-completed {
  background: linear-gradient(135deg, #84fab0 0%, #8fd3f4 100%);
  color: white;
}

.stats-card.stats-confirmed {
  background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
  color: white;
}

.stats-card.stats-pending {
  background: linear-gradient(135deg, #ffecd2 0%, #fcb69f 100%);
  color: #8b4513;
}

.stats-card.stats-cancelled {
  background: linear-gradient(135deg, #d299c2 0%, #fef9d7 100%);
  color: #666;
}

.stats-content {
  position: relative;
  z-index: 2;
}

.stats-number {
  font-size: 24px;
  font-weight: bold;
  margin-bottom: 2px;
}

.stats-label {
  font-size: 13px;
  opacity: 0.9;
}

.stats-icon {
  position: absolute;
  right: 12px;
  top: 50%;
  transform: translateY(-50%);
  font-size: 28px;
  opacity: 0.3;
  z-index: 1;
}

.list-section {
  min-height: 200px;
}

.reservation-items {
  display: flex;
  flex-direction: column;
  gap: 12px;
  margin-bottom: 16px;
}

.reservation-item {
  transition: all 0.3s ease;
  border-radius: 8px;
  border: 1px solid #f0f0f0;
}

.reservation-item:hover {
  box-shadow: 0 4px 15px rgba(0, 0, 0, 0.12);
  transform: translateY(-1px);
}

.reservation-cancelled {
  opacity: 0.7;
  background-color: #fafafa;
}

.reservation-header {
  display: flex;
  justify-content: space-between;
  align-items: flex-start;
  margin-bottom: 12px;
  flex-wrap: wrap;
  gap: 12px;
}

.restaurant-info h3 {
  margin: 0 0 8px 0;
  font-size: 18px;
  color: #303133;
  font-weight: 600;
}

.tags-container {
  display: flex;
  gap: 8px;
  flex-wrap: wrap;
}

.payment-tag {
  margin-left: 0;
}

.reservation-actions {
  display: flex;
  gap: 8px;
  flex-wrap: wrap;
}

.reservation-details {
  padding-top: 12px;
  border-top: 1px solid #f0f0f0;
}

.detail-row {
  display: flex;
  align-items: center;
  margin-bottom: 8px;
  padding: 4px 0;
}

.detail-icon {
  margin-right: 8px;
  color: #409eff;
  font-size: 16px;
}

.label {
  font-weight: 500;
  color: #606266;
  margin-right: 8px;
  min-width: 80px;
}

.value {
  color: #303133;
  word-break: break-word;
  flex: 1;
}

.pagination-container {
  display: flex;
  justify-content: center;
  margin-top: 20px;
  padding: 12px 0;
}

.custom-pagination {
  background: white;
  border-radius: 8px;
  padding: 12px 16px;
  box-shadow: 0 1px 8px rgba(0, 0, 0, 0.06);
}

/* Element Plus 組件樣式覆蓋 */
:deep(.el-button-group .el-button) {
  margin-left: 0;
  border-radius: 6px;
}

:deep(.el-button-group .el-button:first-child) {
  border-radius: 6px 0 0 6px;
}

:deep(.el-button-group .el-button:last-child) {
  border-radius: 0 6px 6px 0;
}

:deep(.el-tag) {
  border-radius: 20px;
  font-weight: 500;
}

:deep(.el-card__body) {
  padding: 16px;
}

@media (max-width: 768px) {
  .reservation-header {
    flex-direction: column;
  }

  .reservation-actions {
    width: 100%;
    justify-content: flex-start;
  }

  :deep(.el-form--inline .el-form-item) {
    display: block;
    margin-bottom: 16px;
  }

  .stats-section :deep(.el-col) {
    margin-bottom: 12px;
  }

  .detail-row {
    flex-direction: column;
    align-items: flex-start;
    gap: 4px;
  }

  .detail-icon {
    margin-bottom: 4px;
  }
}

/* 美化動畫效果 */
@keyframes fadeInUp {
  from {
    opacity: 0;
    transform: translateY(30px);
  }

  to {
    opacity: 1;
    transform: translateY(0);
  }
}

.reservation-item {
  animation: fadeInUp 0.6s ease-out;
}

.stats-card {
  animation: fadeInUp 0.6s ease-out;
}

/* 載入狀態美化 */
:deep(.el-loading-mask) {
  background-color: rgba(255, 255, 255, 0.8);
  backdrop-filter: blur(4px);
}
</style>