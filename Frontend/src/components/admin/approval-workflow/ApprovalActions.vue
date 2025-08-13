<template>
  <div class="approval-actions">
    <button @click="handleApprove" class="approve-button">批准</button>
    <button @click="handleReject" class="reject-button">拒絕</button>
    <button @click="handleView" class="view-button">查看詳情</button>
  </div>
</template>

<script setup>
// 審核操作組件
const emit = defineEmits(['approve', 'reject', 'view'])

const handleApprove = () => {
  emit('approve')
}

const handleReject = () => {
  emit('reject')
}

const handleView = () => {
  emit('view')
}
</script>

<style scoped>
.approval-actions {
  display: flex;
  gap: 0.5rem;
}

button {
  padding: 0.5rem 1rem;
  border: 1px solid;
  border-radius: 0.25rem;
  cursor: pointer;
  font-size: 0.875rem;
}

.approve-button {
  background: #10b981;
  color: white;
  border-color: #10b981;
}

.reject-button {
  background: #ef4444;
  color: white;
  border-color: #ef4444;
}

.view-button {
  background: white;
  color: #374151;
  border-color: #d1d5db;
}
</style>