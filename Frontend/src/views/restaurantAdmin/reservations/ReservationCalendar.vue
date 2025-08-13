<template>
  <div class="container-fluid p-4">
    <!-- 頁面標題 -->
    <div class="row mb-4">
      <div class="col-12">
        <h2 class="mb-3">預約時間設定</h2>
        <p class="text-muted">設定餐廳每月可預約的時間段和座位數量</p>
      </div>
    </div>

    <!-- 快速設定卡片 -->
    <div class="row mb-4">
      <div class="col-md-3">
        <div class="card stats-card">
          <div class="card-body">
            <div class="d-flex align-items-center">
              <div class="stats-icon bg-success">
                <i class="bi bi-calendar-check text-white"></i>
              </div>
              <div class="ms-3">
                <h5 class="card-title mb-1">本月開放</h5>
                <p class="card-text text-success mb-0">{{ availableDays }}天</p>
              </div>
            </div>
          </div>
        </div>
      </div>

      <div class="col-md-3">
        <div class="card stats-card">
          <div class="card-body">
            <div class="d-flex align-items-center">
              <div class="stats-icon bg-primary">
                <i class="bi bi-people text-white"></i>
              </div>
              <div class="ms-3">
                <h5 class="card-title mb-1">總座位數</h5>
                <p class="card-text text-primary mb-0">{{ totalSeats }}席</p>
              </div>
            </div>
          </div>
        </div>
      </div>

      <div class="col-md-3">
        <div class="card stats-card">
          <div class="card-body">
            <div class="d-flex align-items-center">
              <div class="stats-icon bg-warning">
                <i class="bi bi-clock text-white"></i>
              </div>
              <div class="ms-3">
                <h5 class="card-title mb-1">時段設定</h5>
                <p class="card-text text-warning mb-0">{{ timeSlots.length }}個時段</p>
              </div>
            </div>
          </div>
        </div>
      </div>

      <div class="col-md-3">
        <div class="card stats-card">
          <div class="card-body">
            <div class="d-flex align-items-center">
              <div class="stats-icon bg-info">
                <i class="bi bi-calendar-event text-white"></i>
              </div>
              <div class="ms-3">
                <h5 class="card-title mb-1">本月預約</h5>
                <p class="card-text text-info mb-0">{{ monthlyBookings }}筆</p>
              </div>
            </div>
          </div>
        </div>
      </div>
    </div>

    <div class="row">
      <!-- 左側設定面板 -->
      <div class="col-md-4">
        <!-- 時段設定 -->
        <div class="card mb-4">
          <div class="card-header">
            <h5 class="mb-0"><i class="bi bi-clock me-2"></i>營業時段設定</h5>
          </div>
          <div class="card-body">
            <form @submit.prevent="addTimeSlot">
              <div class="mb-3">
                <label class="form-label">開始時間</label>
                <input type="time" class="form-control" v-model="newTimeSlot.start">
              </div>
              <div class="mb-3">
                <label class="form-label">座位數量</label>
                <input type="number" class="form-control" v-model="newTimeSlot.seats" min="1">
              </div>
              <button type="submit" class="btn btn-primary w-100">
                <i class="bi bi-plus-circle me-1"></i>新增時段
              </button>
            </form>

            <!-- 現有時段列表 -->
            <div class="mt-4">
              <h6>現有時段</h6>
              <div class="time-slot-list">
                <div v-for="(slot, index) in timeSlots" :key="index" class="time-slot-item">
                  <div class="d-flex justify-content-between align-items-center">
                    <div>
                      <strong>{{ slot.startTime }}</strong>
                      <br>
                      <small class="text-muted">{{ slot.seats }} 席</small>
                    </div>
                    <button @click="removeTimeSlot(slot.timeSlotId, index)" class="btn btn-sm btn-outline-danger">
                      <i class="bi bi-trash"></i>
                    </button>
                  </div>
                </div>
              </div>
            </div>
          </div>
        </div>

        <!-- 快速操作 -->
        <div class="card">
          <div class="card-header">
            <h5 class="mb-0"><i class="bi bi-lightning me-2"></i>快速操作</h5>
          </div>
          <div class="card-body">
            <button @click="setWeekendClosed" class="btn btn-outline-warning w-100 mb-2">
              <i class="bi bi-calendar-x me-1"></i>關閉所有週末
            </button>
            <button @click="setAllUnset" class="btn btn-outline-secondary w-100">
              <i class="bi bi-arrow-clockwise me-1"></i>設為全部未設定
            </button>
          </div>
        </div>
      </div>

      <!-- 右側日曆 -->
      <div class="col-md-8">
        <div class="card">
          <div class="card-header d-flex justify-content-between align-items-center">
            <h5 class="mb-0"><i class="bi bi-calendar3 me-2"></i>預約日曆設定</h5>
            <!-- 新增：批量選擇控制按鈕 -->
            <div class="btn-group" role="group">
              <button type="button" class="btn btn-sm" :class="batchSelectMode ? 'btn-warning' : 'btn-outline-primary'"
                @click="toggleBatchSelectMode">
                <i class="bi bi-check2-square me-1"></i>
                {{ batchSelectMode ? '退出批量選擇' : '批量選擇' }}
              </button>
              <button v-if="batchSelectMode && selectedDates.length > 0" type="button" class="btn btn-sm btn-success"
                @click="openBatchSettingModal">
                <i class="bi bi-gear me-1"></i>
                設定選中日期 ({{ selectedDates.length }})
              </button>
              <button v-if="batchSelectMode" type="button" class="btn btn-sm btn-outline-secondary"
                @click="clearSelectedDates">
                <i class="bi bi-x-circle me-1"></i>
                清除選擇
              </button>
            </div>
          </div>
          <div class="card-body p-0">
            <!-- 新增：批量選擇提示 -->
            <div v-if="batchSelectMode" class="alert alert-info m-3 mb-0">
              <i class="bi bi-info-circle me-2"></i>
              批量選擇模式：點擊日期來選擇多個日期，然後進行批量設定
              <span v-if="selectedDates.length > 0" class="ms-2">
                (已選擇 {{ selectedDates.length }} 個日期)
              </span>
            </div>
            <div id="calendar" ref="calendarEl"></div>
          </div>
        </div>
      </div>
    </div>

    <!-- 單日設定 Modal（原有的） -->
    <div class="modal fade" id="daySettingModal" tabindex="-1">
      <div class="modal-dialog">
        <div class="modal-content">
          <div class="modal-header">
            <h5 class="modal-title">日期設定 - {{ selectedDate }}</h5>
            <button type="button" class="btn-close" data-bs-dismiss="modal"></button>
          </div>
          <div class="modal-body">
            <form>
              <div class="mb-3">
                <label class="form-label">營業狀態</label>
                <select class="form-select" v-model="daySettings.status">
                  <option value="unset">未設定</option>
                  <option value="open">營業</option>
                  <option value="closed">休息</option>
                </select>
              </div>

              <div v-if="daySettings.status !== 'closed' && daySettings.status !== 'unset'" class="mb-3">
                <label class="form-label">可預約時段</label>

                <!-- 當前可用時段 -->
                <div v-if="timeSlots.length > 0">
                  <h6 class="text-primary mb-2">當前時段</h6>
                  <div class="form-check" v-for="slot in timeSlots" :key="`current-${slot.timeSlotId}`">
                    <input class="form-check-input" type="checkbox" :id="`slot-${slot.timeSlotId}`"
                      :checked="daySettings.timeSlotSettings[slot.startTime] === 'open'"
                      @change="toggleTimeSlot(slot.startTime, $event.target.checked)">
                    <label class="form-check-label" :for="`slot-${slot.timeSlotId}`">
                      {{ slot.startTime }} ({{ slot.seats }} 席)
                      <span class="badge bg-success ms-1">當前</span>
                    </label>
                  </div>
                </div>

                <!-- 歷史時段（存在於該日期但不在當前時段列表中） -->
                <div v-if="getHistoricalTimeSlots().length > 0" class="mt-3">
                  <h6 class="text-warning mb-2">歷史時段</h6>
                  <div class="form-check" v-for="historySlot in getHistoricalTimeSlots()"
                    :key="`history-${historySlot.startTime}`">
                    <input class="form-check-input" type="checkbox" :id="`history-slot-${historySlot.startTime}`"
                      :checked="daySettings.timeSlotSettings[historySlot.startTime] === 'open'"
                      @change="toggleTimeSlot(historySlot.startTime, $event.target.checked)">
                    <label class="form-check-label" :for="`history-slot-${historySlot.startTime}`">
                      {{ historySlot.startTime }} ({{ historySlot.availableSeats }} 席)
                      <span class="badge bg-warning ms-1">歷史</span>
                    </label>
                  </div>
                  <small class="text-muted">
                    <i class="bi bi-info-circle me-1"></i>
                    這些是先前設定的時段，目前已不在營業時段列表中
                  </small>
                </div>
              </div>
            </form>
          </div>
          <div class="modal-footer">
            <button type="button" class="btn btn-secondary" data-bs-dismiss="modal">取消</button>
            <button type="button" class="btn btn-primary" @click="saveDaySettings">儲存設定</button>
          </div>
        </div>
      </div>
    </div>

    <!-- 新增：批量設定 Modal -->
    <div class="modal fade" id="batchSettingModal" tabindex="-1">
      <div class="modal-dialog modal-lg">
        <div class="modal-content">
          <div class="modal-header">
            <h5 class="modal-title">
              <i class="bi bi-calendar-check me-2"></i>
              批量設定 - {{ selectedDates.length }} 個日期
            </h5>
            <button type="button" class="btn-close" data-bs-dismiss="modal"></button>
          </div>
          <div class="modal-body">
            <!-- 選中的日期列表 -->
            <div class="mb-4">
              <h6 class="text-primary mb-2">選中的日期：</h6>
              <div class="selected-dates-container">
                <span v-for="date in selectedDates" :key="date" class="badge bg-primary me-1 mb-1">
                  {{ formatDate(date) }}
                  <button type="button" class="btn-close btn-close-white ms-1" style="font-size: 0.75em;"
                    @click="removeSelectedDate(date)"></button>
                </span>
              </div>
            </div>

            <form>
              <div class="mb-3">
                <label class="form-label">營業狀態</label>
                <select class="form-select" v-model="batchSettings.status">
                  <option value="unset">未設定（清除設定）</option>
                  <option value="open">營業</option>
                  <option value="closed">休息</option>
                </select>
              </div>

              <div v-if="batchSettings.status === 'open'" class="mb-3">
                <label class="form-label">可預約時段</label>
                <div class="row">
                  <div class="col-12">
                    <div class="form-check mb-2">
                      <input class="form-check-input" type="checkbox" id="selectAllTimeSlots"
                        :checked="isAllTimeSlotsSelected" @change="toggleAllTimeSlots">
                      <label class="form-check-label fw-bold" for="selectAllTimeSlots">
                        全選/全不選
                      </label>
                    </div>
                  </div>
                </div>
                <div class="time-slots-grid">
                  <div class="form-check" v-for="slot in timeSlots" :key="`batch-${slot.timeSlotId}`">
                    <input class="form-check-input" type="checkbox" :id="`batch-slot-${slot.timeSlotId}`"
                      :checked="batchSettings.timeSlotSettings[slot.startTime] === 'open'"
                      @change="toggleBatchTimeSlot(slot.startTime, $event.target.checked)">
                    <label class="form-check-label" :for="`batch-slot-${slot.timeSlotId}`">
                      <strong>{{ slot.startTime }}</strong>
                      <span class="text-muted">({{ slot.seats }} 席)</span>
                    </label>
                  </div>
                </div>
              </div>
            </form>
          </div>
          <div class="modal-footer">
            <button type="button" class="btn btn-secondary" data-bs-dismiss="modal">取消</button>
            <button type="button" class="btn btn-primary" @click="saveBatchSettings">
              <i class="bi bi-save me-1"></i>
              批量儲存設定
            </button>
          </div>
        </div>
      </div>
    </div>
  </div>
</template>

<script setup>
import { ref, onMounted, reactive, computed } from 'vue'
import { Calendar } from '@fullcalendar/core'
import dayGridPlugin from '@fullcalendar/daygrid'
import interactionPlugin from '@fullcalendar/interaction'
import zhTwLocale from '@fullcalendar/core/locales/zh-tw'

import { useRestaurantStore } from '@/stores/restaurant';
import { fetchCalendarSettings, fetchRestaurantTimeSlots, addRestaurantTimeSlots, deleteRestaurantTimeSlots, updateDailySettings, fetchMonthlyReservationCount } from '@/api/restaurant';

const restaurantStore = useRestaurantStore();
let calendarData = null;

// 響應式數據
const calendarEl = ref(null)
const calendar = ref(null)
const selectedDate = ref('')

// 新增：批量選擇相關狀態
const batchSelectMode = ref(false)
const selectedDates = ref([])

// 時段設定
const timeSlots = ref([])

const newTimeSlot = reactive({
  start: '',
  seats: 1
})

// 日期設定
const daySettings = reactive({
  status: 'open',
  timeSlotSettings: {},
  note: ''
})

// 新增：批量設定
const batchSettings = reactive({
  status: 'open',
  timeSlotSettings: {},
  note: ''
})

// 當前日期的所有時段（包含歷史時段）
const currentDayTimeSlots = ref([])

// 儲存每日設定的數據
const dailySettings = ref({})

// 新增：儲存當前月份預約筆數
const monthlyBookings = ref(0)

// 新增：獲取月份預約筆數的函數
const fetchMonthlyBookings = async (year, month) => {
  try {
    const response = await fetchMonthlyReservationCount(restaurantStore.myRestaurant.restaurantId, year, month)
    monthlyBookings.value = response.data.reservationCount
  } catch (error) {
    console.error('載入月份預約筆數失敗:', error)
    monthlyBookings.value = 0
  }
}

// 新增：檢查日期是否為過去日期
const isPastDate = (dateStr) => {
  const today = new Date()
  today.setHours(0, 0, 0, 0)
  const checkDate = new Date(dateStr)
  return checkDate < today
}

// 計算屬性
const availableDays = computed(() => {
  let count = 0
  Object.keys(dailySettings.value).forEach(date => {
    const dayData = dailySettings.value[date]
    const hasOpenSlots = Object.values(dayData).some(slot => slot.status === 'open')
    if (hasOpenSlots) count++
  })
  return count
})

const totalSeats = computed(() => {
  return timeSlots.value.reduce((total, slot) => total + slot.seats, 0)
})

// 修改：移除計算屬性，改用響應式數據
// const monthlyBookings = computed(() => {
//   return 156
// })

// 新增：檢查是否所有時段都被選中（批量設定用）
const isAllTimeSlotsSelected = computed(() => {
  if (timeSlots.value.length === 0) return false
  return timeSlots.value.every(slot =>
    batchSettings.timeSlotSettings[slot.startTime] === 'open'
  )
})

// 新增：批量選擇相關方法
const toggleBatchSelectMode = () => {
  batchSelectMode.value = !batchSelectMode.value
  if (!batchSelectMode.value) {
    selectedDates.value = []
  }
  // 更新日曆樣式
  updateCalendarEvents()
}

const clearSelectedDates = () => {
  selectedDates.value = []
  updateCalendarEvents()
}

const removeSelectedDate = (dateToRemove) => {
  const index = selectedDates.value.indexOf(dateToRemove)
  if (index > -1) {
    selectedDates.value.splice(index, 1)
  }
  updateCalendarEvents()
}

const formatDate = (dateStr) => {
  const date = new Date(dateStr)
  return `${date.getMonth() + 1}/${date.getDate()}`
}

const openBatchSettingModal = () => {
  // 重置批量設定
  batchSettings.status = 'open'
  batchSettings.timeSlotSettings = {}
  batchSettings.note = ''

  const modal = new bootstrap.Modal(document.getElementById('batchSettingModal'))
  modal.show()
}

const toggleAllTimeSlots = (event) => {
  const isChecked = event.target.checked
  timeSlots.value.forEach(slot => {
    batchSettings.timeSlotSettings[slot.startTime] = isChecked ? 'open' : 'closed'
  })
}

const toggleBatchTimeSlot = (timeStr, isChecked) => {
  batchSettings.timeSlotSettings[timeStr] = isChecked ? 'open' : 'closed'
}

const saveBatchSettings = async () => {
  if (selectedDates.value.length === 0) {
    alert('請選擇要設定的日期')
    return
  }

  const failedDates = []
  let successCount = 0

  try {
    for (const dateStr of selectedDates.value) {
      try {
        if (batchSettings.status === 'unset') {
          // 清除設定
          await saveDailySettingsToBackend(dateStr, {})
          delete dailySettings.value[dateStr]
        } else {
          // 初始化該日期的設定
          if (!dailySettings.value[dateStr]) {
            dailySettings.value[dateStr] = {}
          }

          if (batchSettings.status === 'closed') {
            // 整天休息
            const existingSetting = dailySettings.value[dateStr]
            const allTimeSlots = new Set([
              ...timeSlots.value.map(slot => slot.startTime),
              ...Object.keys(existingSetting || {})
            ])

            allTimeSlots.forEach(timeStr => {
              const existingSlot = existingSetting?.[timeStr]
              dailySettings.value[dateStr][timeStr] = {
                status: 'closed',
                availableSeats: existingSlot?.availableSeats ||
                  timeSlots.value.find(slot => slot.startTime === timeStr)?.seats || 0,
                note: batchSettings.note
              }
            })
          } else {
            // 營業日，只儲存選中的時段
            const existingSetting = dailySettings.value[dateStr] || {}

            // 重置該日期設定
            dailySettings.value[dateStr] = {}

            // 只處理明確選擇為 'open' 的時段
            timeSlots.value.forEach(slot => {
              const slotStatus = batchSettings.timeSlotSettings[slot.startTime]

              if (slotStatus === 'open') {
                dailySettings.value[dateStr][slot.startTime] = {
                  status: 'open',
                  availableSeats: slot.seats,
                  note: batchSettings.note
                }
              }
            })
          }

          await saveDailySettingsToBackend(dateStr, dailySettings.value[dateStr])
        }

        successCount++
      } catch (error) {
        console.error(`設定 ${dateStr} 失敗:`, error)
        failedDates.push(dateStr)
      }
    }

    // 顯示結果
    if (failedDates.length > 0) {
      alert(`批量設定完成！成功：${successCount} 個日期，失敗：${failedDates.length} 個日期`)
    } else {
      alert(`批量設定完成！成功設定 ${successCount} 個日期`)
    }

    // 更新日曆顯示
    updateCalendarEvents()

    // 清除選擇並關閉模式
    selectedDates.value = []
    batchSelectMode.value = false

    // 關閉 modal
    const modal = bootstrap.Modal.getInstance(document.getElementById('batchSettingModal'))
    if (modal) {
      modal.hide()
    }

  } catch (error) {
    console.error('批量設定過程發生錯誤:', error)
    alert('批量設定過程發生錯誤，請稍後再試')
  }
}

// 原有方法保持不變
const addTimeSlot = () => {
  if (newTimeSlot.start && newTimeSlot.seats) {
    const dto = {
      startTime: newTimeSlot.start,
      availableSeats: newTimeSlot.seats
    };

    addRestaurantTimeSlots(restaurantStore.myRestaurant.restaurantId, dto)

    const isDuplicate = timeSlots.value.some(slot =>
      slot.startTime === newTimeSlot.start &&
      slot.seats === parseInt(newTimeSlot.seats)
    );

    if (!isDuplicate) {
      timeSlots.value.push({
        startTime: newTimeSlot.start,
        seats: parseInt(newTimeSlot.seats)
      });
    } else {
      alert("已有相同時間與席數的時段，請調整後再試");
    }

    newTimeSlot.start = ''
    newTimeSlot.seats = 1
    updateCalendarEvents()
  }
}

const removeTimeSlot = (id, index) => {
  deleteRestaurantTimeSlots(restaurantStore.myRestaurant.restaurantId, id)
  timeSlots.value.splice(index, 1)
  updateCalendarEvents()
}

const saveDailySettingsToBackend = async (dateStr, dayData) => {
  const timeSlotData = {}

  Object.keys(dayData).forEach(timeStr => {
    timeSlotData[timeStr] = {
      Status: dayData[timeStr].status,
      AvailableSeats: dayData[timeStr].availableSeats
    }
  })

  try {
    const result = await updateDailySettings(restaurantStore.myRestaurant.restaurantId, dateStr, timeSlotData)
    return result
  } catch (error) {
    console.error('儲存單日設定失敗:', error)
    throw error
  }
}

const setWeekendClosed = async () => {
  const currentDate = calendar.value.getDate()
  const year = currentDate.getFullYear()
  const month = currentDate.getMonth()
  const daysInMonth = new Date(year, month + 1, 0).getDate()

  let weekendCount = 0
  const failedDates = []

  for (let day = 1; day <= daysInMonth; day++) {
    const date = new Date(year, month, day)
    const dayOfWeek = date.getDay()
    const dateStr = `${year}-${String(month + 1).padStart(2, '0')}-${String(day).padStart(2, '0')}`

    // 新增：跳過過去日期
    if (isPastDate(dateStr)) {
      continue
    }

    if (dayOfWeek === 0 || dayOfWeek === 6) {
      if (!dailySettings.value[dateStr]) {
        dailySettings.value[dateStr] = {}
      }

      timeSlots.value.forEach(slot => {
        dailySettings.value[dateStr][slot.startTime] = {
          status: 'closed',
          availableSeats: slot.seats,
          note: '週末休息'
        }
      })

      try {
        await saveDailySettingsToBackend(dateStr, dailySettings.value[dateStr])
        weekendCount++
      } catch (error) {
        console.error(`設定 ${dateStr} 失敗:`, error)
        failedDates.push(dateStr)
      }
    }
  }

  if (failedDates.length > 0) {
    alert(`設定完成，但 ${failedDates.length} 個日期設定失敗：${failedDates.join(', ')}`)
  } else {
    alert(`已設定 ${weekendCount} 個週末日期為休息日`)
  }

  updateCalendarEvents()
}

const toggleTimeSlot = (timeStr, isChecked) => {
  daySettings.timeSlotSettings[timeStr] = isChecked ? 'open' : 'closed'
}

const getHistoricalTimeSlots = () => {
  const selectedDateStr = selectedDate.value
  const existingSetting = dailySettings.value[selectedDateStr]

  if (!existingSetting) return []

  const currentTimeSlotTimes = timeSlots.value.map(slot => slot.startTime)
  const historicalSlots = []

  Object.keys(existingSetting).forEach(timeStr => {
    if (!currentTimeSlotTimes.includes(timeStr)) {
      historicalSlots.push({
        startTime: timeStr,
        availableSeats: existingSetting[timeStr].availableSeats || 0,
        status: existingSetting[timeStr].status
      })
    }
  })

  return historicalSlots.sort((a, b) => a.startTime.localeCompare(b.startTime))
}

const saveDaySettings = async () => {
  const dateStr = selectedDate.value

  if (daySettings.status === 'unset') {
    try {
      await saveDailySettingsToBackend(dateStr, {})
      delete dailySettings.value[dateStr]
      alert('已清除該日期設定')
    } catch (error) {
      console.error('清除設定失敗:', error)
      alert('清除失敗，請稍後再試')
      return
    }
  } else {
    if (!dailySettings.value[dateStr]) {
      dailySettings.value[dateStr] = {}
    }

    if (daySettings.status === 'closed') {
      const existingSetting = dailySettings.value[dateStr]
      const allTimeSlots = new Set([
        ...timeSlots.value.map(slot => slot.startTime),
        ...Object.keys(existingSetting || {})
      ])

      allTimeSlots.forEach(timeStr => {
        const existingSlot = existingSetting?.[timeStr]
        dailySettings.value[dateStr][timeStr] = {
          status: 'closed',
          availableSeats: existingSlot?.availableSeats ||
            timeSlots.value.find(slot => slot.startTime === timeStr)?.seats || 0,
          note: daySettings.note
        }
      })
    } else {
      const existingSetting = dailySettings.value[dateStr] || {}
      const historicalSlots = getHistoricalTimeSlots()

      dailySettings.value[dateStr] = {}
      historicalSlots.forEach(historySlot => {
        if (existingSetting[historySlot.startTime]) {
          dailySettings.value[dateStr][historySlot.startTime] = existingSetting[historySlot.startTime]
        }
      })

      timeSlots.value.forEach(slot => {
        const slotStatus = daySettings.timeSlotSettings[slot.startTime]

        if (slotStatus === 'open') {
          dailySettings.value[dateStr][slot.startTime] = {
            status: 'open',
            availableSeats: slot.seats,
            note: daySettings.note
          }
        }
      })

      historicalSlots.forEach(historySlot => {
        const slotStatus = daySettings.timeSlotSettings[historySlot.startTime]

        if (slotStatus === 'open') {
          dailySettings.value[dateStr][historySlot.startTime] = {
            status: 'open',
            availableSeats: historySlot.availableSeats,
            note: daySettings.note
          }
        } else if (slotStatus === 'closed') {
          dailySettings.value[dateStr][historySlot.startTime] = {
            status: 'closed',
            availableSeats: historySlot.availableSeats,
            note: daySettings.note
          }
        }
      })
    }

    try {
      await saveDailySettingsToBackend(dateStr, dailySettings.value[dateStr])
      alert('設定已儲存')
    } catch (error) {
      console.error('儲存失敗:', error)
      alert('儲存失敗，請稍後再試')
      return
    }
  }

  updateCalendarEvents()

  const modal = bootstrap.Modal.getInstance(document.getElementById('daySettingModal'))
  if (modal) {
    modal.hide()
  }
}

const updateCalendarEvents = () => {
  if (calendar.value) {
    calendar.value.removeAllEvents()

    const events = []

    // 遍歷所有已設定的日期
    Object.keys(dailySettings.value).forEach(dateStr => {
      const dayData = dailySettings.value[dateStr]

      const timeSlotStatuses = Object.values(dayData)
      const openSlots = timeSlotStatuses.filter(slot => slot.status === 'open').length
      const totalSlots = timeSlotStatuses.length

      let title, backgroundColor, borderColor

      if (openSlots === 0) {
        title = '休息'
        backgroundColor = '#dc3545'
        borderColor = '#dc3545'
      } else if (openSlots === totalSlots) {
        title = `營業 (${openSlots}時段)`
        backgroundColor = '#28a745'
        borderColor = '#28a745'
      } else {
        title = `部分營業 (${openSlots}/${totalSlots})`
        backgroundColor = '#ffc107'
        borderColor = '#ffc107'
      }

      // 新增：如果是過去日期，顯示為灰色且禁用
      if (isPastDate(dateStr)) {
        backgroundColor = '#6c757d'
        borderColor = '#6c757d'
        title = `${title} (已過期)`
      }

      // 修改：在批量選擇模式下，為選中的日期添加特殊樣式
      if (batchSelectMode.value && selectedDates.value.includes(dateStr) && !isPastDate(dateStr)) {
        title = `✓ ${title}`
        borderColor = '#0d6efd'
        // 添加條紋效果的背景
        backgroundColor = `repeating-linear-gradient(45deg, ${backgroundColor}, ${backgroundColor} 10px, #0d6efd 10px, #0d6efd 12px)`
      }

      events.push({
        title: title,
        date: dateStr,
        backgroundColor: backgroundColor,
        borderColor: borderColor,
        textColor: '#ffffff',
        // 添加自定義屬性以便識別
        extendedProps: {
          isSelected: batchSelectMode.value && selectedDates.value.includes(dateStr),
          isPast: isPastDate(dateStr)
        }
      })
    })

    calendar.value.addEventSource(events)
  }
}

const setAllUnset = async () => {
  if (confirm('確定要將本月所有日期設為未設定嗎？')) {
    const currentDate = calendar.value.getDate()
    const year = currentDate.getFullYear()
    const month = currentDate.getMonth()

    const failedDates = []
    let clearedCount = 0

    const datesToClear = Object.keys(dailySettings.value).filter(dateStr => {
      const date = new Date(dateStr)
      // 新增：跳過過去日期
      return date.getFullYear() === year &&
        date.getMonth() === month &&
        !isPastDate(dateStr)
    })

    for (const dateStr of datesToClear) {
      try {
        await saveDailySettingsToBackend(dateStr, {})
        delete dailySettings.value[dateStr]
        clearedCount++
      } catch (error) {
        console.error(`清除 ${dateStr} 失敗:`, error)
        failedDates.push(dateStr)
      }
    }

    if (failedDates.length > 0) {
      alert(`清除完成，但 ${failedDates.length} 個日期清除失敗：${failedDates.join(', ')}`)
    } else {
      alert(`已清除 ${clearedCount} 個日期的設定`)
    }

    updateCalendarEvents()
  }
}

// 生命週期
onMounted(async () => {
  await restaurantStore.fetchMyRestaurant();

  const TSdata = await fetchRestaurantTimeSlots(restaurantStore.myRestaurant.restaurantId)
  timeSlots.value = TSdata.data

  const today = new Date()
  const year = today.getFullYear()
  const month = today.getMonth() + 1

  try {
    calendarData = await fetchCalendarSettings(restaurantStore.myRestaurant.restaurantId, year, month)

    if (calendarData.data) {
      dailySettings.value = calendarData.data
    } else {
      dailySettings.value = {}
    }

    // 新增：載入當前月份的預約筆數
    await fetchMonthlyBookings(year, month)

  } catch (error) {
    console.error('載入日曆設定失敗:', error)
    dailySettings.value = {}
  }

  // 初始化 FullCalendar
  calendar.value = new Calendar(calendarEl.value, {
    plugins: [dayGridPlugin, interactionPlugin],
    locale: zhTwLocale,
    initialView: 'dayGridMonth',
    headerToolbar: {
      left: 'prev,next',
      center: 'title',
      right: 'today'
    },
    titleFormat: {
      year: 'numeric',
      month: 'long'
    },
    height: 600,
    dateClick: function (info) {
      // 新增：檢查是否為過去日期
      if (isPastDate(info.dateStr)) {
        alert('無法設定過去的日期')
        return
      }

      // 修改：在批量選擇模式下處理多選
      if (batchSelectMode.value) {
        const dateStr = info.dateStr
        const index = selectedDates.value.indexOf(dateStr)

        if (index > -1) {
          // 如果已選中，則取消選擇
          selectedDates.value.splice(index, 1)
        } else {
          // 如果未選中，則添加到選擇列表
          selectedDates.value.push(dateStr)
        }

        // 更新日曆顯示
        updateCalendarEvents()
        return
      }

      // 原有的單日設定邏輯
      selectedDate.value = info.dateStr

      const existingSetting = dailySettings.value[info.dateStr]

      if (existingSetting) {
        const timeSlotStatuses = Object.values(existingSetting)
        const openSlots = timeSlotStatuses.filter(slot => slot.status === 'open').length

        if (openSlots === 0) {
          daySettings.status = 'closed'
        } else {
          daySettings.status = 'open'
        }

        daySettings.timeSlotSettings = {}
        Object.keys(existingSetting).forEach(timeStr => {
          daySettings.timeSlotSettings[timeStr] = existingSetting[timeStr].status
        })

        daySettings.note = timeSlotStatuses[0]?.note || ''
      } else {
        daySettings.status = 'unset'
        daySettings.timeSlotSettings = {}
        daySettings.note = ''
      }

      const modal = new bootstrap.Modal(document.getElementById('daySettingModal'))
      modal.show()
    },
    eventClick: function (info) {
      // 新增：檢查是否為過去日期
      if (isPastDate(info.event.startStr)) {
        alert('無法設定過去的日期')
        return
      }

      // 修改：在批量選擇模式下處理多選
      if (batchSelectMode.value) {
        const dateStr = info.event.startStr
        const index = selectedDates.value.indexOf(dateStr)

        if (index > -1) {
          selectedDates.value.splice(index, 1)
        } else {
          selectedDates.value.push(dateStr)
        }

        updateCalendarEvents()
        return
      }

      // 原有的單日設定邏輯
      selectedDate.value = info.event.startStr

      const existingSetting = dailySettings.value[info.event.startStr]

      if (existingSetting) {
        const timeSlotStatuses = Object.values(existingSetting)
        const openSlots = timeSlotStatuses.filter(slot => slot.status === 'open').length

        if (openSlots === 0) {
          daySettings.status = 'closed'
        } else {
          daySettings.status = 'open'
        }

        daySettings.timeSlotSettings = {}
        Object.keys(existingSetting).forEach(timeStr => {
          daySettings.timeSlotSettings[timeStr] = existingSetting[timeStr].status
        })

        daySettings.note = timeSlotStatuses[0]?.note || ''
      }

      const modal = new bootstrap.Modal(document.getElementById('daySettingModal'))
      modal.show()
    },
    datesSet: async (info) => {
      const year = info.view.currentStart.getFullYear()
      const month = info.view.currentStart.getMonth() + 1

      try {
        const calendarDataRes = await fetchCalendarSettings(
          restaurantStore.myRestaurant.restaurantId,
          year,
          month
        )

        dailySettings.value = calendarDataRes.data || {}

        // 新增：同時載入該月份的預約筆數
        await fetchMonthlyBookings(year, month)

        updateCalendarEvents()
      } catch (error) {
        console.error('載入日曆設定失敗:', error)
        dailySettings.value = {}
      }
    }
  })

  calendar.value.render()
  updateCalendarEvents()
})
</script>

<style scoped>
.stats-card {
  border: none;
  box-shadow: 0 2px 4px rgba(0, 0, 0, 0.1);
  transition: transform 0.2s;
}

.stats-card:hover {
  transform: translateY(-2px);
}

.stats-icon {
  width: 48px;
  height: 48px;
  border-radius: 8px;
  display: flex;
  align-items: center;
  justify-content: center;
}

.time-slot-list {
  max-height: 300px;
  overflow-y: auto;
}

.time-slot-item {
  padding: 10px;
  border: 1px solid #e9ecef;
  border-radius: 6px;
  margin-bottom: 8px;
  background-color: #f8f9fa;
}

.time-slot-item:hover {
  background-color: #e9ecef;
}

.card {
  border: none;
  box-shadow: 0 2px 4px rgba(0, 0, 0, 0.1);
}

.card-header {
  background-color: #f8f9fa;
  border-bottom: 1px solid #e9ecef;
}

.btn-group .btn.active {
  background-color: #007bff;
  border-color: #007bff;
  color: white;
}

/* 新增：批量選擇相關樣式 */
.selected-dates-container {
  max-height: 120px;
  overflow-y: auto;
  border: 1px solid #dee2e6;
  border-radius: 0.375rem;
  padding: 0.5rem;
  background-color: #f8f9fa;
}

.time-slots-grid {
  display: grid;
  grid-template-columns: repeat(auto-fit, minmax(200px, 1fr));
  gap: 0.5rem;
  max-height: 200px;
  overflow-y: auto;
  border: 1px solid #dee2e6;
  border-radius: 0.375rem;
  padding: 0.75rem;
  background-color: #f8f9fa;
}

/* FullCalendar 樣式調整 */
:deep(.fc) {
  font-family: inherit;
}

:deep(.fc-event) {
  border-radius: 4px;
  padding: 2px 4px;
  font-size: 12px;
}

:deep(.fc-day-today) {
  background-color: rgba(13, 110, 253, 0.1) !important;
}

:deep(.fc-daygrid-day:hover) {
  background-color: rgba(13, 110, 253, 0.05);
  cursor: pointer;
}

/* 新增：過去日期的樣式 */
:deep(.fc-day-past) {
  background-color: #f8f9fa;
  opacity: 0.6;
}

:deep(.fc-day-past:hover) {
  background-color: #f8f9fa !important;
  cursor: not-allowed !important;
}

:deep(.fc-button-primary) {
  background-color: #007bff;
  border-color: #007bff;
}

:deep(.fc-button-primary:hover) {
  background-color: #0056b3;
  border-color: #0056b3;
}

:deep(.fc-daygrid-day) {
  position: relative;
}

:deep(.fc-daygrid-day:not(.fc-day-past):not(.fc-day-future)) {
  background-color: #f8f9fa;
}

/* 調整月份標題位置 */
:deep(.fc-toolbar-title) {
  margin-left: 1rem;
  font-size: 1.4em;
  font-weight: 600;
}

:deep(.fc-toolbar) {
  margin-bottom: 1rem;
}

:deep(.fc-toolbar-chunk) {
  display: flex;
  align-items: center;
}

/* 新增：批量選擇模式下的特殊樣式 */
.batch-select-mode :deep(.fc-daygrid-day:hover) {
  background-color: rgba(13, 110, 253, 0.1) !important;
  cursor: pointer;
}

.batch-select-mode :deep(.fc-day-past:hover) {
  background-color: #f8f9fa !important;
  cursor: not-allowed !important;
}

/* 選中日期的邊框效果 */
:deep(.fc-event[data-selected="true"]) {
  border-width: 3px !important;
  border-style: solid !important;
}
</style>