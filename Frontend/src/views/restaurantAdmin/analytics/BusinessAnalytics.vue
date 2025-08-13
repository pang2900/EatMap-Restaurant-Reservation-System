<template>
  <div class="business-analytics">
    <!-- 頁面標題 -->
    <div class="page-header">
      <div class="header-left">
        <h1 class="page-title">營運分析</h1>
        <p class="page-description">餐廳營運數據分析和洞察</p>
      </div>
      <div class="header-actions">
        <el-date-picker
          v-model="dateRange"
          type="daterange"
          range-separator="至"
          start-placeholder="開始日期"
          end-placeholder="結束日期"
          @change="updateAnalytics"
        />
        <el-button @click="exportReport">
          <i class="fas fa-download me-2"></i>
          匯出報表
        </el-button>
        <el-button type="primary" @click="refreshData">
          <i class="fas fa-sync-alt me-2"></i>
          刷新數據
        </el-button>
      </div>
    </div>

    <!-- 關鍵指標卡片 -->
    <div class="kpi-cards">
      <div class="kpi-card revenue">
        <div class="kpi-icon">
          <i class="fas fa-dollar-sign"></i>
        </div>
        <div class="kpi-content">
          <div class="kpi-value">NT$ {{ formatNumber(kpiData.revenue) }}</div>
          <div class="kpi-label">總營收</div>
          <div class="kpi-change" :class="kpiData.revenueChange >= 0 ? 'positive' : 'negative'">
            <i :class="kpiData.revenueChange >= 0 ? 'fas fa-arrow-up' : 'fas fa-arrow-down'"></i>
            {{ Math.abs(kpiData.revenueChange) }}%
          </div>
        </div>
      </div>

      <div class="kpi-card orders">
        <div class="kpi-icon">
          <i class="fas fa-receipt"></i>
        </div>
        <div class="kpi-content">
          <div class="kpi-value">{{ formatNumber(kpiData.orders) }}</div>
          <div class="kpi-label">訂單數量</div>
          <div class="kpi-change" :class="kpiData.ordersChange >= 0 ? 'positive' : 'negative'">
            <i :class="kpiData.ordersChange >= 0 ? 'fas fa-arrow-up' : 'fas fa-arrow-down'"></i>
            {{ Math.abs(kpiData.ordersChange) }}%
          </div>
        </div>
      </div>

      <div class="kpi-card customers">
        <div class="kpi-icon">
          <i class="fas fa-users"></i>
        </div>
        <div class="kpi-content">
          <div class="kpi-value">{{ formatNumber(kpiData.customers) }}</div>
          <div class="kpi-label">客戶數量</div>
          <div class="kpi-change" :class="kpiData.customersChange >= 0 ? 'positive' : 'negative'">
            <i :class="kpiData.customersChange >= 0 ? 'fas fa-arrow-up' : 'fas fa-arrow-down'"></i>
            {{ Math.abs(kpiData.customersChange) }}%
          </div>
        </div>
      </div>

      <div class="kpi-card avg-order">
        <div class="kpi-icon">
          <i class="fas fa-chart-line"></i>
        </div>
        <div class="kpi-content">
          <div class="kpi-value">NT$ {{ formatNumber(kpiData.avgOrderValue) }}</div>
          <div class="kpi-label">平均客單價</div>
          <div class="kpi-change" :class="kpiData.avgOrderChange >= 0 ? 'positive' : 'negative'">
            <i :class="kpiData.avgOrderChange >= 0 ? 'fas fa-arrow-up' : 'fas fa-arrow-down'"></i>
            {{ Math.abs(kpiData.avgOrderChange) }}%
          </div>
        </div>
      </div>
    </div>

    <!-- 圖表區域 -->
    <div class="charts-section">
      <div class="charts-left">
        <!-- 營收趨勢 -->
        <div class="chart-card">
          <div class="chart-header">
            <h3 class="chart-title">營收趨勢</h3>
            <div class="chart-controls">
              <el-select v-model="revenueChartType" size="small" style="width: 120px">
                <el-option label="日營收" value="daily" />
                <el-option label="週營收" value="weekly" />
                <el-option label="月營收" value="monthly" />
              </el-select>
            </div>
          </div>
          <div class="chart-content">
            <LineChart 
              :data="revenueChartData" 
              :options="chartOptions"
              height="300px"
            />
          </div>
        </div>

        <!-- 訂單分析 -->
        <div class="chart-card">
          <div class="chart-header">
            <h3 class="chart-title">訂單時段分析</h3>
          </div>
          <div class="chart-content">
            <BarChart 
              :data="orderTimeChartData" 
              :options="barChartOptions"
              height="300px"
            />
          </div>
        </div>
      </div>

      <div class="charts-right">
        <!-- 熱門菜品 -->
        <div class="chart-card">
          <div class="chart-header">
            <h3 class="chart-title">熱門菜品 TOP 10</h3>
          </div>
          <div class="chart-content">
            <div class="popular-dishes">
              <div 
                v-for="(dish, index) in popularDishes" 
                :key="dish.id"
                class="dish-item"
              >
                <div class="dish-rank">{{ index + 1 }}</div>
                <div class="dish-info">
                  <div class="dish-name">{{ dish.name }}</div>
                  <div class="dish-stats">
                    <span class="dish-orders">{{ dish.orders }}份</span>
                    <span class="dish-revenue">NT$ {{ formatNumber(dish.revenue) }}</span>
                  </div>
                </div>
                <div class="dish-progress">
                  <el-progress 
                    :percentage="dish.percentage" 
                    :show-text="false"
                    :stroke-width="6"
                  />
                </div>
              </div>
            </div>
          </div>
        </div>

        <!-- 客戶分析 -->
        <div class="chart-card">
          <div class="chart-header">
            <h3 class="chart-title">客戶來源分析</h3>
          </div>
          <div class="chart-content">
            <PieChart 
              :data="customerSourceData" 
              height="250px"
            />
          </div>
        </div>
      </div>
    </div>

    <!-- 詳細分析標籤頁 -->
    <div class="detailed-analytics">
      <el-tabs v-model="activeTab" type="card">
        <!-- 營收分析 -->
        <el-tab-pane label="營收分析" name="revenue">
          <div class="revenue-analysis">
            <div class="analysis-grid">
              <div class="analysis-card">
                <h4>營收構成</h4>
                <div class="revenue-breakdown">
                  <div class="breakdown-item">
                    <span class="breakdown-label">堂食</span>
                    <span class="breakdown-value">NT$ {{ formatNumber(revenueBreakdown.dineIn) }}</span>
                    <span class="breakdown-percentage">{{ revenueBreakdown.dineInPercentage }}%</span>
                  </div>
                  <div class="breakdown-item">
                    <span class="breakdown-label">外帶</span>
                    <span class="breakdown-value">NT$ {{ formatNumber(revenueBreakdown.takeaway) }}</span>
                    <span class="breakdown-percentage">{{ revenueBreakdown.takeawayPercentage }}%</span>
                  </div>
                  <div class="breakdown-item">
                    <span class="breakdown-label">外送</span>
                    <span class="breakdown-value">NT$ {{ formatNumber(revenueBreakdown.delivery) }}</span>
                    <span class="breakdown-percentage">{{ revenueBreakdown.deliveryPercentage }}%</span>
                  </div>
                </div>
              </div>

              <div class="analysis-card">
                <h4>營收目標</h4>
                <div class="revenue-target">
                  <div class="target-progress">
                    <div class="target-info">
                      <span class="target-current">NT$ {{ formatNumber(revenueTarget.current) }}</span>
                      <span class="target-goal">/ NT$ {{ formatNumber(revenueTarget.goal) }}</span>
                    </div>
                    <el-progress 
                      :percentage="revenueTarget.percentage" 
                      :color="getProgressColor(revenueTarget.percentage)"
                    />
                  </div>
                  <div class="target-remaining">
                    還需 NT$ {{ formatNumber(revenueTarget.remaining) }} 達成目標
                  </div>
                </div>
              </div>
            </div>
          </div>
        </el-tab-pane>

        <!-- 客戶分析 -->
        <el-tab-pane label="客戶分析" name="customer">
          <div class="customer-analysis">
            <div class="analysis-grid">
              <div class="analysis-card">
                <h4>客戶統計</h4>
                <div class="customer-stats">
                  <div class="stat-row">
                    <span class="stat-label">新客戶</span>
                    <span class="stat-value">{{ customerStats.newCustomers }}</span>
                  </div>
                  <div class="stat-row">
                    <span class="stat-label">回頭客</span>
                    <span class="stat-value">{{ customerStats.returningCustomers }}</span>
                  </div>
                  <div class="stat-row">
                    <span class="stat-label">客戶留存率</span>
                    <span class="stat-value">{{ customerStats.retentionRate }}%</span>
                  </div>
                  <div class="stat-row">
                    <span class="stat-label">平均消費頻次</span>
                    <span class="stat-value">{{ customerStats.avgFrequency }}次/月</span>
                  </div>
                </div>
              </div>

              <div class="analysis-card">
                <h4>客戶滿意度</h4>
                <div class="satisfaction-metrics">
                  <div class="satisfaction-item">
                    <div class="satisfaction-label">整體評分</div>
                    <div class="satisfaction-rating">
                      <el-rate 
                        v-model="satisfactionData.overall" 
                        disabled 
                        show-score
                      />
                    </div>
                  </div>
                  <div class="satisfaction-breakdown">
                    <div class="satisfaction-detail">
                      <span>食物品質</span>
                      <el-progress :percentage="satisfactionData.food * 20" :show-text="false" />
                      <span>{{ satisfactionData.food }}/5</span>
                    </div>
                    <div class="satisfaction-detail">
                      <span>服務品質</span>
                      <el-progress :percentage="satisfactionData.service * 20" :show-text="false" />
                      <span>{{ satisfactionData.service }}/5</span>
                    </div>
                    <div class="satisfaction-detail">
                      <span>環境氛圍</span>
                      <el-progress :percentage="satisfactionData.environment * 20" :show-text="false" />
                      <span>{{ satisfactionData.environment }}/5</span>
                    </div>
                  </div>
                </div>
              </div>
            </div>
          </div>
        </el-tab-pane>

        <!-- 營運效率 -->
        <el-tab-pane label="營運效率" name="efficiency">
          <div class="efficiency-analysis">
            <div class="analysis-grid">
              <div class="analysis-card">
                <h4>桌位效率</h4>
                <div class="efficiency-metrics">
                  <div class="metric-item">
                    <span class="metric-label">平均翻桌率</span>
                    <span class="metric-value">{{ efficiencyData.tablesTurnover }}次/日</span>
                  </div>
                  <div class="metric-item">
                    <span class="metric-label">桌位使用率</span>
                    <span class="metric-value">{{ efficiencyData.tableUtilization }}%</span>
                  </div>
                  <div class="metric-item">
                    <span class="metric-label">平均用餐時間</span>
                    <span class="metric-value">{{ efficiencyData.avgDiningTime }}分鐘</span>
                  </div>
                </div>
              </div>

              <div class="analysis-card">
                <h4>服務效率</h4>
                <div class="efficiency-metrics">
                  <div class="metric-item">
                    <span class="metric-label">平均等待時間</span>
                    <span class="metric-value">{{ efficiencyData.avgWaitTime }}分鐘</span>
                  </div>
                  <div class="metric-item">
                    <span class="metric-label">出餐速度</span>
                    <span class="metric-value">{{ efficiencyData.avgCookTime }}分鐘</span>
                  </div>
                  <div class="metric-item">
                    <span class="metric-label">服務滿意度</span>
                    <span class="metric-value">{{ efficiencyData.serviceSatisfaction }}/5</span>
                  </div>
                </div>
              </div>
            </div>
          </div>
        </el-tab-pane>
      </el-tabs>
    </div>
  </div>
</template>

<script setup>
import { ref, reactive, computed, onMounted } from 'vue';
import { LineChart, BarChart, PieChart } from '@/components/common';
import { ElDatePicker, ElButton, ElSelect, ElOption, ElProgress, ElTabs, ElTabPane, ElRate, ElMessage } from 'element-plus';

// 響應式資料
const dateRange = ref([
  new Date(Date.now() - 30 * 24 * 60 * 60 * 1000),
  new Date()
]);
const revenueChartType = ref('daily');
const activeTab = ref('revenue');

const kpiData = ref({
  revenue: 2840000,
  revenueChange: 12.5,
  orders: 1250,
  ordersChange: 8.3,
  customers: 890,
  customersChange: 15.7,
  avgOrderValue: 2272,
  avgOrderChange: -2.1
});

const popularDishes = ref([
  { id: 1, name: '招牌牛肉麵', orders: 245, revenue: 122500, percentage: 100 },
  { id: 2, name: '宮保雞丁', orders: 198, revenue: 79200, percentage: 81 },
  { id: 3, name: '麻婆豆腐', orders: 176, revenue: 61600, percentage: 72 },
  { id: 4, name: '糖醋里肌', orders: 154, revenue: 69300, percentage: 63 },
  { id: 5, name: '蒜泥白肉', orders: 132, revenue: 59400, percentage: 54 }
]);

const revenueBreakdown = ref({
  dineIn: 1704000,
  dineInPercentage: 60,
  takeaway: 852000,
  takeawayPercentage: 30,
  delivery: 284000,
  deliveryPercentage: 10
});

const revenueTarget = ref({
  current: 2840000,
  goal: 3500000,
  percentage: 81,
  remaining: 660000
});

const customerStats = ref({
  newCustomers: 245,
  returningCustomers: 645,
  retentionRate: 72.5,
  avgFrequency: 2.3
});

const satisfactionData = ref({
  overall: 4.2,
  food: 4.3,
  service: 4.1,
  environment: 4.0
});

const efficiencyData = ref({
  tablesTurnover: 3.2,
  tableUtilization: 78,
  avgDiningTime: 85,
  avgWaitTime: 12,
  avgCookTime: 18,
  serviceSatisfaction: 4.1
});

// 計算屬性
const revenueChartData = computed(() => {
  const labels = [];
  const data = [];
  
  // 根據圖表類型生成不同的數據
  const days = revenueChartType.value === 'daily' ? 30 : 
               revenueChartType.value === 'weekly' ? 12 : 6;
  
  for (let i = days - 1; i >= 0; i--) {
    const date = new Date();
    if (revenueChartType.value === 'daily') {
      date.setDate(date.getDate() - i);
      labels.push(date.toLocaleDateString('zh-TW', { month: 'short', day: 'numeric' }));
      data.push(Math.floor(Math.random() * 100000) + 50000);
    } else if (revenueChartType.value === 'weekly') {
      date.setDate(date.getDate() - i * 7);
      labels.push(`第${12-i}週`);
      data.push(Math.floor(Math.random() * 500000) + 300000);
    } else {
      date.setMonth(date.getMonth() - i);
      labels.push(date.toLocaleDateString('zh-TW', { month: 'short' }));
      data.push(Math.floor(Math.random() * 2000000) + 1000000);
    }
  }
  
  return {
    labels,
    datasets: [{
      label: '營收',
      data,
      borderColor: '#67C23A',
      backgroundColor: 'rgba(103, 194, 58, 0.1)',
      tension: 0.4,
      fill: true
    }]
  };
});

const orderTimeChartData = computed(() => {
  return {
    labels: ['06:00', '08:00', '10:00', '12:00', '14:00', '16:00', '18:00', '20:00', '22:00'],
    datasets: [{
      label: '訂單數量',
      data: [5, 12, 25, 85, 45, 30, 95, 75, 35],
      backgroundColor: '#409EFF',
      borderRadius: 4
    }]
  };
});

const customerSourceData = computed(() => {
  return {
    labels: ['直接到店', '線上預約', '外送平台', '電話預約', '其他'],
    datasets: [{
      data: [45, 30, 15, 8, 2],
      backgroundColor: [
        '#409EFF',
        '#67C23A',
        '#E6A23C',
        '#F56C6C',
        '#909399'
      ]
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
        callback: function(value) {
          return 'NT$ ' + (value / 1000) + 'K';
        }
      }
    }
  }
};

const barChartOptions = {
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
};

// 方法
const formatNumber = (num) => {
  if (num >= 1000000) {
    return (num / 1000000).toFixed(1) + 'M';
  } else if (num >= 1000) {
    return (num / 1000).toFixed(0) + 'K';
  }
  return num.toLocaleString();
};

const getProgressColor = (percentage) => {
  if (percentage >= 80) return '#67C23A';
  if (percentage >= 60) return '#E6A23C';
  return '#F56C6C';
};

const updateAnalytics = () => {
  // 根據日期範圍更新分析數據
  ElMessage.success('數據已更新');
};

const refreshData = () => {
  // 刷新所有數據
  ElMessage.success('數據已刷新');
};

const exportReport = () => {
  // 匯出報表功能
  ElMessage.info('匯出功能開發中');
};

// 生命週期
onMounted(() => {
  // 初始化數據
});
</script>

<style scoped>
.business-analytics {
  padding: 24px;
  background-color: #f5f7fa;
  min-height: 100vh;
}

.page-header {
  display: flex;
  justify-content: space-between;
  align-items: center;
  margin-bottom: 24px;
}

.page-title {
  font-size: 28px;
  font-weight: 600;
  color: #333;
  margin-bottom: 8px;
}

.page-description {
  color: #666;
  margin: 0;
}

.header-actions {
  display: flex;
  gap: 12px;
  align-items: center;
}

.kpi-cards {
  display: grid;
  grid-template-columns: repeat(auto-fit, minmax(280px, 1fr));
  gap: 20px;
  margin-bottom: 24px;
}

.kpi-card {
  background: white;
  padding: 24px;
  border-radius: 12px;
  box-shadow: 0 2px 8px rgba(0, 0, 0, 0.1);
  display: flex;
  align-items: center;
  gap: 16px;
}

.kpi-icon {
  width: 60px;
  height: 60px;
  border-radius: 12px;
  display: flex;
  align-items: center;
  justify-content: center;
  color: white;
  font-size: 24px;
}

.kpi-card.revenue .kpi-icon {
  background: #67C23A;
}

.kpi-card.orders .kpi-icon {
  background: #409EFF;
}

.kpi-card.customers .kpi-icon {
  background: #E6A23C;
}

.kpi-card.avg-order .kpi-icon {
  background: #F56C6C;
}

.kpi-content {
  flex: 1;
}

.kpi-value {
  font-size: 28px;
  font-weight: 700;
  color: #333;
  margin-bottom: 4px;
}

.kpi-label {
  font-size: 14px;
  color: #666;
  margin-bottom: 8px;
}

.kpi-change {
  font-size: 12px;
  display: flex;
  align-items: center;
  gap: 4px;
  font-weight: 600;
}

.kpi-change.positive {
  color: #67C23A;
}

.kpi-change.negative {
  color: #F56C6C;
}

.charts-section {
  display: grid;
  grid-template-columns: 2fr 1fr;
  gap: 24px;
  margin-bottom: 24px;
}

.chart-card {
  background: white;
  border-radius: 12px;
  box-shadow: 0 2px 8px rgba(0, 0, 0, 0.1);
  margin-bottom: 24px;
}

.chart-header {
  display: flex;
  justify-content: space-between;
  align-items: center;
  padding: 20px 24px;
  border-bottom: 1px solid #f0f0f0;
}

.chart-title {
  font-size: 18px;
  font-weight: 600;
  color: #333;
  margin: 0;
}

.chart-content {
  padding: 24px;
}

.popular-dishes {
  display: flex;
  flex-direction: column;
  gap: 16px;
}

.dish-item {
  display: flex;
  align-items: center;
  gap: 12px;
  padding: 12px;
  background: #f8f9fa;
  border-radius: 8px;
}

.dish-rank {
  width: 32px;
  height: 32px;
  border-radius: 50%;
  background: #409EFF;
  color: white;
  display: flex;
  align-items: center;
  justify-content: center;
  font-weight: 600;
  font-size: 14px;
}

.dish-info {
  flex: 1;
}

.dish-name {
  font-weight: 600;
  color: #333;
  margin-bottom: 4px;
}

.dish-stats {
  display: flex;
  gap: 12px;
  font-size: 12px;
  color: #666;
}

.dish-progress {
  width: 80px;
}

.detailed-analytics {
  background: white;
  border-radius: 12px;
  box-shadow: 0 2px 8px rgba(0, 0, 0, 0.1);
}

.analysis-grid {
  display: grid;
  grid-template-columns: repeat(auto-fit, minmax(400px, 1fr));
  gap: 24px;
  padding: 24px;
}

.analysis-card {
  background: #f8f9fa;
  padding: 20px;
  border-radius: 8px;
}

.analysis-card h4 {
  color: #333;
  margin-bottom: 16px;
  font-size: 16px;
}

.revenue-breakdown {
  display: flex;
  flex-direction: column;
  gap: 12px;
}

.breakdown-item {
  display: flex;
  justify-content: space-between;
  align-items: center;
  padding: 8px 0;
}

.breakdown-label {
  font-weight: 500;
  color: #666;
}

.breakdown-value {
  font-weight: 600;
  color: #333;
}

.breakdown-percentage {
  font-size: 12px;
  color: #409EFF;
}

.revenue-target {
  display: flex;
  flex-direction: column;
  gap: 12px;
}

.target-info {
  display: flex;
  align-items: baseline;
  gap: 4px;
}

.target-current {
  font-size: 24px;
  font-weight: 700;
  color: #333;
}

.target-goal {
  color: #666;
}

.target-remaining {
  font-size: 14px;
  color: #666;
  text-align: center;
}

.customer-stats,
.efficiency-metrics {
  display: flex;
  flex-direction: column;
  gap: 12px;
}

.stat-row,
.metric-item {
  display: flex;
  justify-content: space-between;
  align-items: center;
  padding: 8px 0;
  border-bottom: 1px solid #e0e0e0;
}

.stat-row:last-child,
.metric-item:last-child {
  border-bottom: none;
}

.stat-label,
.metric-label {
  font-weight: 500;
  color: #666;
}

.stat-value,
.metric-value {
  font-weight: 600;
  color: #333;
}

.satisfaction-metrics {
  display: flex;
  flex-direction: column;
  gap: 16px;
}

.satisfaction-item {
  text-align: center;
}

.satisfaction-label {
  font-weight: 500;
  color: #666;
  margin-bottom: 8px;
}

.satisfaction-breakdown {
  display: flex;
  flex-direction: column;
  gap: 12px;
}

.satisfaction-detail {
  display: flex;
  align-items: center;
  gap: 12px;
}

.satisfaction-detail span:first-child {
  min-width: 80px;
  font-size: 14px;
  color: #666;
}

.satisfaction-detail span:last-child {
  min-width: 40px;
  font-size: 12px;
  color: #666;
}

@media (max-width: 1200px) {
  .charts-section {
    grid-template-columns: 1fr;
  }
}

@media (max-width: 768px) {
  .business-analytics {
    padding: 16px;
  }
  
  .page-header {
    flex-direction: column;
    align-items: flex-start;
    gap: 16px;
  }
  
  .header-actions {
    flex-direction: column;
    width: 100%;
  }
  
  .kpi-cards {
    grid-template-columns: 1fr;
  }
  
  .analysis-grid {
    grid-template-columns: 1fr;
    padding: 16px;
  }
  
  .satisfaction-detail {
    flex-direction: column;
    align-items: flex-start;
    gap: 4px;
  }
}
</style>