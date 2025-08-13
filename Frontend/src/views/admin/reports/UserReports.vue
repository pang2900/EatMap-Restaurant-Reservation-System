<template>
  <div class="user-reports">
    <div class="page-header">
      <h1>用戶報表</h1>
      <p class="text-muted">用戶統計和行為分析</p>
    </div>

    <!-- 統計卡片 -->
    <div class="stats-overview">
      <div class="row">
        <div class="col-md-3">
          <div class="stat-card">
            <div class="card">
              <div class="card-body text-center">
                <i class="fas fa-users fa-2x text-primary mb-2"></i>
                <h3>{{ userStats.totalUsers }}</h3>
                <p class="text-muted">總用戶數</p>
                <small class="text-success">
                  <i class="fas fa-arrow-up"></i>
                  +{{ userStats.newUsersToday }} 今日新增
                </small>
              </div>
            </div>
          </div>
        </div>
        <div class="col-md-3">
          <div class="stat-card">
            <div class="card">
              <div class="card-body text-center">
                <i class="fas fa-user-check fa-2x text-success mb-2"></i>
                <h3>{{ userStats.activeUsers }}</h3>
                <p class="text-muted">活躍用戶</p>
                <small class="text-info">
                  過去7天內活動
                </small>
              </div>
            </div>
          </div>
        </div>
        <div class="col-md-3">
          <div class="stat-card">
            <div class="card">
              <div class="card-body text-center">
                <i class="fas fa-user-clock fa-2x text-warning mb-2"></i>
                <h3>{{ userStats.tempUsers }}</h3>
                <p class="text-muted">臨時用戶</p>
                <small class="text-warning">
                  待轉換為正式用戶
                </small>
              </div>
            </div>
          </div>
        </div>
        <div class="col-md-3">
          <div class="stat-card">
            <div class="card">
              <div class="card-body text-center">
                <i class="fas fa-user-times fa-2x text-danger mb-2"></i>
                <h3>{{ userStats.blockedUsers }}</h3>
                <p class="text-muted">封鎖用戶</p>
                <small class="text-danger">
                  需要處理的問題用戶
                </small>
              </div>
            </div>
          </div>
        </div>
      </div>
    </div>

    <!-- 用戶註冊趨勢 -->
    <div class="registration-section">
      <div class="card">
        <div class="card-header">
          <h4>用戶註冊趨勢</h4>
          <div class="chart-controls">
            <select v-model="chartPeriod" @change="updateChart" class="form-select form-select-sm">
              <option value="7">過去7天</option>
              <option value="30">過去30天</option>
              <option value="90">過去90天</option>
            </select>
          </div>
        </div>
        <div class="card-body">

          
          <div class="registration-stats mb-3">
            <div class="row">
              <div class="col-md-4">
                <div class="stat-item text-center">
                  <h5>{{ registrationTrend.length > 0 ? registrationTrend.reduce((sum, item) => sum + item.count, 0) : 0 }}</h5>
                  <p class="text-muted">過去{{ chartPeriod }}天註冊</p>
                </div>
              </div>
              <div class="col-md-4">
                <div class="stat-item text-center">
                  <h5>{{ registrationTrend.length > 0 ? Math.round(registrationTrend.reduce((sum, item) => sum + item.count, 0) / parseInt(chartPeriod)) : 0 }}</h5>
                  <p class="text-muted">日均註冊數</p>
                </div>
              </div>
              <div class="col-md-4">
                <div class="stat-item text-center">
                  <h5>{{ registrationTrend.length > 0 ? Math.max(...registrationTrend.map(item => item.count)) : 0 }}</h5>
                  <p class="text-muted">單日最高註冊</p>
                </div>
              </div>
            </div>
          </div>
          <div class="table-responsive">
            <table class="table table-sm">
              <thead>
                <tr>
                  <th>日期</th>
                  <th>註冊數量</th>
                  <th>進度條</th>
                </tr>
              </thead>
              <tbody>
                <tr v-if="registrationTrend.length === 0">
                  <td colspan="3" class="text-center text-muted">暫無註冊數據</td>
                </tr>
                <tr v-for="item in registrationTrend.slice(-10)" :key="item.date">
                  <td>{{ item.date }}</td>
                  <td>{{ item.count }}</td>
                  <td>
                    <div class="progress" style="height: 8px;">
                      <div class="progress-bar bg-info" 
                           :style="{ width: registrationTrend.length > 0 ? ((item.count / Math.max(...registrationTrend.map(i => i.count))) * 100) + '%' : '0%' }">
                      </div>
                    </div>
                  </td>
                </tr>
              </tbody>
            </table>
          </div>
        </div>
      </div>
    </div>

    <!-- 用戶等級分布 -->
    <div class="level-distribution-section">
      <div class="card">
        <div class="card-header">
          <h4>用戶等級分布</h4>
        </div>
        <div class="card-body">

          
          <div class="table-responsive">
            <table class="table table-sm">
              <thead>
                <tr>
                  <th>等級</th>
                  <th>用戶數量</th>
                  <th>佔比</th>
                  <th>進度條</th>
                </tr>
              </thead>
              <tbody>
                <tr v-if="levelDistribution.length === 0">
                  <td colspan="4" class="text-center text-muted">暫無等級分布數據</td>
                </tr>
                <tr v-for="level in levelDistribution" :key="level.level">
                  <td>
                    <span class="badge bg-primary">Lv.{{ level.level }}</span>
                  </td>
                  <td>{{ level.count }}</td>
                  <td>{{ userStats.totalUsers > 0 ? ((level.count / userStats.totalUsers) * 100).toFixed(1) : 0 }}%</td>
                  <td>
                    <div class="progress" style="height: 8px;">
                      <div class="progress-bar bg-primary" 
                           :style="{ width: userStats.totalUsers > 0 ? ((level.count / userStats.totalUsers) * 100) + '%' : '0%' }">
                      </div>
                    </div>
                  </td>
                </tr>
              </tbody>
            </table>
          </div>
        </div>
      </div>
    </div>

    <!-- 最活躍用戶 -->
    <div class="active-users-section">
      <div class="card">
        <div class="card-header">
          <h4>最活躍用戶（按預約次數排序）</h4>
        </div>
        <div class="card-body">
          <div class="table-responsive">
            <table class="table table-sm">
              <thead>
                <tr>
                  <th>用戶</th>
                  <th>等級</th>
                  <th>預約次數</th>
                  <th>最後登入</th>
                </tr>
              </thead>
              <tbody>
                <tr v-for="user in topActiveUsers" :key="user.id">
                  <td>
                    <strong>{{ user.nickname }}</strong>
                  </td>
                  <td>
                    <span class="badge bg-primary">Lv.{{ user.level }}</span>
                  </td>
                  <td>
                    <span class="badge bg-success">{{ user.reservationCount }}</span>
                  </td>
                  <td>{{ formatDate(user.lastActivity) }}</td>
                </tr>
              </tbody>
            </table>
          </div>
        </div>
      </div>
    </div>

    <!-- 報表導出 -->
    <div class="export-section">
      <div class="card">
        <div class="card-header">
          <h4>報表導出</h4>
        </div>
        <div class="card-body">
          <div class="row">
            <div class="col-md-6">
              <div class="export-options">
                <h6>選擇導出內容：</h6>
                <div class="form-check">
                  <input class="form-check-input" type="checkbox" v-model="exportOptions.userList" id="exportUserList">
                  <label class="form-check-label" for="exportUserList">用戶列表</label>
                </div>
                <div class="form-check">
                  <input class="form-check-input" type="checkbox" v-model="exportOptions.statistics" id="exportStats">
                  <label class="form-check-label" for="exportStats">統計數據</label>
                </div>
                <div class="form-check">
                  <input class="form-check-input" type="checkbox" v-model="exportOptions.behavior" id="exportBehavior">
                  <label class="form-check-label" for="exportBehavior">行為分析</label>
                </div>
              </div>
            </div>
            <div class="col-md-6">
              <div class="export-actions">
                <h6>導出格式：</h6>
                <div class="btn-group" role="group">
                  <button type="button" class="btn btn-outline-primary" @click="exportReport('excel')" :disabled="exporting">
                    <i class="fas fa-file-excel me-1"></i>
                    Excel
                  </button>
                  <button type="button" class="btn btn-outline-info" @click="exportReport('csv')" :disabled="exporting">
                    <i class="fas fa-file-csv me-1"></i>
                    CSV
                  </button>
                </div>
              </div>
            </div>
          </div>
        </div>
      </div>
    </div>
  </div>
</template>

<script setup>
import { ref, reactive, onMounted } from 'vue'
import { ElMessage } from 'element-plus'
import api from '@/api/api'

// 響應式數據
const chartPeriod = ref('30')
const exporting = ref(false)
const userStats = ref({
  totalUsers: 0,
  newUsersToday: 0,
  activeUsers: 0,
  tempUsers: 0,
  blockedUsers: 0
})

const topActiveUsers = ref([])
const levelDistribution = ref([])
const registrationTrend = ref([])

const exportOptions = reactive({
  userList: true,
  statistics: true,
  behavior: false
})

// 生命週期
onMounted(() => {
  loadUserReports()
})

// 方法
const loadUserReports = async () => {
  try {
    // 載入用戶統計
    await loadUserStats()
    await loadActiveUsers()
    await loadLevelDistribution()
    await loadRegistrationTrend()
  } catch (error) {
    console.error('載入用戶報表失敗:', error)
    ElMessage.error('載入用戶報表失敗')
  }
}

const loadUserStats = async () => {
  try {
    const response = await api.get('/admin/reports/users/overview')
    if (response.data.success) {
      userStats.value = response.data.data
    }
  } catch (error) {
    console.error('載入用戶統計失敗:', error)
    ElMessage.error('載入用戶統計失敗')
  }
}

const loadActiveUsers = async () => {
  try {
    const response = await api.get('/admin/reports/users/top-active-users', {
      params: { limit: 10 }
    })
    if (response.data.success) {
      topActiveUsers.value = response.data.data.map(user => ({
        id: user.memberId,
        nickname: user.nickname,
        level: user.level,
        reservationCount: user.reservationCount,
        lastActivity: user.lastLoginDate,
        avatar: user.avatar
      }))
    }
  } catch (error) {
    console.error('載入活躍用戶失敗:', error)
    ElMessage.error('載入活躍用戶失敗')
  }
}

const loadLevelDistribution = async () => {
  try {
    const response = await api.get('/admin/reports/users/level-distribution')
    console.log('等級分布 API 響應:', response.data) // 調試用
    if (response.data.success) {
      levelDistribution.value = response.data.data
      console.log('等級分布數據:', levelDistribution.value) // 調試用
    }
  } catch (error) {
    console.error('載入等級分布失敗:', error)
    ElMessage.error('載入等級分布失敗')
  }
}

const loadRegistrationTrend = async () => {
  try {
    const response = await api.get('/admin/reports/users/registration-trend', {
      params: { days: parseInt(chartPeriod.value) }
    })
    console.log('註冊趨勢 API 響應:', response.data) // 調試用
    if (response.data.success) {
      registrationTrend.value = response.data.data
      console.log('註冊趨勢數據:', registrationTrend.value) // 調試用
      console.log('註冊趨勢數據長度:', registrationTrend.value.length) // 調試用
      console.log('前3筆數據:', registrationTrend.value.slice(0, 3)) // 調試用
    }
  } catch (error) {
    console.error('載入註冊趨勢失敗:', error)
    ElMessage.error('載入註冊趨勢失敗')
  }
}

const updateChart = async () => {
  // 根據選擇的時間範圍更新圖表
  await loadRegistrationTrend()
}

const exportReport = async (format) => {
  try {
    exporting.value = true
    ElMessage.info(`正在導出 ${format.toUpperCase()} 格式報表...`)
    
    const response = await api.post('/admin/reports/users/export', {
      includeUserList: exportOptions.userList,
      includeStatistics: exportOptions.statistics,
      includeBehavior: exportOptions.behavior,
      format: format
    })
    
    if (response.data.success) {
      // 將數據轉換為 CSV 格式並下載
      if (format === 'csv') {
        downloadCSV(response.data.data, 'user_report.csv')
      } else if (format === 'excel') {
        downloadExcel(response.data.data, 'user_report.xlsx')
      }
      ElMessage.success(`${format.toUpperCase()} 報表導出成功`)
    }
  } catch (error) {
    console.error('導出報表失敗:', error)
    ElMessage.error('導出報表失敗')
  } finally {
    exporting.value = false
  }
}

const downloadCSV = (data, filename) => {
  if (!data || data.length === 0) return
  
  // 生成 CSV 內容
  const headers = ['會員ID', '暱稱', '等級', '註冊日期', '最後登入', '類型', '狀態', '預約次數']
  const csvContent = [
    headers.join(','),
    ...data.map(row => [
      row.memberId,
      `"${row.nickname}"`,
      row.level,
      row.registerDate?.split('T')[0] || '',
      row.lastLoginDate?.split('T')[0] || '',
      row.isTemp ? '臨時' : '正式',
      row.statusText,
      row.reservationCount
    ].join(','))
  ].join('\n')
  
  // 創建下載連結
  const blob = new Blob(['\ufeff' + csvContent], { type: 'text/csv;charset=utf-8;' })
  const link = document.createElement('a')
  const url = URL.createObjectURL(blob)
  link.setAttribute('href', url)
  link.setAttribute('download', filename)
  link.style.visibility = 'hidden'
  document.body.appendChild(link)
  link.click()
  document.body.removeChild(link)
}

const downloadExcel = (data, filename) => {
  // 簡化版本，實際應該使用 xlsx 庫
  downloadCSV(data, filename.replace('.xlsx', '.csv'))
}

const formatDate = (date) => {
  if (!date) return '-';
  // 直接從 ISO 格式字串中提取日期部分，避免時區轉換問題
  return date.split('T')[0];
};
</script>

<style scoped>
.user-reports {
  padding: 20px;
}

.page-header {
  margin-bottom: 30px;
}

.stats-overview,
.registration-section,
.level-distribution-section,
.active-users-section,
.export-section {
  margin-bottom: 30px;
}

.stat-card .card {
  border-radius: 8px;
  box-shadow: 0 2px 4px rgba(0,0,0,0.1);
  transition: transform 0.2s;
}

.stat-card .card:hover {
  transform: translateY(-2px);
}

.card {
  border-radius: 8px;
  box-shadow: 0 2px 4px rgba(0,0,0,0.1);
}

.card-header {
  display: flex;
  justify-content: space-between;
  align-items: center;
}

.chart-controls .form-select {
  width: auto;
}

.registration-stats .stat-item {
  padding: 15px;
  background: #f8f9fa;
  border-radius: 8px;
}

.export-options .form-check {
  margin-bottom: 10px;
}

.export-actions {
  display: flex;
  flex-direction: column;
  justify-content: center;
}

@media (max-width: 768px) {
  .user-reports {
    padding: 10px;
  }
  
  .card-header {
    flex-direction: column;
    align-items: flex-start;
    gap: 10px;
  }
}
</style>