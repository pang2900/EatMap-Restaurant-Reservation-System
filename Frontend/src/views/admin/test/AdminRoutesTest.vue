<template>
  <div class="admin-routes-test">
    <h2>管理員路由測試頁面</h2>
    <p>測試所有新增的管理員功能路由</p>

    <div class="test-sections">
      <!-- 用戶管理測試 -->
      <div class="test-section">
        <h3>用戶管理功能</h3>
        <div class="test-buttons">
          <el-button @click="testRoute('AdminUserManagement')" type="primary">
            用戶列表
          </el-button>
          <el-button @click="testRoute('AdminUserManagement')" type="success">
            用戶管理
          </el-button>
          <el-button @click="testRoute('AdminRoleManagement')" type="warning">
            角色權限管理
          </el-button>
        </div>
      </div>

      <!-- 系統管理測試 -->
      <div class="test-section">
        <h3>系統管理功能</h3>
        <div class="test-buttons">
          <el-button @click="testRoute('AdminSystemSettings')" type="primary">
            系統設定
          </el-button>
          <el-button @click="testRoute('AdminNotificationManagement')" type="success">
            通知管理
          </el-button>
          <el-button @click="testRoute('AdminSystemLogs')" type="warning">
            會員操作日誌
          </el-button>
          <el-button @click="testRoute('AdminSystemMonitoring')" type="info">
            系統監控
          </el-button>
        </div>
      </div>

      <!-- 餐廳管理測試 -->
      <div class="test-section">
        <h3>餐廳管理功能</h3>
        <div class="test-buttons">
          <el-button @click="testRoute('AdminRestaurantManagement')" type="primary">
            餐廳列表
          </el-button>
          <el-button @click="testRoute('AdminRestaurantApproval')" type="success">
            餐廳審核
          </el-button>
        </div>
      </div>

      <!-- 報表分析測試 -->
      <div class="test-section">
        <h3>報表分析功能</h3>
        <div class="test-buttons">
          <el-button @click="testRoute('AdminUserReports')" type="primary">
            用戶報表
          </el-button>
          <el-button @click="testRoute('AdminReservationReports')" type="success">
            預約報表
          </el-button>
          <el-button @click="testRoute('AdminRevenueReports')" type="warning">
            營收報表
          </el-button>
          <el-button @click="testRoute('AdminSystemReports')" type="info">
            系統報表
          </el-button>
        </div>
      </div>
    </div>

    <!-- 測試結果 -->
    <div class="test-results" v-if="testResults.length > 0">
      <h3>測試結果</h3>
      <div class="result-list">
        <div 
          v-for="result in testResults" 
          :key="result.route"
          class="result-item"
          :class="{ success: result.success, error: !result.success }"
        >
          <i :class="result.success ? 'fas fa-check-circle' : 'fas fa-times-circle'"></i>
          <span>{{ result.route }}: {{ result.message }}</span>
        </div>
      </div>
    </div>

    <!-- API 測試 -->
    <div class="api-test-section">
      <h3>API 測試</h3>
      <div class="api-buttons">
        <el-button @click="testMemberAPI" type="primary" :loading="apiTesting.member">
          測試會員管理 API
        </el-button>
        <el-button @click="testRoleAPI" type="success" :loading="apiTesting.role">
          測試角色管理 API
        </el-button>
        <el-button @click="testNotificationAPI" type="warning" :loading="apiTesting.notification">
          測試通知模板 API
        </el-button>
      </div>
    </div>

    <!-- API 測試結果 -->
    <div class="api-results" v-if="apiResults.length > 0">
      <h3>API 測試結果</h3>
      <div class="result-list">
        <div 
          v-for="result in apiResults" 
          :key="result.api"
          class="result-item"
          :class="{ success: result.success, error: !result.success }"
        >
          <i :class="result.success ? 'fas fa-check-circle' : 'fas fa-times-circle'"></i>
          <span>{{ result.api }}: {{ result.message }}</span>
        </div>
      </div>
    </div>
  </div>
</template>

<script setup>
import { ref, reactive } from 'vue';
import { useRouter } from 'vue-router';
import { ElMessage } from 'element-plus';
import api from '@/api/api';

const router = useRouter();

// 響應式資料
const testResults = ref([]);
const apiResults = ref([]);
const apiTesting = reactive({
  member: false,
  role: false,
  notification: false
});

// 方法
const testRoute = (routeName) => {
  try {
    router.push({ name: routeName });
    testResults.value.push({
      route: routeName,
      success: true,
      message: '路由導航成功'
    });
    ElMessage.success(`成功導航到 ${routeName}`);
  } catch (error) {
    testResults.value.push({
      route: routeName,
      success: false,
      message: `路由導航失敗: ${error.message}`
    });
    ElMessage.error(`導航失敗: ${error.message}`);
  }
};

const testMemberAPI = async () => {
  apiTesting.member = true;
  try {
    // 測試會員列表 API
    const response = await api.get('/AdminMember', {
      params: { pageNumber: 1, pageSize: 10 }
    });
    
    apiResults.value.push({
      api: '會員管理 API',
      success: true,
      message: `成功獲取 ${response.data.totalCount || 0} 筆會員資料`
    });
    ElMessage.success('會員管理 API 測試成功');
  } catch (error) {
    apiResults.value.push({
      api: '會員管理 API',
      success: false,
      message: `API 調用失敗: ${error.message}`
    });
    ElMessage.error('會員管理 API 測試失敗');
  } finally {
    apiTesting.member = false;
  }
};

const testRoleAPI = async () => {
  apiTesting.role = true;
  try {
    // 測試角色列表 API
    const response = await api.get('/admin/roles');
    
    apiResults.value.push({
      api: '角色管理 API',
      success: true,
      message: `成功獲取 ${response.data.data?.length || 0} 個角色`
    });
    ElMessage.success('角色管理 API 測試成功');
  } catch (error) {
    apiResults.value.push({
      api: '角色管理 API',
      success: false,
      message: `API 調用失敗: ${error.message}`
    });
    ElMessage.error('角色管理 API 測試失敗');
  } finally {
    apiTesting.role = false;
  }
};

const testNotificationAPI = async () => {
  apiTesting.notification = true;
  try {
    // 測試通知模板 API
    const response = await api.get('/admin/notification-templates');
    
    apiResults.value.push({
      api: '通知模板 API',
      success: true,
      message: `成功獲取 ${response.data.data?.length || 0} 個模板`
    });
    ElMessage.success('通知模板 API 測試成功');
  } catch (error) {
    apiResults.value.push({
      api: '通知模板 API',
      success: false,
      message: `API 調用失敗: ${error.message}`
    });
    ElMessage.error('通知模板 API 測試失敗');
  } finally {
    apiTesting.notification = false;
  }
};
</script>

<style scoped>
.admin-routes-test {
  padding: 20px;
  max-width: 1000px;
  margin: 0 auto;
}

.admin-routes-test h2 {
  color: #2c3e50;
  margin-bottom: 10px;
}

.admin-routes-test p {
  color: #7f8c8d;
  margin-bottom: 30px;
}

.test-sections {
  margin-bottom: 40px;
}

.test-section {
  background: white;
  padding: 20px;
  border-radius: 8px;
  box-shadow: 0 2px 4px rgba(0,0,0,0.1);
  margin-bottom: 20px;
}

.test-section h3 {
  color: #2c3e50;
  margin-bottom: 15px;
  border-bottom: 2px solid #3498db;
  padding-bottom: 5px;
}

.test-buttons {
  display: flex;
  flex-wrap: wrap;
  gap: 10px;
}

.test-results,
.api-results {
  background: white;
  padding: 20px;
  border-radius: 8px;
  box-shadow: 0 2px 4px rgba(0,0,0,0.1);
  margin-bottom: 20px;
}

.test-results h3,
.api-results h3 {
  color: #2c3e50;
  margin-bottom: 15px;
}

.result-list {
  max-height: 300px;
  overflow-y: auto;
}

.result-item {
  display: flex;
  align-items: center;
  gap: 10px;
  padding: 10px;
  border-radius: 4px;
  margin-bottom: 5px;
}

.result-item.success {
  background: #d5f4e6;
  color: #27ae60;
}

.result-item.error {
  background: #fadbd8;
  color: #e74c3c;
}

.api-test-section {
  background: white;
  padding: 20px;
  border-radius: 8px;
  box-shadow: 0 2px 4px rgba(0,0,0,0.1);
  margin-bottom: 20px;
}

.api-test-section h3 {
  color: #2c3e50;
  margin-bottom: 15px;
}

.api-buttons {
  display: flex;
  flex-wrap: wrap;
  gap: 10px;
}

@media (max-width: 768px) {
  .admin-routes-test {
    padding: 15px;
  }
  
  .test-buttons,
  .api-buttons {
    flex-direction: column;
  }
  
  .test-buttons .el-button,
  .api-buttons .el-button {
    width: 100%;
  }
}
</style>