<template>
  <div class="bar-chart">
    <canvas ref="chartCanvas"></canvas>
  </div>
</template>

<script setup>
import { ref, onMounted } from 'vue'

// 柱狀圖組件
const chartCanvas = ref(null)

onMounted(() => {
  // 圖表初始化邏輯
})
</script>

<style scoped>
.bar-chart {
  width: 100%;
  height: 300px;
}
</style>