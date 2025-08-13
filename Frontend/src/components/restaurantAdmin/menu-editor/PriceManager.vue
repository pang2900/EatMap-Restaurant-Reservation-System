<template>
  <div class="price-manager">
    <h3>價格管理</h3>
    <div class="price-controls">
      <div class="bulk-actions">
        <select v-model="bulkAction">
          <option value="">選擇批量操作</option>
          <option value="increase">批量漲價</option>
          <option value="decrease">批量降價</option>
          <option value="set">設定固定價格</option>
        </select>
        <input v-model="bulkValue" type="number" step="0.01" placeholder="金額或百分比" />
        <button @click="applyBulkAction">套用</button>
      </div>
    </div>
    <div class="price-list">
      <div v-for="item in menuItems" :key="item.id" class="price-item">
        <span class="item-name">{{ item.name }}</span>
        <div class="price-input">
          <input 
            v-model="item.price" 
            type="number" 
            step="0.01" 
            @change="updatePrice(item.id, item.price)"
          />
        </div>
      </div>
    </div>
  </div>
</template>

<script setup>
import { ref } from 'vue'

// 價格管理器組件
defineProps({
  menuItems: Array
})

const bulkAction = ref('')
const bulkValue = ref(0)

const emit = defineEmits(['update-price', 'bulk-update'])

const updatePrice = (itemId, price) => {
  emit('update-price', { itemId, price })
}

const applyBulkAction = () => {
  if (bulkAction.value && bulkValue.value) {
    emit('bulk-update', {
      action: bulkAction.value,
      value: bulkValue.value
    })
  }
}
</script>

<style scoped>
.price-manager {
  padding: 1rem;
}

.bulk-actions {
  display: flex;
  gap: 0.5rem;
  margin: 1rem 0;
  padding: 1rem;
  border: 1px solid #e5e7eb;
  border-radius: 0.5rem;
  background: #f9fafb;
}

.bulk-actions select,
.bulk-actions input {
  padding: 0.5rem;
  border: 1px solid #d1d5db;
  border-radius: 0.25rem;
}

.price-list {
  display: flex;
  flex-direction: column;
  gap: 0.5rem;
}

.price-item {
  display: flex;
  justify-content: space-between;
  align-items: center;
  padding: 0.75rem;
  border: 1px solid #e5e7eb;
  border-radius: 0.25rem;
  background: white;
}

.item-name {
  flex: 1;
}

.price-input input {
  width: 100px;
  padding: 0.25rem;
  border: 1px solid #d1d5db;
  border-radius: 0.25rem;
  text-align: right;
}
</style>