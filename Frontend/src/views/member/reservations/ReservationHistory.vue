<template>
  <div class="reservation-history">
    <div class="page-header">
      <h2>預約歷史</h2>
      <p class="text-muted">查看您過去的預約記錄</p>
    </div>

    <div class="filters-section">
      <div class="row">
        <div class="col-md-3">
          <select v-model="filters.status" class="form-select" @change="applyFilters">
            <option value="">所有狀態</option>
            <option value="completed">已完成</option>
            <option value="cancelled">已取消</option>
            <option value="no-show">未出席</option>
          </select>
        </div>
        <div class="col-md-3">
          <input
            type="date"
            v-model="filters.startDate"
            class="form-control"
            @change="applyFilters"
          />
        </div>
        <div class="col-md-3">
          <input
            type="date"
            v-model="filters.endDate"
            class="form-control"
            @change="applyFilters"
          />
        </div>
        <div class="col-md-3">
          <button class="btn btn-outline-secondary" @click="clearFilters">
            清除篩選
          </button>
        </div>
      </div>
    </div>

    <div class="history-list">
      <div v-if="loading" class="text-center py-4">
        <div class="spinner-border" role="status">
          <span class="visually-hidden">載入中...</span>
        </div>
      </div>

      <div v-else-if="filteredReservations.length === 0" class="empty-state">
        <div class="text-center py-5">
          <i class="fas fa-calendar-times fa-3x text-muted mb-3"></i>
          <h4>沒有預約記錄</h4>
          <p class="text-muted">您還沒有符合條件的預約記錄</p>
        </div>
      </div>

      <div v-else>
        <div
          v-for="reservation in filteredReservations"
          :key="reservation.id"
          class="reservation-card"
        >
          <div class="card">
            <div class="card-body">
              <div class="row">
                <div class="col-md-8">
                  <h5 class="card-title">{{ reservation.restaurantName }}</h5>
                  <div class="reservation-details">
                    <p class="mb-1">
                      <i class="fas fa-calendar me-2"></i>
                      {{ formatDate(reservation.date) }}
                    </p>
                    <p class="mb-1">
                      <i class="fas fa-clock me-2"></i>
                      {{ reservation.time }}
                    </p>
                    <p class="mb-1">
                      <i class="fas fa-users me-2"></i>
                      {{ reservation.guestCount }} 人
                    </p>
                    <p class="mb-0">
                      <i class="fas fa-map-marker-alt me-2"></i>
                      {{ reservation.restaurantAddress }}
                    </p>
                  </div>
                </div>
                <div class="col-md-4 text-end">
                  <span :class="getStatusClass(reservation.status)" class="status-badge">
                    {{ getStatusText(reservation.status) }}
                  </span>
                  <div class="mt-3">
                    <button
                      class="btn btn-sm btn-outline-primary me-2"
                      @click="viewDetails(reservation)"
                    >
                      查看詳情
                    </button>
                    <button
                      v-if="reservation.status === 'completed'"
                      class="btn btn-sm btn-outline-success"
                      @click="writeReview(reservation)"
                    >
                      寫評價
                    </button>
                    <button
                      v-if="canRebook(reservation)"
                      class="btn btn-sm btn-primary"
                      @click="rebook(reservation)"
                    >
                      再次預約
                    </button>
                  </div>
                </div>
              </div>
            </div>
          </div>
        </div>
      </div>
    </div>

    <!-- 分頁 -->
    <div v-if="totalPages > 1" class="pagination-section">
      <nav>
        <ul class="pagination justify-content-center">
          <li class="page-item" :class="{ disabled: currentPage === 1 }">
            <button class="page-link" @click="changePage(currentPage - 1)">上一頁</button>
          </li>
          <li
            v-for="page in visiblePages"
            :key="page"
            class="page-item"
            :class="{ active: page === currentPage }"
          >
            <button class="page-link" @click="changePage(page)">{{ page }}</button>
          </li>
          <li class="page-item" :class="{ disabled: currentPage === totalPages }">
            <button class="page-link" @click="changePage(currentPage + 1)">下一頁</button>
          </li>
        </ul>
      </nav>
    </div>
  </div>
</template>

<script setup>
import { ref, computed, onMounted } from 'vue'
import { useRouter } from 'vue-router'

const router = useRouter()

const loading = ref(false)
const reservations = ref([])
const currentPage = ref(1)
const totalPages = ref(1)
const itemsPerPage = 10

const filters = ref({
  status: '',
  startDate: '',
  endDate: ''
})

const filteredReservations = computed(() => {
  let filtered = [...reservations.value]
  
  if (filters.value.status) {
    filtered = filtered.filter(r => r.status === filters.value.status)
  }
  
  if (filters.value.startDate) {
    filtered = filtered.filter(r => new Date(r.date) >= new Date(filters.value.startDate))
  }
  
  if (filters.value.endDate) {
    filtered = filtered.filter(r => new Date(r.date) <= new Date(filters.value.endDate))
  }
  
  return filtered
})

const visiblePages = computed(() => {
  const pages = []
  const start = Math.max(1, currentPage.value - 2)
  const end = Math.min(totalPages.value, start + 4)
  
  for (let i = start; i <= end; i++) {
    pages.push(i)
  }
  
  return pages
})

onMounted(() => {
  loadReservationHistory()
})

const loadReservationHistory = async () => {
  loading.value = true
  try {
    // TODO: 實作 API 調用
    // 模擬資料
    reservations.value = [
      {
        id: 1,
        restaurantName: '美味餐廳',
        restaurantAddress: '台北市信義區信義路五段7號',
        date: '2024-01-15',
        time: '19:00',
        guestCount: 4,
        status: 'completed'
      },
      {
        id: 2,
        restaurantName: '精緻料理',
        restaurantAddress: '台北市大安區敦化南路二段216號',
        date: '2024-01-10',
        time: '18:30',
        guestCount: 2,
        status: 'cancelled'
      }
    ]
    
    totalPages.value = Math.ceil(reservations.value.length / itemsPerPage)
  } catch (error) {
    console.error('載���預約歷史失敗:', error)
  } finally {
    loading.value = false
  }
}

const applyFilters = () => {
  currentPage.value = 1
  // 重新計算分頁
  totalPages.value = Math.ceil(filteredReservations.value.length / itemsPerPage)
}

const clearFilters = () => {
  filters.value = {
    status: '',
    startDate: '',
    endDate: ''
  }
  applyFilters()
}

const getStatusClass = (status) => {
  const classes = {
    'completed': 'badge bg-success',
    'cancelled': 'badge bg-danger',
    'no-show': 'badge bg-warning'
  }
  return classes[status] || 'badge bg-secondary'
}

const getStatusText = (status) => {
  const texts = {
    'completed': '已完成',
    'cancelled': '已取消',
    'no-show': '未出席'
  }
  return texts[status] || '未知'
}

const formatDate = (date) => {
  return new Date(date).toLocaleDateString('zh-TW', {
    year: 'numeric',
    month: 'long',
    day: 'numeric',
    weekday: 'long'
  })
}

const viewDetails = (reservation) => {
  router.push({
    name: 'MemberReservationDetail',
    params: { id: reservation.id }
  })
}

const writeReview = (reservation) => {
  // TODO: 導向評價頁面
  console.log('寫評價:', reservation)
}

const canRebook = (reservation) => {
  return reservation.status === 'completed' || reservation.status === 'cancelled'
}

const rebook = (reservation) => {
  router.push({
    name: 'Reservation',
    params: { restaurantId: reservation.restaurantId }
  })
}

const changePage = (page) => {
  if (page >= 1 && page <= totalPages.value) {
    currentPage.value = page
  }
}
</script>

<style scoped>
.reservation-history {
  padding: 20px;
}

.page-header {
  margin-bottom: 30px;
}

.filters-section {
  margin-bottom: 30px;
  padding: 20px;
  background: #f8f9fa;
  border-radius: 8px;
}

.reservation-card {
  margin-bottom: 20px;
}

.reservation-card .card {
  border-radius: 8px;
  box-shadow: 0 2px 4px rgba(0,0,0,0.1);
  transition: transform 0.2s;
}

.reservation-card .card:hover {
  transform: translateY(-2px);
}

.reservation-details p {
  color: #666;
  font-size: 0.9rem;
}

.status-badge {
  padding: 5px 10px;
  border-radius: 20px;
  font-size: 0.8rem;
  font-weight: 500;
}

.empty-state {
  background: white;
  border-radius: 8px;
  box-shadow: 0 2px 4px rgba(0,0,0,0.1);
}

.pagination-section {
  margin-top: 30px;
}

.page-link {
  border: none;
  color: #007bff;
}

.page-item.active .page-link {
  background-color: #007bff;
  border-color: #007bff;
}
</style>