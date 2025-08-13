<template>
  <div class="table-pagination">
    <button @click="prevPage" :disabled="currentPage <= 1">上一頁</button>
    <span>第 {{ currentPage }} 頁，共 {{ totalPages }} 頁</span>
    <button @click="nextPage" :disabled="currentPage >= totalPages">下一頁</button>
  </div>
</template>

<script setup>
// 表格分頁組件
const props = defineProps({
  currentPage: Number,
  totalPages: Number
})

const emit = defineEmits(['page-change'])

const prevPage = () => {
  if (props.currentPage > 1) {
    emit('page-change', props.currentPage - 1)
  }
}

const nextPage = () => {
  if (props.currentPage < props.totalPages) {
    emit('page-change', props.currentPage + 1)
  }
}
</script>

<style scoped>
.table-pagination {
  display: flex;
  justify-content: center;
  align-items: center;
  gap: 1rem;
  margin-top: 1rem;
}

button {
  padding: 0.5rem 1rem;
  border: 1px solid #d1d5db;
  background: white;
  cursor: pointer;
}

button:disabled {
  opacity: 0.5;
  cursor: not-allowed;
}
</style>