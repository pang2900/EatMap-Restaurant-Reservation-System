<template>
  <div class="approval-card">
    <div class="card-header">
      <h4>{{ title }}</h4>
      <span class="status-badge" :class="statusClass">{{ status }}</span>
    </div>
    <div class="card-content">
      <slot></slot>
    </div>
    <div class="card-actions">
      <slot name="actions"></slot>
    </div>
  </div>
</template>

<script setup>
import { computed } from 'vue'

// 審核卡片組件
const props = defineProps({
  title: String,
  status: String
})

const statusClass = computed(() => {
  return {
    'status-pending': props.status === 'PENDING',
    'status-approved': props.status === 'APPROVED',
    'status-rejected': props.status === 'REJECTED'
  }
})
</script>

<style scoped>
.approval-card {
  border: 1px solid #e5e7eb;
  border-radius: 0.5rem;
  padding: 1rem;
  background: white;
}

.card-header {
  display: flex;
  justify-content: space-between;
  align-items: center;
  margin-bottom: 1rem;
}

.status-badge {
  padding: 0.25rem 0.5rem;
  border-radius: 0.25rem;
  font-size: 0.875rem;
  font-weight: 500;
}

.status-pending {
  background: #fef3c7;
  color: #92400e;
}

.status-approved {
  background: #d1fae5;
  color: #065f46;
}

.status-rejected {
  background: #fee2e2;
  color: #991b1b;
}

.card-actions {
  display: flex;
  gap: 0.5rem;
  margin-top: 1rem;
}
</style>