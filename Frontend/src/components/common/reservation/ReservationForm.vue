<template>
  <div class="reservation-form-container">
    <!-- 預約表單 -->
    <div class="reservation-form">
      <h4 class="form-title">
        <i class="fas fa-calendar-plus me-2"></i>
        預約資訊
      </h4>

      <form @submit.prevent="handleSubmit">
        <!-- 餐廳資訊 -->
        <div class="restaurant-info mb-4" v-if="restaurant">
          <div class="d-flex align-items-center">
            <img :src="restaurant.imageUrl || '/images/default-restaurant.jpg'" :alt="restaurant.name"
              class="restaurant-image me-3" />
            <div>
              <h5 class="restaurant-name mb-1">{{ restaurant.name }}</h5>
              <p class="restaurant-address text-muted mb-0">
                <i class="fas fa-map-marker-alt me-1"></i>
                {{ restaurant.address }}
              </p>
            </div>
          </div>
        </div>

        <!-- 日期選擇 -->
        <div class="form-group mb-3">
          <label class="form-label required">預約日期</label>
          <el-date-picker v-model="formData.date" type="date" placeholder="選擇日期" :disabled-date="disabledDate"
            format="YYYY-MM-DD" value-format="YYYY-MM-DD" class="w-100" @change="handleDateChange" />
          <div v-if="errors.date" class="invalid-feedback d-block">
            {{ errors.date }}
          </div>
        </div>

        <!-- 人數選擇 -->
        <div class="form-group mb-3">
          <label class="form-label required">用餐人數</label>
          <el-select v-model="formData.partySize" placeholder="選擇人數" class="w-100" @change="handlePartySizeChange">
            <el-option v-for="size in partySizeOptions" :key="size.value" :label="size.label" :value="size.value"
              :disabled="size.disabled" />
          </el-select>
          <div v-if="errors.partySize" class="invalid-feedback d-block">
            {{ errors.partySize }}
          </div>
        </div>

        <!-- 時間選擇 -->
        <div class="form-group mb-3">
          <label class="form-label required">預約時間</label>

          <!-- 載入狀態 -->
          <div v-if="timeSlotsLoading" class="time-slots-status loading">
            <div class="loading-spinner"></div>
            <span>正在載入可用時間槽...</span>
          </div>

          <!-- 無資料狀態 -->
          <div v-else-if="formData.date && timeSlots.length === 0" class="time-slots-status no-data">
            <i class="fas fa-exclamation-triangle"></i>
            <div class="status-content">
              <span class="status-title">該日期暫無可用時間槽</span>
              <span class="status-suggestion">建議選擇其他日期或聯繫餐廳確認營業時間</span>
            </div>
            <button type="button" class="btn btn-sm btn-outline-warning refresh-btn" @click="refreshTimeSlots">
              重新載入
            </button>
          </div>

          <!-- 無可用時間槽 -->
          <div v-else-if="formData.date && availableTimeSlots.length === 0 && timeSlots.length > 0"
            class="time-slots-status no-available">
            <i class="fas fa-info-circle"></i>
            <div class="status-content">
              <span class="status-title">該日期無法容納 {{ formData.partySize }} 人</span>
              <span class="status-suggestion">請調整人數或選擇其他日期</span>
            </div>
          </div>

          <!-- 時間槽按鈕 -->
          <div v-else-if="availableTimeSlots.length > 0" class="time-slots">
            <button v-for="slot in availableTimeSlots" :key="slot.value" type="button" class="btn time-slot-btn" :class="{
              'btn-primary': formData.time === slot.value,
              'btn-outline-primary': formData.time !== slot.value && slot.available,
              'btn-outline-secondary': !slot.available,
              'disabled': !slot.available,
              'limited-seats': slot.available && slot.remainingSeats <= 5
            }" :disabled="!slot.available" @click="selectTimeSlot(slot)">
              <div class="time-slot-content">
                <span class="time-range">{{ slot.timeRange }}</span>
                <small class="seat-info" :class="{
                  'text-success': slot.remainingSeats > 5,
                  'text-warning': slot.remainingSeats > 0 && slot.remainingSeats <= 5,
                  'text-danger': slot.remainingSeats <= 0
                }">
                  {{ slot.remainingSeats > 0 ? `剩餘 ${slot.remainingSeats} 位` : '已滿' }}
                </small>
              </div>
            </button>
          </div>

          <!-- 成功載入狀態 -->
          <div v-if="formData.date && availableTimeSlots.length > 0" class="time-slots-status success">
            <i class="fas fa-check-circle"></i>
            <span>找到 {{ availableTimeSlots.length }} 個可用時間槽</span>
          </div>

          <div v-if="errors.time" class="invalid-feedback d-block">
            {{ errors.time }}
          </div>
        </div>

        <!-- 聯絡資訊 -->
        <div class="contact-info mb-4">
          <h5 class="section-title">聯絡資訊</h5>

          <div class="row">
            <div class="col-md-6 mb-3">
              <label class="form-label required">聯絡人姓名</label>
              <input v-model="formData.contactName" type="text" class="form-control"
                :class="{ 'is-invalid': errors.contactName }" placeholder="請輸入聯絡人姓名" />
              <div v-if="errors.contactName" class="invalid-feedback">
                {{ errors.contactName }}
              </div>
            </div>

            <div class="col-md-6 mb-3">
              <label class="form-label required">聯絡電話</label>
              <input v-model="formData.contactPhone" type="tel" class="form-control"
                :class="{ 'is-invalid': errors.contactPhone }" placeholder="請輸入聯絡電話" />
              <div v-if="errors.contactPhone" class="invalid-feedback">
                {{ errors.contactPhone }}
              </div>
            </div>
          </div>
        </div>

        <!-- 特殊需求 -->
        <div class="form-group mb-4">
          <label class="form-label">特殊需求</label>
          <textarea v-model="formData.specialRequests" class="form-control" rows="3"
            placeholder="如有特殊需求請在此說明（例如：素食、輪椅通道、慶生等）"></textarea>
        </div>

        <!-- 預約條款 -->
        <div class="terms-section mb-4">
          <div class="form-check">
            <input v-model="formData.agreeToTerms" class="form-check-input" type="checkbox" id="agreeToTerms"
              :class="{ 'is-invalid': errors.agreeToTerms }" />
            <label class="form-check-label" for="agreeToTerms">
              我已閱讀並同意
              <a href="#" @click.prevent="showTerms = true">預約條款</a>
              和
              <a href="#" @click.prevent="showPrivacyPolicy = true">隱私政策</a>
            </label>
            <div v-if="errors.agreeToTerms" class="invalid-feedback d-block">
              {{ errors.agreeToTerms }}
            </div>
          </div>
        </div>

        <!-- 提交按鈕 -->
        <div class="form-actions">
          <button type="button" class="btn btn-outline-secondary me-2" @click="goToRestaurant(props.restaurantId)">
            取消
          </button>
          <button type="submit" class="btn btn-primary" :disabled="isSubmitting">
            <span v-if="isSubmitting" class="spinner-border spinner-border-sm me-2"></span>
            {{ isSubmitting ? '處理中...' : '確認預約' }}
          </button>
        </div>
      </form>
    </div>

    <!-- 條款對話框 -->
    <el-dialog v-model="showTerms" title="預約條款" width="600px">
      <div class="terms-content">
        <h6>預約政策</h6>
        <ul>
          <li>預約時間前30分鐘內取消將收取50%訂金</li>
          <li>預約時間前2小時內取消將收取100%訂金</li>
          <li>遲到超過15分鐘將視為取消預約</li>
          <li>如需修改預約請提前24小時聯絡餐廳</li>
        </ul>

        <h6>用餐規則</h6>
        <ul>
          <li>用餐時間限制為2小時</li>
          <li>請準時到達，遲到可能影響用餐時間</li>
          <li>如有特殊飲食需求請事先告知</li>
          <li>餐廳保留拒絕服務的權利</li>
        </ul>
      </div>
      <template #footer>
        <el-button @click="showTerms = false">關閉</el-button>
      </template>
    </el-dialog>

    <!-- 隱私政策對話框 -->
    <el-dialog v-model="showPrivacyPolicy" title="隱私政策" width="600px">
      <div class="privacy-content">
        <h6>資料收集</h6>
        <p>我們收集您的姓名、電話等聯絡資訊僅用於預約服務。</p>

        <h6>資料使用</h6>
        <p>您的個人資料僅用於預約確認、聯絡及服務改善，不會提供給第三方。</p>

        <h6>資料保護</h6>
        <p>我們採用適當的安全措施保護您的個人資料。</p>
      </div>
      <template #footer>
        <el-button @click="showPrivacyPolicy = false">關閉</el-button>
      </template>
    </el-dialog>
  </div>
</template>

<script setup>
import { ref, reactive, computed, onMounted, watch } from 'vue';
import { useAuthStore } from '@/stores/auth';
import { ElDatePicker, ElSelect, ElOption, ElDialog, ElButton } from 'element-plus';
import { fetchAvailableTimeSlots } from '@/api/timeslot';
import { ElMessage } from 'element-plus';
import { useRouter } from 'vue-router'

const props = defineProps({
  restaurant: {
    type: Object,
    required: true
  },
  restaurantId: {
    type: [String, Number],
    required: true
  },
  selectedDate: {
    type: String,
    default: null
  },
  selectedTime: {
    type: String,
    default: null
  },
  initialData: {
    type: Object,
    default: () => ({})
  }
});

const router = useRouter()
const emit = defineEmits(['submit', 'cancel']);

const authStore = useAuthStore();

// 響應式資料
const formData = reactive({
  date: props.initialData?.reservationDate || props.selectedDate || '',
  time: props.initialData?.reservationTime || props.selectedTime || '',
  partySize: props.initialData?.partySize || 2,
  contactName: props.initialData?.contactName || authStore.user?.name || authStore.user?.nickname || '',
  contactPhone: props.initialData?.contactPhone || authStore.user?.phone || '',
  specialRequests: props.initialData?.specialRequests || '',
  agreeToTerms: false
});

const errors = ref({});
const isSubmitting = ref(false);
const showTerms = ref(false);
const showPrivacyPolicy = ref(false);

// 時間槽相關資料
const timeSlotsLoading = ref(false);
const timeSlots = ref([]);

// 計算屬性
const partySizeOptions = computed(() => {
  // 找到所有時間槽中的最大 maxGuests
  const overallMaxGuests = timeSlots.value.reduce((max, slot) => {
    return Math.max(max, slot.maxGuests || 0);
  }, 0);

  // 如果沒有時間槽或 maxGuests 為 0，則預設為 12
  const max = overallMaxGuests > 0 ? overallMaxGuests : 12;

  const options = [];
  for (let i = 1; i <= max; i++) {
    options.push({
      value: i,
      label: `${i} 人`,
      disabled: false
    });
  }
  return options;
});

// 計算可用時間槽選項
const availableTimeSlots = computed(() => {
  if (!timeSlots.value || timeSlots.value.length === 0) {
    return []
  }

  // 獲取當前時間，用於禁用已過去的時間槽
  const now = new Date();
  const today = new Date(now.getFullYear(), now.getMonth(), now.getDate());

  return timeSlots.value.map(slot => {
    const startTime = new Date(slot.startTime);

    // 計算結束時間：startTime + reservePeriod (分鐘)
    const endTime = new Date(startTime.getTime() + slot.reservePeriod * 60 * 1000);

    const timeString = startTime.toTimeString().substring(0, 5); // HH:mm
    const endTimeString = endTime.toTimeString().substring(0, 5);

    const currentRemainingSeats = slot.availableSeats;

    // 檢查座位是否足夠
    const hasEnoughSeats = slot.isAvailable && currentRemainingSeats >= formData.partySize;

    // 檢查時間槽是否已過期 (只對今天有效)
    const isPastTime = (startTime.toDateString() === today.toDateString()) && (startTime.getTime() < now.getTime());

    return {
      value: timeString,
      timeRange: `${timeString} - ${endTimeString}`,
      available: hasEnoughSeats && !isPastTime,
      availableSeats: slot.availableSeats,
      bookedSeats: slot.bookedSeats,
      remainingSeats: currentRemainingSeats,
      isAvailable: slot.isAvailable,
      startTime: slot.startTime,
      reservePeriod: slot.reservePeriod,
      maxGuests: slot.maxGuests
    }
  }).sort((a, b) => {
    return new Date(a.startTime) - new Date(b.startTime)
  })
});

// 方法
const disabledDate = (date) => {
  try {
    const today = new Date();
    today.setHours(0, 0, 0, 0);

    const compareDate = new Date(date);
    compareDate.setHours(0, 0, 0, 0);

    return compareDate < today;
  } catch (error) {
    console.error('日期驗證錯誤:', error);
    return false;
  }
};

// 載入時間槽資料
const loadTimeSlots = async (date) => {
  const restaurantId = props.restaurantId || props.restaurant?.RestaurantId || props.restaurant?.restaurantId || props.restaurant?.id;

  if (!date || !restaurantId) {
    console.warn('loadTimeSlots - 缺少必要參數:', { date, restaurantId });
    return;
  }

  timeSlotsLoading.value = true

  try {
    let formattedDate;
    if (date instanceof Date) {
      const year = date.getFullYear();
      const month = (date.getMonth() + 1).toString().padStart(2, '0');
      const day = date.getDate().toString().padStart(2, '0');
      formattedDate = `${year}-${month}-${day}`;
    } else if (typeof date === 'string') {
      formattedDate = date;
    } else {
      throw new Error('日期必須是 Date 對象或字串');
    }

    console.log('載入時間槽，餐廳ID:', restaurantId, '日期:', formattedDate);
    const response = await fetchAvailableTimeSlots(restaurantId, formattedDate)
    timeSlots.value = response.data || []
    console.log('載入時間槽成功，資料:', timeSlots.value);

    if (timeSlots.value.length === 0) {
      ElMessage.info('該日期暫無可用時間槽')
    }
  } catch (error) {
    console.error('載入時間槽失敗:', error)
    ElMessage.error(error.message || '載入時間槽失敗，請稍後再試')
    timeSlots.value = []
  } finally {
    timeSlotsLoading.value = false
  }
}

const handleDateChange = (date) => {
  formData.time = ''; // 重置時間選擇
  if (date) {
    ElMessage.info({
      message: '正在載入該日期的可用時間槽...',
      duration: 1500,
      showClose: false
    })
    loadTimeSlots(date);
  } else {
    timeSlots.value = [];
  }
  clearError('date');
};

const handlePartySizeChange = () => {
  // 如果當前選擇的時間槽座位不足，清空時間選擇
  if (formData.time) {
    const selectedSlot = timeSlots.value.find(slot => {
      const timeString = new Date(slot.startTime).toTimeString().substring(0, 5)
      return timeString === formData.time
    })

    if (selectedSlot && selectedSlot.availableSeats < formData.partySize) {
      formData.time = ''

      // 尋找可容納新人數的替代時間
      const alternativeSlots = timeSlots.value
        .filter(slot => slot.isAvailable && slot.availableSeats >= formData.partySize)
        .slice(0, 3)
        .map(slot => {
          const timeString = new Date(slot.startTime).toTimeString().substring(0, 5)
          const alternativeEndTime = new Date(new Date(slot.startTime).getTime() + slot.reservePeriod * 60 * 1000);
          const endTimeString = alternativeEndTime.toTimeString().substring(0, 5);
          return `${timeString}-${endTimeString}`;
        })

      if (alternativeSlots.length > 0) {
        ElMessage.warning({
          message: `所選時間座位不足，建議選擇: ${alternativeSlots.join(', ')}`,
          duration: 5000
        })
      } else {
        ElMessage.warning('所選時間座位不足，該日期無其他可容納此人數的時間槽')
      }
    }
  }

  clearError('partySize');
};

const selectTimeSlot = (slot) => {
  if (slot.available) {
    formData.time = slot.value;
    clearError('time');
  }
};

// 重新載入時間槽
const refreshTimeSlots = async () => {
  if (formData.date) {
    ElMessage.info('重新載入時間槽...')
    await loadTimeSlots(formData.date)
  }
}

const validateForm = () => {
  errors.value = {};

  if (!formData.date) {
    errors.value.date = '請選擇預約日期';
  }

  if (!formData.time) {
    errors.value.time = '請選擇預約時間';
  }

  if (!formData.partySize || formData.partySize < 1) {
    errors.value.partySize = '請選擇用餐人數';
  }

  if (!formData.contactName.trim()) {
    errors.value.contactName = '請輸入聯絡人姓名';
  }

  if (!formData.contactPhone.trim()) {
    errors.value.contactPhone = '請輸入聯絡電話';
  } else if (!/^09\d{8}$/.test(formData.contactPhone)) {
    errors.value.contactPhone = '請輸入有效的手機號碼';
  }

  if (!formData.agreeToTerms) {
    errors.value.agreeToTerms = '請同意預約條款和隱私政策';
  }

  return Object.keys(errors.value).length === 0;
};

const clearError = (field) => {
  if (errors.value[field]) {
    delete errors.value[field];
  }
};

const goToRestaurant = (id) => {
  router.push({ name: 'RestaurantDetailMain', params: { id: id } })
}

const handleSubmit = async () => {
  if (!validateForm()) {
    return;
  }

  // 再次檢查座位可用性
  const selectedSlot = availableTimeSlots.value.find(slot => {
    return slot.value === formData.time
  })

  if (!selectedSlot || !selectedSlot.available) {
    ElMessage.error('所選時間槽已無足夠座位，請重新選擇或調整人數');
    await loadTimeSlots(formData.date);
    return;
  }

  isSubmitting.value = true;

  try {
    console.log('ReservationForm - props.restaurantId:', props.restaurantId);
    console.log('ReservationForm - props.restaurant:', props.restaurant);

    const restaurantId = props.restaurantId || props.restaurant?.RestaurantId || props.restaurant?.restaurantId || props.restaurant?.id;

    if (!restaurantId) {
      console.error('ReservationForm - 無法獲取餐廳ID');
      ElMessage.error('無法獲取餐廳資訊，請重新載入頁面');
      return;
    }

    const reservationData = {
      restaurantId: restaurantId,
      date: formData.date,
      time: formData.time,
      partySize: formData.partySize,
      contactName: formData.contactName,
      contactPhone: formData.contactPhone,
      specialRequests: formData.specialRequests
    };

    console.log('ReservationForm - 準備提交的資料:', reservationData);

    emit('submit', reservationData);
  } catch (error) {
    console.error('預約提交錯誤:', error);
  } finally {
    isSubmitting.value = false;
  }
};

// 生命週期
onMounted(() => {
  console.log('dsdsd', formData)
  if (formData.date) {
    loadTimeSlots(formData.date);
  }
});

// 監聽器
watch(() => props.selectedDate, (newDate) => {
  if (newDate) {
    formData.date = newDate;
    loadTimeSlots(newDate);
  }
});

watch(() => props.selectedTime, (newTime) => {
  if (newTime) {
    formData.time = newTime;
  }
});

// 監聽 initialData 的變化
watch(() => props.initialData, (newInitialData) => {
  console.log('ReservationForm received initialData:', newInitialData);

  if (newInitialData) {
    if (newInitialData.reservationDate) {
      formData.date = newInitialData.reservationDate;
      console.log('Set date to:', newInitialData.reservationDate);
    }
    if (newInitialData.reservationTime) {
      formData.time = newInitialData.reservationTime;
      console.log('Set time to:', newInitialData.reservationTime);
    }
    if (newInitialData.partySize) formData.partySize = newInitialData.partySize;
    if (newInitialData.contactName) formData.contactName = newInitialData.contactName;
    if (newInitialData.contactPhone) formData.contactPhone = newInitialData.contactPhone;
    if (newInitialData.specialRequests) formData.specialRequests = newInitialData.specialRequests;

    // 如果有日期，載入可用時段
    if (newInitialData.reservationDate) {
      loadTimeSlots(newInitialData.reservationDate);
    }
  }
}, { immediate: true, deep: true });

// 監聽人數變更，更新時間槽可用性
watch(() => formData.partySize, (newPeople, oldPeople) => {
  handlePartySizeChange();

  // 如果增加人數且有可用時間槽，提示用戶注意座位限制
  if (newPeople > oldPeople && timeSlots.value.length > 0) {
    const availableCount = timeSlots.value.filter(slot =>
      slot.isAvailable && slot.availableSeats >= newPeople
    ).length

    if (availableCount === 0) {
      ElMessage.info(`${newPeople} 人用餐在該日期暫無可用時間槽，請考慮調整人數或選擇其他日期`)
    } else if (availableCount < timeSlots.value.length / 2) {
      ElMessage.info(`${newPeople} 人用餐的可選時間較少，建議提早預約`)
    }
  }
}, { immediate: false });
</script>

<style scoped>
.reservation-form-container {
  max-width: 600px;
  margin: 0 auto;
}

.reservation-form {
  background: #fff;
  border-radius: 12px;
  padding: 24px;
  box-shadow: 0 4px 12px rgba(0, 0, 0, 0.1);
}

.form-title {
  color: #333;
  font-weight: 600;
  margin-bottom: 24px;
  padding-bottom: 12px;
  border-bottom: 2px solid #f0f0f0;
}

.restaurant-info {
  background: #f8f9fa;
  border-radius: 8px;
  padding: 16px;
}

.restaurant-image {
  width: 60px;
  height: 60px;
  object-fit: cover;
  border-radius: 8px;
}

.restaurant-name {
  color: #333;
  font-weight: 600;
}

.restaurant-address {
  font-size: 0.9rem;
}

.form-label.required::after {
  content: ' *';
  color: #dc3545;
}

.time-slots {
  display: grid;
  grid-template-columns: repeat(auto-fill, minmax(140px, 1fr));
  gap: 12px;
  margin-top: 12px;
}

.time-slot-btn {
  padding: 12px 8px;
  border-radius: 8px;
  font-size: 0.9rem;
  transition: all 0.2s ease;
  position: relative;
  min-height: 60px;
}

.time-slot-btn:not(.disabled):hover {
  transform: translateY(-1px);
  box-shadow: 0 2px 8px rgba(0, 0, 0, 0.1);
}

.time-slot-btn.disabled {
  opacity: 0.5;
  cursor: not-allowed;
}

.time-slot-btn.limited-seats {
  border-color: #ffc107;
}

.time-slot-content {
  display: flex;
  flex-direction: column;
  align-items: center;
  gap: 4px;
}

.time-range {
  font-weight: 500;
  line-height: 1.2;
}

.seat-info {
  font-size: 0.75rem;
  font-weight: 500;
}

.section-title {
  color: #333;
  font-weight: 600;
  margin-bottom: 16px;
  font-size: 1.1rem;
}

.terms-section {
  background: #f8f9fa;
  border-radius: 8px;
  padding: 16px;
}

.form-check-label a {
  color: #007bff;
  text-decoration: none;
}

.form-check-label a:hover {
  text-decoration: underline;
}

.form-actions {
  display: flex;
  justify-content: flex-end;
  gap: 12px;
  margin-top: 24px;
  padding-top: 16px;
  border-top: 1px solid #f0f0f0;
}

.terms-content h6,
.privacy-content h6 {
  color: #333;
  font-weight: 600;
  margin-top: 16px;
  margin-bottom: 8px;
}

.terms-content ul,
.privacy-content ul {
  padding-left: 20px;
}

.terms-content li,
.privacy-content li {
  margin-bottom: 4px;
  line-height: 1.5;
}

/* 時間槽狀態提示樣式 */
.time-slots-status {
  display: flex;
  align-items: center;
  gap: 8px;
  margin-top: 8px;
  padding: 12px 16px;
  border-radius: 8px;
  font-size: 13px;
  transition: all 0.3s ease;
}

.time-slots-status.loading {
  background-color: #e3f2fd;
  color: #1976d2;
  border: 1px solid #bbdefb;
}

.time-slots-status.no-data {
  background-color: #fff3cd;
  color: #856404;
  border: 1px solid #ffeaa7;
}

.time-slots-status.no-available {
  background-color: #f8d7da;
  color: #721c24;
  border: 1px solid #f5c6cb;
}

.time-slots-status.success {
  background-color: #d4edda;
  color: #155724;
  border: 1px solid #c3e6cb;
}

.time-slots-status i {
  font-size: 16px;
  flex-shrink: 0;
}

.status-content {
  display: flex;
  flex-direction: column;
  gap: 4px;
}

.status-title {
  font-weight: 500;
  line-height: 1.2;
}

.status-suggestion {
  font-size: 12px;
  opacity: 0.8;
  line-height: 1.3;
}

/* 自定義載入動畫 */
.loading-spinner {
  width: 16px;
  height: 16px;
  border: 2px solid #bbdefb;
  border-top: 2px solid #1976d2;
  border-radius: 50%;
  animation: spin 1s linear infinite;
  flex-shrink: 0;
}

@keyframes spin {
  0% {
    transform: rotate(0deg);
  }

  100% {
    transform: rotate(360deg);
  }
}

/* 重新載入按鈕樣式 */
.refresh-btn {
  margin-left: auto;
  font-size: 12px;
  padding: 4px 8px;
  min-height: auto;
}

@media (max-width: 768px) {
  .reservation-form {
    padding: 16px;
  }

  .time-slots {
    grid-template-columns: repeat(auto-fill, minmax(120px, 1fr));
    gap: 8px;
  }

  .time-slot-btn {
    padding: 10px 6px;
    font-size: 0.8rem;
    min-height: 55px;
  }

  .form-actions {
    flex-direction: column;
  }

  .form-actions .btn {
    width: 100%;
  }

  .time-slots-status {
    flex-wrap: wrap;
  }

  .refresh-btn {
    margin-left: 0;
    margin-top: 8px;
    width: 100%;
  }
}
</style>