<template>
  <div class="admin-log-monitoring">
    <h1 class="page-title">會員操作日誌監控</h1>

    <!-- 篩選區域 -->
    <div class="filter-section">
      <div class="filter-row">
        <div class="filter-item">
          <label>會員ID</label>
          <el-input v-model.number="filters.memberId" placeholder="輸入會員ID" clearable />
        </div>
        <div class="filter-item">
          <label>操作類型</label>
          <el-select v-model="filters.action" placeholder="選擇操作類型" clearable>
            <el-option v-for="action in availableActions" :key="action" :label="action" :value="action" />
          </el-select>
        </div>
        <div class="filter-item">
          <label>狀態</label>
          <el-select v-model="filters.status" placeholder="選擇狀態" clearable>
            <el-option label="成功" value="success" />
            <el-option label="失敗" value="failed" />
            <el-option label="警告" value="warning" />
          </el-select>
        </div>
      </div>
      <div class="filter-row">
        <div class="filter-item date-range">
          <label>日期範圍</label>
          <el-date-picker
            v-model="dateRange"
            type="daterange"
            range-separator="至"
            start-placeholder="開始日期"
            end-placeholder="結束日期"
            format="YYYY-MM-DD"
            value-format="YYYY-MM-DD"
            :shortcuts="dateShortcuts"
          />
        </div>
        <div class="filter-actions">
          <el-button type="primary" @click="fetchLogs">搜尋</el-button>
          <el-button @click="resetFilters">重置</el-button>
        </div>
      </div>
    </div>

    <!-- 統計卡片 -->
    <div class="stats-section" v-if="stats">
      <el-row :gutter="20">
        <el-col :span="6">
          <el-card shadow="hover" class="stats-card">
            <div class="stats-card-content">
              <div class="stats-icon">
                <i class="el-icon-document"></i>
              </div>
              <div class="stats-info">
                <div class="stats-title">總日誌數</div>
                <div class="stats-value">{{ stats.summary.totalLogs }}</div>
              </div>
            </div>
          </el-card>
        </el-col>
        <el-col :span="6">
          <el-card shadow="hover" class="stats-card">
            <div class="stats-card-content">
              <div class="stats-icon">
                <i class="el-icon-menu"></i>
              </div>
              <div class="stats-info">
                <div class="stats-title">操作類型數</div>
                <div class="stats-value">{{ stats.summary.uniqueActions }}</div>
              </div>
            </div>
          </el-card>
        </el-col>
        <el-col :span="6">
          <el-card shadow="hover" class="stats-card">
            <div class="stats-card-content">
              <div class="stats-icon">
                <i class="el-icon-user"></i>
              </div>
              <div class="stats-info">
                <div class="stats-title">活躍會員數</div>
                <div class="stats-value">{{ stats.summary.uniqueMembers }}</div>
              </div>
            </div>
          </el-card>
        </el-col>
        <el-col :span="6">
          <el-card shadow="hover" class="stats-card">
            <div class="stats-card-content">
              <div class="stats-icon">
                <i class="el-icon-date"></i>
              </div>
              <div class="stats-info">
                <div class="stats-title">日期範圍</div>
                <div class="stats-value">{{ stats.dateRange.startDate }} 至 {{ stats.dateRange.endDate }}</div>
              </div>
            </div>
          </el-card>
        </el-col>
      </el-row>
    </div>

    <!-- 圖表區域 -->
    <div class="charts-section" v-if="stats">
      <el-row :gutter="20">
        <el-col :span="12">
          <el-card shadow="hover" class="chart-card">
            <template #header>
              <div class="chart-header">
                <span>每日操作數量</span>
              </div>
            </template>
            <div class="chart-container">
              <div ref="dailyChart" class="chart"></div>
            </div>
          </el-card>
        </el-col>
        <el-col :span="12">
          <el-card shadow="hover" class="chart-card">
            <template #header>
              <div class="chart-header">
                <span>操作類型分佈</span>
              </div>
            </template>
            <div class="chart-container action-chart-container">
              <div class="pie-chart-container">
                <div ref="actionChart" class="chart"></div>
              </div>
              <div class="legend-container" ref="actionLegend"></div>
            </div>
          </el-card>
        </el-col>
      </el-row>
    </div>

    <!-- 日誌表格 -->
    <div class="logs-table-section">
      <el-card shadow="hover">
        <template #header>
          <div class="table-header">
            <span>會員操作日誌列表</span>
            <el-button size="small" type="primary" @click="exportToExcel">匯出 Excel</el-button>
          </div>
        </template>
        <el-table
          v-loading="loading"
          :data="logs"
          border
          stripe
          style="width: 100%"
          :header-cell-style="{ background: '#f5f7fa', color: '#606266' }"
        >
          <el-table-column prop="logId" label="ID" width="80" />
          <el-table-column prop="memberId" label="會員ID" width="100" />
          <el-table-column prop="memberName" label="會員名稱" width="120" />
          <el-table-column prop="action" label="操作類型" width="120" />
          <el-table-column prop="description" label="描述" min-width="200" show-overflow-tooltip />
          <el-table-column prop="ip" label="IP地址" width="140" />
          <el-table-column label="狀態" width="100">
            <template #default="{ row }">
              <el-tag
                :type="getStatusType(row.status)"
                size="small"
              >
                {{ row.status }}
              </el-tag>
            </template>
          </el-table-column>
          <el-table-column label="時間" width="180">
            <template #default="{ row }">
              {{ formatDate(row.createdAt) }}
            </template>
          </el-table-column>
          <el-table-column label="操作" width="120" fixed="right">
            <template #default="{ row }">
              <el-button
                size="small"
                type="primary"
                @click="viewLogDetails(row)"
                :icon="View"
                circle
              />
            </template>
          </el-table-column>
        </el-table>

        <!-- 分頁 -->
        <div class="pagination-container">
          <el-pagination
            @size-change="handleSizeChange"
            @current-change="handleCurrentChange"
            :current-page="pagination.currentPage"
            :page-sizes="[10, 20, 50, 100]"
            :page-size="pagination.pageSize"
            layout="total, sizes, prev, pager, next, jumper"
            :total="pagination.totalCount"
          />
        </div>
      </el-card>
    </div>

    <!-- 日誌詳情對話框 -->
    <el-dialog
      title="日誌詳情"
      v-model="dialogVisible"
      width="60%"
      :before-close="handleDialogClose"
    >
      <div v-if="selectedLog" class="log-details">
        <el-descriptions :column="2" border>
          <el-descriptions-item label="日誌ID">{{ selectedLog.logId }}</el-descriptions-item>
          <el-descriptions-item label="操作時間">{{ formatDate(selectedLog.createdAt) }}</el-descriptions-item>
          <el-descriptions-item label="會員ID">{{ selectedLog.memberId }}</el-descriptions-item>
          <el-descriptions-item label="會員名稱">{{ selectedLog.member?.nickname || '未知' }}</el-descriptions-item>
          <el-descriptions-item label="操作類型">{{ selectedLog.action }}</el-descriptions-item>
          <el-descriptions-item label="狀態">
            <el-tag :type="getStatusType(selectedLog.status)">{{ selectedLog.status }}</el-tag>
          </el-descriptions-item>
          <el-descriptions-item label="IP地址">{{ selectedLog.ip }}</el-descriptions-item>
          <el-descriptions-item label="目標類型">{{ selectedLog.targetType || '無' }}</el-descriptions-item>
          <el-descriptions-item label="目標ID">{{ selectedLog.targetId || '無' }}</el-descriptions-item>
          <el-descriptions-item label="描述" :span="2">{{ selectedLog.description }}</el-descriptions-item>
          <el-descriptions-item label="用戶代理" :span="2">{{ selectedLog.userAgent }}</el-descriptions-item>
        </el-descriptions>

        <div v-if="selectedLog.member" class="member-info">
          <h3>會員資訊</h3>
          <el-descriptions :column="2" border>
            <el-descriptions-item label="會員ID">{{ selectedLog.member.memberId }}</el-descriptions-item>
            <el-descriptions-item label="暱稱">{{ selectedLog.member.nickname }}</el-descriptions-item>
            <el-descriptions-item label="電子郵件">{{ selectedLog.member.email }}</el-descriptions-item>
            <el-descriptions-item label="電話">{{ selectedLog.member.phone || '未提供' }}</el-descriptions-item>
          </el-descriptions>
        </div>
      </div>
      <template #footer>
        <span class="dialog-footer">
          <el-button @click="dialogVisible = false">關閉</el-button>
        </span>
      </template>
    </el-dialog>
  </div>
</template>

<script setup>
import { ref, reactive, onMounted, onBeforeUnmount, nextTick } from 'vue';
import api from '@/api/api';
import { View } from '@element-plus/icons-vue';
import * as echarts from 'echarts';
import { format } from 'date-fns';
import { saveAs } from 'file-saver';
import ExcelJS from 'exceljs';
import { ElMessage } from 'element-plus';

const loading = ref(false);
const logs = ref([]);
const availableActions = ref([]);
const stats = ref(null);
const filters = reactive({
  memberId: null,
  action: null,
  status: null,
});
const dateRange = ref(null);
const pagination = reactive({
  currentPage: 1,
  pageSize: 20,
  totalCount: 0,
  totalPages: 0,
});
const dialogVisible = ref(false);
const selectedLog = ref(null);
const charts = {
  dailyChart: null,
  actionChart: null,
};
const dailyChart = ref(null);
const actionChart = ref(null);
const actionLegend = ref(null);

const dateShortcuts = [
  {
    text: '最近一週',
    value: () => {
      const end = new Date();
      const start = new Date();
      start.setTime(start.getTime() - 3600 * 1000 * 24 * 7);
      return [start, end];
    },
  },
  {
    text: '最近一個月',
    value: () => {
      const end = new Date();
      const start = new Date();
      start.setTime(start.getTime() - 3600 * 1000 * 24 * 30);
      return [start, end];
    },
  },
  {
    text: '最近三個月',
    value: () => {
      const end = new Date();
      const start = new Date();
      start.setTime(start.getTime() - 3600 * 1000 * 24 * 90);
      return [start, end];
    },
  },
];

const fetchLogs = async () => {
  loading.value = true;
  try {
    const params = {
      page: pagination.currentPage,
      pageSize: pagination.pageSize,
    };

    if (filters.memberId) {
      params.memberId = filters.memberId;
    }

    if (filters.action) {
      params.action = filters.action;
    }

    if (filters.status) {
      params.status = filters.status;
    }

    if (dateRange.value && dateRange.value.length === 2) {
      params.startDate = dateRange.value[0];
      params.endDate = dateRange.value[1];
    }

    const response = await api.get('/admin/member-logs', { params });
    logs.value = response.data.logs;
    Object.assign(pagination, response.data.pagination);
  } catch (error) {
    console.error('獲取會員日誌失敗:', error);
    ElMessage.error('獲取會員日誌失敗，請稍後再試');
  } finally {
    loading.value = false;
  }
};

const fetchAvailableActions = async () => {
  try {
    const response = await api.get('/admin/member-logs/actions');
    availableActions.value = response.data;
  } catch (error) {
    console.error('獲取操作類型列表失敗:', error);
  }
};

const fetchStats = async () => {
  try {
    const params = {};
    if (dateRange.value && dateRange.value.length === 2) {
      params.startDate = dateRange.value[0];
      params.endDate = dateRange.value[1];
    }

    const response = await api.get('/admin/member-logs/stats', { params });
    stats.value = response.data;

    nextTick(() => {
      initCharts();
    });
  } catch (error) {
    console.error('獲取統計資訊失敗:', error);
  }
};

const viewLogDetails = async (log) => {
  try {
    const response = await api.get(`/admin/member-logs/${log.logId}`);
    selectedLog.value = response.data;
    dialogVisible.value = true;
  } catch (error) {
    console.error('獲取日誌詳情失敗:', error);
    ElMessage.error('獲取日誌詳情失敗，請稍後再試');
  }
};

const handleSizeChange = (size) => {
  pagination.pageSize = size;
  fetchLogs();
};

const handleCurrentChange = (page) => {
  pagination.currentPage = page;
  fetchLogs();
};

const resetFilters = () => {
  filters.memberId = null;
  filters.action = null;
  filters.status = null;
  dateRange.value = null;
  pagination.currentPage = 1;
  fetchLogs();
  fetchStats();
};

const handleDialogClose = () => {
  dialogVisible.value = false;
  selectedLog.value = null;
};

const formatDate = (dateString) => {
  if (!dateString) return '';
  const date = new Date(dateString);
  return format(date, 'yyyy-MM-dd HH:mm:ss');
};

const getStatusType = (status) => {
  switch (status?.toLowerCase()) {
    case 'success':
      return 'success';
    case 'failed':
      return 'danger';
    case 'warning':
      return 'warning';
    default:
      return 'info';
  }
};

const initCharts = () => {
  if (!stats.value) return;

  nextTick(() => {
    initDailyChart();
    initActionChart();
  });
};

const initDailyChart = () => {
  if (charts.dailyChart) {
    charts.dailyChart.dispose();
  }

  const dailyChartDom = dailyChart.value;
  if (!dailyChartDom || !stats.value || !stats.value.dailyStats) return;

  charts.dailyChart = echarts.init(dailyChartDom);

  const dates = Object.keys(stats.value.dailyStats).sort();
  const counts = dates.map(date => stats.value.dailyStats[date]);

  const option = {
    tooltip: {
      trigger: 'axis',
      axisPointer: {
        type: 'shadow'
      }
    },
    grid: {
      left: '3%',
      right: '4%',
      bottom: '3%',
      containLabel: true
    },
    xAxis: {
      type: 'category',
      data: dates,
      axisLabel: {
        rotate: 45,
        interval: Math.floor(dates.length / 10)
      }
    },
    yAxis: {
      type: 'value'
    },
    series: [
      {
        name: '操作數量',
        type: 'line',
        data: counts,
        smooth: true,
        lineStyle: {
          width: 3,
          color: '#409EFF'
        },
        areaStyle: {
          color: {
            type: 'linear',
            x: 0,
            y: 0,
            x2: 0,
            y2: 1,
            colorStops: [
              {
                offset: 0,
                color: 'rgba(64, 158, 255, 0.5)'
              },
              {
                offset: 1,
                color: 'rgba(64, 158, 255, 0.1)'
              }
            ]
          }
        }
      }
    ]
  };

  charts.dailyChart.setOption(option);
};

const initActionChart = () => {
  if (charts.actionChart) {
    charts.actionChart.dispose();
  }

  const actionChartDom = actionChart.value;
  const legendDom = actionLegend.value;
  if (!actionChartDom || !legendDom || !stats.value || !stats.value.actionStats) return;

  charts.actionChart = echarts.init(actionChartDom);

  const actionStats = stats.value.actionStats;
  const data = Object.keys(actionStats).map(key => ({
    name: key,
    value: actionStats[key]
  }));

  const pieOption = {
    tooltip: {
      trigger: 'item',
      formatter: '{a} <br/>{b}: {c} ({d}%)'
    },
    series: [
      {
        name: '操作類型',
        type: 'pie',
        radius: ['40%', '70%'],
        center: ['50%', '50%'],
        avoidLabelOverlap: false,
        itemStyle: {
          borderRadius: 10,
          borderColor: '#fff',
          borderWidth: 2
        },
        label: {
          show: false
        },
        emphasis: {
          label: {
            show: true,
            fontSize: '16',
            fontWeight: 'bold'
          }
        },
        labelLine: {
          show: false
        },
        data: data
      }
    ]
  };

  charts.actionChart.setOption(pieOption);

  const legendHtml = document.createElement('div');
  legendHtml.className = 'custom-legend';
  legendHtml.style.padding = '10px';
  legendHtml.style.overflowY = 'auto';
  legendHtml.style.maxHeight = '100%';

  const titleElement = document.createElement('h4');
  titleElement.textContent = '操作類型圖例';
  titleElement.style.marginBottom = '10px';
  titleElement.style.fontWeight = 'bold';
  legendHtml.appendChild(titleElement);

  data.forEach((item, index) => {
    const legendItem = document.createElement('div');
    legendItem.style.display = 'flex';
    legendItem.style.alignItems = 'center';
    legendItem.style.marginBottom = '8px';
    legendItem.style.cursor = 'pointer';

    const colors = [
      '#5470c6', '#91cc75', '#fac858', '#ee6666', '#73c0de',
      '#3ba272', '#fc8452', '#9a60b4', '#ea7ccc', '#c23531',
      '#2f4554', '#61a0a8', '#d48265', '#749f83', '#ca8622'
    ];
    const colorIndex = index % colors.length;

    const colorBlock = document.createElement('span');
    colorBlock.style.display = 'inline-block';
    colorBlock.style.width = '12px';
    colorBlock.style.height = '12px';
    colorBlock.style.backgroundColor = colors[colorIndex];
    colorBlock.style.marginRight = '8px';

    const textLabel = document.createElement('span');
    textLabel.textContent = `${item.name}: ${item.value} (${((item.value / data.reduce((sum, d) => sum + d.value, 0)) * 100).toFixed(1)}%)`;
    textLabel.style.flex = '1';
    textLabel.style.overflow = 'hidden';
    textLabel.style.textOverflow = 'ellipsis';

    legendItem.appendChild(colorBlock);
    legendItem.appendChild(textLabel);

    legendItem.addEventListener('click', () => {
      const chartInstance = charts.actionChart;
      chartInstance.dispatchAction({
        type: 'highlight',
        seriesIndex: 0,
        dataIndex: index
      });

      data.forEach((_, i) => {
        if (i !== index) {
          chartInstance.dispatchAction({
            type: 'downplay',
            seriesIndex: 0,
            dataIndex: i
          });
        }
      });
    });

    legendItem.addEventListener('mouseenter', () => {
      legendItem.style.backgroundColor = '#f5f7fa';
    });

    legendItem.addEventListener('mouseleave', () => {
      legendItem.style.backgroundColor = 'transparent';
    });

    legendHtml.appendChild(legendItem);
  });

  legendDom.innerHTML = '';
  legendDom.appendChild(legendHtml);
};

const resizeCharts = () => {
  if (charts.dailyChart) {
    charts.dailyChart.resize();
  }
  if (charts.actionChart) {
    charts.actionChart.resize();
  }
};

const disposeCharts = () => {
  if (charts.dailyChart) {
    charts.dailyChart.dispose();
    charts.dailyChart = null;
  }
  if (charts.actionChart) {
    charts.actionChart.dispose();
    charts.actionChart = null;
  }
};

const exportToExcel = async () => {
  if (!logs.value || logs.value.length === 0) {
    ElMessage.warning('沒有可匯出的數據');
    return;
  }

  const workbook = new ExcelJS.Workbook();
  const worksheet = workbook.addWorksheet('會員操作日誌');

  worksheet.columns = [
    { header: '日誌ID', key: 'logId', width: 15 },
    { header: '會員ID', key: 'memberId', width: 15 },
    { header: '會員名稱', key: 'memberName', width: 20 },
    { header: '操作類型', key: 'action', width: 15 },
    { header: '描述', key: 'description', width: 30 },
    { header: 'IP地址', key: 'ip', width: 15 },
    { header: '狀態', key: 'status', width: 10 },
    { header: '時間', key: 'createdAt', width: 20 }
  ];

  logs.value.forEach(log => {
    worksheet.addRow({
      logId: log.logId,
      memberId: log.memberId,
      memberName: log.memberName,
      action: log.action,
      description: log.description,
      ip: log.ip,
      status: log.status,
      createdAt: formatDate(log.createdAt)
    });
  });

  worksheet.getRow(1).font = { bold: true };
  worksheet.getRow(1).fill = {
    type: 'pattern',
    pattern: 'solid',
    fgColor: { argb: 'FFE0E0E0' }
  };

  const fileName = `會員操作日誌_${format(new Date(), 'yyyyMMdd_HHmmss')}.xlsx`;
  const buffer = await workbook.xlsx.writeBuffer();
  const data = new Blob([buffer], { type: 'application/vnd.openxmlformats-officedocument.spreadsheetml.sheet' });
  saveAs(data, fileName);

  ElMessage.success('匯出成功');
};

onMounted(() => {
  fetchAvailableActions();
  fetchLogs();
  fetchStats();
  window.addEventListener('resize', resizeCharts);
});

onBeforeUnmount(() => {
  window.removeEventListener('resize', resizeCharts);
  disposeCharts();
});

</script>

<style scoped>
.admin-log-monitoring {
  padding: 20px;
}

.page-title {
  margin-bottom: 20px;
  font-size: 24px;
  color: #303133;
}

.filter-section {
  background-color: #f5f7fa;
  padding: 20px;
  border-radius: 4px;
  margin-bottom: 20px;
}

.filter-row {
  display: flex;
  margin-bottom: 15px;
}

.filter-row:last-child {
  margin-bottom: 0;
}

.filter-item {
  margin-right: 20px;
  flex: 1;
}

.filter-item label {
  display: block;
  margin-bottom: 5px;
  font-weight: bold;
}

.date-range {
  flex: 2;
}

.filter-actions {
  display: flex;
  align-items: flex-end;
}

.stats-section {
  margin-bottom: 20px;
}

.stats-card {
  height: 120px;
}

.stats-card-content {
  display: flex;
  align-items: center;
  height: 100%;
}

.stats-icon {
  font-size: 48px;
  color: #409EFF;
  margin-right: 20px;
}

.stats-info {
  flex: 1;
}

.stats-title {
  font-size: 14px;
  color: #909399;
}

.stats-value {
  font-size: 24px;
  font-weight: bold;
  color: #303133;
  margin-top: 5px;
}

.charts-section {
  margin-bottom: 20px;
}

.chart-card {
  margin-bottom: 20px;
}

.chart-header {
  display: flex;
  justify-content: space-between;
  align-items: center;
}

.chart-container {
  height: 300px;
}

.action-chart-container {
  display: flex;
  flex-direction: row;
  justify-content: space-between;
}

.pie-chart-container {
  width: 60%;
  height: 100%;
}

.legend-container {
  width: 40%;
  height: 100%;
  overflow-y: auto;
  padding-left: 10px;
}

.chart {
  width: 100%;
  height: 100%;
}

.logs-table-section {
  margin-bottom: 20px;
}

.table-header {
  display: flex;
  justify-content: space-between;
  align-items: center;
}

.pagination-container {
  margin-top: 20px;
  text-align: right;
}

.log-details {
  margin-bottom: 20px;
}

.member-info {
  margin-top: 20px;
}

.member-info h3 {
  margin-bottom: 15px;
  font-size: 18px;
  color: #303133;
}
</style>