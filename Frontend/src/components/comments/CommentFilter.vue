<template>
    <div class="filter-bar">
      <el-select v-model="sortKey" placeholder="排序方式" @change="emitChange" style="width: 160px;">
        <el-option label="日期新到舊" value="date-desc" />
        <el-option label="日期舊到新" value="date-asc" />
        <el-option label="環境星數高到低" value="env-star-desc" />
        <el-option label="環境星數低到高" value="env-star-asc" />
        <el-option label="餐點星數高到低" value="food-star-desc" />
        <el-option label="餐點星數低到高" value="food-star-asc" />
        <el-option label="服務星數高到低" value="service-star-desc" />
        <el-option label="服務星數低到高" value="service-star-asc" />
        <!-- 移除總星數排序選項 -->
      </el-select>
      <el-input
        v-model="keyword"
        placeholder="搜尋關鍵字"
        style="width: 200px; margin-left: 16px"
        @input="emitChange"
        clearable
      />
      <el-select v-model="statusFilter" placeholder="審核狀態" @change="emitChange" style="width: 140px;">
        <el-option label="全部" value="" />
        <el-option label="已上架" value="null" />
        <el-option label="已下架" value="false" />
        <el-option label="待審核" value="true" />
      </el-select>
    </div>
</template>

<script setup>
import { ref } from 'vue'
const sortKey = ref('date-desc')
const keyword = ref('')
const statusFilter = ref('')
const emit = defineEmits(['change'])
const emitChange = () => {
  emit('change', { 
    sortKey: sortKey.value, 
    keyword: keyword.value, 
    statusFilter: statusFilter.value === 'null' ? null : statusFilter.value === 'true' ? true : statusFilter.value === 'false' ? false : null
  })
}
</script>

<style scoped>
.filter-bar {
  display: flex;
  align-items: center;
  margin-bottom: 24px;
  gap: 12px;
}
</style> 