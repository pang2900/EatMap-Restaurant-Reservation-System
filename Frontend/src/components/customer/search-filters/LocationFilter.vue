<template>
  <div class="location-filter">
    <label class="filter-label">地點</label>
    <div class="location-input">
      <input 
        v-model="searchLocation" 
        type="text" 
        placeholder="搜尋地點..."
        @input="handleLocationSearch"
      />
      <button @click="getCurrentLocation" class="location-button">
        📍 使用目前位置
      </button>
    </div>
    <div v-if="suggestions.length" class="location-suggestions">
      <div 
        v-for="suggestion in suggestions" 
        :key="suggestion.id"
        class="suggestion-item"
        @click="selectLocation(suggestion)"
      >
        {{ suggestion.name }}
      </div>
    </div>
  </div>
</template>

<script setup>
import { ref } from 'vue'

// 地點篩選器組件
const searchLocation = ref('')
const suggestions = ref([])

const emit = defineEmits(['location-selected'])

const handleLocationSearch = () => {
  // 搜尋地點建議邏輯
  if (searchLocation.value.length > 2) {
    // 模擬搜尋結果
    suggestions.value = [
      { id: 1, name: '台北市信義區' },
      { id: 2, name: '台北市大安區' },
      { id: 3, name: '台北市中山區' }
    ].filter(item => 
      item.name.includes(searchLocation.value)
    )
  } else {
    suggestions.value = []
  }
}

const selectLocation = (location) => {
  searchLocation.value = location.name
  suggestions.value = []
  emit('location-selected', location)
}

const getCurrentLocation = () => {
  if (navigator.geolocation) {
    navigator.geolocation.getCurrentPosition(
      (position) => {
        const { latitude, longitude } = position.coords
        emit('location-selected', { latitude, longitude, name: '目前位置' })
      },
      (error) => {
        console.error('無法取得位置:', error)
      }
    )
  }
}
</script>

<style scoped>
.location-filter {
  position: relative;
}

.filter-label {
  display: block;
  margin-bottom: 0.5rem;
  font-weight: 500;
  color: #374151;
}

.location-input {
  display: flex;
  gap: 0.5rem;
}

.location-input input {
  flex: 1;
  padding: 0.5rem;
  border: 1px solid #d1d5db;
  border-radius: 0.25rem;
}

.location-button {
  padding: 0.5rem 1rem;
  background: #3b82f6;
  color: white;
  border: none;
  border-radius: 0.25rem;
  cursor: pointer;
  font-size: 0.875rem;
  white-space: nowrap;
}

.location-suggestions {
  position: absolute;
  top: 100%;
  left: 0;
  right: 0;
  background: white;
  border: 1px solid #d1d5db;
  border-top: none;
  border-radius: 0 0 0.25rem 0.25rem;
  max-height: 200px;
  overflow-y: auto;
  z-index: 10;
}

.suggestion-item {
  padding: 0.75rem;
  cursor: pointer;
  border-bottom: 1px solid #f3f4f6;
}

.suggestion-item:hover {
  background: #f9fafb;
}

.suggestion-item:last-child {
  border-bottom: none;
}
</style>