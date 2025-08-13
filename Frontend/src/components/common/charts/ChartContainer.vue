<template>
  <div class="chart-container">
    <div v-if="title" class="chart-title">{{ title }}</div>
    <slot></slot>
  </div>
</template>

<script setup>
// 圖表容器組件
defineProps({
  title: String
})
</script>

<style scoped>
.chart-container {
  padding: 1rem;
  border: 1px solid #e5e7eb;
  border-radius: 0.5rem;
  background: white;
}

.chart-title {
  font-size: 1.125rem;
  font-weight: 600;
  margin-bottom: 1rem;
  text-align: center;
}
</style>