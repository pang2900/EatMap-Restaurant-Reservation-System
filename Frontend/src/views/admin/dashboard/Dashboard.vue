<template>
  <div :class="dashboardClasses">
    <!-- 歡迎區域 -->
    <DashboardCard 
      :title="`歡迎回來，${authStore.user?.nickname || '管理員'}！`"
      :subtitle="`今天是 ${currentDate}，${systemStatus.text}`"
      :loading="dashboardLoading"
      theme="admin"
      custom-class="welcome-card"
      style="margin-bottom: 28px;"
    >
      <template #actions>
        <div class="welcome-actions">
          <el-button 
            type="primary" 
            @click="refreshDashboard" 
            :loading="refreshing"
            :disabled="dashboardLoading"
          >
            <i class="fas fa-sync-alt me-2"></i>
            刷新數據
          </el-button>
          
          <el-button 
            v-if="hasError" 
            type="warning" 
            @click="handleGlobalRetry"
            :loading="refreshing"
          >
            <i class="fas fa-exclamation-triangle me-2"></i>
            重試載入
          </el-button>
        </div>
      </template>
    </DashboardCard>

    <!-- 統計卡片 -->
    <DashboardGrid :columns="3" gap="24px" responsive theme="admin" style="margin-bottom: 28px;">
      <template v-if="!sectionErrors.stats">
        <StatCard
          v-for="stat in stats"
          :key="stat.key"
          :title="stat.label"
          :value="stat.value || 0"
          :icon="stat.icon"
          :color="getStatColor(stat.color)"
          :change="stat.change ? {
            value: stat.change,
            type: stat.changeType,
            period: '較上月'
          } : null"
          :loading="getLoadingState('stats')"
          theme="admin"
          hoverable
          @click="handleStatClick(stat)"
        />
      </template>
      <DashboardCard v-else class="error-card stats-error" theme="admin">
        <div class="error-content">
          <i class="fas fa-exclamation-triangle error-icon"></i>
          <h4>統計資料載入失敗</h4>
          <p>{{ sectionErrors.stats.message }}</p>
          <div class="error-actions">
            <el-button type="primary" size="small" :loading="getLoadingState('stats')" @click="retrySection('stats')">
              <i class="fas fa-redo-alt"></i>
              重試
            </el-button>
            <el-button link size="small" @click="clearSectionError('stats')">
              忽略
            </el-button>
          </div>
        </div>
      </DashboardCard>
    </DashboardGrid>

    <!-- 主要內容區域 -->
    <DashboardGrid 
      :columns="12" 
      gap="28px" 
      responsive 
      custom-class="main-content-grid"
      :tablet-columns="8"
      :mobile-columns="1"
    >
      <!-- 用戶增長趨勢 - 佔據 8 欄 -->
      <div class="grid-item span-8">
        <DashboardCard 
          title="用戶增長趨勢" 
          :loading="getLoadingState('userGrowth')"
          custom-class="chart-card"
          padding="lg"
        >
          <template #actions>
            <el-select v-model="chartPeriod" size="small" style="width: 120px" @change="updateChartData" v-if="!sectionErrors.userGrowth">
              <el-option label="最近7天" value="7d"></el-option>
              <el-option label="最近30天" value="30d"></el-option>
              <el-option label="最近90天" value="90d"></el-option>
            </el-select>
          </template>
          
          <div v-if="getLoadingState('userGrowth')" class="chart-skeleton"></div>
          <div v-else-if="sectionErrors.userGrowth" class="error-content">
            <i class="fas fa-exclamation-triangle error-icon"></i>
            <h4>用戶增長資料載入失敗</h4>
            <p>{{ sectionErrors.userGrowth.message }}</p>
            <div class="error-actions">
              <el-button type="primary" size="small" :loading="getLoadingState('userGrowth')" @click="retrySection('userGrowth')">
                <i class="fas fa-redo-alt"></i>
                重試
              </el-button>
              <el-button link size="small" @click="clearSectionError('userGrowth')">
                忽略
              </el-button>
            </div>
          </div>
          <div v-else class="chart-container">
            <LineChart 
              v-if="userGrowthData.labels?.length > 0" 
              :data="userGrowthData" 
              :options="chartOptions" 
              height="320px" 
            />
            <EmptyState
              v-else
              icon="fas fa-chart-line"
              title="暫無數據"
              description="用戶增長數據將顯示在這裡"
              action-text="重新載入"
              action-icon="fas fa-refresh"
              type="no-data"
              @action="retryLoadData(loadUserGrowthData, 'userGrowth')"
            />
          </div>
        </DashboardCard>
      </div>

      <!-- 待處理事項 - 佔據 4 欄 -->
      <div class="grid-item span-4">
        <DashboardCard 
          title="待處理事項" 
          :loading="getLoadingState('pendingTasks')"
          custom-class="tasks-card"
          padding="lg"
        >
          <template #actions>
            <el-badge :value="pendingTasks.length" class="pending-badge" v-if="!sectionErrors.pendingTasks">
              <i class="fas fa-tasks"></i>
            </el-badge>
          </template>

          <div v-if="getLoadingState('pendingTasks')" class="tasks-skeleton">
            <div v-for="n in 3" :key="n" class="task-skeleton-item"></div>
          </div>
          <div v-else-if="sectionErrors.pendingTasks" class="error-content">
            <i class="fas fa-exclamation-triangle error-icon"></i>
            <h4>待處理事項載入失敗</h4>
            <p>{{ sectionErrors.pendingTasks.message }}</p>
            <div class="error-actions">
              <el-button type="primary" size="small" :loading="getLoadingState('pendingTasks')" @click="retrySection('pendingTasks')">
                <i class="fas fa-redo-alt"></i>
                重試
              </el-button>
              <el-button link size="small" @click="clearSectionError('pendingTasks')">
                忽略
              </el-button>
            </div>
          </div>
          <div v-else-if="pendingTasks.length > 0" class="pending-list">
            <div v-for="task in pendingTasks" :key="task.id" class="pending-item" @click="handleTaskClick(task)">
              <div class="task-icon" :class="task.priority">
                <i :class="task.icon"></i>
              </div>
              <div class="task-content">
                <div class="task-title">{{ task.title }}</div>
                <div class="task-description">{{ task.description }}</div>
                <div class="task-time">{{ formatTime(task.createdAt) }}</div>
              </div>
              <div class="task-action">
                <i class="fas fa-chevron-right"></i>
              </div>
            </div>
          </div>
          <EmptyState
            v-else
            icon="fas fa-check-circle"
            title="太棒了！"
            description="沒有待處理事項"
            type="no-data"
            size="small"
          />
        </DashboardCard>
      </div>

      <!-- 預約統計 - 佔據 6 欄 -->
      <div class="grid-item span-6">
        <DashboardCard 
          title="預約狀態分布" 
          :loading="getLoadingState('reservations')"
          custom-class="chart-card"
          padding="lg"
        >
          <div v-if="getLoadingState('reservations')" class="chart-skeleton"></div>
          <div v-else-if="sectionErrors.reservations" class="error-content">
            <i class="fas fa-exclamation-triangle error-icon"></i>
            <h4>預約狀態資料載入失敗</h4>
            <p>{{ sectionErrors.reservations.message }}</p>
            <div class="error-actions">
              <el-button type="primary" size="small" :loading="getLoadingState('reservations')" @click="retrySection('reservations')">
                <i class="fas fa-redo-alt"></i>
                重試
              </el-button>
              <el-button link size="small" @click="clearSectionError('reservations')">
                忽略
              </el-button>
            </div>
          </div>
          <div v-else class="chart-container">
            <PieChart 
              v-if="reservationData.labels?.length > 0" 
              :data="reservationData" 
              height="280px" 
            />
            <EmptyState
              v-else
              icon="fas fa-chart-pie"
              title="暫無預約數據"
              description="預約統計數據將顯示在這裡"
              action-text="重新載入"
              action-icon="fas fa-refresh"
              type="no-data"
              @action="retryLoadData(loadReservationDistribution, 'reservations')"
            />
          </div>
        </DashboardCard>
      </div>

      <!-- 系統狀態 - 佔據 3 欄 -->
      <div class="grid-item span-3">
        <DashboardCard 
          title="系統狀態" 
          :loading="getLoadingState('systemStatus')"
          custom-class="system-card"
          padding="lg"
        >
          <template #actions>
            <div class="status-indicator" :class="systemStatus.status" v-if="!sectionErrors.systemStatus">
              <i class="fas fa-circle"></i>
              {{ systemStatus.text }}
            </div>
          </template>

          <div v-if="getLoadingState('systemStatus')" class="system-skeleton">
            <div v-for="n in 3" :key="n" class="metric-skeleton-item"></div>
          </div>
          <div v-else-if="sectionErrors.systemStatus" class="error-content">
            <i class="fas fa-exclamation-triangle error-icon"></i>
            <h4>系統狀態載入失敗</h4>
            <p>{{ sectionErrors.systemStatus.message }}</p>
            <div class="error-actions">
              <el-button type="primary" size="small" :loading="getLoadingState('systemStatus')" @click="retrySection('systemStatus')">
                <i class="fas fa-redo-alt"></i>
                重試
              </el-button>
              <el-button link size="small" @click="clearSectionError('systemStatus')">
                忽略
              </el-button>
            </div>
          </div>
          <div v-else class="system-metrics">
            <div class="metric-item">
              <div class="metric-label">CPU 使用率</div>
              <div class="metric-value">
                <el-progress 
                  :percentage="systemMetrics.cpu" 
                  :color="getProgressColor(systemMetrics.cpu)"
                  :show-text="false" 
                  :stroke-width="8"
                />
                <span class="metric-text">{{ systemMetrics.cpu }}%</span>
              </div>
            </div>

            <div class="metric-item">
              <div class="metric-label">記憶體使用率</div>
              <div class="metric-value">
                <el-progress 
                  :percentage="systemMetrics.memory" 
                  :color="getProgressColor(systemMetrics.memory)"
                  :show-text="false" 
                  :stroke-width="8"
                />
                <span class="metric-text">{{ systemMetrics.memory }}%</span>
              </div>
            </div>

            <div class="metric-item">
              <div class="metric-label">磁碟使用率</div>
              <div class="metric-value">
                <el-progress 
                  :percentage="systemMetrics.disk" 
                  :color="getProgressColor(systemMetrics.disk)"
                  :show-text="false" 
                  :stroke-width="8"
                />
                <span class="metric-text">{{ systemMetrics.disk }}%</span>
              </div>
            </div>
          </div>
        </DashboardCard>
      </div>

      <!-- 快速操作 - 佔據 3 欄 -->
      <div class="grid-item span-3">
        <DashboardCard
          title="快速操作"
          :loading="getLoadingState('quickActions')"
          custom-class="quick-actions-card"
        >
          <div v-if="getLoadingState('quickActions')" class="quick-actions-skeleton">
            <div v-for="n in 4" :key="n" class="action-skeleton-item"></div>
          </div>
          <div v-else-if="sectionErrors.quickActions" class="error-content">
            <i class="fas fa-exclamation-triangle error-icon"></i>
            <h4>快速操作載入失敗</h4>
            <p>{{ sectionErrors.quickActions.message }}</p>
            <div class="error-actions">
              <el-button type="primary" size="small" :loading="getLoadingState('quickActions')" @click="retrySection('quickActions')">
                <i class="fas fa-redo-alt"></i>
                重試
              </el-button>
              <el-button link size="small" @click="clearSectionError('quickActions')">
                忽略
              </el-button>
            </div>
          </div>
          <QuickActions
            v-else
            :actions="quickActionsData"
            layout="grid"
            :columns="1"
            custom-class="admin-quick-actions"
            @action-click="handleQuickActionClick"
          />
        </DashboardCard>
      </div>
    </DashboardGrid>

    <!-- 最近活動 -->
    <DashboardCard 
      title="最近活動" 
      :loading="getLoadingState('recentActivities')"
      custom-class="activities-card full-width"
      style="margin-top: 28px;"
    >
      <template #actions>
        <router-link to="/admin/logs" class="view-all-link" v-if="!sectionErrors.recentActivities">
          查看全部
          <i class="fas fa-arrow-right ms-1"></i>
        </router-link>
      </template>

      <div v-if="getLoadingState('recentActivities')" class="activities-skeleton">
        <div v-for="n in 5" :key="n" class="activity-skeleton-item"></div>
      </div>
      <div v-else-if="sectionErrors.recentActivities" class="error-content">
        <i class="fas fa-exclamation-triangle error-icon"></i>
        <h4>最近活動載入失敗</h4>
        <p>{{ sectionErrors.recentActivities.message }}</p>
        <div class="error-actions">
          <el-button type="primary" size="small" :loading="getLoadingState('recentActivities')" @click="retrySection('recentActivities')">
            <i class="fas fa-redo-alt"></i>
            重試
          </el-button>
          <el-button link size="small" @click="clearSectionError('recentActivities')">
            忽略
          </el-button>
        </div>
      </div>
      <div v-else-if="recentActivities.length > 0" class="activity-timeline">
        <div v-for="activity in recentActivities" :key="activity.id" class="activity-item">
          <div class="activity-time">{{ formatTime(activity.timestamp) }}</div>
          <div class="activity-icon" :class="activity.type">
            <i :class="activity.icon"></i>
          </div>
          <div class="activity-content">
            <div class="activity-title">{{ activity.title }}</div>
            <div class="activity-description">{{ activity.description }}</div>
          </div>
        </div>
      </div>
      <EmptyState
        v-else
        icon="fas fa-history"
        title="暫無活動記錄"
        description="系統活動記錄將顯示在這裡"
        type="no-data"
        size="small"
      />
    </DashboardCard>
  </div>
</template>

<script setup>
import { ref, computed, onMounted, onUnmounted } from 'vue';
import { useRouter } from 'vue-router';
import { useAuthStore } from '@/stores/auth';
import { LineChart, PieChart } from '@/components/common';
import DashboardCard from '@/components/common/dashboard/DashboardCard.vue';
import StatCard from '@/components/common/dashboard/StatCard.vue';
import QuickActions from '@/components/common/dashboard/QuickActions.vue';
import EmptyState from '@/components/common/dashboard/EmptyState.vue';
import DashboardGrid from '@/components/common/dashboard/DashboardGrid.vue';
import { useDashboard } from '@/composables/useDashboard';
import { ElButton, ElSelect, ElOption, ElBadge, ElProgress, ElMessage } from 'element-plus';
import api from '@/api/api';

const router = useRouter();
const authStore = useAuthStore();

// 使用 Dashboard Composable
const {
  setLoadingState,
  getLoadingState,
  handleError,
  hasError,
  retry,
  clearError,
  formatNumber: formatDashboardNumber,
  formatDate,
  formatRelativeTime,
  dashboardClasses,
  currentTheme,
  setTheme
} = useDashboard({
  autoDetectScreen: true,
  showErrorMessage: true,
  retryAttempts: 3,
  defaultTheme: 'admin',
  enableThemeTransition: true
});

// 響應式資料
const chartPeriod = ref('30d');
const refreshTimer = ref(null);
const dashboardLoading = ref(false);
const refreshing = ref(false);

// 錯誤狀態管理
const sectionErrors = ref({
  stats: null,
  userGrowth: null,
  reservations: null,
  recentActivities: null,
  pendingTasks: null,
  systemStatus: null,
  quickActions: null
});

// 計算屬性
const currentDate = computed(() => {
  return new Date().toLocaleDateString('zh-TW', {
    year: 'numeric',
    month: 'long',
    day: 'numeric',
    weekday: 'long'
  });
});

// 統計數據
const stats = ref([
  {
    key: 'users',
    label: '總用戶數',
    value: 0,
    change: 0,
    changeType: 'increase',
    icon: 'fas fa-users',
    color: '#3498db'
  },
  {
    key: 'restaurants',
    label: '合作餐廳',
    value: 0,
    change: 0,
    changeType: 'increase',
    icon: 'fas fa-store',
    color: '#2ecc71'
  },
  {
    key: 'reservations',
    label: '本月預約',
    value: 0,
    change: 0,
    changeType: 'increase',
    icon: 'fas fa-calendar-check',
    color: '#f39c12'
  }
]);

// 用戶增長數據
const userGrowthData = ref({
  labels: [],
  datasets: [{
    label: '新用戶',
    data: [],
    borderColor: '#3498db',
    backgroundColor: 'rgba(52, 152, 219, 0.1)',
    tension: 0.4
  }]
});

// 預約數據
const reservationData = ref({
  labels: [],
  datasets: [{
    data: [],
    backgroundColor: ['#2ecc71', '#f39c12', '#e74c3c', '#95a5a6']
  }]
});

// 圖表選項
const chartOptions = ref({
  responsive: true,
  maintainAspectRatio: false,
  plugins: {
    legend: {
      display: false
    }
  },
  scales: {
    y: {
      beginAtZero: true
    }
  }
});

// 待處理事項
const pendingTasks = ref([]);

// 系統狀態
const systemStatus = ref({
  status: 'healthy',
  text: '運行正常'
});

// 系統指標
const systemMetrics = ref({
  cpu: 0,
  memory: 0,
  disk: 0
});

// 快速操作
const quickActions = ref([
  {
    key: 'create-user',
    text: '新增用戶',
    icon: 'fas fa-user-plus',
    color: '#3498db'
  },
  {
    key: 'approve-restaurant',
    text: '審核餐廳',
    icon: 'fas fa-check',
    color: '#2ecc71'
  },
  {
    key: 'send-notification',
    text: '發送通知',
    icon: 'fas fa-bell',
    color: '#f39c12'
  },
  {
    key: 'view-reports',
    text: '查看報表',
    icon: 'fas fa-chart-bar',
    color: '#9b59b6'
  }
]);

// 最近活動
const recentActivities = ref([]);

// 方法
const formatNumber = (num) => {
  if (typeof num !== 'number') return '0';
  if (num >= 1000000) return (num / 1000000).toFixed(1) + 'M';
  if (num >= 1000) return (num / 1000).toFixed(1) + 'K';
  return num.toString();
};

const getStatColor = (color) => {
  const colorMap = {
    '#3498db': 'primary',
    '#2ecc71': 'success',
    '#f39c12': 'warning',
    '#e74c3c': 'danger'
  };
  return colorMap[color] || 'primary';
};

const handleStatClick = (stat) => {
  switch (stat.key) {
    case 'users':
      router.push({ name: 'AdminUserManagement' });
      break;
    case 'restaurants':
      router.push({ name: 'AdminRestaurantManagement' });
      break;
    case 'reservations':
      router.push({ name: 'AdminReservationManagement' });
      break;
    default:
      console.log('統計卡片點擊:', stat.key);
  }
};

const quickActionsData = computed(() => {
  return quickActions.value.map(action => ({
    key: action.key,
    text: action.text,
    icon: action.icon,
    color: action.color,
    onClick: () => handleQuickAction(action.key)
  }));
});

const handleQuickActionClick = (action) => {
  handleQuickAction(action.key);
};

const handleGlobalRetry = async () => {
  clearError();
  await refreshDashboard();
};

const formatTime = (dateString) => {
  try {
    const date = new Date(dateString);
    if (isNaN(date.getTime())) return '時間未知';
    const now = new Date();
    const diffInMinutes = Math.floor((now - date) / (1000 * 60));

    if (diffInMinutes < 1) return '剛剛';
    if (diffInMinutes < 60) return `${diffInMinutes}分鐘前`;
    const diffInHours = Math.floor(diffInMinutes / 60);
    if (diffInHours < 24) return `${diffInHours}小時前`;
    const diffInDays = Math.floor(diffInHours / 24);
    if (diffInDays < 30) return `${diffInDays}天前`;
    const diffInMonths = Math.floor(diffInDays / 30);
    if (diffInMonths < 12) return `${diffInMonths}個月前`;
    const diffInYears = Math.floor(diffInMonths / 12);
    return `${diffInYears}年前`;
  } catch (error) {
    console.error('時間格式化錯誤:', error, dateString);
    return '時間未知';
  }
};

const getProgressColor = (percentage) => {
  if (percentage < 50) return '#2ecc71';
  if (percentage < 80) return '#f39c12';
  return '#e74c3c';
};

const refreshDashboard = async () => {
  try {
    refreshing.value = true;
    await fetchDashboardData();
    ElMessage.success('數據已刷新');
  } catch (error) {
    handleError(error, 'refreshDashboard');
    ElMessage.error('刷新失敗');
  } finally {
    refreshing.value = false;
  }
};

const handleTaskClick = (task) => {
  switch (task.action) {
    case 'restaurant-approval':
      router.push({ name: 'AdminRestaurantApproval' });
      break;
    case 'user-complaints':
      router.push({ name: 'AdminCommentManagement' });
      break;
    case 'system-update':
      router.push({ name: 'SystemSettings' });
      break;
    default:
      console.log('任務點擊:', task.action);
  }
};

const handleQuickAction = (actionKey) => {
  switch (actionKey) {
    case 'create-user':
      router.push({ name: 'AdminUserManagement', query: { action: 'create' } });
      break;
    case 'approve-restaurant':
      router.push({ name: 'AdminRestaurantApproval' });
      break;
    case 'send-notification':
      router.push({ name: 'AdminNotificationManagement', query: { action: 'create' } });
      break;
    case 'view-reports':
      router.push({ name: 'AdminUserReports' });
      break;
    default:
      console.log('快速操作點擊:', actionKey);
  }
};

const fetchDashboardData = async () => {
  try {
    dashboardLoading.value = true;
    console.log('=== 開始載入儀表板資料 ===');

    await Promise.all([
      loadDashboardStats(),
      loadUserGrowthData(),
      loadReservationDistribution(),
      loadRecentActivities(),
      loadPendingTasks(),
      loadSystemStatus(),
      loadQuickActions()
    ]);

    console.log('=== 儀表板資料載入完成 ===');
  } catch (error) {
    handleError(error, 'fetchDashboardData');
    ElMessage.error('載入儀表板資料失敗');
  } finally {
    dashboardLoading.value = false;
  }
};

const startAutoRefresh = () => {
  refreshTimer.value = setInterval(() => {
    fetchDashboardData();
  }, 5 * 60 * 1000); // 每5分鐘刷新一次
};

const stopAutoRefresh = () => {
  if (refreshTimer.value) {
    clearInterval(refreshTimer.value);
    refreshTimer.value = null;
  }
};

const retrySection = async (section) => {
  const loaders = {
    stats: loadDashboardStats,
    userGrowth: loadUserGrowthData,
    reservations: loadReservationDistribution,
    recentActivities: loadRecentActivities,
    pendingTasks: loadPendingTasks,
    systemStatus: loadSystemStatus,
    quickActions: loadQuickActions
  }

  const loader = loaders[section]
  if (loader) {
    sectionErrors.value[section] = null;
    await retry(loader, {
      maxAttempts: 3,
      delay: 1000,
      exponentialBackoff: true
    })
  }
}

const clearSectionError = (section) => {
  if (sectionErrors.value[section]) {
    sectionErrors.value[section] = null
  }
}

const updateChartData = async () => {
  setLoadingState('userGrowth', true);
  try {
    await loadUserGrowthData();
  } catch (error) {
    handleError(error, 'updateChartData');
  } finally {
    setLoadingState('userGrowth', false);
  }
};

const loadDashboardStats = async () => {
  setLoadingState('stats', true);
  try {
    const response = await api.get('/admin/dashboard/stats');
    if (response.data.success) {
      const data = response.data.data;
      stats.value = [
        {
          key: 'users',
          label: '總用戶數',
          value: data.members.total || 0,
          change: Math.abs(data.members.growthRate || 0),
          changeType: data.members.growthRate >= 0 ? 'increase' : 'decrease',
          icon: 'fas fa-users',
          color: '#3498db'
        },
        {
          key: 'restaurants',
          label: '合作餐廳',
          value: data.restaurants.total || 0,
          change: Math.abs(data.restaurants.growthRate || 0),
          changeType: data.restaurants.growthRate >= 0 ? 'increase' : 'decrease',
          icon: 'fas fa-store',
          color: '#2ecc71'
        },
        {
          key: 'reservations',
          label: '本月預約',
          value: data.reservations.thisMonth || 0,
          change: Math.abs(data.reservations.growthRate || 0),
          changeType: data.reservations.growthRate >= 0 ? 'increase' : 'decrease',
          icon: 'fas fa-calendar-check',
          color: '#f39c12'
        }
      ];
      console.log('統計資料更新完成:', stats.value);
    }
  } catch (error) {
    console.error('載入統計資料失敗:', error);
    sectionErrors.value.stats = error;
  } finally {
    setLoadingState('stats', false);
  }
};

const loadUserGrowthData = async () => {
  setLoadingState('userGrowth', true);
  try {
    const response = await api.get(`/admin/dashboard/user-growth?period=${chartPeriod.value}`);
    if (response.data.success) {
      const data = response.data.data;
      userGrowthData.value = {
        labels: data.map(item => item.date) || [],
        datasets: [{
          label: '新用戶',
          data: data.map(item => item.newUsers) || [],
          borderColor: '#3498db',
          backgroundColor: 'rgba(52, 152, 219, 0.1)',
          tension: 0.4
        }]
      };
      console.log('用戶增長資料更新完成');
    }
  } catch (error) {
    handleError(error, 'loadUserGrowthData');
    console.error('載入用戶增長資料失敗:', error);
  } finally {
    setLoadingState('userGrowth', false);
  }
};

const loadReservationDistribution = async () => {
  setLoadingState('reservations', true);
  try {
    const response = await api.get('/admin/dashboard/reservation-distribution');
    if (response.data.success) {
      const data = response.data.data;
      reservationData.value = {
        labels: data.map(item => item.label) || [],
        datasets: [{
          data: data.map(item => item.value) || [],
          backgroundColor: ['#2ecc71', '#f39c12', '#e74c3c', '#95a5a6']
        }]
      };
      console.log('預約分布資料更新完成');
    }
  } catch (error) {
    handleError(error, 'loadReservationDistribution');
    console.error('載入預約分布資料失敗:', error);
  } finally {
    setLoadingState('reservations', false);
  }
};

const loadRecentActivities = async () => {
  setLoadingState('recentActivities', true);
  try {
    const response = await api.get('/admin/dashboard/recent-activities?limit=10');
    if (response.data.success) {
      recentActivities.value = response.data.data || [];
      console.log('最近活動資料更新完成:', recentActivities.value);
    }
  } catch (error) {
    handleError(error, 'loadRecentActivities');
    console.error('載入最近活動失敗:', error);
  } finally {
    setLoadingState('recentActivities', false);
  }
};

const loadPendingTasks = async () => {
  setLoadingState('pendingTasks', true);
  try {
    const response = await api.get('/admin/dashboard/pending-tasks');
    if (response.data.success) {
      pendingTasks.value = response.data.data || [];
      console.log('待處理任務更新完成');
    }
  } catch (error) {
    handleError(error, 'loadPendingTasks');
    console.error('載入待處理任務失敗:', error);
  } finally {
    setLoadingState('pendingTasks', false);
  }
};

const loadSystemStatus = async () => {
  setLoadingState('systemStatus', true);
  try {
    // 模擬系統狀態 API 調用
    systemMetrics.value = {
      cpu: Math.floor(Math.random() * 100),
      memory: Math.floor(Math.random() * 100),
      disk: Math.floor(Math.random() * 100)
    };
    const maxUsage = Math.max(systemMetrics.value.cpu, systemMetrics.value.memory, systemMetrics.value.disk);
    systemStatus.value = {
      status: maxUsage > 90 ? 'error' : maxUsage > 70 ? 'warning' : 'healthy',
      text: maxUsage > 90 ? '系統負載過高' : maxUsage > 70 ? '系統負載較高' : '運行正常'
    };
    console.log('系統狀態更新完成');
  } catch (error) {
    handleError(error, 'loadSystemStatus');
    console.error('載入系統狀態失敗:', error);
  } finally {
    setLoadingState('systemStatus', false);
  }
};

const loadQuickActions = async () => {
  setLoadingState('quickActions', true);
  try {
    // 模擬快速操作權限檢查
    console.log('快速操作數據更新完成');
  } catch (error) {
    console.error('載入快速操作失敗:', error);
    sectionErrors.value.quickActions = error;
  } finally {
    setLoadingState('quickActions', false);
  }
};

const retryLoadData = async (loadFunction, context) => {
  try {
    await loadFunction();
  } catch (error) {
    handleError(error, context);
    console.warn(`重試載入 ${context}`);
  }
};

const startSystemMonitoring = () => {
  const updateSystemMetrics = () => {
    systemMetrics.value = {
      cpu: Math.floor(Math.random() * 100),
      memory: Math.floor(Math.random() * 100),
      disk: Math.floor(Math.random() * 100)
    };
    const maxUsage = Math.max(systemMetrics.value.cpu, systemMetrics.value.memory, systemMetrics.value.disk);
    systemStatus.value = {
      status: maxUsage > 90 ? 'error' : maxUsage > 70 ? 'warning' : 'healthy',
      text: maxUsage > 90 ? '系統負載過高' : maxUsage > 70 ? '系統負載較高' : '運行正常'
    };
  };
  const systemTimer = setInterval(updateSystemMetrics, 30000);
  return () => clearInterval(systemTimer);
};

// 清理函數引用
let stopSystemMonitoring = null;

// 生命週期
onMounted(async () => {
  try {
    await fetchDashboardData();
    startAutoRefresh();
    stopSystemMonitoring = startSystemMonitoring();
  } catch (error) {
    handleError(error, 'dashboard initialization');
  }
});

// 統一的清理邏輯
onUnmounted(() => {
  stopAutoRefresh();
  if (stopSystemMonitoring && typeof stopSystemMonitoring === 'function') {
    stopSystemMonitoring();
  }
});
</script>

<style scoped>
.admin-dashboard {
  max-width: 1400px;
  margin: 0 auto;
  display: flex;
  flex-direction: column;
  gap: 28px;
}

.welcome-card {
  background: linear-gradient(135deg, #89f7fe 0%, #66a6ff 100%);
  color: white;
  border: none;
}
.welcome-card .card-title {
  color: #2c3e50;
  font-size: 28px;
  font-weight: 600;
  margin-bottom: 8px;
}
.welcome-card .card-subtitle {
  color: #2c3e50;
  font-size: 16px;
  margin: 0;
}
.welcome-card .card-actions .welcome-actions {
  display: flex;
  gap: 12px;
  align-items: center;
}
.welcome-card .card-actions .el-button {
  background: rgba(255, 255, 255, 0.2);
  border-color: rgba(255, 255, 255, 0.3);
  color: white;
}
.welcome-card .card-actions .el-button:hover:not(:disabled) {
  background: rgba(255, 255, 255, 0.3);
  border-color: rgba(255, 255, 255, 0.5);
}
.welcome-card .card-actions .el-button:disabled {
  opacity: 0.5;
  cursor: not-allowed;
}
.welcome-card .card-actions .el-button--warning {
  background: rgba(230, 162, 60, 0.8);
  border-color: rgba(230, 162, 60, 0.9);
}
.welcome-card .card-actions .el-button--warning:hover:not(:disabled) {
  background: rgba(230, 162, 60, 0.9);
  border-color: rgba(230, 162, 60, 1);
}

.main-content-grid .grid-item.span-8 {
  grid-column: span 8;
}
@media (max-width: 1200px) {
  .main-content-grid .grid-item.span-8 {
    grid-column: span 8;
  }
}
@media (max-width: 1024px) {
  .main-content-grid .grid-item.span-8 {
    grid-column: span 8;
  }
}
@media (max-width: 768px) {
  .main-content-grid .grid-item.span-8 {
    grid-column: span 1;
  }
}
.main-content-grid .grid-item.span-6 {
  grid-column: span 6;
}
@media (max-width: 1200px) {
  .main-content-grid .grid-item.span-6 {
    grid-column: span 6;
  }
}
@media (max-width: 1024px) {
  .main-content-grid .grid-item.span-6 {
    grid-column: span 4;
  }
}
@media (max-width: 768px) {
  .main-content-grid .grid-item.span-6 {
    grid-column: span 1;
  }
}
.main-content-grid .grid-item.span-4 {
  grid-column: span 4;
}
@media (max-width: 1200px) {
  .main-content-grid .grid-item.span-4 {
    grid-column: span 4;
  }
}
@media (max-width: 1024px) {
  .main-content-grid .grid-item.span-4 {
    grid-column: span 4;
  }
}
@media (max-width: 768px) {
  .main-content-grid .grid-item.span-4 {
    grid-column: span 1;
  }
}
.main-content-grid .grid-item.span-3 {
  grid-column: span 3;
}
@media (max-width: 1200px) {
  .main-content-grid .grid-item.span-3 {
    grid-column: span 3;
  }
}
@media (max-width: 1024px) {
  .main-content-grid .grid-item.span-3 {
    grid-column: span 4;
  }
}
@media (max-width: 768px) {
  .main-content-grid .grid-item.span-3 {
    grid-column: span 1;
  }
}
.main-content-grid .grid-item > * {
  height: 100%;
  min-height: 300px;
}
.main-content-grid .grid-item.span-8 > *,
.main-content-grid .grid-item.span-6 > * {
  min-height: 380px;
}

.chart-card .chart-container {
  height: 100%;
  min-height: 280px;
  display: flex;
  align-items: center;
  justify-content: center;
  padding: 8px 0;
}
.chart-card .card-content {
  padding: 16px 24px 24px 24px;
  height: calc(100% - 80px);
}

.system-card .system-metrics {
  display: flex;
  flex-direction: column;
  gap: 24px;
  height: 100%;
  justify-content: space-around;
}
.system-card .metric-item {
  display: flex;
  flex-direction: column;
  gap: 12px;
  padding: 12px 0;
}
.system-card .metric-label {
  font-size: 13px;
  color: #7f8c8d;
  font-weight: 500;
  margin-bottom: 4px;
}
.system-card .metric-value {
  display: flex;
  align-items: center;
  gap: 12px;
}
.system-card .metric-value .el-progress {
  flex: 1;
}
.system-card .metric-text {
  font-size: 13px;
  font-weight: 600;
  color: #2c3e50;
  min-width: 45px;
  text-align: right;
}
.system-card .card-content {
  height: calc(100% - 80px);
  display: flex;
  flex-direction: column;
}

.tasks-card .card-content {
  height: calc(100% - 80px);
  display: flex;
  flex-direction: column;
}
.tasks-card .pending-list {
  flex: 1;
  overflow-y: auto;
  max-height: 320px;
  padding-right: 4px;
}
.tasks-card .pending-list::-webkit-scrollbar {
  width: 4px;
}
.tasks-card .pending-list::-webkit-scrollbar-track {
  background: #f1f1f1;
  border-radius: 2px;
}
.tasks-card .pending-list::-webkit-scrollbar-thumb {
  background: #c1c1c1;
  border-radius: 2px;
}
.tasks-card .pending-list::-webkit-scrollbar-thumb:hover {
  background: #a8a8a8;
}
.tasks-card .pending-item {
  display: flex;
  align-items: center;
  gap: 12px;
  padding: 12px;
  border-radius: 8px;
  cursor: pointer;
  transition: all 0.2s ease;
  margin-bottom: 6px;
  border: 1px solid transparent;
}
.tasks-card .pending-item:hover {
  background-color: #f8f9fa;
  border-color: #e9ecef;
  transform: translateX(2px);
}
.tasks-card .pending-item:last-child {
  margin-bottom: 0;
}
.tasks-card .task-icon {
  width: 36px;
  height: 36px;
  border-radius: 8px;
  display: flex;
  align-items: center;
  justify-content: center;
  font-size: 14px;
  color: white;
  flex-shrink: 0;
}
.tasks-card .task-icon.high {
  background-color: #e74c3c;
}
.tasks-card .task-icon.medium {
  background-color: #f39c12;
}
.tasks-card .task-icon.low {
  background-color: #3498db;
}
.tasks-card .task-content {
  flex: 1;
  min-width: 0;
}
.tasks-card .task-title {
  font-weight: 600;
  color: #2c3e50;
  margin-bottom: 2px;
  font-size: 14px;
  line-height: 1.3;
  overflow: hidden;
  text-overflow: ellipsis;
  white-space: nowrap;
}
.tasks-card .task-description {
  font-size: 12px;
  color: #7f8c8d;
  margin-bottom: 2px;
  line-height: 1.3;
  overflow: hidden;
  text-overflow: ellipsis;
  white-space: nowrap;
}
.tasks-card .task-time {
  font-size: 11px;
  color: #95a5a6;
  line-height: 1.2;
}
.tasks-card .task-action {
  color: #bdc3c7;
  font-size: 12px;
  flex-shrink: 0;
  transition: color 0.2s ease;
}
.tasks-card .pending-item:hover .task-action {
  color: #7f8c8d;
}

.pending-badge {
  color: #e74c3c;
}

.status-indicator {
  display: flex;
  align-items: center;
  gap: 8px;
  font-size: 14px;
  font-weight: 500;
}
.status-indicator.healthy {
  color: #27ae60;
}
.status-indicator.warning {
  color: #f39c12;
}
.status-indicator.error {
  color: #e74c3c;
}

.admin-quick-actions .actions-grid {
  gap: 8px;
}
.admin-quick-actions .action-button {
  padding: 16px 12px;
  min-height: 80px;
}
.admin-quick-actions .action-button .action-icon-container {
  margin-bottom: 8px;
}
.admin-quick-actions .action-button .action-icon-container .action-icon {
  font-size: 20px;
}
.admin-quick-actions .action-button .action-text {
  font-size: 12px;
  line-height: 1.3;
  text-align: center;
}

.activities-card.full-width {
  grid-column: 1 / -1;
}
.activities-card .activity-timeline {
  display: flex;
  flex-direction: column;
  gap: 16px;
}
.activities-card .activity-item {
  display: flex;
  align-items: center;
  gap: 16px;
  padding: 16px;
  background-color: #f8f9fa;
  border-radius: 8px;
}
.activities-card .activity-time {
  font-size: 12px;
  color: #95a5a6;
  min-width: 80px;
}
.activities-card .activity-icon {
  width: 36px;
  height: 36px;
  border-radius: 50%;
  display: flex;
  align-items: center;
  justify-content: center;
  font-size: 14px;
  color: white;
}
.activities-card .activity-icon.user {
  background-color: #3498db;
}
.activities-card .activity-icon.restaurant {
  background-color: #2ecc71;
}
.activities-card .activity-icon.reservation {
  background-color: #f39c12;
}
.activities-card .activity-icon.system {
  background-color: #95a5a6;
}
.activities-card .activity-content {
  flex: 1;
}
.activities-card .activity-title {
  font-weight: 600;
  color: #2c3e50;
  margin-bottom: 4px;
}
.activities-card .activity-description {
  font-size: 14px;
  color: #7f8c8d;
}

.view-all-link {
  color: #3498db;
  text-decoration: none;
  font-size: 14px;
  font-weight: 500;
}
.view-all-link:hover {
  text-decoration: underline;
}

.error-card {
  border-color: #f56c6c;
  background: linear-gradient(135deg, #fef0f0 0%, #fdf2f2 100%);
}

.stats-error {
  grid-column: 1 / -1; /* 跨越所有列 */
}

.error-content {
  display: flex;
  flex-direction: column;
  align-items: center;
  justify-content: center;
  text-align: center;
  padding: 32px 20px;
  min-height: 120px;
}

.error-icon {
  font-size: 48px;
  color: #f56c6c;
  margin-bottom: 16px;
  animation: pulse 2s infinite;
}

.error-content h4 {
  margin: 0 0 8px 0;
  font-size: 16px;
  font-weight: 600;
  color: #f56c6c;
}

.error-content p {
  margin: 0 0 16px 0;
  color: #909399;
  font-size: 14px;
  line-height: 1.4;
  max-width: 300px;
}

.error-actions {
  display: flex;
  gap: 8px;
  align-items: center;
  justify-content: center;
  flex-wrap: wrap;
}

.error-actions .el-button {
  min-width: 80px;
  display: inline-flex;
  align-items: center;
  gap: 6px;
}

.error-actions .el-button i {
  font-size: 12px;
}

@keyframes pulse {
  0%, 100% {
    opacity: 1;
  }
  50% {
    opacity: 0.5;
  }
}

.chart-skeleton, .tasks-skeleton, .system-skeleton, .quick-actions-skeleton, .activities-skeleton {
  width: 100%;
  height: 100%;
  min-height: 200px;
  background: linear-gradient(90deg, #f0f0f0 25%, #e0e0e0 50%, #f0f0f0 75%);
  background-size: 200% 100%;
  animation: skeletonShimmer 1.5s infinite;
  border-radius: 8px;
}

.tasks-skeleton, .system-skeleton, .quick-actions-skeleton, .activities-skeleton {
  display: flex;
  flex-direction: column;
  gap: 12px;
  padding: 16px;
}

.task-skeleton-item, .metric-skeleton-item, .action-skeleton-item, .activity-skeleton-item {
  height: 40px;
  background: linear-gradient(90deg, #e0e0e0 25%, #d0d0d0 50%, #e0e0e0 75%);
  background-size: 200% 100%;
  animation: skeletonShimmer 1.5s infinite;
  border-radius: 4px;
}

@keyframes skeletonShimmer {
  0% {
    background-position: -200% 0;
  }
  100% {
    background-position: 200% 0;
  }
}

@media (max-width: 1200px) {
  .main-content-grid .grid-item > * {
    min-height: 280px;
  }
  .main-content-grid .grid-item.span-8 > *,
  .main-content-grid .grid-item.span-6 > * {
    min-height: 320px;
  }
}

@media (max-width: 1024px) {
  .admin-dashboard {
    gap: 20px;
  }
  .main-content-grid {
    gap: 20px;
  }
  .main-content-grid .grid-item > * {
    min-height: 260px;
  }
  .main-content-grid .grid-item.span-8 > *,
  .main-content-grid .grid-item.span-6 > * {
    min-height: 300px;
  }
  .chart-card .chart-container {
    min-height: 240px;
  }
  .tasks-card .pending-list {
    max-height: 240px;
  }
}

@media (max-width: 768px) {
  .admin-dashboard {
    gap: 16px;
  }
  .welcome-card .card-header {
    flex-direction: column;
    gap: 16px;
    text-align: center;
  }
  .welcome-card .card-title {
    font-size: 24px;
  }
  .main-content-grid {
    gap: 16px;
  }
  .main-content-grid .grid-item > * {
    min-height: auto;
  }
  .chart-card .chart-container {
    min-height: 200px;
  }
  .tasks-card .pending-list {
    max-height: 200px;
  }
  .tasks-card .pending-item {
    padding: 10px;
    gap: 10px;
  }
  .tasks-card .task-icon {
    width: 32px;
    height: 32px;
    font-size: 12px;
  }
  .system-card .system-metrics {
    gap: 16px;
  }
  .system-card .metric-item {
    padding: 8px 0;
  }
  .admin-quick-actions .action-button {
    padding: 12px 8px;
    min-height: 60px;
  }
  .admin-quick-actions .action-button .action-icon-container {
    margin-bottom: 4px;
  }
  .admin-quick-actions .action-button .action-icon-container .action-icon {
    font-size: 16px;
  }
  .admin-quick-actions .action-button .action-text {
    font-size: 11px;
  }
  .activities-card .activity-item {
    flex-direction: column;
    align-items: flex-start;
    gap: 12px;
  }
  .activities-card .activity-time {
    min-width: auto;
  }
}

@media (max-width: 576px) {
  .chart-card .chart-container {
    min-height: 180px;
  }
  .tasks-card .task-title {
    font-size: 13px;
  }
  .tasks-card .task-description {
    font-size: 11px;
  }
}
</style>