<template>
  <div class="restaurant-dashboard">
    <!-- 歡迎區域 -->
    <div class="welcome-section">
      <div class="welcome-content">
        <h1 class="welcome-title">
          歡迎回來，{{ restaurantInfo.name }}！
        </h1>
        <p class="welcome-subtitle">
          今天是 {{ currentDate }}，營業狀態：
          <el-tag :type="restaurantInfo.isOpen ? 'success' : 'danger'">
            {{ restaurantInfo.isOpen ? '營業中' : '休息中' }}
          </el-tag>
        </p>
      </div>
      <div class="welcome-actions">
        <el-button type="primary" @click="refreshDashboard" :loading="isRefreshing">
          <i class="fas fa-sync-alt me-2"></i>
          刷新數據
        </el-button>
        <el-button @click="toggleBusinessStatus">
          <i :class="restaurantInfo.isOpen ? 'fas fa-pause' : 'fas fa-play'" class="me-2"></i>
          {{ restaurantInfo.isOpen ? '暫停營業' : '開始營業' }}
        </el-button>
      </div>
    </div>

    <!-- 今日統計卡片 -->
    <div class="stats-grid">
      <div class="stat-card" v-for="stat in todayStats" :key="stat.key">
        <div class="stat-icon" :style="{ backgroundColor: stat.color }">
          <i :class="stat.icon"></i>
        </div>
        <div class="stat-content">
          <div class="stat-value">{{ formatNumber(stat.value) }}</div>
          <div class="stat-label">{{ stat.label }}</div>
          <div class="stat-change" :class="stat.changeType">
            <i :class="stat.changeType === 'increase' ? 'fas fa-arrow-up' : 'fas fa-arrow-down'"></i>
            {{ stat.change }}%
            <span class="change-period">較昨日</span>
          </div>
        </div>
      </div>
    </div>

    <!-- 主要內容區域 -->
    <div class="dashboard-content">
      <div class="content-left">
        <!-- 今日預約時間軸 -->
        <div class="dashboard-card">
          <div class="card-header">
            <h3 class="card-title">今日預約時間軸</h3>
            <div class="card-actions">
              <el-button link @click="goToReservations">
                查看全部
              </el-button>
            </div>
          </div>
          <div class="card-content">
            <div class="reservation-timeline">
              <div v-if="todayReservations.length === 0" class="no-reservations">
                <p>今日暫無預約。</p>
              </div>
              <div v-for="reservation in todayReservations" :key="reservation.id" class="timeline-item"
                :class="getReservationStatus(reservation)">
                <div class="timeline-time">{{ formatTime(reservation.time) }}</div>
                <div class="timeline-content">
                  <div class="reservation-info">
                    <span class="customer-name">{{ reservation.customerName }}</span>
                    <span class="party-size">{{ reservation.partySize }}人</span>
                  </div>
                  <div class="reservation-table">桌號：{{ reservation.tableNumber }}</div>
                  <div class="reservation-status">
                    <el-tag :type="getStatusTagType(reservation.status)" size="small">
                      {{ getStatusText(reservation.status) }}
                    </el-tag>
                  </div>
                </div>
                <div class="timeline-actions">
                  <el-button v-if="reservation.status === 'confirmed'" link size="small"
                    @click="checkInReservation(reservation)">
                    報到
                  </el-button>
                </div>
              </div>
            </div>
          </div>
        </div>

        <!-- 營收趨勢 -->
        <div class="dashboard-card">
          <div class="card-header">
            <h3 class="card-title">營收趨勢</h3>
            <div class="card-actions">
              <el-select v-model="revenuePeriod" size="small" style="width: 120px" @change="updateRevenueChart">
                <el-option label="最近7天" value="7d"></el-option>
                <el-option label="最近30天" value="30d"></el-option>
                <el-option label="最近90天" value="90d"></el-option>
              </el-select>
            </div>
          </div>
          <div class="card-content">
            <LineChart :data="revenueChartData" :options="chartOptions" height="300px" />
          </div>
        </div>
      </div>

      <div class="content-right">
        <!-- 快速操作 -->
        <div class="dashboard-card">
          <div class="card-header">
            <h3 class="card-title">快速操作</h3>
          </div>
          <div class="card-content">
            <div class="quick-actions">
              <div class="action-item" @click="goToReservations">
                <div class="action-icon reservations">
                  <i class="fas fa-calendar-check"></i>
                </div>
                <div class="action-content">
                  <div class="action-title">預約管理</div>
                  <div class="action-description">管理今日預約</div>
                </div>
                <div class="action-badge">
                  <el-badge :value="pendingReservations" />
                </div>
              </div>

              <div class="action-item" @click="goToMenu">
                <div class="action-icon menu">
                  <i class="fas fa-utensils"></i>
                </div>
                <div class="action-content">
                  <div class="action-title">菜單管理</div>
                  <div class="action-description">編輯菜單項目</div>
                </div>
              </div>

              <!-- <div class="action-item" @click="goToTables">
                <div class="action-icon tables">
                  <i class="fas fa-chair"></i>
                </div>
                <div class="action-content">
                  <div class="action-title">桌位管理</div>
                  <div class="action-description">管理桌位狀態</div>
                </div>
              </div> -->

              <div class="action-item" @click="goToReviews">
                <div class="action-icon reviews">
                  <i class="fas fa-star"></i>
                </div>
                <div class="action-content">
                  <div class="action-title">評價管理</div>
                  <div class="action-description">回覆客戶評價</div>
                </div>
                <div class="action-badge">
                  <el-badge :value="unreadReviews" />
                </div>
              </div>
            </div>
          </div>
        </div>

        <!-- 桌位狀態 -->
        <!--
        <div class="dashboard-card">
          <div class="card-header">
            <h3 class="card-title">桌位狀態</h3>
            <router-link to="/restaurant-admin/tables" class="view-all-link">
              查看詳情
            </router-link>
          </div>
          <div class="card-content">
            <div class="table-status-grid">
              <div 
                v-for="table in tableStatus" 
                :key="table.id"
                class="table-item"
                :class="table.status"
              >
                <div class="table-number">{{ table.number }}</div>
                <div class="table-capacity">{{ table.capacity }}人</div>
                <div class="table-status-text">{{ getTableStatusText(table.status) }}</div>
              </div>
            </div>
            
            <div class="status-legend">
              <div class="legend-item">
                <div class="legend-color available"></div>
                <span>空閒</span>
              </div>
              <div class="legend-item">
                <div class="legend-color occupied"></div>
                <span>使用中</span>
              </div>
              <div class="legend-item">
                <div class="legend-color reserved"></div>
                <span>已預約</span>
              </div>
              <div class="legend-item">
                <div class="legend-color maintenance"></div>
                <span>維護中</span>
              </div>
            </div>
          </div>
        </div>
        -->

        <!-- 最新評價 -->
        <div class="dashboard-card">
          <div class="card-header">
            <h3 class="card-title">最新評價</h3>
            <router-link to="/restaurant-admin/reviews" class="view-all-link">
              查看全部
            </router-link>
          </div>
          <div class="card-content">
            <div v-if="isLoadingReviews" class="loading-reviews">
              <i class="fas fa-spinner fa-spin"></i>
              <span>載入評論中...</span>
            </div>
            <div v-else-if="recentReviews.length === 0" class="no-reviews">
              <span>暫無評論</span>
            </div>
            <div v-else class="reviews-list">
              <div v-for="review in recentReviews" :key="review.commentId" class="review-item">
                <div class="review-header">
                  <div class="reviewer-info">
                    <span class="reviewer-name">{{ review.memberNickname || '匿名用戶' }}</span>
                  </div>
                  <div class="review-time">{{ formatTime(review.commentDate || review.createdAt) }}</div>
                </div>
                <div v-if="review.title" class="review-title" style="font-weight: bold; margin-bottom: 4px;">
                  {{ review.title }}
                </div>
                <!-- 星星區塊：每個細項一行 -->
                <div class="review-stars" style="margin-bottom: 8px;">
                  <div style="font-size: 13px; color: #888;">
                    環境：
                    <el-rate :model-value="review.environmentStar" disabled size="small"
                      style="vertical-align: middle;" />
                  </div>
                  <div style="font-size: 13px; color: #888;">
                    餐點：
                    <el-rate :model-value="review.foodStar" disabled size="small" style="vertical-align: middle;" />
                  </div>
                  <div style="font-size: 13px; color: #888;">
                    服務：
                    <el-rate :model-value="review.serviceStar" disabled size="small" style="vertical-align: middle;" />
                  </div>
                </div>
                <div class="review-content">{{ review.content }}</div>
                <div class="review-actions" v-if="!review.hasReply">
                  <el-button type="primary" link size="small" @click="replyToReview(review)">
                    回覆
                  </el-button>
                </div>
              </div>
            </div>
          </div>
        </div>
      </div>
    </div>

    <!-- 回覆評價對話框 -->
    <el-dialog v-model="showReplyDialog" title="回覆評價" width="500px">
      <div v-if="selectedReview" class="reply-dialog">
        <div class="original-review">
          <div class="review-info">
            <span class="customer-name">{{ selectedReview.customerName }}</span>
            <el-rate v-model="selectedReview.rating" disabled size="small" />
          </div>
          <p class="review-text">{{ selectedReview.comment }}</p>
        </div>

        <el-form :model="replyForm" label-width="80px">
          <el-form-item label="回覆內容">
            <el-input v-model="replyForm.content" type="textarea" rows="4" placeholder="輸入您的回覆..." />
          </el-form-item>
        </el-form>
      </div>

      <template #footer>
        <el-button @click="showReplyDialog = false">取消</el-button>
        <el-button type="primary" @click="submitReply">發送回覆</el-button>
      </template>
    </el-dialog>
  </div>
</template>

<script setup>
import { ref, reactive, computed, onMounted, watch } from 'vue';
import { useRouter } from 'vue-router';
import { useAuthStore } from '@/stores/auth';
import { LineChart } from '@/components/common';
import { ElButton, ElTag, ElSelect, ElOption, ElBadge, ElRate, ElDialog, ElForm, ElFormItem, ElInput, ElMessage } from 'element-plus';
import { useRestaurantStore } from '@/stores/restaurant';
import reservationApi from '@/api/reservation';
import { getRestaurantManagerComments } from '@/api/comment';
import { toggleRestaurantVisibility } from '@/api/restaurant';

const router = useRouter();
const authStore = useAuthStore();

// 響應式資料
const isRefreshing = ref(false);
const showReplyDialog = ref(false);
const selectedReview = ref(null);
const revenuePeriod = ref('7d');

const restaurantInfo = ref({});

const todayStats = ref([
  {
    key: 'todayReservations',
    label: '今日預約',
    value: 0,
    change: 12.5,
    changeType: 'increase',
    icon: 'fas fa-calendar-check',
    color: '#409EFF'
  },
  {
    key: 'todayRevenue',
    label: '今日營收',
    value: 28400,
    change: 8.3,
    changeType: 'increase',
    icon: 'fas fa-dollar-sign',
    color: '#67C23A'
  },
  {
    key: 'averageRating',
    label: '平均評分',
    value: 4.5,
    change: 2.1,
    changeType: 'increase',
    icon: 'fas fa-star',
    color: '#E6A23C'
  }
]);

const todayReservations = ref([]);

const recentReviews = ref([]);
const isLoadingReviews = ref(false);

const loadLatestReviews = async () => {
  try {
    isLoadingReviews.value = true;
    const response = await getRestaurantManagerComments();
    if (Array.isArray(response)) {
      recentReviews.value = response;
    } else if (response && response.data) {
      recentReviews.value = response.data;
    } else {
      recentReviews.value = [];
    }
    console.log('載入的評論數據:', recentReviews.value);
  } catch (error) {
    ElMessage.error('載入評論失敗');
    recentReviews.value = [];
  } finally {
    isLoadingReviews.value = false;
  }
};

const replyForm = reactive({
  content: ''
});

const pendingReservations = ref(8);
const unreadReviews = ref(3);

// 計算屬性
const currentDate = computed(() => {
  return new Date().toLocaleDateString('zh-TW', {
    year: 'numeric',
    month: 'long',
    day: 'numeric',
    weekday: 'long'
  });
});

const revenueChartData = computed(() => {
  const labels = [];
  const data = [];
  const days = revenuePeriod.value === '7d' ? 7 : revenuePeriod.value === '30d' ? 30 : 90;

  for (let i = days - 1; i >= 0; i--) {
    const date = new Date();
    date.setDate(date.getDate() - i);
    labels.push(date.toLocaleDateString('zh-TW', { month: 'short', day: 'numeric' }));
    data.push(Math.floor(Math.random() * 50000) + 20000);
  }

  return {
    labels,
    datasets: [{
      label: '營收',
      data,
      borderColor: '#67C23A',
      backgroundColor: 'rgba(103, 194, 58, 0.1)',
      tension: 0.4
    }]
  };
});

const chartOptions = {
  responsive: true,
  maintainAspectRatio: false,
  plugins: {
    legend: {
      display: false
    }
  },
  scales: {
    y: {
      beginAtZero: true,
      ticks: {
        callback: function (value) {
          return 'NT$ ' + value.toLocaleString();
        }
      }
    }
  }
};

// 方法
const formatNumber = (num) => {
  if (num >= 1000000) {
    return (num / 1000000).toFixed(1) + 'M';
  } else if (num >= 1000) {
    return (num / 1000).toFixed(1) + 'K';
  }
  return num.toString();
};

const formatTime = (time) => {
  if (!time) return '';
  let dateObj = time;
  if (typeof time === 'string') {
    dateObj = new Date(time);
    if (isNaN(dateObj.getTime())) return time;
  }
  const now = new Date();
  const diffInMinutes = Math.floor((now - dateObj) / (1000 * 60));
  if (diffInMinutes < 1) return '剛剛';
  if (diffInMinutes < 60) return `${diffInMinutes}分鐘前`;
  const diffInHours = Math.floor(diffInMinutes / 60);
  if (diffInHours < 24) return `${diffInHours}小時前`;
  return dateObj.toLocaleDateString('zh-TW');
};

const getReservationStatus = (reservation) => {
  return reservation.status;
};

const getStatusTagType = (status) => {
  const typeMap = {
    confirmed: 'warning',
    checked_in: 'success',
    completed: 'info',
    cancelled: 'danger',
    no_show: 'danger'
  };
  return typeMap[status] || 'info';
};

const getStatusText = (status) => {
  const textMap = {
    confirmed: '已確認',
    checked_in: '已報到',
    completed: '已完成',
    cancelled: '已取消',
    no_show: '未到場'
  };
  return textMap[status] || status;
};

const refreshDashboard = async () => {
  isRefreshing.value = true;
  try {
    await new Promise(resolve => setTimeout(resolve, 1000));
    ElMessage.success('數據已更新');
  } catch (error) {
    ElMessage.error('更新失敗');
  } finally {
    isRefreshing.value = false;
  }
};

const toggleBusinessStatus = async () => {
  const toggleVisibility = await toggleRestaurantVisibility(
    restaurantInfo.value.restaurantId,
    !restaurantInfo.value.isOpen
  );

  console.log('toggleVisibility:', toggleVisibility);

  if (toggleVisibility) {
    restaurantInfo.value.isOpen = !restaurantInfo.value.isOpen;
    ElMessage.success(`已${restaurantInfo.value.isOpen ? '開始' : '暫停'}營業`);
  }
};


const updateRevenueChart = () => {
  // 圖表數據會通過 computed 自動更新
};

const checkInReservation = (reservation) => {
  reservation.status = 'checked_in';
  ElMessage.success(`${reservation.customerName} 已報到`);
};

const replyToReview = (review) => {
  selectedReview.value = review;
  replyForm.content = '';
  showReplyDialog.value = true;
};

const submitReply = async () => {
  if (!replyForm.content.trim()) {
    ElMessage.warning('請輸入回覆內容');
    return;
  }

  try {
    // 模擬 API 調用
    selectedReview.value.hasReply = true;
    showReplyDialog.value = false;
    ElMessage.success('回覆已發送');
  } catch (error) {
    ElMessage.error('發送失敗');
  }
};

// 導航方法
const goToReservations = () => {
  router.push('/restaurant-admin/reservations');
};

const goToMenu = () => {
  router.push('/restaurant-admin/menu');
};

const goToTables = () => {
  router.push('/restaurant-admin/tables');
};

const goToReviews = () => {
  router.push('/restaurant-admin/reviews');
};

const restaurantStore = useRestaurantStore();

// 數據加載
const loadDashboardData = async () => {
  console.log('Dashboard: Starting to load dashboard data...');
  try {
    await restaurantStore.fetchMyRestaurant();
    const restaurant = restaurantStore.myRestaurant;

    if (restaurant && restaurant.restaurantId) {
      // 寫入餐廳基本資料
      restaurantInfo.value = {
        restaurantId: restaurant.restaurantId,
        name: restaurant.name,
        isOpen: restaurant.isActive === '啟用',
        rating: restaurant.sumOfRatings,
        totalReviews: restaurant.totalReviews,
      };
      // 寫入餐廳評分資料
      todayStats.value[2].value = restaurant.sumOfRatings;

      console.log('Dashboard: Restaurant info updated.', restaurantInfo.value);
    } else {
      ElMessage.warning('您的帳號目前未被指派管理任何餐廳。');
      console.warn('Dashboard: No restaurant assigned to this user.', 'Received data:', restaurant);
    }

    const today = new Date().toISOString().split('T')[0];
    const reservationsResponse = await reservationApi.restaurant.getReservations({ startDate: today, endDate: today });

    // 處理預約列表
    if (reservationsResponse.data && reservationsResponse.data.reservations) {
      todayReservations.value = reservationsResponse.data.reservations.map(r => ({
        id: r.reservationId,
        time: r.reservationTime,
        customerName: r.member?.nickname || '未知客戶',
        partySize: r.reserveNumber,
        status: getInternalStatusCode(r.reserveStatus)
        // 如果有 tableNumber，也可加上
      }));
      todayStats.value[1].value = reservationsResponse.data.reservations.length;
    }

  } catch (error) {
    console.error('Failed to fetch dashboard data:', error);
    if (error.response?.status === 403) {
      ElMessage.error('權限不足，無法載入餐廳資料。');
    } else if (error.response?.status === 404) {
      ElMessage.error('找不到對應的餐廳資料，請聯繫系統管理員。');
    }
    else {
      ElMessage.error('無法載入儀表板資料，請參考主控台錯誤訊息。');
    }
  }
};

const getInternalStatusCode = (statusText) => {
  switch (statusText) {
    case '已確認': return 'confirmed';
    case '已完成': return 'completed';
    case '已取消': return 'cancelled';
    case '未到場': return 'no_show';
    default: return 'unknown';
  }
};

// 生命週期
onMounted(() => {
  console.log('Dashboard: Component mounted. Setting up user watcher.');

  let unwatch = null; // 先宣告變數
  unwatch = watch(
    () => authStore.isRestaurantAdmin, // 直接監聽是否為餐廳管理員
    (isRestaurantAdmin) => {
      console.log(`Dashboard watcher triggered. Is restaurant admin: ${isRestaurantAdmin}`);
      if (isRestaurantAdmin) {
        loadDashboardData();
        loadLatestReviews(); // 新增載入評論的呼叫
        if (unwatch) { // 成功加載後停止監聽
          unwatch();
        }
      }
    },
    { immediate: true } // 立即執行一次，以處理頁面刷新時用戶已登入的情況
  );
});
</script>

<style scoped>
.restaurant-dashboard {
  padding: 24px;
  background-color: #f5f7fa;
  min-height: 100vh;
}

.welcome-section {
  display: flex;
  justify-content: space-between;
  align-items: center;
  background: linear-gradient(135deg, #67C23A 0%, #85CE61 100%);
  color: white;
  padding: 32px;
  border-radius: 12px;
  margin-bottom: 24px;
}

.welcome-title {
  font-size: 28px;
  font-weight: 600;
  margin-bottom: 8px;
}

.welcome-subtitle {
  font-size: 16px;
  opacity: 0.9;
  margin: 0;
  display: flex;
  align-items: center;
  gap: 8px;
}

.welcome-actions {
  display: flex;
  gap: 12px;
}

.stats-grid {
  display: grid;
  grid-template-columns: repeat(auto-fit, minmax(280px, 1fr));
  gap: 20px;
  margin-bottom: 24px;
}

.stat-card {
  background: white;
  padding: 24px;
  border-radius: 12px;
  box-shadow: 0 2px 8px rgba(0, 0, 0, 0.1);
  display: flex;
  align-items: center;
  gap: 16px;
}

.stat-icon {
  width: 60px;
  height: 60px;
  border-radius: 12px;
  display: flex;
  align-items: center;
  justify-content: center;
  color: white;
  font-size: 24px;
}

.stat-content {
  flex: 1;
}

.stat-value {
  font-size: 32px;
  font-weight: 700;
  color: #333;
  margin-bottom: 4px;
}

.stat-label {
  font-size: 14px;
  color: #666;
  margin-bottom: 8px;
}

.stat-change {
  font-size: 12px;
  display: flex;
  align-items: center;
  gap: 4px;
}

.stat-change.increase {
  color: #67C23A;
}

.stat-change.decrease {
  color: #F56C6C;
}

.change-period {
  color: #999;
  margin-left: 4px;
}

.dashboard-content {
  display: grid;
  grid-template-columns: 2fr 1fr;
  gap: 24px;
}

.dashboard-card {
  background: white;
  border-radius: 12px;
  box-shadow: 0 2px 8px rgba(0, 0, 0, 0.1);
  margin-bottom: 24px;
}

.card-header {
  display: flex;
  justify-content: space-between;
  align-items: center;
  padding: 20px 24px;
  border-bottom: 1px solid #f0f0f0;
}

.card-title {
  font-size: 18px;
  font-weight: 600;
  color: #333;
  margin: 0;
}

.view-all-link {
  color: #409EFF;
  text-decoration: none;
  font-size: 14px;
}

.view-all-link:hover {
  text-decoration: underline;
}

.card-content {
  padding: 24px;
}

.reservation-timeline {
  display: flex;
  flex-direction: column;
  gap: 16px;
}

.timeline-item {
  display: flex;
  align-items: center;
  gap: 16px;
  padding: 16px;
  border-radius: 8px;
  background: #f8f9fa;
  transition: all 0.2s ease;
}

.timeline-item:hover {
  background: #e9ecef;
}

.timeline-item.confirmed {
  border-left: 4px solid #E6A23C;
}

.timeline-item.checked_in {
  border-left: 4px solid #67C23A;
}

.timeline-time {
  font-weight: 600;
  color: #333;
  min-width: 60px;
}

.timeline-content {
  flex: 1;
}

.reservation-info {
  display: flex;
  align-items: center;
  gap: 12px;
  margin-bottom: 4px;
}

.customer-name {
  font-weight: 600;
  color: #333;
}

.party-size {
  color: #666;
  font-size: 14px;
}

.reservation-table {
  font-size: 14px;
  color: #666;
  margin-bottom: 4px;
}

.quick-actions {
  display: flex;
  flex-direction: column;
  gap: 12px;
}

.action-item {
  display: flex;
  align-items: center;
  gap: 12px;
  padding: 16px;
  border-radius: 8px;
  background: #f8f9fa;
  cursor: pointer;
  transition: all 0.2s ease;
}

.action-item:hover {
  background: #e9ecef;
  transform: translateY(-1px);
}

.action-icon {
  width: 40px;
  height: 40px;
  border-radius: 8px;
  display: flex;
  align-items: center;
  justify-content: center;
  color: white;
}

.action-icon.reservations {
  background: #409EFF;
}

.action-icon.menu {
  background: #67C23A;
}

.action-icon.tables {
  background: #E6A23C;
}

.action-icon.reviews {
  background: #F56C6C;
}

.action-content {
  flex: 1;
}

.action-title {
  font-weight: 600;
  color: #333;
  margin-bottom: 2px;
}

.action-description {
  font-size: 12px;
  color: #666;
}

.table-status-grid {
  display: grid;
  grid-template-columns: repeat(auto-fill, minmax(80px, 1fr));
  gap: 12px;
  margin-bottom: 16px;
}

.table-item {
  padding: 12px;
  border-radius: 8px;
  text-align: center;
  border: 2px solid transparent;
  transition: all 0.2s ease;
}

.table-item.available {
  background: #f0f9ff;
  border-color: #67C23A;
}

.table-item.occupied {
  background: #fef0f0;
  border-color: #F56C6C;
}

.table-item.reserved {
  background: #fff7e6;
  border-color: #E6A23C;
}

.table-item.maintenance {
  background: #f5f5f5;
  border-color: #909399;
}

.table-number {
  font-weight: 600;
  color: #333;
  margin-bottom: 4px;
}

.table-capacity {
  font-size: 12px;
  color: #666;
  margin-bottom: 4px;
}

.table-status-text {
  font-size: 10px;
  color: #666;
}

.status-legend {
  display: flex;
  gap: 16px;
  flex-wrap: wrap;
}

.legend-item {
  display: flex;
  align-items: center;
  gap: 6px;
  font-size: 12px;
  color: #666;
}

.legend-color {
  width: 12px;
  height: 12px;
  border-radius: 2px;
}

.legend-color.available {
  background: #67C23A;
}

.legend-color.occupied {
  background: #F56C6C;
}

.legend-color.reserved {
  background: #E6A23C;
}

.legend-color.maintenance {
  background: #909399;
}

.reviews-list {
  display: flex;
  flex-direction: column;
  gap: 16px;
}

.review-item {
  padding: 16px;
  border-radius: 8px;
  background: #f8f9fa;
}

.review-header {
  display: flex;
  justify-content: space-between;
  align-items: center;
  margin-bottom: 8px;
}

.reviewer-info {
  display: flex;
  align-items: center;
  gap: 8px;
}

.reviewer-name {
  font-weight: 600;
  color: #333;
}

.review-time {
  font-size: 12px;
  color: #999;
}

.review-content {
  color: #666;
  margin-bottom: 8px;
  line-height: 1.5;
}

.reply-dialog {
  padding: 16px 0;
}

.original-review {
  background: #f8f9fa;
  padding: 16px;
  border-radius: 8px;
  margin-bottom: 16px;
}

.review-info {
  display: flex;
  align-items: center;
  gap: 8px;
  margin-bottom: 8px;
}

.review-text {
  color: #666;
  margin: 0;
  line-height: 1.5;
}

.loading-reviews {
  display: flex;
  align-items: center;
  justify-content: center;
  padding: 20px;
  color: #67C23A;
}

.loading-reviews i {
  margin-right: 8px;
}

.no-reviews {
  display: flex;
  align-items: center;
  justify-content: center;
  padding: 20px;
  color: #909399;
  font-style: italic;
}

@media (max-width: 1200px) {
  .dashboard-content {
    grid-template-columns: 1fr;
  }
}

@media (max-width: 768px) {
  .restaurant-dashboard {
    padding: 16px;
  }

  .welcome-section {
    flex-direction: column;
    text-align: center;
    gap: 16px;
  }

  .stats-grid {
    grid-template-columns: 1fr;
  }

  .stat-card {
    padding: 16px;
  }

  .card-content {
    padding: 16px;
  }

  .table-status-grid {
    grid-template-columns: repeat(3, 1fr);
  }

  .status-legend {
    justify-content: center;
  }
}
</style>