<template>
  <div class="menu-item-editor">
    <BaseForm @submit="handleSubmit">
      <FormField label="菜品名稱" :error="errors.name">
        <input v-model="form.name" type="text" />
      </FormField>
      <FormField label="價格" :error="errors.price">
        <input v-model="form.price" type="number" step="0.01" />
      </FormField>
      <FormField label="描述" :error="errors.description">
        <textarea v-model="form.description" rows="3"></textarea>
      </FormField>
      <FormField label="分類" :error="errors.category">
        <select v-model="form.category">
          <option value="">請選擇分類</option>
          <option v-for="category in categories" :key="category.id" :value="category.id">
            {{ category.name }}
          </option>
        </select>
      </FormField>
      <FormActions>
        <button type="submit">保存</button>
        <button type="button" @click="handleCancel">取消</button>
      </FormActions>
    </BaseForm>
  </div>
</template>

<script setup>
import { reactive } from 'vue'
import BaseForm from '@/components/common/forms/BaseForm.vue'
import FormField from '@/components/common/forms/FormField.vue'
import FormActions from '@/components/common/forms/FormActions.vue'

// 菜品編輯器組件
defineProps({
  categories: Array
})

const form = reactive({
  name: '',
  price: 0,
  description: '',
  category: ''
})

const errors = reactive({})

const emit = defineEmits(['submit', 'cancel'])

const handleSubmit = () => {
  emit('submit', form)
}

const handleCancel = () => {
  emit('cancel')
}
</script>

<style scoped>
.menu-item-editor {
  max-width: 500px;
}

input, select, textarea {
  width: 100%;
  padding: 0.5rem;
  border: 1px solid #d1d5db;
  border-radius: 0.25rem;
}

textarea {
  resize: vertical;
}
</style>