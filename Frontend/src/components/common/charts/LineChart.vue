<template>
  <div class="line-chart">
    <canvas ref="chartCanvas"></canvas>
  </div>
</template>

<script setup>
import { ref, onMounted } from 'vue'

// 線圖組件
const chartCanvas = ref(null)

onMounted(() => {
  // 圖表初始化邏輯
})
</script>

<style scoped>
.line-chart {
  width: 100%;
  height: 300px;
}
</style>