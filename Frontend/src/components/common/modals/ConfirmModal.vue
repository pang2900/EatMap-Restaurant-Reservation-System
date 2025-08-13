<template>
  <BaseModal :visible="visible" :title="title" @close="handleCancel">
    <p>{{ message }}</p>
    <template #footer>
      <button @click="handleCancel" class="cancel-button">取消</button>
      <button @click="handleConfirm" class="confirm-button">確認</button>
    </template>
  </BaseModal>
</template>

<script setup>
import BaseModal from './BaseModal.vue'

// 確認彈窗組件
defineProps({
  visible: Boolean,
  title: String,
  message: String
})

const emit = defineEmits(['confirm', 'cancel'])

const handleConfirm = () => {
  emit('confirm')
}

const handleCancel = () => {
  emit('cancel')
}
</script>

<style scoped>
.cancel-button, .confirm-button {
  padding: 0.5rem 1rem;
  border: 1px solid #d1d5db;
  border-radius: 0.25rem;
  cursor: pointer;
  margin-left: 0.5rem;
}

.confirm-button {
  background: #ef4444;
  color: white;
  border-color: #ef4444;
}

.cancel-button {
  background: white;
}
</style>