<template>
  <div class="admin-reservation-management">
    <!-- 頁面標題 -->
    <div class="page-header">
      <h1>預約管理 (系統管理員)</h1>
      <p>管理所有餐廳的預約資訊</p>
      <button @click="testAuth" class="btn-secondary" style="margin-top: 10px;">測試權限</button>
    </div>

    <!-- 統計卡片 -->
    <div class="stats-cards" v-if="stats">
      <div class="stat-card">
        <div class="stat-number">{{ stats.summary?.totalReservations || 0 }}</div>
        <div class="stat-label">總預約數</div>
      </div>
      <div class="stat-card confirmed">
        <div class="stat-number">{{ stats.summary?.confirmedReservations || 0 }}</div>
        <div class="stat-label">已確認</div>
      </div>
      <div class="stat-card pending">
        <div class="stat-number">{{ stats.summary?.pendingReservations || 0 }}</div>
        <div class="stat-label">待確認</div>
      </div>
      <div class="stat-card cancelled">
        <div class="stat-number">{{ stats.summary?.cancelledReservations || 0 }}</div>
        <div class="stat-label">已取消</div>
      </div>
      <div class="stat-card">
        <div class="stat-number">{{ stats.summary?.totalPartySize || 0 }}</div>
        <div class="stat-label">總用餐人數</div>
      </div>
    </div>

    <!-- 篩選區域 -->
    <div class="filter-section">
      <div class="filter-row">
        <div class="filter-group">
          <label>開始日期：</label>
          <input type="date" v-model="filters.startDate" @change="loadReservations" />
        </div>
        <div class="filter-group">
          <label>結束日期：</label>
          <input type="date" v-model="filters.endDate" @change="loadReservations" />
        </div>
        <div class="filter-group">
          <label>預約狀態：</label>
          <select v-model="filters.status" @change="loadReservations">
            <option value="">全部</option>
            <option value="0">待確認</option>
            <option value="1">已確認</option>
            <option value="2">已完成</option>
            <option value="3">已取消</option>
          </select>
        </div>
        <div class="filter-group">
          <label>餐廳：</label>
          <select v-model="filters.restaurantId" @change="loadReservations">
            <option value="">全部餐廳</option>
            <option v-for="restaurant in restaurants" :key="restaurant.id" :value="restaurant.id">
              {{ restaurant.name }}
            </option>
          </select>
        </div>
        <button @click="resetFilters" class="btn-secondary">重置篩選</button>
      </div>
    </div>

    <!-- 預約列表 -->
    <div class="reservations-section">
      <div class="section-header">
        <h2>預約列表</h2>
        <div class="pagination-info" v-if="pagination">
          顯示 {{ ((pagination.currentPage - 1) * pagination.pageSize) + 1 }} -
          {{ Math.min(pagination.currentPage * pagination.pageSize, pagination.totalCount) }}
          筆，共 {{ pagination.totalCount }} 筆
        </div>
      </div>

      <!-- 載入中 -->
      <div v-if="loading" class="loading">
        <div class="spinner"></div>
        <p>載入中...</p>
      </div>

      <!-- 預約表格 -->
      <div v-else-if="reservations.length > 0" class="table-container">
        <table class="reservations-table">
          <thead>
            <tr>
              <th>預約編號</th>
              <th>會員資訊</th>
              <th>餐廳</th>
              <th>預約時間</th>
              <th>人數</th>
              <th>狀態</th>
              <th>付款狀態</th>
              <th>建立時間</th>
              <th>操作</th>
            </tr>
          </thead>
          <tbody>
            <tr v-for="reservation in reservations" :key="reservation.id">
              <td>{{ reservation.id }}</td>
              <td>
                <div class="member-info">
                  <div>{{ reservation.memberName || '非會員' }}</div>
                  <div class="phone">{{ reservation.memberPhone }}</div>
                </div>
              </td>
              <td>
                <div class="restaurant-info">
                  <div>{{ reservation.restaurantName }}</div>
                  <div class="address">{{ reservation.restaurantAddress }}</div>
                </div>
              </td>
              <td>
                <div class="datetime">
                  {{ formatDateTime(reservation.reservationTime) }}
                </div>
              </td>
              <td>{{ reservation.partySize }} 人</td>
              <td>
                <span :class="['status-badge', getStatusClass(reservation.status)]">
                  {{ getStatusText(reservation.status) }}
                </span>
              </td>
              <td>
                <span :class="['payment-badge', reservation.hasPayment ? 'paid' : 'unpaid']">
                  {{ reservation.hasPayment ? `已付款 ${reservation.paymentAmount}` : '未付款' }}
                </span>
              </td>
              <td>{{ formatDateTime(reservation.createdAt) }}</td>
              <td>
                <div class="action-buttons">
                  <button @click="viewReservation(reservation.id)" class="btn-info">詳情</button>
                  <button v-if="reservation.status === 0" @click="updateStatus(reservation.id, 1)" class="btn-success">
                    確認
                  </button>
                  <button v-if="reservation.status !== 3" @click="updateStatus(reservation.id, 3)" class="btn-danger">
                    取消
                  </button>
                </div>
              </td>
            </tr>
          </tbody>
        </table>
      </div>

      <!-- 無資料 -->
      <div v-else class="no-data">
        <p>目前沒有符合條件的預約資料</p>
      </div>

      <!-- 分頁 -->
      <div v-if="pagination && pagination.totalPages > 1" class="pagination">
        <button @click="changePage(pagination.currentPage - 1)" :disabled="pagination.currentPage <= 1"
          class="btn-secondary">
          上一頁
        </button>

        <span class="page-numbers">
          <button v-for="page in getPageNumbers()" :key="page" @click="changePage(page)"
            :class="['page-btn', { active: page === pagination.currentPage }]">
            {{ page }}
          </button>
        </span>

        <button @click="changePage(pagination.currentPage + 1)"
          :disabled="pagination.currentPage >= pagination.totalPages" class="btn-secondary">
          下一頁
        </button>
      </div>
    </div>

    <!-- 預約詳情彈窗 -->
    <div v-if="showDetailModal" class="modal-overlay" @click="closeDetailModal">
      <div class="modal-content" @click.stop>
        <div class="modal-header">
          <h3>預約詳情 #{{ selectedReservation?.id }}</h3>
          <button @click="closeDetailModal" class="close-btn">&times;</button>
        </div>

        <div class="modal-body" v-if="selectedReservation">
          <div class="detail-section">
            <h4>基本資訊</h4>
            <div class="detail-grid">
              <div class="detail-item">
                <label>預約編號：</label>
                <span>{{ selectedReservation.id }}</span>
              </div>
              <div class="detail-item">
                <label>會員姓名：</label>
                <span>{{ selectedReservation.memberName || '非會員' }}</span>
              </div>
              <div class="detail-item">
                <label>聯絡電話：</label>
                <span>{{ selectedReservation.memberPhone }}</span>
              </div>
              <div class="detail-item">
                <label>電子郵件：</label>
                <span>{{ selectedReservation.memberEmail || '無' }}</span>
              </div>
            </div>
          </div>

          <div class="detail-section">
            <h4>餐廳資訊</h4>
            <div class="detail-grid">
              <div class="detail-item">
                <label>餐廳名稱：</label>
                <span>{{ selectedReservation.restaurantName }}</span>
              </div>
              <div class="detail-item">
                <label>餐廳地址：</label>
                <span>{{ selectedReservation.restaurantAddress }}</span>
              </div>
              <div class="detail-item">
                <label>餐廳電話：</label>
                <span>{{ selectedReservation.restaurantPhone }}</span>
              </div>
            </div>
          </div>

          <div class="detail-section">
            <h4>預約詳情</h4>
            <div class="detail-grid">
              <div class="detail-item">
                <label>預約時間：</label>
                <span>{{ formatDateTime(selectedReservation.reservationTime) }}</span>
              </div>
              <div class="detail-item">
                <label>用餐人數：</label>
                <span>{{ selectedReservation.partySize }} 人</span>
              </div>
              <div class="detail-item">
                <label>預約狀態：</label>
                <span :class="['status-badge', getStatusClass(selectedReservation.status)]">
                  {{ getStatusText(selectedReservation.status) }}
                </span>
              </div>
              <div class="detail-item">
                <label>特殊需求：</label>
                <span>{{ selectedReservation.specialRequests || '無' }}</span>
              </div>
            </div>
          </div>

          <div class="detail-section" v-if="selectedReservation.payments?.length > 0">
            <h4>付款資訊</h4>
            <div class="payments-list">
              <div v-for="payment in selectedReservation.payments" :key="payment.id" class="payment-item">
                <div class="payment-info">
                  <span class="payment-amount">${{ payment.amount }}</span>
                  <span :class="['payment-status', payment.status === 1 ? 'paid' : 'unpaid']">
                    {{ payment.status === 1 ? '已付款' : '未付款' }}
                  </span>
                </div>
                <div class="payment-details">
                  <small>交易編號: {{ payment.transactionId }}</small>
                  <small>付款時間: {{ formatDateTime(payment.createdAt) }}</small>
                </div>
              </div>
            </div>
          </div>

          <div class="detail-section">
            <h4>時間記錄</h4>
            <div class="detail-grid">
              <div class="detail-item">
                <label>建立時間：</label>
                <span>{{ formatDateTime(selectedReservation.createdAt) }}</span>
              </div>
              <div class="detail-item">
                <label>更新時間：</label>
                <span>{{ formatDateTime(selectedReservation.updatedAt) }}</span>
              </div>
              <div class="detail-item" v-if="selectedReservation.cancelledAt">
                <label>取消時間：</label>
                <span>{{ formatDateTime(selectedReservation.cancelledAt) }}</span>
              </div>
              <div class="detail-item" v-if="selectedReservation.cancelReason">
                <label>取消原因：</label>
                <span>{{ selectedReservation.cancelReason }}</span>
              </div>
            </div>
          </div>
        </div>

        <div class="modal-footer">
          <button @click="closeDetailModal" class="btn-secondary">關閉</button>
          <button v-if="selectedReservation?.status === 0" @click="updateStatusFromModal(selectedReservation.id, 1)"
            class="btn-success">
            確認預約
          </button>
          <button v-if="selectedReservation?.status !== 3" @click="updateStatusFromModal(selectedReservation.id, 3)"
            class="btn-danger">
            取消預約
          </button>
        </div>
      </div>
    </div>
  </div>
</template>

<script setup>
import { ref, reactive, onMounted, computed } from 'vue'
import reservationApi from '@/api/reservation'
import { adminFetchRestaurants } from '@/api/restaurant'
import { ElMessage, ElMessageBox } from 'element-plus'

// 響應式資料
const loading = ref(false)
const reservations = ref([])
const restaurants = ref([])
const stats = ref(null)
const pagination = ref(null)
const showDetailModal = ref(false)
const selectedReservation = ref(null)

// 篩選條件
const filters = reactive({
  startDate: '',
  endDate: '',
  status: '',
  restaurantId: '',
  page: 1,
  pageSize: 20
})

// 初始化
onMounted(async () => {
  // 設定預設日期範圍（過去30天到未來30天）
  const today = new Date()
  const pastDate = new Date(today)
  pastDate.setDate(today.getDate() - 30)
  const futureDate = new Date(today)
  futureDate.setDate(today.getDate() + 30)

  filters.startDate = pastDate.toISOString().split('T')[0]
  filters.endDate = futureDate.toISOString().split('T')[0]

  await Promise.all([
    loadReservations(),
    loadRestaurants(),
    loadStats()
  ])
})

// 載入預約列表
const loadReservations = async () => {
  try {
    loading.value = true

    const params = {
      page: filters.page,
      pageSize: filters.pageSize
    }

    if (filters.startDate) params.startDate = filters.startDate
    if (filters.endDate) params.endDate = filters.endDate
    if (filters.status !== '') params.status = parseInt(filters.status)
    if (filters.restaurantId) params.restaurantId = parseInt(filters.restaurantId)

    const response = await reservationApi.admin.getAllReservations(params)

    if (response.data) {
      reservations.value = response.data.reservations || []
      pagination.value = response.data.pagination || null
    }
  } catch (error) {
    console.error('載入預約列表失敗:', error)
    ElMessage.error('載入預約列表失敗')
  } finally {
    loading.value = false
  }
}

// 載入餐廳列表
const loadRestaurants = async () => {
  try {
    const response = await adminFetchRestaurants()
    if (response.data) {
      restaurants.value = response.data
    }
  } catch (error) {
    console.error('載入餐廳列表失敗:', error)
  }
}

// 載入統計資料
const loadStats = async () => {
  try {
    const params = {}
    if (filters.startDate) params.startDate = filters.startDate
    if (filters.endDate) params.endDate = filters.endDate

    const response = await reservationApi.admin.getStats(params)
    if (response.data) {
      stats.value = response.data
    }
  } catch (error) {
    console.error('載入統計資料失敗:', error)
  }
}

// 重置篩選條件
const resetFilters = () => {
  const today = new Date()
  const pastDate = new Date(today)
  pastDate.setDate(today.getDate() - 30)
  const futureDate = new Date(today)
  futureDate.setDate(today.getDate() + 30)

  filters.startDate = pastDate.toISOString().split('T')[0]
  filters.endDate = futureDate.toISOString().split('T')[0]
  filters.status = ''
  filters.restaurantId = ''
  filters.page = 1

  loadReservations()
  loadStats()
}

// 查看預約詳情
const viewReservation = async (id) => {
  try {
    const response = await reservationApi.admin.getReservation(id)
    if (response.data) {
      selectedReservation.value = response.data
      showDetailModal.value = true
    }
  } catch (error) {
    console.error('載入預約詳情失敗:', error)
    ElMessage.error('載入預約詳情失敗')
  }
}

// 關閉詳情彈窗
const closeDetailModal = () => {
  showDetailModal.value = false
  selectedReservation.value = null
}

// 更新預約狀態
const updateStatus = async (id, status) => {
  try {
    let confirmMessage = ''
    let cancelReason = ''

    switch (status) {
      case 1:
        confirmMessage = '確定要確認這個預約嗎？'
        break
      case 3:
        confirmMessage = '確定要取消這個預約嗎？'
        const { value } = await ElMessageBox.prompt('請輸入取消原因：', '取消預約', {
          confirmButtonText: '確定',
          cancelButtonText: '取消',
          inputPattern: /.+/,
          inputErrorMessage: '請輸入取消原因'
        })
        cancelReason = value
        break
      default:
        return
    }

    await ElMessageBox.confirm(confirmMessage, '確認操作', {
      confirmButtonText: '確定',
      cancelButtonText: '取消',
      type: 'warning'
    })

    const updateData = { status }
    if (cancelReason) updateData.cancelReason = cancelReason

    await reservationApi.admin.updateReservationStatus(id, updateData)

    ElMessage.success('預約狀態更新成功')
    await loadReservations()
    await loadStats()
  } catch (error) {
    if (error !== 'cancel') {
      console.error('更新預約狀態失敗:', error)
      ElMessage.error('更新預約狀態失敗')
    }
  }
}

// 從彈窗更新預約狀態
const updateStatusFromModal = async (id, status) => {
  await updateStatus(id, status)
  closeDetailModal()
}

// 換頁
const changePage = (page) => {
  if (page >= 1 && page <= pagination.value.totalPages) {
    filters.page = page
    loadReservations()
  }
}

// 取得頁碼陣列
const getPageNumbers = () => {
  if (!pagination.value) return []

  const current = pagination.value.currentPage
  const total = pagination.value.totalPages
  const pages = []

  // 顯示當前頁面前後各2頁
  const start = Math.max(1, current - 2)
  const end = Math.min(total, current + 2)

  for (let i = start; i <= end; i++) {
    pages.push(i)
  }

  return pages
}

// 格式化日期時間
const formatDateTime = (dateTimeString) => {
  if (!dateTimeString) return ''

  const date = new Date(dateTimeString)
  return date.toLocaleString('zh-TW', {
    year: 'numeric',
    month: '2-digit',
    day: '2-digit',
    hour: '2-digit',
    minute: '2-digit'
  })
}

// 取得狀態樣式類別
const getStatusClass = (status) => {
  switch (status) {
    case 0: return 'pending'
    case 1: return 'confirmed'
    case 2: return 'completed'
    case 3: return 'cancelled'
    default: return ''
  }
}

// 取得狀態文字
const getStatusText = (status) => {
  switch (status) {
    case 0: return '待確認'
    case 1: return '已確認'
    case 2: return '已完成'
    case 3: return '已取消'
    default: return '未知'
  }
}

// 測試權限
const testAuth = async () => {
  try {
    const response = await reservationApi.admin.getStats({ test: true })
    console.log('測試權限成功:', response.data)
    ElMessage.success('權限測試成功')
  } catch (error) {
    console.error('測試權限失敗:', error)

    // 直接調用測試端點
    try {
              const testResponse = await fetch(`${import.meta.env.VITE_API_BASEURL || '/api'}/admin/reservations/test-auth`, {
        headers: {
          'Authorization': `Bearer ${localStorage.getItem('token')}`,
          'Content-Type': 'application/json'
        }
      })

      if (testResponse.ok) {
        const testData = await testResponse.json()
        console.log('權限測試結果:', testData)
        ElMessage.success(`權限測試結果: ${JSON.stringify(testData, null, 2)}`)
      } else {
        console.error('測試端點失敗:', testResponse.status, testResponse.statusText)
        ElMessage.error(`測試端點失敗: ${testResponse.status}`)
      }
    } catch (fetchError) {
      console.error('直接調用測試端點失敗:', fetchError)
      ElMessage.error('測試權限失敗')
    }
  }
}
</script>

<style scoped>
.admin-reservation-management {
  padding: 20px;
  max-width: 1400px;
  margin: 0 auto;
}

.page-header {
  margin-bottom: 30px;
}

.page-header h1 {
  color: #333;
  margin-bottom: 8px;
}

.page-header p {
  color: #666;
  margin: 0;
}

/* 統計卡片 */
.stats-cards {
  display: grid;
  grid-template-columns: repeat(auto-fit, minmax(200px, 1fr));
  gap: 20px;
  margin-bottom: 30px;
}

.stat-card {
  background: white;
  padding: 20px;
  border-radius: 8px;
  box-shadow: 0 2px 4px rgba(0, 0, 0, 0.1);
  text-align: center;
  border-left: 4px solid #007bff;
}

.stat-card.confirmed {
  border-left-color: #28a745;
}

.stat-card.pending {
  border-left-color: #ffc107;
}

.stat-card.cancelled {
  border-left-color: #dc3545;
}

.stat-number {
  font-size: 2em;
  font-weight: bold;
  color: #333;
  margin-bottom: 5px;
}

.stat-label {
  color: #666;
  font-size: 0.9em;
}

/* 篩選區域 */
.filter-section {
  background: white;
  padding: 20px;
  border-radius: 8px;
  box-shadow: 0 2px 4px rgba(0, 0, 0, 0.1);
  margin-bottom: 30px;
}

.filter-row {
  display: flex;
  gap: 20px;
  align-items: end;
  flex-wrap: wrap;
}

.filter-group {
  display: flex;
  flex-direction: column;
  gap: 5px;
}

.filter-group label {
  font-weight: 500;
  color: #333;
  font-size: 0.9em;
}

.filter-group input,
.filter-group select {
  padding: 8px 12px;
  border: 1px solid #ddd;
  border-radius: 4px;
  font-size: 14px;
}

/* 預約列表區域 */
.reservations-section {
  background: white;
  border-radius: 8px;
  box-shadow: 0 2px 4px rgba(0, 0, 0, 0.1);
  overflow: hidden;
}

.section-header {
  display: flex;
  justify-content: space-between;
  align-items: center;
  padding: 20px;
  border-bottom: 1px solid #eee;
}

.section-header h2 {
  margin: 0;
  color: #333;
}

.pagination-info {
  color: #666;
  font-size: 0.9em;
}

/* 載入中 */
.loading {
  text-align: center;
  padding: 40px;
}

.spinner {
  width: 40px;
  height: 40px;
  border: 4px solid #f3f3f3;
  border-top: 4px solid #007bff;
  border-radius: 50%;
  animation: spin 1s linear infinite;
  margin: 0 auto 20px;
}

@keyframes spin {
  0% {
    transform: rotate(0deg);
  }

  100% {
    transform: rotate(360deg);
  }
}

/* 表格 */
.table-container {
  overflow-x: auto;
}

.reservations-table {
  width: 100%;
  border-collapse: collapse;
}

.reservations-table th,
.reservations-table td {
  padding: 12px;
  text-align: left;
  border-bottom: 1px solid #eee;
}

.reservations-table th {
  background-color: #f8f9fa;
  font-weight: 600;
  color: #333;
}

.member-info,
.restaurant-info {
  display: flex;
  flex-direction: column;
  gap: 4px;
}

.phone,
.address {
  font-size: 0.85em;
  color: #666;
}

.datetime {
  white-space: nowrap;
}

/* 狀態標籤 */
.status-badge {
  padding: 4px 8px;
  border-radius: 12px;
  font-size: 0.8em;
  font-weight: 500;
}

.status-badge.pending {
  background-color: #fff3cd;
  color: #856404;
}

.status-badge.confirmed {
  background-color: #d4edda;
  color: #155724;
}

.status-badge.completed {
  background-color: #d1ecf1;
  color: #0c5460;
}

.status-badge.cancelled {
  background-color: #f8d7da;
  color: #721c24;
}

/* 付款標籤 */
.payment-badge {
  padding: 4px 8px;
  border-radius: 12px;
  font-size: 0.8em;
  font-weight: 500;
}

.payment-badge.paid {
  background-color: #d4edda;
  color: #155724;
}

.payment-badge.unpaid {
  background-color: #f8d7da;
  color: #721c24;
}

/* 操作按鈕 */
.action-buttons {
  display: flex;
  gap: 8px;
  flex-wrap: wrap;
}

.action-buttons button {
  padding: 4px 8px;
  border: none;
  border-radius: 4px;
  font-size: 0.8em;
  cursor: pointer;
  transition: background-color 0.2s;
}

.btn-info {
  background-color: #17a2b8;
  color: white;
}

.btn-info:hover {
  background-color: #138496;
}

.btn-success {
  background-color: #28a745;
  color: white;
}

.btn-success:hover {
  background-color: #218838;
}

.btn-danger {
  background-color: #dc3545;
  color: white;
}

.btn-danger:hover {
  background-color: #c82333;
}

.btn-secondary {
  background-color: #6c757d;
  color: white;
  padding: 8px 16px;
  border: none;
  border-radius: 4px;
  cursor: pointer;
  transition: background-color 0.2s;
}

.btn-secondary:hover {
  background-color: #5a6268;
}

.btn-secondary:disabled {
  background-color: #ccc;
  cursor: not-allowed;
}

/* 無資料 */
.no-data {
  text-align: center;
  padding: 40px;
  color: #666;
}

/* 分頁 */
.pagination {
  display: flex;
  justify-content: center;
  align-items: center;
  gap: 10px;
  padding: 20px;
  border-top: 1px solid #eee;
}

.page-numbers {
  display: flex;
  gap: 5px;
}

.page-btn {
  padding: 8px 12px;
  border: 1px solid #ddd;
  background: white;
  color: #333;
  border-radius: 4px;
  cursor: pointer;
  transition: all 0.2s;
}

.page-btn:hover {
  background-color: #f8f9fa;
}

.page-btn.active {
  background-color: #007bff;
  color: white;
  border-color: #007bff;
}

/* 彈窗 */
.modal-overlay {
  position: fixed;
  top: 0;
  left: 0;
  right: 0;
  bottom: 0;
  background-color: rgba(0, 0, 0, 0.5);
  display: flex;
  justify-content: center;
  align-items: center;
  z-index: 1000;
}

.modal-content {
  background: white;
  border-radius: 8px;
  width: 90%;
  max-width: 800px;
  max-height: 90vh;
  overflow-y: auto;
}

.modal-header {
  display: flex;
  justify-content: space-between;
  align-items: center;
  padding: 20px;
  border-bottom: 1px solid #eee;
}

.modal-header h3 {
  margin: 0;
  color: #333;
}

.close-btn {
  background: none;
  border: none;
  font-size: 24px;
  cursor: pointer;
  color: #666;
}

.close-btn:hover {
  color: #333;
}

.modal-body {
  padding: 20px;
}

.detail-section {
  margin-bottom: 30px;
}

.detail-section h4 {
  margin: 0 0 15px 0;
  color: #333;
  border-bottom: 2px solid #007bff;
  padding-bottom: 5px;
}

.detail-grid {
  display: grid;
  grid-template-columns: repeat(auto-fit, minmax(250px, 1fr));
  gap: 15px;
}

.detail-item {
  display: flex;
  flex-direction: column;
  gap: 5px;
}

.detail-item label {
  font-weight: 600;
  color: #333;
  font-size: 0.9em;
}

.detail-item span {
  color: #666;
}

.payments-list {
  display: flex;
  flex-direction: column;
  gap: 15px;
}

.payment-item {
  padding: 15px;
  border: 1px solid #eee;
  border-radius: 6px;
  background-color: #f8f9fa;
}

.payment-info {
  display: flex;
  justify-content: space-between;
  align-items: center;
  margin-bottom: 8px;
}

.payment-amount {
  font-weight: 600;
  font-size: 1.1em;
  color: #333;
}

.payment-status.paid {
  background-color: #d4edda;
  color: #155724;
  padding: 4px 8px;
  border-radius: 12px;
  font-size: 0.8em;
}

.payment-status.unpaid {
  background-color: #f8d7da;
  color: #721c24;
  padding: 4px 8px;
  border-radius: 12px;
  font-size: 0.8em;
}

.payment-details {
  display: flex;
  flex-direction: column;
  gap: 4px;
}

.payment-details small {
  color: #666;
  font-size: 0.85em;
}

.modal-footer {
  display: flex;
  justify-content: flex-end;
  gap: 10px;
  padding: 20px;
  border-top: 1px solid #eee;
}

/* 響應式設計 */
@media (max-width: 768px) {
  .admin-reservation-management {
    padding: 10px;
  }

  .stats-cards {
    grid-template-columns: repeat(auto-fit, minmax(150px, 1fr));
    gap: 15px;
  }

  .filter-row {
    flex-direction: column;
    align-items: stretch;
  }

  .filter-group {
    width: 100%;
  }

  .reservations-table {
    font-size: 0.9em;
  }

  .reservations-table th,
  .reservations-table td {
    padding: 8px;
  }

  .action-buttons {
    flex-direction: column;
  }

  .modal-content {
    width: 95%;
    margin: 20px;
  }

  .detail-grid {
    grid-template-columns: 1fr;
  }

  .pagination {
    flex-wrap: wrap;
  }
}
</style>