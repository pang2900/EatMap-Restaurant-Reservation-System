<template>
  <ResponsiveMemberLayout page-title="我的預約" page-description="管理您的所有預約記錄" :breadcrumbs="['預約記錄']">
    <div class="reservations-content">

      <!-- 使用預約列表組件 -->
      <ReservationList v-model:filters="filters" :initial-page="currentPage" :initial-page-size="pageSize"
        @view-details="viewDetails" @edit-reservation="showEditDialog" @cancel-reservation="showCancelDialog"
        @pay-reservation="handlePayment" @create-reservation="$router.push('/restaurants')" />

      <!-- 修改預約對話框 -->
      <el-dialog v-model="editDialogVisible" title="修改預約" width="500px">
        <el-form :model="editForm" :rules="editRules" ref="editFormRef" label-width="100px">
          <el-form-item label="預約日期" prop="reserveDate">
            <el-date-picker v-model="editForm.reserveDate" type="date" placeholder="選擇日期" format="YYYY-MM-DD"
              value-format="YYYY-MM-DD" :disabled-date="disabledDate" @change="handleEditDateChange"
              style="width: 100%" />
          </el-form-item>
          <el-form-item label="預約時間" prop="reserveTime">
            <el-select v-model="editForm.reserveTime" placeholder="選擇時間" style="width: 100%"
              :loading="editTimeSlotLoading">
              <el-option v-for="timeSlot in editAvailableTimes" :key="timeSlot.timeSlotText"
                :label="`${timeSlot.timeSlotText} (${timeSlot.availabilityStatus})`" :value="timeSlot.timeSlotText"
                :disabled="!timeSlot.isAvailable" />
            </el-select>
          </el-form-item>
          <el-form-item label="預約人數" prop="reserveNumber">
            <el-input-number v-model="editForm.reserveNumber" :min="1" :max="getMaxGuestsForSelectedTime()" />
          </el-form-item>
          <el-form-item label="特殊需求">
            <el-input v-model="editForm.reserveNote" type="textarea" :rows="3" placeholder="如有任何特殊需求，請在此註明" />
          </el-form-item>
          <el-form-item label="聯絡電話" prop="phone">
            <el-input v-model="editForm.phone" type="tel" placeholder="請輸入聯絡電話" />
          </el-form-item>
        </el-form>
        <template #footer>
          <el-button @click="editDialogVisible = false">取消</el-button>
          <el-button type="primary" @click="submitEdit" :loading="editLoading">確認修改</el-button>
        </template>
      </el-dialog>

      <!-- 取消預約對話框 -->
      <el-dialog v-model="cancelDialogVisible" title="取消預約" width="400px">
        <el-form :model="cancelForm" :rules="cancelRules" ref="cancelFormRef">
          <el-form-item label="取消原因" prop="cancelReason">
            <el-input v-model="cancelForm.cancelReason" type="textarea" :rows="4" placeholder="請說明取消原因" />
          </el-form-item>
        </el-form>
        <template #footer>
          <el-button @click="cancelDialogVisible = false">取消</el-button>
          <el-button type="danger" @click="submitCancel" :loading="cancelLoading">確認取消</el-button>
        </template>
      </el-dialog>
    </div>
  </ResponsiveMemberLayout>
</template>

<script setup>
import { ref, reactive, onMounted } from 'vue';
import { useRouter } from 'vue-router';
import { ElMessage, ElMessageBox } from 'element-plus';
import { fetchAvailableTimeSlots } from '@/api/timeslot'
import reservationApi from '@/api/reservation';
// import paymentApi from '@/api/payment';
import ReservationList from '@/components/common/reservation/ReservationList.vue';
import { useReservationStore } from '@/stores/reservation';
import { handleReservationError, showSuccessMessage, handleNetworkErrorWithRetry, handleComponentError } from '@/utils/errorHandler';
import {
  mapReservationStatus,
  getStatusText,
  getStatusTagType,
  formatDateTime,
  canModifyReservation,
  canCancelReservation,
  getPaymentTagType,
  normalizeReservationData
} from '@/utils/reservationFormatter';

const router = useRouter();
const reservationStore = useReservationStore();

// 響應式數據
const loading = ref(false);
const currentPage = ref(1);
const pageSize = ref(20);

// 篩選器
const filters = reactive({
  status: null,
  dateRange: null
});

// 修改預約相關
const editDialogVisible = ref(false);
const editLoading = ref(false);
const editTimeSlotLoading = ref(false);
const editFormRef = ref(null);
const editAvailableTimes = ref([]);
const currentEditReservation = ref(null);

const editForm = reactive({
  reserveDate: '',
  reserveTime: '',
  reserveNumber: 1,
  reserveNote: '',
  phone: ''
});

const editRules = {
  reserveDate: [{ required: true, message: '請選擇預約日期', trigger: 'change' }],
  reserveTime: [{ required: true, message: '請選擇預約時間', trigger: 'change' }],
  reserveNumber: [{ required: true, message: '請選擇預約人數', trigger: 'change' }],
  phone: [
    { required: true, message: '請輸入聯絡電話', trigger: 'blur' },
    { pattern: /^09\d{8}$/, message: '請輸入有效的台灣手機號碼', trigger: 'blur' }
  ]
};

// 取消預約相關
const cancelDialogVisible = ref(false);
const cancelLoading = ref(false);
const cancelFormRef = ref(null);
const currentCancelReservation = ref(null);

const cancelForm = reactive({
  cancelReason: ''
});

const cancelRules = {
  cancelReason: [{ required: true, message: '請說明取消原因', trigger: 'blur' }]
};

// 輔助函數
const resetFilters = async () => {
  filters.status = null;
  filters.dateRange = null;
  currentPage.value = 1;
  await reservationStore.clearFilters();
};

const disabledDate = (time) => {
  return time.getTime() < Date.now() - 3600 * 1000 * 24;
};

// 獲取選中時間段的最大人數
const getMaxGuestsForSelectedTime = () => {
  if (!editForm.reserveTime || !editAvailableTimes.value.length) {
    return 20; // 預設最大值
  }

  const selectedTimeSlot = editAvailableTimes.value.find(
    slot => slot.timeSlotText === editForm.reserveTime
  );

  return selectedTimeSlot ? Math.min(selectedTimeSlot.maxGuests, selectedTimeSlot.availableSeats) : 20;
};

const showEditDialog = (reservation) => {
  currentEditReservation.value = reservation;
  editForm.reserveDate = reservation.reservationDate;
  editForm.reserveTime = reservation.reservationTime;
  editForm.reserveNumber = reservation.partySize;
  editForm.reserveNote = reservation.reserveNote || '';
  editForm.phone = reservation.reservationPhone;
  editDialogVisible.value = true;

  console.log('Showing edit dialog for reservation:', reservation);
  // 載入可用時段
  handleEditDateChange(reservation.reservationDate);
};

const handleEditDateChange = async (date) => {
  console.log('Handling edit date change:', date, currentEditReservation.value);
  if (!date || !currentEditReservation.value) return;

  editTimeSlotLoading.value = true;
  try {
    const response = await fetchAvailableTimeSlots(
      currentEditReservation.value.restaurantId,
      date
    );
    console.log('Available time slots:', response.data);

    // 處理回傳的時間段數據
    if (response.data && Array.isArray(response.data)) {
      editAvailableTimes.value = response.data.filter(slot => {
        // 可以選擇只顯示可用的時間段，或顯示全部但禁用不可用的
        return slot.isAvailable || slot.timeSlotText === editForm.reserveTime; // 保留當前選中的時間
      });
    } else {
      editAvailableTimes.value = [];
    }

    // 如果當前選中的時間不在可用時間列表中，清空選擇
    const currentTimeExists = editAvailableTimes.value.some(
      slot => slot.timeSlotText === editForm.reserveTime
    );
    if (!currentTimeExists && editForm.reserveTime) {
      editForm.reserveTime = '';
    }

  } catch (error) {
    // 使用組件層級錯誤處理，提供重試功能
    handleComponentError(error, '載入可用時段', {
      retryCallback: () => handleEditDateChange(date)
    });
    editAvailableTimes.value = [];
  } finally {
    editTimeSlotLoading.value = false;
  }
};

const submitEdit = async () => {
  if (!editFormRef.value) return;

  try {
    await editFormRef.value.validate();

    // 檢查選中的時間段是否可用且人數不超過限制
    const selectedTimeSlot = editAvailableTimes.value.find(
      slot => slot.timeSlotText === editForm.reserveTime
    );

    if (selectedTimeSlot) {
      const maxAllowed = Math.min(selectedTimeSlot.maxGuests, selectedTimeSlot.availableSeats);
      if (editForm.reserveNumber > maxAllowed) {
        ElMessage.error(`該時段最多只能預約 ${maxAllowed} 人`);
        return;
      }

      if (!selectedTimeSlot.isAvailable && selectedTimeSlot.timeSlotText !== currentEditReservation.value.reservationTime) {
        ElMessage.error('選中的時段已不可預約，請選擇其他時段');
        return;
      }
    }

    editLoading.value = true;

    const updateData = {
      reserveDate: editForm.reserveDate,
      reserveTime: editForm.reserveTime,
      reserveNumber: editForm.reserveNumber,
      reserveNote: editForm.reserveNote,
      phone: editForm.phone
    };

    await reservationApi.updateReservation(currentEditReservation.value.reservationId, updateData);

    showSuccessMessage('預約修改成功！');
    editDialogVisible.value = false;

    // 重新載入預約列表，如果失敗則提供重試選項
    try {
      await reservationStore.fetchMyReservations(currentPage.value, pageSize.value);
    } catch (refreshError) {
      handleComponentError(refreshError, '重新載入預約列表', {
        retryCallback: () => reservationStore.fetchMyReservations(currentPage.value, pageSize.value)
      });
    }
  } catch (error) {
    // 區分驗證錯誤和API錯誤
    if (error.name === 'ValidationError') {
      handleComponentError(error, '表單驗證', { showUserFeedback: true });
    } else {
      handleReservationError(error, '修改');
    }
  } finally {
    editLoading.value = false;
  }
};

const showCancelDialog = (reservation) => {
  currentCancelReservation.value = reservation;
  cancelForm.cancelReason = '';
  cancelDialogVisible.value = true;
};

const submitCancel = async () => {
  if (!cancelFormRef.value) return;

  try {
    await cancelFormRef.value.validate();
    cancelLoading.value = true;

    const response = await reservationApi.cancelReservation(currentCancelReservation.value.reservationId, {
      reason: cancelForm.cancelReason
    });

    // 顯示通知預覽（如果後端有返回）
    if (response.data.notificationPreview) {
      showSuccessMessage(response.data.notificationPreview, 5000);
    } else {
      showSuccessMessage('預約取消成功！');
    }

    cancelDialogVisible.value = false;

    // 重新載入預約列表，如果失敗則提供重試選項
    try {
      await reservationStore.fetchMyReservations(currentPage.value, pageSize.value);
    } catch (refreshError) {
      handleComponentError(refreshError, '重新載入預約列表', {
        retryCallback: () => reservationStore.fetchMyReservations(currentPage.value, pageSize.value)
      });
    }
  } catch (error) {
    // 區分驗證錯誤和API錯誤
    if (error.name === 'ValidationError') {
      handleComponentError(error, '表單驗證', { showUserFeedback: true });
    } else {
      handleReservationError(error, '取消');
    }
  } finally {
    cancelLoading.value = false;
  }
};

const viewDetails = (reservation) => {
  router.push(`/member/reservations/${reservation.reservationId}`);
};

// 支付處理
const handlePayment = async (reservation) => {
  try {
    loading.value = true;

    // 計算訂金金額（假設為總金額的10%）
    // 實際情況中，這個金額應該由後端計算或提供
    const depositAmount = 100; // 假設固定訂金金額為100元

    // 創建支付訂單
    const paymentResponse = await reservationStore.createPaymentOrder(
      reservation.id,
      depositAmount
    );

    if (paymentResponse && paymentResponse.paymentUrl) {
      // 重定向到支付頁面
      window.location.href = paymentResponse.paymentUrl;
    } else {
      handleComponentError(new Error('無法獲取支付連結'), '創建支付訂單', {
        retryCallback: () => handlePayment(reservation)
      });
    }
  } catch (error) {
    handleComponentError(error, '創建支付訂單', {
      retryCallback: () => handlePayment(reservation)
    });
  } finally {
    loading.value = false;
  }
};

// 生命週期
onMounted(() => {
  // 使用ReservationList組件後，不需要在這裡加載預約
  // 因為ReservationList組件會自行加載數據
});
</script>

<style scoped>
.my-reservations {
  padding: 20px;
  max-width: 1200px;
  margin: 0 auto;
}

.page-header {
  margin-bottom: 20px;
}

.page-header h2 {
  margin: 0 0 8px 0;
  color: #303133;
}

.page-header p {
  margin: 0;
  color: #909399;
}

.filter-card {
  margin-bottom: 20px;
}

.reservations-card {
  min-height: 400px;
}

.empty-state {
  text-align: center;
  padding: 40px 0;
}

.reservations-list {
  space-y: 16px;
}

.reservation-item {
  border: 1px solid #ebeef5;
  border-radius: 8px;
  padding: 20px;
  margin-bottom: 16px;
  transition: box-shadow 0.2s;
}

.reservation-item:hover {
  box-shadow: 0 2px 12px 0 rgba(0, 0, 0, 0.1);
}

.reservation-header {
  display: flex;
  justify-content: space-between;
  align-items: flex-start;
  margin-bottom: 16px;
}

.restaurant-info h3 {
  margin: 0 0 8px 0;
  color: #303133;
  font-size: 18px;
}

.reservation-actions {
  display: flex;
  gap: 8px;
}

.reservation-details {
  display: grid;
  grid-template-columns: repeat(auto-fit, minmax(250px, 1fr));
  gap: 12px;
}

.detail-row {
  display: flex;
  align-items: center;
}

.detail-row .label {
  font-weight: 500;
  color: #606266;
  margin-right: 8px;
  min-width: 80px;
}

.detail-row .value {
  color: #303133;
}

.pagination {
  display: flex;
  justify-content: center;
  margin-top: 20px;
}

@media (max-width: 768px) {
  .my-reservations {
    padding: 10px;
  }

  .reservation-header {
    flex-direction: column;
    gap: 12px;
  }

  .reservation-actions {
    align-self: stretch;
  }

  .reservation-details {
    grid-template-columns: 1fr;
  }
}
</style>