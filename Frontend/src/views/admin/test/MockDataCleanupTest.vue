<template>
  <div class="mock-cleanup-test">
    <div class="page-header">
      <h2>Mock 數據清理測試</h2>
      <p class="description">
        此頁面用於測試清理 Mock 數據後的 API 連接狀況
      </p>
    </div>

    <div class="test-controls">
      <el-button 
        type="primary" 
        @click="runAllTests" 
        :loading="testing"
        icon="el-icon-refresh"
      >
        執行所有測試
      </el-button>
      <el-button 
        @click="clearResults"
        :disabled="!testResults"
      >
        清除結果
      </el-button>
    </div>

    <!-- 測試結果概覽 -->
    <div v-if="testResults" class="test-summary">
      <el-card>
        <template #header>
          <div class="card-header">
            <span>測試結果概覽</span>
            <el-tag 
              :type="testResults.summary.failed === 0 ? 'success' : 'danger'"
              size="large"
            >
              {{ testResults.summary.passed }}/{{ testResults.summary.total }} 通過
            </el-tag>
          </div>
        </template>
        
        <div class="summary-stats">
          <div class="stat-item">
            <div class="stat-value">{{ testResults.summary.total }}</div>
            <div class="stat-label">總測試數</div>
          </div>
          <div class="stat-item success">
            <div class="stat-value">{{ testResults.summary.passed }}</div>
            <div class="stat-label">通過</div>
          </div>
          <div class="stat-item danger">
            <div class="stat-value">{{ testResults.summary.failed }}</div>
            <div class="stat-label">失敗</div>
          </div>
        </div>
        
        <div class="test-time">
          測試時間: {{ formatTime(testResults.timestamp) }}
        </div>
      </el-card>
    </div>

    <!-- 詳細測試結果 -->
    <div v-if="testResults" class="test-details">
      <el-card>
        <template #header>
          <span>詳細測試結果</span>
        </template>
        
        <div class="test-categories">
          <!-- 餐廳管理員 API 測試 -->
          <div class="category-section">
            <h3>🏪 餐廳管理員 API</h3>
            <div class="test-items">
              <div 
                v-for="test in getTestsByCategory('restaurant')" 
                :key="`restaurant-${test.testName}`"
                class="test-item"
                :class="{ success: test.success, failed: !test.success }"
              >
                <div class="test-info">
                  <div class="test-name">
                    <i :class="test.success ? 'el-icon-check' : 'el-icon-close'"></i>
                    {{ getTestDisplayName(test.testName) }}
                  </div>
                  <div v-if="test.error" class="test-error">
                    錯誤: {{ test.error }}
                  </div>
                  <div v-if="test.hasData" class="test-data">
                    ✓ 有數據返回
                  </div>
                </div>
              </div>
            </div>
          </div>

          <!-- 會員管理 API 測試 -->
          <div class="category-section">
            <h3>👥 會員管理 API</h3>
            <div class="test-items">
              <div 
                v-for="test in getTestsByCategory('member')" 
                :key="`member-${test.testName}`"
                class="test-item"
                :class="{ success: test.success, failed: !test.success }"
              >
                <div class="test-info">
                  <div class="test-name">
                    <i :class="test.success ? 'el-icon-check' : 'el-icon-close'"></i>
                    {{ getTestDisplayName(test.testName) }}
                  </div>
                  <div v-if="test.error" class="test-error">
                    錯誤: {{ test.error }}
                  </div>
                  <div v-if="test.hasData" class="test-data">
                    ✓ 有數據返回
                  </div>
                </div>
              </div>
            </div>
          </div>
        </div>
      </el-card>
    </div>

    <!-- 建議和說明 -->
    <div class="recommendations">
      <el-card>
        <template #header>
          <span>💡 清理說明和建議</span>
        </template>
        
        <div class="cleanup-info">
          <h4>已清理的 Mock 數據檔案：</h4>
          <ul>
            <li><code>src/stores/modules/restaurantAdmin/tables.js</code> - 桌位管理</li>
            <li><code>src/stores/modules/restaurantAdmin/staff.js</code> - 員工管理</li>
            <li><code>src/stores/modules/restaurantAdmin/analytics.js</code> - 分析數據</li>
          </ul>

          <h4>需要的後端 API 端點：</h4>
          <div class="api-endpoints">
            <div class="endpoint-group">
              <h5>桌位管理</h5>
              <ul>
                <li><code>GET /restaurant-admin/tables</code></li>
                <li><code>GET /restaurant-admin/tables/{id}</code></li>
                <li><code>POST /restaurant-admin/tables</code></li>
                <li><code>PUT /restaurant-admin/tables/{id}</code></li>
                <li><code>DELETE /restaurant-admin/tables/{id}</code></li>
              </ul>
            </div>
            
            <div class="endpoint-group">
              <h5>員工管理</h5>
              <ul>
                <li><code>GET /restaurant-admin/staff</code></li>
                <li><code>GET /restaurant-admin/staff/{id}</code></li>
                <li><code>POST /restaurant-admin/staff</code></li>
                <li><code>PUT /restaurant-admin/staff/{id}</code></li>
                <li><code>DELETE /restaurant-admin/staff/{id}</code></li>
              </ul>
            </div>
            
            <div class="endpoint-group">
              <h5>分析數據</h5>
              <ul>
                <li><code>GET /restaurant-admin/analytics/revenue</code></li>
                <li><code>GET /restaurant-admin/analytics/reservations</code></li>
                <li><code>GET /restaurant-admin/analytics/customers</code></li>
                <li><code>GET /restaurant-admin/analytics/menu</code></li>
                <li><code>GET /restaurant-admin/analytics/operational</code></li>
              </ul>
            </div>
          </div>

          <h4>下一步行動：</h4>
          <ol>
            <li>確保後端 API 端點已實作並可正常訪問</li>
            <li>檢查 API 響應格式是否符合前端期望</li>
            <li>測試所有功能是否正常運作</li>
            <li>更新相關文檔和測試案例</li>
          </ol>
        </div>
      </el-card>
    </div>
  </div>
</template>

<script setup>
import { ref } from 'vue'
import { ElMessage } from 'element-plus'
import { runFullAPITest } from '@/utils/apiTestHelper'

// 響應式數據
const testing = ref(false)
const testResults = ref(null)

// 測試顯示名稱映射
const testDisplayNames = {
  tables: '桌位管理 API',
  staff: '員工管理 API', 
  analytics: '分析數據 API',
  memberList: '會員列表 API',
  tempMembers: '臨時會員 API'
}

// 方法
const runAllTests = async () => {
  testing.value = true
  
  try {
    ElMessage.info('開始執行 API 測試...')
    const results = await runFullAPITest()
    testResults.value = results
    
    if (results.summary.failed === 0) {
      ElMessage.success(`所有測試通過！(${results.summary.passed}/${results.summary.total})`)
    } else {
      ElMessage.warning(`測試完成，${results.summary.failed} 項失敗`)
    }
  } catch (error) {
    console.error('測試執行失敗:', error)
    ElMessage.error('測試執行失敗: ' + error.message)
  } finally {
    testing.value = false
  }
}

const clearResults = () => {
  testResults.value = null
  ElMessage.info('測試結果已清除')
}

const getTestsByCategory = (category) => {
  if (!testResults.value) return []
  return testResults.value.details.filter(test => test.category === category)
}

const getTestDisplayName = (testName) => {
  return testDisplayNames[testName] || testName
}

const formatTime = (timestamp) => {
  return new Date(timestamp).toLocaleString('zh-TW')
}
</script>

<style scoped>
.mock-cleanup-test {
  padding: 20px;
  max-width: 1200px;
  margin: 0 auto;
}

.page-header {
  margin-bottom: 20px;
}

.page-header h2 {
  margin: 0 0 10px 0;
  color: #2c3e50;
}

.description {
  color: #666;
  margin: 0;
}

.test-controls {
  margin-bottom: 20px;
  display: flex;
  gap: 10px;
}

.test-summary {
  margin-bottom: 20px;
}

.card-header {
  display: flex;
  justify-content: space-between;
  align-items: center;
}

.summary-stats {
  display: flex;
  gap: 30px;
  margin-bottom: 15px;
}

.stat-item {
  text-align: center;
}

.stat-value {
  font-size: 24px;
  font-weight: bold;
  color: #2c3e50;
}

.stat-item.success .stat-value {
  color: #67c23a;
}

.stat-item.danger .stat-value {
  color: #f56c6c;
}

.stat-label {
  font-size: 12px;
  color: #666;
  margin-top: 5px;
}

.test-time {
  font-size: 12px;
  color: #999;
}

.test-details {
  margin-bottom: 20px;
}

.category-section {
  margin-bottom: 30px;
}

.category-section h3 {
  margin: 0 0 15px 0;
  color: #2c3e50;
  border-bottom: 2px solid #e4e7ed;
  padding-bottom: 5px;
}

.test-items {
  display: flex;
  flex-direction: column;
  gap: 10px;
}

.test-item {
  padding: 15px;
  border-radius: 6px;
  border: 1px solid #e4e7ed;
}

.test-item.success {
  background-color: #f0f9ff;
  border-color: #67c23a;
}

.test-item.failed {
  background-color: #fef0f0;
  border-color: #f56c6c;
}

.test-name {
  font-weight: bold;
  margin-bottom: 5px;
}

.test-name i {
  margin-right: 8px;
}

.test-item.success .test-name i {
  color: #67c23a;
}

.test-item.failed .test-name i {
  color: #f56c6c;
}

.test-error {
  color: #f56c6c;
  font-size: 12px;
  margin-top: 5px;
}

.test-data {
  color: #67c23a;
  font-size: 12px;
  margin-top: 5px;
}

.cleanup-info h4 {
  color: #2c3e50;
  margin: 20px 0 10px 0;
}

.cleanup-info ul {
  margin: 10px 0;
  padding-left: 20px;
}

.cleanup-info li {
  margin: 5px 0;
}

.cleanup-info code {
  background-color: #f5f5f5;
  padding: 2px 6px;
  border-radius: 3px;
  font-family: 'Courier New', monospace;
}

.api-endpoints {
  display: grid;
  grid-template-columns: repeat(auto-fit, minmax(300px, 1fr));
  gap: 20px;
  margin: 15px 0;
}

.endpoint-group h5 {
  color: #409eff;
  margin: 0 0 10px 0;
}

.endpoint-group ul {
  margin: 0;
  padding-left: 15px;
}

.endpoint-group li {
  margin: 3px 0;
  font-size: 13px;
}

@media (max-width: 768px) {
  .mock-cleanup-test {
    padding: 10px;
  }
  
  .summary-stats {
    flex-direction: column;
    gap: 15px;
  }
  
  .api-endpoints {
    grid-template-columns: 1fr;
  }
}
</style>