<template>
  <div class="connection-test">
    <el-card class="test-card">
      <template #header>
        <div class="card-header">
          <span>🔧 API 連接測試</span>
          <el-button type="primary" @click="runTests">執行測試</el-button>
        </div>
      </template>
      
      <div class="test-results">
        <div v-for="(result, index) in testResults" :key="index" class="test-result">
          <el-tag :type="result.success ? 'success' : 'danger'">
            {{ result.success ? '✅' : '❌' }} {{ result.name }}
          </el-tag>
          <div class="result-details">
            <p><strong>時間:</strong> {{ result.timestamp }}</p>
            <p><strong>狀態:</strong> {{ result.status }}</p>
            <p><strong>訊息:</strong> {{ result.message }}</p>
            <div v-if="result.details" class="result-data">
              <strong>詳細資訊:</strong>
              <pre>{{ JSON.stringify(result.details, null, 2) }}</pre>
            </div>
          </div>
        </div>
      </div>
      
      <div class="config-info">
        <h3>🔧 當前配置</h3>
        <ul>
          <li><strong>前端端口:</strong> {{ window.location.port }}</li>
          <li><strong>API 基礎 URL:</strong> {{ apiBaseUrl }}</li>
          <li><strong>代理目標:</strong> {{ proxyTarget }}</li>
          <li><strong>完整 API URL:</strong> {{ fullApiUrl }}</li>
        </ul>
      </div>
    </el-card>
  </div>
</template>

<script setup>
import { ref, computed } from 'vue';
import { ElMessage } from 'element-plus';
import { testApiConnection } from '@/utils/apiTest';
import { detectBackendPort, autoConfigureBackend } from '@/utils/backendDetection';
import api from '@/api/api';

const testResults = ref([]);
    const apiBaseUrl = import.meta.env.VITE_API_BASEURL || '/api';
    const proxyTarget = import.meta.env.VITE_PROXY_TARGET || '/api';
const fullApiUrl = computed(() => `${window.location.origin}${apiBaseUrl}/AdminMember`);

const addTestResult = (name, success, status, message, details = null) => {
  testResults.value.unshift({
    name,
    success,
    status,
    message,
    details,
    timestamp: new Date().toLocaleString()
  });
};

const runTests = async () => {
  testResults.value = [];
  ElMessage.info('開始執行 API 連接測試...');
  
  // 測試 0: 後端端點檢測
  try {
    const detection = await detectBackendPort();
    addTestResult(
      '後端端點檢測',
      detection.success,
      detection.success ? 'SUCCESS' : 'FAILED',
      detection.message,
      {
        detectedEndpoint: detection.endpoint,
        allTestedEndpoints: ['/api', '/api/v1', '/api/v2']
      }
    );
  } catch (error) {
    addTestResult('後端端點檢測', false, 'ERROR', error.message);
  }
  
  // 測試 1: 基本連接測試
  try {
    const result = await testApiConnection();
    if (result.success) {
      addTestResult(
        '基本 API 連接',
        true,
        'SUCCESS',
        'API 連接成功',
        {
          responseStructure: result.data ? Object.keys(result.data) : [],
          hasSuccess: !!result.data?.success,
          hasData: !!result.data?.data
        }
      );
    } else {
      addTestResult('基本 API 連接', false, 'FAILED', result.error);
    }
  } catch (error) {
    addTestResult('基本 API 連接', false, 'ERROR', error.message);
  }
  
  // 測試 2: 直接 axios 測試
  try {
    const response = await api.get('/AdminMember?pageNumber=1&pageSize=1');
    addTestResult(
      '直接 Axios 調用',
      true,
      response.status,
      '直接調用成功',
      {
        status: response.status,
        statusText: response.statusText,
        dataStructure: response.data ? Object.keys(response.data) : [],
        fullResponse: response.data
      }
    );
  } catch (error) {
    addTestResult(
      '直接 Axios 調用',
      false,
      error.response?.status || 'ERROR',
      error.message,
      {
        errorType: error.response ? 'HTTP_ERROR' : 'NETWORK_ERROR',
        responseData: error.response?.data,
        requestConfig: {
          url: error.config?.url,
          baseURL: error.config?.baseURL,
          method: error.config?.method
        }
      }
    );
  }
  
  // 測試 3: 網路連通性測試
  try {
    const response = await fetch(`${window.location.origin}/api/AdminMember?pageNumber=1&pageSize=1`);
    addTestResult(
      'Fetch API 測試',
      response.ok,
      response.status,
      response.ok ? 'Fetch 調用成功' : `HTTP ${response.status} ${response.statusText}`,
      {
        status: response.status,
        statusText: response.statusText,
        headers: Object.fromEntries(response.headers.entries())
      }
    );
  } catch (error) {
    addTestResult('Fetch API 測試', false, 'ERROR', error.message);
  }
  
  ElMessage.success('API 連接測試完成！');
};
</script>

<style scoped>
.connection-test {
  padding: 20px;
}

.test-card {
  max-width: 1000px;
  margin: 0 auto;
}

.card-header {
  display: flex;
  justify-content: space-between;
  align-items: center;
}

.test-results {
  margin: 20px 0;
}

.test-result {
  margin-bottom: 20px;
  padding: 15px;
  border: 1px solid #e4e7ed;
  border-radius: 8px;
  background-color: #fafafa;
}

.result-details {
  margin-top: 10px;
  font-size: 14px;
}

.result-data {
  margin-top: 10px;
}

.result-data pre {
  background-color: #f5f5f5;
  padding: 10px;
  border-radius: 4px;
  font-size: 12px;
  max-height: 300px;
  overflow-y: auto;
}

.config-info {
  margin-top: 30px;
  padding: 20px;
  background-color: #f0f9ff;
  border-radius: 8px;
}

.config-info ul {
  list-style-type: none;
  padding: 0;
}

.config-info li {
  margin: 10px 0;
  padding: 5px 0;
  border-bottom: 1px solid #e0e7ff;
}
</style>