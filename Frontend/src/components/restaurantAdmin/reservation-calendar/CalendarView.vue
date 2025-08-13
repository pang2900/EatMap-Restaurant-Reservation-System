<template>
  <div class="calendar-view">
    <div class="calendar-header">
      <button @click="previousMonth">‹</button>
      <h3>{{ currentMonthYear }}</h3>
      <button @click="nextMonth">›</button>
    </div>
    <div class="calendar-grid">
      <div class="calendar-weekdays">
        <div v-for="day in weekdays" :key="day" class="weekday">{{ day }}</div>
      </div>
      <div class="calendar-days">
        <div 
          v-for="date in calendarDates" 
          :key="date.key"
          class="calendar-day"
          :class="{
            'other-month': !date.isCurrentMonth,
            'today': date.isToday,
            'has-reservations': date.reservationCount > 0
          }"
          @click="selectDate(date)"
        >
          <div class="day-number">{{ date.day }}</div>
          <div v-if="date.reservationCount" class="reservation-count">
            {{ date.reservationCount }}
          </div>
        </div>
      </div>
    </div>
  </div>
</template>

<script setup>
import { ref, computed } from 'vue'

// 日曆檢視組件
const props = defineProps({
  reservations: Array
})

const currentDate = ref(new Date())
const weekdays = ['日', '一', '二', '三', '四', '五', '六']

const currentMonthYear = computed(() => {
  return `${currentDate.value.getFullYear()}年${currentDate.value.getMonth() + 1}月`
})

const calendarDates = computed(() => {
  // 日曆日期計算邏輯
  const dates = []
  const year = currentDate.value.getFullYear()
  const month = currentDate.value.getMonth()
  
  // 簡化的日曆生成邏輯
  const daysInMonth = new Date(year, month + 1, 0).getDate()
  
  for (let day = 1; day <= daysInMonth; day++) {
    const date = new Date(year, month, day)
    const reservationCount = getReservationCount(date)
    
    dates.push({
      key: `${year}-${month}-${day}`,
      day,
      date,
      isCurrentMonth: true,
      isToday: isToday(date),
      reservationCount
    })
  }
  
  return dates
})

const emit = defineEmits(['date-selected'])

const previousMonth = () => {
  currentDate.value = new Date(currentDate.value.getFullYear(), currentDate.value.getMonth() - 1, 1)
}

const nextMonth = () => {
  currentDate.value = new Date(currentDate.value.getFullYear(), currentDate.value.getMonth() + 1, 1)
}

const selectDate = (date) => {
  emit('date-selected', date)
}

const isToday = (date) => {
  const today = new Date()
  return date.toDateString() === today.toDateString()
}

const getReservationCount = (date) => {
  // 計算指定日期的預約數量
  return props.reservations?.filter(reservation => {
    const reservationDate = new Date(reservation.date)
    return reservationDate.toDateString() === date.toDateString()
  }).length || 0
}
</script>

<style scoped>
.calendar-view {
  padding: 1rem;
  background: white;
  border-radius: 0.5rem;
  border: 1px solid #e5e7eb;
}

.calendar-header {
  display: flex;
  justify-content: space-between;
  align-items: center;
  margin-bottom: 1rem;
}

.calendar-header button {
  background: none;
  border: 1px solid #d1d5db;
  padding: 0.5rem;
  border-radius: 0.25rem;
  cursor: pointer;
}

.calendar-grid {
  width: 100%;
}

.calendar-weekdays {
  display: grid;
  grid-template-columns: repeat(7, 1fr);
  gap: 1px;
  margin-bottom: 1px;
}

.weekday {
  padding: 0.5rem;
  text-align: center;
  font-weight: 600;
  background: #f3f4f6;
}

.calendar-days {
  display: grid;
  grid-template-columns: repeat(7, 1fr);
  gap: 1px;
}

.calendar-day {
  min-height: 80px;
  padding: 0.5rem;
  border: 1px solid #e5e7eb;
  cursor: pointer;
  position: relative;
  background: white;
}

.calendar-day:hover {
  background: #f9fafb;
}

.calendar-day.other-month {
  color: #9ca3af;
  background: #f9fafb;
}

.calendar-day.today {
  background: #dbeafe;
  border-color: #3b82f6;
}

.calendar-day.has-reservations {
  background: #fef3c7;
}

.day-number {
  font-weight: 500;
}

.reservation-count {
  position: absolute;
  top: 0.25rem;
  right: 0.25rem;
  background: #ef4444;
  color: white;
  border-radius: 50%;
  width: 20px;
  height: 20px;
  display: flex;
  align-items: center;
  justify-content: center;
  font-size: 0.75rem;
}
</style>