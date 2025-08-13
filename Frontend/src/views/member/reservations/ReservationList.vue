<template>
  <div class="reservation-list">
    <div class="page-header">
      <h2>預約列表</h2>
      <p class="text-muted">管理您的所有預約</p>
    </div>

    <div class="list-controls">
      <div class="row align-items-center">
        <div class="col-md-6">
          <div class="btn-group" role="group">
            <button
              type="button"
              class="btn"
              :class="activeTab === 'upcoming' ? 'btn-primary' : 'btn-outline-primary'"
              @click="setActiveTab('upcoming')"
            >
              即將到來 ({{ upcomingCount }})
            </button>
            <button
              type="button"
              class="btn"
              :class="activeTab === 'past' ? 'btn-primary' : 'btn-outline-primary'"
              @click="setActiveTab('past')"
            >
              歷史記錄 ({{ pastCount }})
            </button>
          </div>
        </div>
        <div class="col-md-6 text-end">
          <button class="btn btn-success" @click="makeNewReservation">
            <i class="fas fa-plus me-2"></i>
            新增預約
          </button>
        </div>
      </div>
    </div>

    <div class="reservations-container">
      <div v-if="loading" class="text-center py-4">
        <div class="spinner-border" role="status">
          <span class="visually-hidden">載入中...</span>
        </div>
      </div>

      <div v-else-if="currentReservations.length === 0" class="empty-state">
        <div class="text-center py-5">
          <i class="fas fa-calendar-alt fa-3x text-muted mb-3"></i>
          <h4>{{ activeTab === 'upcoming' ? '沒有即將到來的預約' : '沒有歷史預約' }}</h4>
          <p class="text-muted">
            {{ activeTab === 'upcoming' ? '立即預約您喜愛的餐廳' : '您還沒有任何預約記錄' }}
          </p>
          <button v-if="activeTab === 'upcoming'" class="btn btn-primary" @click="makeNewReservation">
            立即預約
          </button>
        </div>
      </div>

      <div v-else class="reservations-grid">
        <div
          v-for="reservation in currentReservations"
          :key="reservation.id"
          class="reservation-item"
        >
          <div class="card">
            <div class="card-body">
              <div class="d-flex justify-content-between align-items-start mb-3">
                <div class="restaurant-info">
                  <h5 class="card-title mb-1">{{ reservation.restaurantName }}</h5>
                  <p class="text-muted mb-0">{{ reservation.restaurantAddress }}</p>
                </div>
                <span :class="getStatusClass(reservation.status)" class="status-badge">
                  {{ getStatusText(reservation.status) }}
                </span>
              </div>

              <div class="reservation-details">
                <div class="detail-row">
                  <i class="fas fa-calendar me-2 text-primary"></i>
                  <span>{{ formatDate(reservation.date) }}</span>
                </div>
                <div class="detail-row">
                  <i class="fas fa-clock me-2 text-primary"></i>
                  <span>{{ reservation.time }}</span>
                </div>
                <div class="detail-row">
                  <i class="fas fa-users me-2 text-primary"></i>
                  <span>{{ reservation.guestCount }} 人</span>
                </div>
                <div v-if="reservation.specialRequests" class="detail-row">
                  <i class="fas fa-comment me-2 text-primary"></i>
                  <span>{{ reservation.specialRequests }}</span>
                </div>
              </div>

              <div class="card-actions mt-3">
                <button
                  class="btn btn-sm btn-outline-primary me-2"
                  @click="viewDetails(reservation)"
                >
                  查看詳情
                </button>
                
                <template v-if="activeTab === 'upcoming'">
                  <button
                    v-if="canEdit(reservation)"
                    class="btn btn-sm btn-outline-warning me-2"
                    @click="editReservation(reservation)"
                  >
                    修改
                  </button>
                  <button
                    v-if="canCancel(reservation)"
                    class="btn btn-sm btn-outline-danger"
                    @click="cancelReservation(reservation)"
                  >
                    取消
                  </button>
                </template>
                
                <template v-else>
                  <button
                    v-if="reservation.status === 'completed'"
                    class="btn btn-sm btn-outline-success me-2"
                    @click="writeReview(reservation)"
                  >
                    寫評價
                  </button>
                  <button
                    class="btn btn-sm btn-primary"
                    @click="rebook(reservation)"
                  >
                    再次預約
                  </button>
                </template>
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
const activeTab = ref('upcoming')
const reservations = ref([])
const currentPage = ref(1)
const itemsPerPage = 6

const upcomingReservations = computed(() => {
  const now = new Date()
  return reservations.value.filter(r => {
    const reservationDate = new Date(r.date + ' ' + r.time)
    return reservationDate > now && r.status !== 'cancelled'
  })
})

const pastReservations = computed(() => {
  const now = new Date()
  return reservations.value.filter(r => {
    const reservationDate = new Date(r.date + ' ' + r.time)
    return reservationDate <= now || r.status === 'cancelled'
  })
})

const currentReservations = computed(() => {
  const source = activeTab.value === 'upcoming' ? upcomingReservations.value : pastReservations.value
  const start = (currentPage.value - 1) * itemsPerPage
  return source.slice(start, start + itemsPerPage)
})

const upcomingCount = computed(() => upcomingReservations.value.length)
const pastCount = computed(() => pastReservations.value.length)

const totalPages = computed(() => {
  const source = activeTab.value === 'upcoming' ? upcomingReservations.value : pastReservations.value
  return Math.ceil(source.length / itemsPerPage)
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
  loadReservations()
})

const loadReservations = async () => {
  loading.value = true
  try {
    // TODO: 實作 API 調用
    // 模擬資料
    reservations.value = [
      {
        id: 1,
        restaurantName: '美味餐廳',
        restaurantAddress: '台北市信義區信義路五段7號',
        date: '2024-02-15',
        time: '19:00',
        guestCount: 4,
        status: 'confirmed',
        specialRequests: '靠窗座位'
      },
      {
        id: 2,
        restaurantName: '精緻料理',
        restaurantAddress: '台北市大安區敦化南路二段216號',
        date: '2024-01-10',
        time: '18:30',
        guestCount: 2,
        status: 'completed'
      }
    ]
  } catch (error) {
    console.error('載入預約失敗:', error)
  } finally {
    loading.value = false
  }
}

const setActiveTab = (tab) => {
  activeTab.value = tab
  currentPage.value = 1
}

const getStatusClass = (status) => {
  const classes = {
    'confirmed': 'badge bg-success',
    'pending': 'badge bg-warning',
    'cancelled': 'badge bg-danger',
    'completed': 'badge bg-info',
    'no-show': 'badge bg-secondary'
  }
  return classes[status] || 'badge bg-secondary'
}

const getStatusText = (status) => {
  const texts = {
    'confirmed': '已確認',
    'pending': '待確認',
    'cancelled': '已取消',
    'completed': '已完成',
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

const canEdit = (reservation) => {
  const reservationDate = new Date(reservation.date + ' ' + reservation.time)
  const now = new Date()
  const hoursDiff = (reservationDate - now) / (1000 * 60 * 60)
  return hoursDiff > 2 && reservation.status === 'confirmed'
}

const canCancel = (reservation) => {
  const reservationDate = new Date(reservation.date + ' ' + reservation.time)
  const now = new Date()
  const hoursDiff = (reservationDate - now) / (1000 * 60 * 60)
  return hoursDiff > 1 && reservation.status !== 'cancelled'
}

const viewDetails = (reservation) => {
  router.push({
    name: 'MemberReservationDetail',
    params: { id: reservation.id }
  })
}

const editReservation = (reservation) => {
  router.push({
    name: 'MemberReservationEdit',
    params: { id: reservation.id }
  })
}

const cancelReservation = async (reservation) => {
  if (confirm('確定要取消這個預約嗎？')) {
    try {
      // TODO: 實作取消預約 API
      console.log('取消預約:', reservation.id)
      await loadReservations()
    } catch (error) {
      console.error('取消預約失敗:', error)
    }
  }
}

const writeReview = (reservation) => {
  // TODO: 導向評價頁面
  console.log('寫評價:', reservation)
}

const rebook = (reservation) => {
  router.push({
    name: 'Reservation',
    params: { restaurantId: reservation.restaurantId }
  })
}

const makeNewReservation = () => {
  router.push({ name: 'RestaurantList' })
}

const changePage = (page) => {
  if (page >= 1 && page <= totalPages.value) {
    currentPage.value = page
  }
}
</script>

<style scoped>
.reservation-list {
  padding: 20px;
}

.page-header {
  margin-bottom: 30px;
}

.list-controls {
  margin-bottom: 30px;
}

.reservations-grid {
  display: grid;
  grid-template-columns: repeat(auto-fill, minmax(400px, 1fr));
  gap: 20px;
}

.reservation-item .card {
  border-radius: 8px;
  box-shadow: 0 2px 4px rgba(0,0,0,0.1);
  transition: transform 0.2s, box-shadow 0.2s;
  height: 100%;
}

.reservation-item .card:hover {
  transform: translateY(-2px);
  box-shadow: 0 4px 8px rgba(0,0,0,0.15);
}

.restaurant-info h5 {
  color: #333;
  font-weight: 600;
}

.status-badge {
  padding: 4px 8px;
  border-radius: 12px;
  font-size: 0.75rem;
  font-weight: 500;
}

.reservation-details {
  margin: 15px 0;
}

.detail-row {
  display: flex;
  align-items: center;
  margin-bottom: 8px;
  font-size: 0.9rem;
}

.detail-row:last-child {
  margin-bottom: 0;
}

.card-actions {
  border-top: 1px solid #f0f0f0;
  padding-top: 15px;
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

@media (max-width: 768px) {
  .reservations-grid {
    grid-template-columns: 1fr;
  }
  
  .list-controls .row {
    flex-direction: column;
    gap: 15px;
  }
  
  .list-controls .text-end {
    text-align: start !important;
  }
}
</style>