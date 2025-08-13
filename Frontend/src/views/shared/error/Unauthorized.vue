<template>
  <div class="unauthorized-page">
    <div class="error-container">
      <div class="error-icon">
        <el-icon :size="80">
          <Warning />
        </el-icon>
      </div>

      <h1 class="error-title">403 - 權限不足</h1>

      <p class="error-message">
        {{ errorMessage }}
      </p>

      <div class="error-actions">
        <el-button type="primary" @click="goHome">
          返回首頁
        </el-button>

        <el-button @click="goBack" v-if="canGoBack">
          返回上一頁
        </el-button>

        <el-button type="info" @click="contactSupport">
          聯繫客服
        </el-button>
      </div>

      <div class="error-details" v-if="showDetails">
        <el-collapse>
          <el-collapse-item title="錯誤詳情" name="details">
            <p><strong>請求路徑：</strong>{{ requestPath }}</p>
            <p><strong>需要權限：</strong>{{ requiredRole }}</p>
            <p><strong>當前權限：</strong>{{ (userRoles && userRoles.length > 0) ? userRoles.join(', ') : '無' }}</p>
            <p><strong>時間：</strong>{{ errorTime }}</p>
          </el-collapse-item>
        </el-collapse>
      </div>
    </div>
  </div>
</template>

<script setup>
import { ref, computed, onMounted } from 'vue';
import { useRouter, useRoute } from 'vue-router';
import { useAuthStore } from '@/stores/auth';
import { ElButton, ElCollapse, ElCollapseItem, ElMessage, ElIcon } from 'element-plus';
import { Warning } from '@element-plus/icons-vue';

const router = useRouter();
const route = useRoute();
const authStore = useAuthStore();

const showDetails = ref(false);
const errorTime = ref(new Date().toLocaleString());

const errorMessage = computed(() => {
  if (authStore.isAuthenticated) {
    return '您沒有權限訪問此頁面，請聯繫管理員或使用其他帳戶登入。';
  } else {
    return '請先登入以訪問此功能。';
  }
});

const requestPath = computed(() => route.fullPath);
const requiredRole = computed(() => route.meta?.role || route.meta?.roles?.join(', ') || '未知');
const userRoles = computed(() => authStore.userRoles || []);
const canGoBack = computed(() => window.history.length > 1);

const goHome = () => {
  router.push({ name: 'Home' });
};

const goBack = () => {
  router.go(-1);
};

const contactSupport = () => {
  ElMessage.info('客服功能開發中，請稍後再試');
};

onMounted(() => {
  // 在開發環境顯示詳細資訊
  showDetails.value = import.meta.env.DEV;
});
</script>

<style scoped>
.unauthorized-page {
  min-height: 100vh;
  display: flex;
  align-items: center;
  justify-content: center;
  background: linear-gradient(135deg, #f5f7fa 0%, #c3cfe2 100%);
  padding: 20px;
}

.error-container {
  text-align: center;
  max-width: 600px;
  background: white;
  padding: 40px;
  border-radius: 12px;
  box-shadow: 0 10px 30px rgba(0, 0, 0, 0.1);
}

.error-icon {
  color: #f56c6c;
  margin-bottom: 20px;
}

.error-title {
  font-size: 32px;
  color: #303133;
  margin-bottom: 16px;
  font-weight: 600;
}

.error-message {
  font-size: 16px;
  color: #606266;
  margin-bottom: 30px;
  line-height: 1.6;
}

.error-actions {
  display: flex;
  gap: 12px;
  justify-content: center;
  flex-wrap: wrap;
  margin-bottom: 30px;
}

.error-details {
  margin-top: 20px;
  text-align: left;
}

.error-details p {
  margin: 8px 0;
  font-size: 14px;
  color: #909399;
}

@media (max-width: 768px) {
  .error-container {
    padding: 30px 20px;
  }

  .error-title {
    font-size: 24px;
  }

  .error-actions {
    flex-direction: column;
    align-items: center;
  }

  .error-actions .el-button {
    width: 200px;
  }
}
</style>