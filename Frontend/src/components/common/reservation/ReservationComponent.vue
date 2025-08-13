<template>
  <div class="reservation-box">
    <h3 class="reservation-title">線上預約訂位</h3>
    <el-form :model="form" class="reservation-form" label-width="60px">
      <el-form-item label="日期">
        <el-date-picker v-model="form.date" type="date" placeholder="選擇日期" style="width: 100%" @change="onDateChange"
          :disabled-date="disabledDate" />
      </el-form-item>
      <el-form-item label="時間">
        <el-select v-model="form.time" placeholder="選擇時間" style="width: 100%" :loading="timeSlotsLoading"
          :disabled="!form.date || timeSlotsLoading" no-data-text="暫無可用時間槽">
          <el-option v-for="slot in availableTimeSlots" :key="slot.value" :label="slot.label" :value="slot.value"
            :disabled="!slot.available" :class="{
              'time-slot-available': slot.available,
              'time-slot-unavailable': !slot.available,
              'time-slot-limited': slot.available && slot.availableSeats < 5
            }">
            <div class="time-slot-option">
              <span class="time-range">{{ slot.label.split(' (')[0] }}</span>
              <span class="seat-info" :class="{
                'seat-available': slot.availableSeats > 5,
                'seat-unavailable': slot.availableSeats <= 0,
                'seat-limited': slot.availableSeats > 0 && slot.availableSeats <= 5
              }">
                {{ slot.availableSeats > 0 ? `剩餘 ${slot.availableSeats} 位` : '已滿' }}
              </span>
            </div>
          </el-option>
        </el-select>
        <!-- 顯示時間槽載入狀態或無資料提示 (需求 5.1, 5.3) -->
        <div v-if="timeSlotsLoading" class="time-slots-status loading">
          <div class="loading-spinner"></div>
          <span>正在載入可用時間槽...</span>
        </div>
        <div v-else-if="form.date && timeSlots.length === 0" class="time-slots-status no-data">
          <i class="el-icon-warning-outline"></i>
          <div class="status-content">
            <span class="status-title">該日期暫無可用時間槽</span>
            <span class="status-suggestion">建議選擇其他日期或聯繫餐廳確認營業時間</span>
          </div>
          <el-button size="small" link @click="refreshTimeSlots" class="refresh-btn">
            重新載入
          </el-button>
        </div>
        <div v-else-if="form.date && availableTimeSlots.length === 0 && timeSlots.length > 0"
          class="time-slots-status no-available">
          <i class="el-icon-info"></i>
          <div class="status-content">
            <span class="status-title">該日期無法容納 {{ form.people }} 人</span>
            <span class="status-suggestion">請調整人數或選擇其他日期</span>
          </div>
        </div>
        <div v-else-if="form.date && availableTimeSlots.length > 0" class="time-slots-status success">
          <i class="el-icon-success"></i>
          <span>找到 {{ availableTimeSlots.length }} 個可用時間槽</span>
        </div>
      </el-form-item>
      <el-form-item label="人數">
        <el-select v-model="form.people" placeholder="人數" style="width: 100%">
          <el-option v-for="n in peopleOptions" :key="n" :label="n + '人'" :value="n" />
        </el-select>
      </el-form-item>
      <el-form-item>
        <el-button type="primary" @click="handleReserve" style="width: 100%" :loading="reserveLoading">
          預約餐桌
        </el-button>
      </el-form-item>
    </el-form>
  </div>
</template>

<script setup>
import { ref, computed, watch } from 'vue'
import { ElMessage } from 'element-plus'
import { useRouter } from 'vue-router'
import { useAuthStore } from '@/stores/auth'
import { fetchAvailableTimeSlots } from '@/api/timeslot'

const props = defineProps({
  restaurantId: {
    type: [String, Number],
    required: true
  }
})

const emit = defineEmits(['reserve', 'reservation-created'])
const router = useRouter()
const authStore = useAuthStore()

// 表單資料
const form = ref({
  date: '',
  time: '',
  people: 2
})

// 載入狀態
const timeSlotsLoading = ref(false)
const reserveLoading = ref(false)

// 時間槽資料
const timeSlots = ref([])
const peopleOptions = computed(() => {
  // 找到所有時間槽中的最大 maxGuests
  const overallMaxGuests = timeSlots.value.reduce((max, slot) => {
    return Math.max(max, slot.maxGuests || 0); // 確保 maxGuests 存在且為數字
  }, 0);

  // 如果沒有時間槽或 maxGuests 為 0，則預設為 10
  const max = overallMaxGuests > 0 ? overallMaxGuests : 10;

  const options = [];
  for (let i = 1; i <= max; i++) {
    options.push(i);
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
  const today = new Date(now.getFullYear(), now.getMonth(), now.getDate()); // 今天的日期，時間設為00:00:00

  return timeSlots.value.map(slot => {
    const startTime = new Date(slot.startTime);

    // 計算結束時間：startTime + reservePeriod (分鐘)
    const endTime = new Date(startTime.getTime() + slot.reservePeriod * 60 * 1000);

    const timeString = startTime.toTimeString().substring(0, 5); // HH:mm
    const endTimeString = endTime.toTimeString().substring(0, 5);

    const currentRemainingSeats = slot.availableSeats; // 計算剩餘座位

    // 檢查座位是否足夠
    const hasEnoughSeats = slot.isAvailable && currentRemainingSeats >= form.value.people;

    // 檢查時間槽是否已過期 (只對今天有效)
    const isPastTime = (startTime.toDateString() === today.toDateString()) && (startTime.getTime() < now.getTime());

    // 根據座位可用性和是否已過期生成不同的標籤
    let label = `${timeString} - ${endTimeString}`;
    if (slot.availableSeats > 0) {
      label += ` (剩餘 ${slot.availableSeats} 位)`;
    } else {
      label += ' (已滿)';
    }

    // 如果座位不足但還有位置，顯示警告
    if (!hasEnoughSeats && slot.availableSeats > 0) {
      label += ` - 需要 ${form.value.people} 位`;
    }

    return {
      value: timeString,
      label: label,
      available: hasEnoughSeats && !isPastTime, // 只有有足夠座位且未過期的時間槽才可用
      availableSeats: slot.availableSeats,
      bookedSeats: slot.bookedSeats, // 保留 bookedSeats
      remainingSeats: currentRemainingSeats, // 添加 remainingSeats
      isAvailable: slot.isAvailable,
      startTime: slot.startTime,
      reservePeriod: slot.reservePeriod, // 保留 reservePeriod
      maxGuests: slot.maxGuests // 保留 maxGuests
    }
  }).sort((a, b) => {
    // 嚴格按時間順序排列
    return new Date(a.startTime) - new Date(b.startTime)
  })
})

// 禁用過去日期
const disabledDate = (date) => {
  try {
    // 使用本地時間比較，避免時區問題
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
  if (!date || !props.restaurantId) return

  timeSlotsLoading.value = true
  form.value.time = '' // 清空已選時間

  try {
    // 使用原生 JavaScript Date API 處理日期
    let formattedDate;
    if (date instanceof Date) {
      // 確保使用本地時間格式化，避免時區問題
      const year = date.getFullYear();
      const month = (date.getMonth() + 1).toString().padStart(2, '0');
      const day = date.getDate().toString().padStart(2, '0');
      formattedDate = `${year}-${month}-${day}`;
    } else {
      throw new Error('日期必須是 Date 對象');
    }

    console.log('載入時間槽，日期:', formattedDate);
    const response = await fetchAvailableTimeSlots(props.restaurantId, formattedDate)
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

// 日期變更處理 (需求 5.4)
const onDateChange = (date) => {
  try {
    // 自動清除時間選擇 (需求 5.4)
    form.value.time = ''

    if (date) {
      // 確保 date 是 Date 對象
      let validDate;
      if (date instanceof Date) {
        validDate = date;
      } else if (typeof date === 'string') {
        validDate = new Date(date);
      } else {
        throw new Error('無效的日期格式');
      }

      // 驗證日期有效性
      if (isNaN(validDate.getTime())) {
        throw new Error('無效的日期');
      }

      // 顯示友善的載入提示
      ElMessage.info({
        message: '正在載入該日期的可用時間槽...',
        duration: 1500,
        showClose: false
      })
      loadTimeSlots(validDate)
    } else {
      timeSlots.value = []
    }
  } catch (error) {
    console.error('日期變更處理錯誤:', error);
    ElMessage.error('日期格式錯誤，請重新選擇');
    form.value.time = '';
    timeSlots.value = [];
  }
}

// 監聽人數變更，更新時間槽可用性
watch(() => form.value.people, (newPeople, oldPeople) => {
  // 如果當前選擇的時間槽座位不足，清空時間選擇並提供建議
  if (form.value.time) {
    const selectedSlot = timeSlots.value.find(slot => {
      const timeString = new Date(slot.startTime).toTimeString().substring(0, 5)
      return timeString === form.value.time
    })

    if (selectedSlot && selectedSlot.availableSeats < newPeople) {
      form.value.time = ''

      // 尋找可容納新人數的替代時間
      const alternativeSlots = timeSlots.value
        .filter(slot => slot.isActive && slot.availableSeats >= newPeople)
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
}, { immediate: false })

// 重新載入時間槽 (需求 5.1 - 錯誤恢復)
const refreshTimeSlots = async () => {
  if (form.value.date) {
    ElMessage.info('重新載入時間槽...')
    await loadTimeSlots(form.value.date)
  }
}

// 預約處理
const handleReserve = async () => {
  if (!form.value.date || !form.value.time || !form.value.people) {
    ElMessage.warning('請完整填寫預約資訊')
    return
  }

  // 再次檢查座位可用性
  const selectedSlot = availableTimeSlots.value.find(slot => {
    return slot.value === form.value.time
  })

  console.log('Selected slot in handleReserve:', selectedSlot);

  if (!selectedSlot || !selectedSlot.available) {
    ElMessage.error('所選時間槽已無足夠座位，請重新選擇或調整人數');
    await loadTimeSlots(form.value.date); // 重新載入時間槽
    return;
  }

  reserveLoading.value = true

  try {
    // 格式化日期為 YYYY-MM-DD 格式
    let formattedDate;
    if (form.value.date instanceof Date) {
      const year = form.value.date.getFullYear();
      const month = (form.value.date.getMonth() + 1).toString().padStart(2, '0');
      const day = form.value.date.getDate().toString().padStart(2, '0');
      formattedDate = `${year}-${month}-${day}`;
    } else if (typeof form.value.date === 'string') {
      formattedDate = form.value.date;
    } else {
      throw new Error('無效的日期格式');
    }

    // 導向完整預約頁面，傳遞格式化的日期
    router.push({
      name: 'Reservation',
      params: { restaurantId: props.restaurantId },
      query: {
        date: formattedDate, // YYYY-MM-DD 格式
        time: form.value.time, // HH:mm 格式
        guests: form.value.people
      }
    })
  } catch (error) {
    console.error('預約處理錯誤:', error);
    ElMessage.error('預約資料格式錯誤，請重新選擇');
  } finally {
    reserveLoading.value = false
  }
}
</script>

<style scoped>
.reservation-box {
  background: #fff;
  border-radius: 12px;
  box-shadow: 0 2px 12px rgba(0, 0, 0, 0.06);
  max-width: 400px;
  margin: 32px auto 0 auto;
  padding: 32px 24px 24px 24px;
}

.reservation-title {
  text-align: center;
  color: #409eff;
  margin-bottom: 18px;
  font-weight: bold;
  font-size: 22px;
}

.reservation-form {
  width: 100%;
}

/* 時間槽選項樣式 */
.time-slot-option {
  display: flex;
  justify-content: space-between;
  align-items: center;
  width: 100%;
}

.time-range {
  font-weight: 500;
  color: #303133;
}

.seat-info {
  font-size: 12px;
  padding: 2px 6px;
  border-radius: 4px;
  font-weight: 500;
}

.seat-available {
  background-color: #f0f9ff;
  color: #067f23;
}

.seat-limited {
  background-color: #fff7ed;
  color: #ea580c;
}

.seat-unavailable {
  background-color: #fef2f2;
  color: #dc2626;
}

/* 時間槽選項狀態樣式 */
:deep(.el-select-dropdown__item.time-slot-available) {
  color: #303133;
}

:deep(.el-select-dropdown__item.time-slot-unavailable) {
  color: #c0c4cc;
  background-color: #f5f7fa;
}

:deep(.el-select-dropdown__item.time-slot-limited) {
  border-left: 3px solid #e6a23c;
}

:deep(.el-select-dropdown__item.time-slot-available:hover) {
  background-color: #f5f7fa;
}

/* 時間槽狀態提示樣式 (需求 5.1, 5.3) */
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
  background-color: #f0f9ff;
  color: #1d4ed8;
  border: 1px solid #bfdbfe;
}

.time-slots-status.no-data {
  background-color: #fffbeb;
  color: #d97706;
  border: 1px solid #fed7aa;
}

.time-slots-status.no-available {
  background-color: #fef2f2;
  color: #dc2626;
  border: 1px solid #fecaca;
}

.time-slots-status.success {
  background-color: #f0fdf4;
  color: #15803d;
  border: 1px solid #bbf7d0;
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

/* 自定義載入動畫 (需求 5.1) */
.loading-spinner {
  width: 16px;
  height: 16px;
  border: 2px solid #bfdbfe;
  border-top: 2px solid #1d4ed8;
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

/* 舊的載入動畫保留作為備用 */
.time-slots-status.loading i {
  animation: rotate 1s linear infinite;
}

@keyframes rotate {
  from {
    transform: rotate(0deg);
  }

  to {
    transform: rotate(360deg);
  }
}

/* 重新載入按鈕樣式 */
.refresh-btn {
  margin-left: auto;
  color: #d97706 !important;
  font-size: 12px;
  padding: 4px 8px;
  min-height: auto;
}

.refresh-btn:hover {
  background-color: rgba(217, 119, 6, 0.1);
}

/* 響應式設計 */
@media (max-width: 480px) {
  .reservation-box {
    margin: 16px;
    padding: 24px 16px;
  }

  .time-slot-option {
    flex-direction: column;
    align-items: flex-start;
    gap: 4px;
  }

  .seat-info {
    align-self: flex-end;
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