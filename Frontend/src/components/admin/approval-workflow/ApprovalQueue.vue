<template>
  <div class="approval-queue">
    <h3>待審核項目</h3>
    <div class="queue-list">
      <slot></slot>
    </div>
  </div>
</template>

<script setup>
// 審核佇列組件
</script>

<style scoped>
.approval-queue {
  padding: 1rem;
}

.queue-list {
  display: flex;
  flex-direction: column;
  gap: 1rem;
  margin-top: 1rem;
}
</style>