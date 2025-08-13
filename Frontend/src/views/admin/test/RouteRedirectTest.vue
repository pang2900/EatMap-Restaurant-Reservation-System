<template>
  <div class="route-redirect-test">
    <div class="page-header">
      <h1>路由重定向測試</h1>
      <p class="page-description">測試和驗證路由重定向功能的正確性</p>
    </div>

    <!-- 重定向配置概覽 -->
    <el-card class="section-card" shadow="hover">
      <template #header>
        <div class="card-header">
          <h2>重定向配置概覽</h2>
          <el-button type="primary" size="small" @click="refreshStats">
            <i class="fas fa-sync-alt"></i> 刷新
          </el-button>
        </div>
      </template>
      
      <div class="stats-grid">
        <div class="stat-item">
          <div class="stat-value">{{ redirectStats.totalConfigurations }}</div>
          <div class="stat-label">總配置數</div>
        </div>
        <div class="stat-item">
          <div class="stat-value">{{ redirectStats.activeRedirects }}</div>
          <div class="stat-label">活躍重定向</div>
        </div>
        <div class="stat-item">
          <div class="stat-value">{{ redirectStats.totalRedirects }}</div>
          <div class="stat-label">執行次數</div>
        </div>
        <div class="stat-item">
          <div class="stat-value">{{ Object.keys(redirectStats.redirectsByType).length }}</div>
          <div class="stat-label">重定向類型</div>
        </div>
      </div>
    </el-card>

    <!-- 重定向測試工具 -->
    <el-card class="section-card" shadow="hover">
      <template #header>
        <h2>重定向測試工具</h2>
      </template>
      
      <div class="test-form">
        <el-form :model="testForm" label-width="120px">
          <el-form-item label="測試路徑">
            <el-input 
              v-model="testForm.testPath" 
              placeholder="輸入要測試的路由路徑，例如：/admin/member-management"
              style="width: 400px;"
            />
            <el-button type="primary" @click="testRedirect" style="margin-left: 10px;">
              測試重定向
            </el-button>
          </el-form-item>
        </el-form>
        
        <div v-if="testResult" class="test-result">
          <el-alert 
            :type="testResult.hasRedirect ? 'success' : 'info'"
            :title="testResult.hasRedirect ? '找到重定向配置' : '無重定向配置'"
            :description="testResult.description"
            show-icon
          />
          
          <div v-if="testResult.hasRedirect" class="redirect-details">
            <h4>重定向詳情：</h4>
            <el-descriptions :column="2" border>
              <el-descriptions-item label="目標路徑">{{ testResult.config.target }}</el-descriptions-item>
              <el-descriptions-item label="目標路由名">{{ testResult.config.targetName || '無' }}</el-descriptions-item>
              <el-descriptions-item label="重定向類型">{{ testResult.config.type }}</el-descriptions-item>
              <el-descriptions-item label="重定向原因">{{ testResult.config.reason }}</el-descriptions-item>
              <el-descriptions-item label="描述" :span="2">{{ testResult.config.description }}</el-descriptions-item>
            </el-descriptions>
            
            <el-button type="success" @click="executeTestRedirect" style="margin-top: 10px;">
              <i class="fas fa-external-link-alt"></i> 執行重定向
            </el-button>
          </div>
        </div>
      </div>
    </el-card>

    <!-- 重定向配置列表 -->
    <el-card class="section-card" shadow="hover">
      <template #header>
        <div class="card-header">
          <h2>重定向配置列表</h2>
          <div class="header-actions">
            <el-select v-model="filterType" placeholder="按類型過濾" clearable style="width: 150px; margin-right: 10px;">
              <el-option label="永久重定向" value="permanent" />
              <el-option label="臨時重定向" value="temporary" />
              <el-option label="功能合併" value="merge" />
              <el-option label="結構重組" value="restructure" />
            </el-select>
            <el-button type="primary" size="small" @click="exportRedirectConfig">
              <i class="fas fa-download"></i> 導出配置
            </el-button>
          </div>
        </div>
      </template>
      
      <el-table :data="filteredRedirectConfigs" stripe>
        <el-table-column prop="path" label="原路徑" width="250" />
        <el-table-column prop="target" label="目標路徑" width="250" />
        <el-table-column prop="type" label="類型" width="120">
          <template #default="{ row }">
            <el-tag :type="getTypeTagType(row.type)">{{ getTypeLabel(row.type) }}</el-tag>
          </template>
        </el-table-column>
        <el-table-column prop="reason" label="原因" width="150">
          <template #default="{ row }">
            <el-tag type="info" size="small">{{ getReasonLabel(row.reason) }}</el-tag>
          </template>
        </el-table-column>
        <el-table-column prop="description" label="描述" min-width="200" />
        <el-table-column prop="implementedAt" label="實施日期" width="120" />
        <el-table-column label="操作" width="120">
          <template #default="{ row }">
            <el-button type="primary" size="small" @click="testSpecificRedirect(row.path)">
              測試
            </el-button>
          </template>
        </el-table-column>
      </el-table>
    </el-card>

    <!-- 重定向統計 -->
    <el-card class="section-card" shadow="hover">
      <template #header>
        <h2>重定向統計</h2>
      </template>
      
      <el-row :gutter="20">
        <el-col :span="12">
          <h4>按類型統計</h4>
          <div class="chart-container">
            <div v-for="(count, type) in redirectStats.redirectsByType" :key="type" class="stat-bar">
              <div class="stat-bar-label">{{ getTypeLabel(type) }}</div>
              <div class="stat-bar-container">
                <div 
                  class="stat-bar-fill" 
                  :style="{ width: `${(count / Math.max(...Object.values(redirectStats.redirectsByType))) * 100}%` }"
                ></div>
                <span class="stat-bar-value">{{ count }}</span>
              </div>
            </div>
          </div>
        </el-col>
        
        <el-col :span="12">
          <h4>按原因統計</h4>
          <div class="chart-container">
            <div v-for="(count, reason) in redirectStats.redirectsByReason" :key="reason" class="stat-bar">
              <div class="stat-bar-label">{{ getReasonLabel(reason) }}</div>
              <div class="stat-bar-container">
                <div 
                  class="stat-bar-fill" 
                  :style="{ width: `${(count / Math.max(...Object.values(redirectStats.redirectsByReason))) * 100}%` }"
                ></div>
                <span class="stat-bar-value">{{ count }}</span>
              </div>
            </div>
          </div>
        </el-col>
      </el-row>
    </el-card>

    <!-- 最近的重定向記錄 -->
    <el-card class="section-card" shadow="hover">
      <template #header>
        <div class="card-header">
          <h2>最近的重定向記錄</h2>
          <el-button type="primary" size="small" @click="refreshHistory">
            <i class="fas fa-history"></i> 刷新記錄
          </el-button>
        </div>
      </template>
      
      <el-table :data="recentRedirects" stripe>
        <el-table-column prop="timestamp" label="時間" width="180">
          <template #default="{ row }">
            {{ formatTimestamp(row.timestamp) }}
          </template>
        </el-table-column>
        <el-table-column prop="type" label="類型" width="120">
          <template #default="{ row }">
            <el-tag :type="getTypeTagType(row.type)" size="small">{{ getTypeLabel(row.type) }}</el-tag>
          </template>
        </el-table-column>
        <el-table-column prop="target" label="目標" width="200" />
        <el-table-column prop="reason" label="原因" width="150">
          <template #default="{ row }">
            <el-tag type="info" size="small">{{ getReasonLabel(row.reason) }}</el-tag>
          </template>
        </el-table-column>
      </el-table>
    </el-card>

    <!-- 驗證結果 -->
    <el-card class="section-card" shadow="hover">
      <template #header>
        <div class="card-header">
          <h2>配置驗證</h2>
          <el-button type="primary" size="small" @click="validateConfig">
            <i class="fas fa-check-circle"></i> 驗證配置
          </el-button>
        </div>
      </template>
      
      <div v-if="validationResult">
        <el-alert 
          :type="validationResult.isValid ? 'success' : 'error'"
          :title="validationResult.isValid ? '配置驗證通過' : '配置驗證失敗'"
          show-icon
        />
        
        <div v-if="validationResult.errors.length > 0" class="validation-errors">
          <h4>錯誤：</h4>
          <ul>
            <li v-for="error in validationResult.errors" :key="error" class="error-item">
              {{ error }}
            </li>
          </ul>
        </div>
        
        <div v-if="validationResult.warnings.length > 0" class="validation-warnings">
          <h4>警告：</h4>
          <ul>
            <li v-for="warning in validationResult.warnings" :key="warning" class="warning-item">
              {{ warning }}
            </li>
          </ul>
        </div>
      </div>
    </el-card>
  </div>
</template>

<script>
import { redirectManager } from '@/utils/routeRedirectManager'
import { RedirectType, RedirectReason } from '@/utils/routeRedirectManager'

export default {
  name: 'RouteRedirectTest',
  data() {
    return {
      redirectStats: {},
      testForm: {
        testPath: ''
      },
      testResult: null,
      filterType: '',
      recentRedirects: [],
      validationResult: null,
      redirectConfigs: []
    }
  },
  computed: {
    filteredRedirectConfigs() {
      if (!this.filterType) {
        return this.redirectConfigs
      }
      return this.redirectConfigs.filter(config => config.type === this.filterType)
    }
  },
  mounted() {
    this.loadData()
  },
  methods: {
    loadData() {
      this.refreshStats()
      this.refreshHistory()
      this.loadRedirectConfigs()
    },
    
    refreshStats() {
      this.redirectStats = redirectManager.getStats()
    },
    
    refreshHistory() {
      this.recentRedirects = redirectManager.getHistory(20)
    },
    
    loadRedirectConfigs() {
      // 從重定向管理器獲取配置
      const { DetailedRedirectConfig } = require('@/utils/routeRedirectManager')
      this.redirectConfigs = Object.entries(DetailedRedirectConfig).map(([path, config]) => ({
        path,
        ...config
      }))
    },
    
    testRedirect() {
      if (!this.testForm.testPath) {
        this.$message.warning('請輸入要測試的路徑')
        return
      }
      
      const redirectConfig = redirectManager.checkRedirect(this.testForm.testPath)
      
      if (redirectConfig) {
        this.testResult = {
          hasRedirect: true,
          config: redirectConfig,
          description: `路徑 "${this.testForm.testPath}" 將重定向到 "${redirectConfig.target}"`
        }
      } else {
        this.testResult = {
          hasRedirect: false,
          description: `路徑 "${this.testForm.testPath}" 沒有配置重定向`
        }
      }
    },
    
    executeTestRedirect() {
      if (this.testResult && this.testResult.hasRedirect) {
        const config = this.testResult.config
        if (config.targetName) {
          this.$router.push({ name: config.targetName })
        } else {
          this.$router.push(config.target)
        }
      }
    },
    
    testSpecificRedirect(path) {
      this.testForm.testPath = path
      this.testRedirect()
    },
    
    validateConfig() {
      this.validationResult = redirectManager.validateRedirectConfig()
    },
    
    exportRedirectConfig() {
      const report = redirectManager.generateReport()
      const dataStr = JSON.stringify(report, null, 2)
      const dataBlob = new Blob([dataStr], { type: 'application/json' })
      
      const link = document.createElement('a')
      link.href = URL.createObjectURL(dataBlob)
      link.download = `redirect-config-${new Date().toISOString().split('T')[0]}.json`
      link.click()
      
      this.$message.success('重定向配置已導出')
    },
    
    getTypeLabel(type) {
      const labels = {
        [RedirectType.PERMANENT]: '永久重定向',
        [RedirectType.TEMPORARY]: '臨時重定向',
        [RedirectType.MERGE]: '功能合併',
        [RedirectType.RESTRUCTURE]: '結構重組'
      }
      return labels[type] || type
    },
    
    getTypeTagType(type) {
      const tagTypes = {
        [RedirectType.PERMANENT]: 'danger',
        [RedirectType.TEMPORARY]: 'warning',
        [RedirectType.MERGE]: 'success',
        [RedirectType.RESTRUCTURE]: 'info'
      }
      return tagTypes[type] || 'info'
    },
    
    getReasonLabel(reason) {
      const labels = {
        [RedirectReason.ROUTE_RESTRUCTURE]: '路由重構',
        [RedirectReason.FEATURE_MERGE]: '功能合併',
        [RedirectReason.NAVIGATION_REORGANIZE]: '導覽重組',
        [RedirectReason.LEGACY_COMPATIBILITY]: '向後相容',
        [RedirectReason.URL_STANDARDIZATION]: 'URL標準化'
      }
      return labels[reason] || reason
    },
    
    formatTimestamp(timestamp) {
      return new Date(timestamp).toLocaleString('zh-TW')
    }
  }
}
</script>

<style scoped>
.route-redirect-test {
  padding: 20px;
}

.page-header {
  margin-bottom: 20px;
}

.page-header h1 {
  margin: 0 0 8px 0;
  color: #303133;
}

.page-description {
  margin: 0;
  color: #606266;
  font-size: 14px;
}

.section-card {
  margin-bottom: 20px;
}

.card-header {
  display: flex;
  justify-content: space-between;
  align-items: center;
}

.card-header h2 {
  margin: 0;
  font-size: 16px;
  color: #303133;
}

.header-actions {
  display: flex;
  align-items: center;
}

.stats-grid {
  display: grid;
  grid-template-columns: repeat(auto-fit, minmax(200px, 1fr));
  gap: 20px;
}

.stat-item {
  text-align: center;
  padding: 20px;
  background: #f8f9fa;
  border-radius: 8px;
}

.stat-value {
  font-size: 32px;
  font-weight: bold;
  color: #409eff;
  margin-bottom: 8px;
}

.stat-label {
  font-size: 14px;
  color: #606266;
}

.test-form {
  margin-bottom: 20px;
}

.test-result {
  margin-top: 20px;
}

.redirect-details {
  margin-top: 15px;
  padding: 15px;
  background: #f8f9fa;
  border-radius: 8px;
}

.redirect-details h4 {
  margin: 0 0 10px 0;
  color: #303133;
}

.chart-container {
  margin-top: 10px;
}

.stat-bar {
  margin-bottom: 15px;
}

.stat-bar-label {
  font-size: 14px;
  color: #606266;
  margin-bottom: 5px;
}

.stat-bar-container {
  position: relative;
  height: 24px;
  background: #f0f0f0;
  border-radius: 12px;
  overflow: hidden;
}

.stat-bar-fill {
  height: 100%;
  background: linear-gradient(90deg, #409eff, #67c23a);
  transition: width 0.3s ease;
}

.stat-bar-value {
  position: absolute;
  right: 8px;
  top: 50%;
  transform: translateY(-50%);
  font-size: 12px;
  color: #303133;
  font-weight: bold;
}

.validation-errors,
.validation-warnings {
  margin-top: 15px;
}

.validation-errors h4 {
  color: #f56c6c;
}

.validation-warnings h4 {
  color: #e6a23c;
}

.error-item {
  color: #f56c6c;
  margin-bottom: 5px;
}

.warning-item {
  color: #e6a23c;
  margin-bottom: 5px;
}
</style>