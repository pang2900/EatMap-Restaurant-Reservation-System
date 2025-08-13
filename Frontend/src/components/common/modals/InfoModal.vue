<template>
  <BaseModal :visible="visible" :title="title" @close="handleClose">
    <p>{{ message }}</p>
    <template #footer>
      <button @click="handleClose" class="ok-button">確定</button>
    </template>
  </BaseModal>
</template>

<script setup>
import BaseModal from './BaseModal.vue'

// 資訊彈窗組件
defineProps({
  visible: Boolean,
  title: String,
  message: String
})

const emit = defineEmits(['close'])

const handleClose = () => {
  emit('close')
}
</script>

<style scoped>
.ok-button {
  padding: 0.5rem 1rem;
  background: #3b82f6;
  color: white;
  border: 1px solid #3b82f6;
  border-radius: 0.25rem;
  cursor: pointer;
}
</style>