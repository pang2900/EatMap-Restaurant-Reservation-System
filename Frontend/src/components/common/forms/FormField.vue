<template>
  <div class="form-field">
    <label v-if="label" :for="fieldId" class="field-label">{{ label }}</label>
    <slot></slot>
    <div v-if="error" class="field-error">{{ error }}</div>
  </div>
</template>

<script setup>
// 表單欄位組件
defineProps({
  label: String,
  error: String,
  fieldId: String
})
</script>

<style scoped>
.form-field {
  margin-bottom: 1rem;
}

.field-label {
  display: block;
  margin-bottom: 0.5rem;
  font-weight: 500;
}

.field-error {
  color: #ef4444;
  font-size: 0.875rem;
  margin-top: 0.25rem;
}
</style>