<template>
  <div class="reservation-detail-container" v-loading="loading">
    <el-card class="detail-card">
      <template #header>
        <div class="card-header">
          <h2>預約詳情</h2>
          <div class="status-tags">
            <el-tag :type="getStatusTagType(reservation?.status)" size="large">
              {{ getStatusText(reservation?.status) }}
            </el-tag>
            <el-tag v-if="reservation?.status !== 2" :type="getPaymentTagType(reservation?.payment?.status === 1)"
              size="large" class="payment-tag">
              {{ reservation?.payment?.status === 1 ? '已付款' : '未付款' }}
            </el-tag>
          </div>
        </div>
      </template>

      <!-- 支付處理組件 -->
      <PaymentProcessor :reservation="reservation" :visible="showPaymentProcessor" @close="showPaymentProcessor = false"
        @payment-success="handlePaymentSuccess" @payment-error="handlePaymentError" />

      <div v-if="!reservation" class="empty-state">
        <el-empty description="無法載入預約詳情" />
      </div>

      <div v-else class="detail-content">
        <!-- 餐廳信息 -->
        <div class="section restaurant-section">
          <h3 class="section-title">餐廳資訊</h3>
          <div class="info-grid">
            <div class="info-item">
              <span class="label">餐廳名稱：</span>
              <span class="value">{{ reservation.restaurantName }}</span>
            </div>
            <div class="info-item">
              <span class="label">餐廳地址：</span>
              <span class="value">{{ reservation.restaurantAddress || '未提供' }}</span>
            </div>
          </div>
        </div>

        <!-- 預約信息 -->
        <div class="section reservation-section">
          <h3 class="section-title">預約資訊</h3>
          <div class="info-grid">
            <div class="info-item">
              <span class="label">預約日期：</span>
              <span class="value">{{ formatDate(reservation.reservationTime) }}</span>
            </div>
            <div class="info-item">
              <span class="label">預約時間：</span>
              <span class="value">{{ formatTime(reservation.reservationTime) }}</span>
            </div>
            <div class="info-item">
              <span class="label">預約人數：</span>
              <span class="value">{{ reservation.partySize }} 人</span>
            </div>
            <div class="info-item">
              <span class="label">聯絡電話：</span>
              <span class="value">{{ reservation.contactPhone || '未提供' }}</span>
            </div>
            <div class="info-item full-width" v-if="reservation.specialRequests">
              <span class="label">特殊要求：</span>
              <span class="value">{{ reservation.specialRequests }}</span>
            </div>
            <div class="info-item">
              <span class="label">建立時間：</span>
              <span class="value">{{ formatDateTime(reservation.createdAt) }}</span>
            </div>
            <div class="info-item" v-if="reservation.updatedAt">
              <span class="label">最後更新：</span>
              <span class="value">{{ formatDateTime(reservation.updatedAt) }}</span>
            </div>
          </div>
        </div>

        <!-- 支付信息 -->
        <div class="section payment-section">
          <h3 class="section-title">支付資訊</h3>
          <div v-if="!reservation.payment" class="empty-payment">
            <el-empty description="尚未有支付記錄" :image-size="100">
              <template #extra>
                <el-button v-if="reservation.status !== 2" type="primary" @click="handlePayment">
                  立即支付訂金
                </el-button>
              </template>
            </el-empty>
          </div>
          <div v-else class="info-grid">
            <div class="info-item">
              <span class="label">支付狀態：</span>
              <span class="value">
                <el-tag :type="getPaymentStatusTagType(reservation.payment.status)">
                  {{ getPaymentStatusText(reservation.payment.status) }}
                </el-tag>
              </span>
            </div>
            <div class="info-item">
              <span class="label">支付金額：</span>
              <span class="value">NT$ {{ reservation.payment.amount }}</span>
            </div>
            <div class="info-item">
              <span class="label">交易編號：</span>
              <span class="value">{{ reservation.payment.transactionId || '尚未完成交易' }}</span>
            </div>
            <div class="info-item">
              <span class="label">支付時間：</span>
              <span class="value">{{ reservation.payment.createdAt ? formatDateTime(reservation.payment.createdAt) :
                '尚未支付'
              }}</span>
            </div>
            <div class="payment-actions" v-if="reservation.payment.status === 0">
              <el-button type="primary" @click="handlePayment">繼續支付</el-button>
            </div>
          </div>
        </div>

        <!-- 操作按鈕 -->
        <div class="section actions-section">
          <el-button-group>
            <el-button v-if="canModify(reservation)" type="primary" @click="$emit('edit-reservation', reservation)">
              修改預約
            </el-button>
            <el-button v-if="canCancel(reservation)" type="danger" @click="$emit('cancel-reservation', reservation)">
              取消預約
            </el-button>
            <el-button v-if="!reservation.payment && reservation.status !== 2" type="warning" @click="handlePayment">
              支付訂金
            </el-button>
            <el-button @click="$emit('back')">返回列表</el-button>
          </el-button-group>
        </div>

        <!-- 通知歷史 -->
        <div class="section notifications-section">
          <h3 class="section-title">通知歷史</h3>
          <div v-if="loadingNotifications" class="loading-notifications">
            <el-skeleton :rows="3" animated />
          </div>
          <div v-else-if="!notifications.length" class="empty-notifications">
            <el-empty description="暫無通知記錄" :image-size="100" />
          </div>
          <div v-else class="notifications-list">
            <el-timeline>
              <el-timeline-item v-for="notification in notifications" :key="notification.id"
                :type="getNotificationTimelineType(notification.type)"
                :timestamp="formatDateTime(notification.createdAt)">
                <h4>{{ getNotificationTitle(notification.type) }}</h4>
                <p>{{ notification.message }}</p>
              </el-timeline-item>
            </el-timeline>
          </div>
        </div>
      </div>
    </el-card>
  </div>
</template>

<script setup>
import { ref, computed, onMounted, watch } from 'vue';
import { useReservationStore } from '@/stores/reservation';
import { useNotificationStore } from '@/stores/notification';
import { handleError } from '@/utils/errorHandler';
import { ElMessage } from 'element-plus';
import PaymentProcessor from './PaymentProcessor.vue';

// Props
const props = defineProps({
  reservationId: {
    type: [String, Number],
    required: true
  }
});

// Emits
const emit = defineEmits([
  'edit-reservation',
  'cancel-reservation',
  'back'
]);

// Stores
const reservationStore = useReservationStore();
const notificationStore = useNotificationStore();

// Reactive state
const loading = ref(false);
const loadingNotifications = ref(false);
const reservation = ref(null);
const notifications = ref([]);
const showPaymentProcessor = ref(false);

// 載入預約詳情
const loadReservationDetails = async () => {
  loading.value = true;
  try {
    console.log('載入預約詳情，ID:', props.reservationId);
    const data = await reservationStore.fetchReservationById(props.reservationId);
    reservation.value = data;
    console.log('預約詳情:', reservation.value);
  } catch (error) {
    handleError(error, '載入預約詳情');
  } finally {
    loading.value = false;
  }
};

// 載入通知歷史
const loadNotifications = async () => {
  if (!props.reservationId) return;

  loadingNotifications.value = true;
  try {
    const response = await notificationStore.fetchReservationNotifications(props.reservationId);
    notifications.value = response.notifications || [];
  } catch (error) {
    handleError(error, '載入通知歷史');
  } finally {
    loadingNotifications.value = false;
  }
};

// 處理支付
const handlePayment = async () => {
  try {
    if (!reservation.value) return;

    // 直接顯示支付處理組件
    showPaymentProcessor.value = true;
  } catch (error) {
    handleError(error, '處理支付');
  }
};

// 處理支付成功
const handlePaymentSuccess = async (paymentData) => {
  try {
    ElMessage.success('支付成功！');
    // 重新載入預約詳情以更新狀態
    await loadReservationDetails();
    // 重新載入通知
    await loadNotifications();
  } catch (error) {
    handleError(error, '處理支付成功回調');
  }
};

// 處理支付錯誤
const handlePaymentError = (errorData) => {
  ElMessage.error(errorData?.message || '支付處理失敗，請稍後再試');
};

// 格式化日期時間
const formatDateTime = (dateTimeString) => {
  if (!dateTimeString) return '';
  const date = new Date(dateTimeString);
  return date.toLocaleString('zh-TW', {
    year: 'numeric',
    month: '2-digit',
    day: '2-digit',
    hour: '2-digit',
    minute: '2-digit'
  });
};

// 格式化日期
const formatDate = (dateTimeString) => {
  if (!dateTimeString) return '';
  const date = new Date(dateTimeString);
  return date.toLocaleDateString('zh-TW', {
    year: 'numeric',
    month: '2-digit',
    day: '2-digit'
  });
};

// 格式化時間
const formatTime = (dateTimeString) => {
  if (!dateTimeString) return '';
  const date = new Date(dateTimeString);
  return date.toLocaleTimeString('zh-TW', {
    hour: '2-digit',
    minute: '2-digit'
  });
};

// 獲取狀態文字
const getStatusText = (status) => {
  const statusMap = {
    0: '待確認',
    1: '已確認',
    2: '已取消'
  };
  return statusMap[status] || '待確認';
};

// 獲取狀態標籤類型
const getStatusTagType = (status) => {
  const statusMap = {
    0: 'warning', // 待確認
    1: 'success', // 已確認
    2: 'info'     // 已取消
  };
  return statusMap[status] || 'info';
};

// 獲取支付標籤類型
const getPaymentTagType = (hasPaid) => {
  return hasPaid ? 'success' : 'warning';
};

// 獲取支付狀態文字
const getPaymentStatusText = (status) => {
  const statusMap = {
    0: '待支付',
    1: '已支付',
    2: '支付失敗',
    3: '已退款'
  };
  return statusMap[status] || '未知狀態';
};

// 獲取支付狀態標籤類型
const getPaymentStatusTagType = (status) => {
  const statusMap = {
    0: 'warning',  // 待支付
    1: 'success',  // 已支付
    2: 'danger',   // 支付失敗
    3: 'info'      // 已退款
  };
  return statusMap[status] || 'info';
};

// 獲取通知標題
const getNotificationTitle = (type) => {
  const titleMap = {
    'reservation_created': '預約已建立',
    'reservation_confirmed': '預約已確認',
    'reservation_cancelled': '預約已取消',
    'payment_completed': '支付已完成',
    'payment_failed': '支付失敗',
    'reservation_updated': '預約已更新',
    'reservation_reminder': '預約提醒'
  };
  return titleMap[type] || '系統通知';
};

// 獲取通知時間軸類型
const getNotificationTimelineType = (type) => {
  const typeMap = {
    'reservation_created': 'primary',
    'reservation_confirmed': 'success',
    'reservation_cancelled': 'danger',
    'payment_completed': 'success',
    'payment_failed': 'danger',
    'reservation_updated': 'warning',
    'reservation_reminder': 'info'
  };
  return typeMap[type] || 'info';
};

// 判斷是否可以修改預約
const canModify = (reservation) => {
  if (!reservation) return false;
  if (reservation.status === 2) return false; // 已取消不可修改

  try {
    const reserveDateTime = new Date(reservation.reservationTime);
    const now = new Date();
    const hoursDiff = (reserveDateTime - now) / (1000 * 60 * 60);

    return hoursDiff > 24; // 需要提前24小時修改
  } catch (error) {
    console.error('日期計算錯誤:', error);
    return false;
  }
};

// 判斷是否可以取消預約
const canCancel = (reservation) => {
  if (!reservation) return false;
  if (reservation.status === 2) return false; // 已取消不可再取消

  try {
    const reserveDateTime = new Date(reservation.reservationTime);
    const now = new Date();
    const hoursDiff = (reserveDateTime - now) / (1000 * 60 * 60);

    return hoursDiff > 24; // 需要提前24小時取消
  } catch (error) {
    console.error('日期計算錯誤:', error);
    return false;
  }
};

// 監聽預約ID變化
watch(
  () => props.reservationId,
  (newId) => {
    if (newId) {
      loadReservationDetails();
      loadNotifications();
    }
  },
  { immediate: true }
);

// 組件掛載時載入數據
// onMounted(() => {
//   if (props.reservationId) {
//     loadReservationDetails();
//     loadNotifications();
//   }
// });
</script>

<style scoped>
.reservation-detail-container {
  max-width: 800px;
  margin: 0 auto;
  padding: 20px 0;
}

.detail-card {
  border-radius: 8px;
}

.card-header {
  display: flex;
  justify-content: space-between;
  align-items: center;
  flex-wrap: wrap;
  gap: 10px;
}

.card-header h2 {
  margin: 0;
  font-size: 24px;
  color: #303133;
}

.status-tags {
  display: flex;
  gap: 10px;
}

.payment-tag {
  margin-left: 8px;
}

.detail-content {
  display: flex;
  flex-direction: column;
  gap: 24px;
}

.section {
  border-bottom: 1px solid #ebeef5;
  padding-bottom: 20px;
}

.section:last-child {
  border-bottom: none;
  padding-bottom: 0;
}

.section-title {
  margin: 0 0 16px 0;
  font-size: 18px;
  color: #303133;
  font-weight: 600;
}

.info-grid {
  display: grid;
  grid-template-columns: repeat(auto-fit, minmax(250px, 1fr));
  gap: 16px;
}

.info-item {
  display: flex;
  flex-direction: column;
}

.full-width {
  grid-column: 1 / -1;
}

.label {
  font-weight: 500;
  color: #606266;
  margin-bottom: 4px;
}

.value {
  color: #303133;
  word-break: break-word;
}

.empty-state,
.empty-payment,
.empty-notifications {
  padding: 20px 0;
  text-align: center;
}

.payment-actions {
  grid-column: 1 / -1;
  margin-top: 16px;
}

.actions-section {
  display: flex;
  justify-content: center;
  padding: 20px 0;
}

.loading-notifications {
  padding: 10px;
}

.notifications-list {
  padding: 10px 0;
}

@media (max-width: 768px) {
  .reservation-detail-container {
    padding: 10px;
  }

  .card-header {
    flex-direction: column;
    align-items: flex-start;
  }

  .info-grid {
    grid-template-columns: 1fr;
  }
}
</style>