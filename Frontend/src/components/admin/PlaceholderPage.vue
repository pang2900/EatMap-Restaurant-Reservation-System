<template>
  <div class="placeholder-page">
    <div class="placeholder-content">
      <div class="placeholder-icon">
        <i class="fas fa-tools"></i>
      </div>
      <h2 class="placeholder-title">功能開發中</h2>
      <p class="placeholder-description">
        此功能正在開發中，敬請期待。
      </p>
      <div class="placeholder-info">
        <p class="text-muted">
          如有任何問題或建議，請聯繫系統管理員。
        </p>
      </div>
    </div>
  </div>
</template>

<script>
export default {
  name: 'PlaceholderPage',
  props: {
    title: {
      type: String,
      default: '功能開發中'
    },
    description: {
      type: String,
      default: '此功能正在開發中，敬請期待。'
    },
    icon: {
      type: String,
      default: 'fas fa-tools'
    }
  }
}
</script>

<style scoped>
.placeholder-page {
  display: flex;
  align-items: center;
  justify-content: center;
  min-height: 60vh;
  padding: 2rem;
}

.placeholder-content {
  text-align: center;
  max-width: 500px;
}

.placeholder-icon {
  font-size: 4rem;
  color: #6c757d;
  margin-bottom: 1.5rem;
}

.placeholder-title {
  font-size: 1.5rem;
  font-weight: 600;
  color: #495057;
  margin-bottom: 1rem;
}

.placeholder-description {
  font-size: 1rem;
  color: #6c757d;
  margin-bottom: 2rem;
  line-height: 1.6;
}

.placeholder-info {
  padding-top: 1rem;
  border-top: 1px solid #dee2e6;
}

.text-muted {
  color: #6c757d;
  font-size: 0.875rem;
}
</style>