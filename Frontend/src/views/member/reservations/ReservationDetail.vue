<template>
  <div class="reservation-detail">
    <div class="page-header">
      <el-button @click="$router.go(-1)" type="primary" link class="back-btn">
        <el-icon><ArrowLeft /></el-icon>
        返回
      </el-button>
      <h2>預約詳情</h2>
    </div>

    <div v-loading="loading">
      <el-card v-if="reservation" class="detail-card">
        <!-- 預約狀態 -->
        <div class="status-section">
          <div class="status-info">
            <h3>預約狀態</h3>
            <el-tag :type="getStatusTagType(reservation.status)" size="large">
              {{ reservation.status }}
            </el-tag>
          </div>
          <div class="actions">
            <el-button
              v-if="canModify(reservation)"
              type="primary"
              @click="$router.push(`/member/reservations/${reservation.reservationId}/edit`)"
            >
              修改預約
            </el-button>
            <el-button
              v-if="canCancel(reservation)"
              type="danger"
              @click="showCancelDialog"
            >
              取消預約
            </el-button>
          </div>
        </div>

        <el-divider />

        <!-- 餐廳資訊 -->
        <div class="section">
          <div class="section-header">
            <h3>餐廳資訊</h3>
            <el-button 
              type="primary" 
              plain 
              size="small"
              @click="goToRestaurant"
            >
              前往餐廳頁面
            </el-button>
          </div>
          <div class="info-grid">
            <div class="info-item">
              <span class="label">餐廳名稱</span>
              <span class="value">{{ reservation.restaurantName }}</span>
            </div>
            <div class="info-item">
              <span class="label">餐廳電話</span>
              <span class="value">{{ reservation.restaurantPhone }}</span>
            </div>
          </div>
        </div>

        <el-divider />

        <!-- 預約資訊 -->
        <div class="section">
          <h3>預約資訊</h3>
          <div class="info-grid">
            <div class="info-item">
              <span class="label">預約日期</span>
              <span class="value">{{ formatDate(reservation.reservationDate) }}</span>
            </div>
            <div class="info-item">
              <span class="label">預約時間</span>
              <span class="value">{{ reservation.reservationTime }}</span>
            </div>
            <div class="info-item">
              <span class="label">預約人數</span>
              <span class="value">{{ reservation.partySize }}人</span>
            </div>
            <div class="info-item">
              <span class="label">聯絡電話</span>
              <span class="value">{{ reservation.contactPhone }}</span>
            </div>
            <div v-if="reservation.specialRequests" class="info-item full-width">
              <span class="label">特殊需求</span>
              <span class="value">{{ reservation.specialRequests }}</span>
            </div>
          </div>
        </div>

        <el-divider />

        <!-- 付款資訊 -->
        <div v-if="reservation.advancePay" class="section">
          <h3>付款資訊</h3>
          <div class="info-grid">
            <div class="info-item">
              <span class="label">需要訂金</span>
              <span class="value">是</span>
            </div>
            <div class="info-item">
              <span class="label">付款狀態</span>
              <el-tag :type="getPaymentTagType(reservation.paymentStatus)">
                {{ reservation.paymentStatusText || '待付款' }}
              </el-tag>
            </div>
            <div v-if="reservation.paymentOrderNo" class="info-item">
              <span class="label">訂單編號</span>
              <span class="value">{{ reservation.paymentOrderNo }}</span>
            </div>
            <div v-if="reservation.paymentDate" class="info-item">
              <span class="label">付款時間</span>
              <span class="value">{{ formatDateTime(reservation.paymentDate) }}</span>
            </div>
            <div v-if="reservation.advanceCost" class="info-item">
              <span class="label">訂金金額</span>
              <span class="value">NT$ {{ reservation.advanceCost }}</span>
            </div>
          </div>
          
          <!-- 付款按鈕 -->
          <div v-if="needPayment(reservation)" class="payment-actions">
            <el-button type="primary" @click="goToPayment">前往付款</el-button>
          </div>
        </div>

        <el-divider />

        <!-- 確認資訊 -->
        <div v-if="reservation.isConfirmed" class="section">
          <h3>確認資訊</h3>
          <div class="info-grid">
            <div class="info-item">
              <span class="label">確認狀態</span>
              <el-tag type="success">已確認</el-tag>
            </div>
            <div v-if="reservation.confirmedDate" class="info-item">
              <span class="label">確認時間</span>
              <span class="value">{{ formatDateTime(reservation.confirmedDate) }}</span>
            </div>
            <div v-if="reservation.confirmedBy" class="info-item">
              <span class="label">確認人員</span>
              <span class="value">{{ reservation.confirmedBy }}</span>
            </div>
          </div>
        </div>

        <el-divider />

        <!-- 取消資訊 -->
        <div v-if="reservation.reserveStatus === 3" class="section">
          <h3>取消資訊</h3>
          <div class="info-grid">
            <div v-if="reservation.cancelDate" class="info-item">
              <span class="label">取消時間</span>
              <span class="value">{{ formatDateTime(reservation.cancelDate) }}</span>
            </div>
            <div v-if="reservation.cancelReason" class="info-item full-width">
              <span class="label">取消原因</span>
              <span class="value">{{ reservation.cancelReason }}</span>
            </div>
          </div>
        </div>

        <el-divider />

        <!-- 系統資訊 -->
        <div class="section">
          <h3>系統資訊</h3>
          <div class="info-grid">
            <div class="info-item">
              <span class="label">建立時間</span>
              <span class="value">{{ formatDateTime(reservation.createdDate) }}</span>
            </div>
            <div class="info-item">
              <span class="label">最後更新</span>
              <span class="value">{{ formatDateTime(reservation.updatedDate) }}</span>
            </div>
          </div>
        </div>
      </el-card>

      <!-- 通知歷史 -->
      <el-card v-if="notifications.length > 0" class="notifications-card">
        <template #header>
          <h3>通知歷史</h3>
        </template>
        <el-timeline>
          <el-timeline-item
            v-for="notification in notifications"
            :key="notification.notificationId"
            :timestamp="formatDateTime(notification.createdDate)"
            placement="top"
          >
            <div class="notification-item">
              <h4>{{ notification.title }}</h4>
              <p>{{ notification.content }}</p>
              <div class="notification-meta">
                <el-tag size="small" :type="notification.isRead ? 'success' : 'warning'">
                  {{ notification.isRead ? '已讀' : '未讀' }}
                </el-tag>
                <span class="notification-type">{{ notification.notificationTypeText }}</span>
              </div>
            </div>
          </el-timeline-item>
        </el-timeline>
      </el-card>
    </div>

    <!-- 取消預約對話框 -->
    <el-dialog v-model="cancelDialogVisible" title="取消預約" width="400px">
      <el-form :model="cancelForm" :rules="cancelRules" ref="cancelFormRef">
        <el-form-item label="取消原因" prop="cancelReason">
          <el-input
            v-model="cancelForm.cancelReason"
            type="textarea"
            :rows="4"
            placeholder="請說明取消原因"
          />
        </el-form-item>
      </el-form>
      <template #footer>
        <el-button @click="cancelDialogVisible = false">取消</el-button>
        <el-button type="danger" @click="submitCancel" :loading="cancelLoading">確認取消</el-button>
      </template>
    </el-dialog>
  </div>
</template>

<script setup>
import { ref, reactive, onMounted } from 'vue';
import { useRoute, useRouter } from 'vue-router';
import { ElMessage } from 'element-plus';
import { ArrowLeft } from '@element-plus/icons-vue';
import reservationApi from '@/api/reservation';
import notificationApi from '@/api/notification';
// import paymentApi from '@/api/payment';

const route = useRoute();
const router = useRouter();

// 響應式數據
const loading = ref(false);
const reservation = ref(null);
const notifications = ref([]);

// 取消預約相關
const cancelDialogVisible = ref(false);
const cancelLoading = ref(false);
const cancelFormRef = ref(null);

const cancelForm = reactive({
  cancelReason: ''
});

const cancelRules = {
  cancelReason: [{ required: true, message: '請說明取消原因', trigger: 'blur' }]
};

// 方法
const loadReservationDetail = async () => {
  loading.value = true;
  try {
    const reservationId = route.params.id;
    const response = await reservationApi.getReservation(reservationId);
    reservation.value = response.data.data;
    
    // 載入通知歷史 (因 API 函式不存在而暫時停用)
    // await loadNotifications(reservationId);
  } catch (error) {
    console.error('載入預約詳情失敗:', error);
    ElMessage.error('載入預約詳情失敗，請稍後再試');
    router.push('/member/reservations');
  } finally {
    loading.value = false;
  }
};

const loadNotifications = async (reservationId) => {
  try {
    const response = await notificationApi.getReservationNotifications(reservationId);
    notifications.value = response.data;
  } catch (error) {
    console.error('載入通知歷史失敗:', error);
    // 不顯示錯誤訊息，因為這不是關鍵功能
  }
};

const getStatusTagType = (status) => {
  const statusMap = {
    '待確認': 'warning',
    '已確認': 'success',
    '已取消': 'info',
    '已完成': 'success',
    '未到店': 'danger'
  };
  return statusMap[status] || 'info';
};

const getPaymentTagType = (status) => {
  const statusMap = {
    1: 'warning', // 待付款
    2: 'success', // 已付款
    3: 'danger',  // 付款失敗
    4: 'info',    // 已退款
    5: 'warning'  // 退款中
  };
  return statusMap[status] || 'warning';
};

const formatDate = (dateStr) => {
  return new Date(dateStr).toLocaleDateString('zh-TW');
};

const formatDateTime = (dateTimeStr) => {
  return new Date(dateTimeStr).toLocaleString('zh-TW');
};

const canModify = (reservation) => {
  const canModifyStatus = [1, 2].includes(reservation.reserveStatus);
  const reserveDateTime = new Date(`${reservation.reserveDate} ${reservation.reserveTime}`);
  const now = new Date();
  const timeDiff = reserveDateTime.getTime() - now.getTime();
  const hoursDiff = timeDiff / (1000 * 60 * 60);
  
  return canModifyStatus && hoursDiff > 48;
};

const canCancel = (reservation) => {
  const canCancelStatus = [1, 2].includes(reservation.reserveStatus);
  const reserveDateTime = new Date(`${reservation.reserveDate} ${reservation.reserveTime}`);
  const now = new Date();
  const timeDiff = reserveDateTime.getTime() - now.getTime();
  const hoursDiff = timeDiff / (1000 * 60 * 60);
  
  return canCancelStatus && hoursDiff > 24;
};

const needPayment = (reservation) => {
  return reservation.advancePay && (!reservation.paymentStatus || reservation.paymentStatus === 1);
};

const showCancelDialog = () => {
  cancelForm.cancelReason = '';
  cancelDialogVisible.value = true;
};

const submitCancel = async () => {
  if (!cancelFormRef.value) return;
  
  try {
    await cancelFormRef.value.validate();
    cancelLoading.value = true;

    await reservationApi.cancelReservation(reservation.value.reservationId, {
      cancelReason: cancelForm.cancelReason
    });
    
    ElMessage.success('預約取消成功！');
    cancelDialogVisible.value = false;
    
    // 重新載入預約詳情
    await loadReservationDetail();
  } catch (error) {
    console.error('取消預約失敗:', error);
    if (error.response?.data?.message) {
      ElMessage.error(error.response.data.message);
    } else {
      ElMessage.error('取消預約失敗，請稍後再試');
    }
  } finally {
    cancelLoading.value = false;
  }
};

const goToPayment = async () => {
  try {
    // 計算預估消費金額（假設每人平均消費500元）
    const estimatedAmount = reservation.value.reserveNumber * 500;
    
    // 建立付款訂單
    const paymentResponse = await paymentApi.createPaymentOrder({
      reservationId: reservation.value.reservationId,
      amount: estimatedAmount,
      returnUrl: `${window.location.origin}/member/reservations/${reservation.value.reservationId}`
    });
    
    // 如果有付款URL，跳轉到付款頁面
    if (paymentResponse.data && paymentResponse.data.paymentUrl) {
      window.location.href = paymentResponse.data.paymentUrl;
    } else {
      ElMessage.error('無法獲取付款頁面，請稍後再試');
    }
  } catch (error) {
    console.error('建立付款訂單失敗:', error);
    if (error.response?.data?.message) {
      ElMessage.error(error.response.data.message);
    } else {
      ElMessage.error('建立付款訂單失敗，請稍後再試');
    }
  }
};

const goToRestaurant = () => {
  if (reservation.value && reservation.value.restaurantId) {
    router.push({ 
      name: 'RestaurantDetailMain', 
      params: { id: reservation.value.restaurantId } 
    });
  }
};

// 生命週期
onMounted(() => {
  loadReservationDetail();
});
</script>

<style scoped>
.reservation-detail {
  padding: 20px;
  max-width: 800px;
  margin: 0 auto;
}

.page-header {
  margin-bottom: 20px;
}

.back-btn {
  margin-bottom: 10px;
  padding: 0;
}

.page-header h2 {
  margin: 0;
  color: #303133;
}

.detail-card {
  margin-bottom: 20px;
}

.status-section {
  display: flex;
  justify-content: space-between;
  align-items: flex-start;
  margin-bottom: 20px;
}

.status-info h3 {
  margin: 0 0 10px 0;
  color: #303133;
}

.actions {
  display: flex;
  gap: 10px;
}

.section {
  margin: 20px 0;
}

.section-header {
  display: flex;
  justify-content: space-between;
  align-items: center;
  margin-bottom: 15px;
}

.section-header h3 {
  margin: 0;
}

.section h3 {
  margin: 0 0 15px 0;
  color: #303133;
  font-size: 16px;
}

.info-grid {
  display: grid;
  grid-template-columns: repeat(auto-fit, minmax(250px, 1fr));
  gap: 15px;
}

.info-item {
  display: flex;
  flex-direction: column;
  gap: 5px;
}

.info-item.full-width {
  grid-column: 1 / -1;
}

.info-item .label {
  font-weight: 500;
  color: #606266;
  font-size: 14px;
}

.info-item .value {
  color: #303133;
  font-size: 15px;
}

.payment-actions {
  margin-top: 15px;
}

.notifications-card {
  margin-top: 20px;
}

.notifications-card h3 {
  margin: 0;
  color: #303133;
}

.notification-item h4 {
  margin: 0 0 8px 0;
  color: #303133;
  font-size: 14px;
}

.notification-item p {
  margin: 0 0 10px 0;
  color: #606266;
  font-size: 13px;
}

.notification-meta {
  display: flex;
  align-items: center;
  gap: 10px;
}

.notification-type {
  font-size: 12px;
  color: #909399;
}

@media (max-width: 768px) {
  .reservation-detail {
    padding: 10px;
  }
  
  .status-section {
    flex-direction: column;
    gap: 15px;
  }
  
  .actions {
    align-self: stretch;
  }
  
  .info-grid {
    grid-template-columns: 1fr;
  }
}
</style>