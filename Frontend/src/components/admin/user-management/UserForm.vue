<template>
  <div class="user-form">
    <BaseForm @submit="handleSubmit">
      <FormField label="姓名" :error="errors.name">
        <input v-model="form.name" type="text" />
      </FormField>
      <FormField label="電子郵件" :error="errors.email">
        <input v-model="form.email" type="email" />
      </FormField>
      <FormField label="角色" :error="errors.role">
        <select v-model="form.role">
          <option value="CUSTOMER">訪客</option>
          <option value="MEMBER">會員</option>
          <option value="RESTAURANT_ADMIN">餐廳管理者</option>
          <option value="ADMIN">系統管理員</option>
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

// 用戶表單組件
const form = reactive({
  name: '',
  email: '',
  role: 'CUSTOMER'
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
.user-form {
  max-width: 500px;
}

input, select {
  width: 100%;
  padding: 0.5rem;
  border: 1px solid #d1d5db;
  border-radius: 0.25rem;
}
</style>