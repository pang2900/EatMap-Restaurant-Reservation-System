<template>
  <div class="feedback-dashboard-page">
    <div class="page-header">
      <h1>系統反饋與監控</h1>
      <p class="page-description">
        監控系統使用情況、用戶行為分析和性能指標
      </p>
    </div>

    <!-- 反饋儀表板組件 -->
    <Suspense>
      <template #default>
        <FeedbackDashboard />
      </template>
      <template #fallback>
        <div class="loading-container">
          <el-skeleton :rows="5" animated />
        </div>
      </template>
    </Suspense>
  </div>
</template>

<script setup>
import { onMounted } from 'vue'
import FeedbackDashboard from '@/components/admin/feedback/FeedbackDashboard.vue'

// 簡化版本，移除可能有問題的 useFeedback
onMounted(() => {
  console.log('FeedbackDashboardPage mounted')
})
</script>

<style scoped lang="scss">
.feedback-dashboard-page {
  padding: 0;
}

.page-header {
  background: white;
  padding: 24px;
  border-radius: 8px;
  margin-bottom: 24px;
  box-shadow: 0 2px 8px rgba(0, 0, 0, 0.1);

  h1 {
    margin: 0 0 8px 0;
    font-size: 28px;
    font-weight: 600;
    color: #2c3e50;
  }

  .page-description {
    margin: 0;
    color: #6c757d;
    font-size: 16px;
    line-height: 1.5;
  }
}

.loading-container {
  background: white;
  padding: 24px;
  border-radius: 8px;
  box-shadow: 0 2px 8px rgba(0, 0, 0, 0.1);
}
</style>