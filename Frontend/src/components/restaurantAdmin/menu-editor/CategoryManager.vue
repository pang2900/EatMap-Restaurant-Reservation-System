<template>
  <div class="category-manager">
    <h3>菜單分類管理</h3>
    <div class="category-form">
      <input v-model="newCategoryName" placeholder="新增分類名稱" />
      <button @click="addCategory">新增</button>
    </div>
    <div class="category-list">
      <div v-for="category in categories" :key="category.id" class="category-item">
        <span>{{ category.name }}</span>
        <div class="category-actions">
          <button @click="editCategory(category)">編輯</button>
          <button @click="deleteCategory(category.id)">刪除</button>
        </div>
      </div>
    </div>
  </div>
</template>

<script setup>
import { ref } from 'vue'

// 分類管理器組件
defineProps({
  categories: Array
})

const newCategoryName = ref('')

const emit = defineEmits(['add', 'edit', 'delete'])

const addCategory = () => {
  if (newCategoryName.value.trim()) {
    emit('add', { name: newCategoryName.value.trim() })
    newCategoryName.value = ''
  }
}

const editCategory = (category) => {
  emit('edit', category)
}

const deleteCategory = (categoryId) => {
  emit('delete', categoryId)
}
</script>

<style scoped>
.category-manager {
  padding: 1rem;
}

.category-form {
  display: flex;
  gap: 0.5rem;
  margin: 1rem 0;
}

.category-form input {
  flex: 1;
  padding: 0.5rem;
  border: 1px solid #d1d5db;
  border-radius: 0.25rem;
}

.category-list {
  display: flex;
  flex-direction: column;
  gap: 0.5rem;
}

.category-item {
  display: flex;
  justify-content: space-between;
  align-items: center;
  padding: 0.75rem;
  border: 1px solid #e5e7eb;
  border-radius: 0.25rem;
  background: white;
}

.category-actions {
  display: flex;
  gap: 0.5rem;
}

button {
  padding: 0.25rem 0.5rem;
  border: 1px solid #d1d5db;
  border-radius: 0.25rem;
  cursor: pointer;
  font-size: 0.875rem;
}
</style>