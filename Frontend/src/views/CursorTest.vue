<template>
  <div class="cursor-test">
    <div class="test-header">
      <h1>游標測試頁面</h1>
      <p>測試筷子游標的開關功能</p>
    </div>

    <div class="test-content">
      <div class="test-section">
        <h2>游標狀態</h2>
        <p>當前游標狀態: {{ isEnabled ? '雙筷子游標 🥢' : '系統游標 ↖️' }}</p>
        <div class="status-indicator" :class="{ active: isEnabled }">
          {{ isEnabled ? '筷子游標已啟用' : '系統游標已啟用' }}
        </div>
        
        <div class="control-buttons">
          <el-button 
            type="primary" 
            @click="enableCursor"
            :disabled="isEnabled"
          >
            啟用筷子游標
          </el-button>
          
          <el-button 
            type="default" 
            @click="disableCursor"
            :disabled="!isEnabled"
          >
            關閉筷子游標
          </el-button>
          
          <el-button 
            type="warning" 
            @click="toggleCursor"
          >
            切換游標
          </el-button>
        </div>
      </div>

      <div class="test-section">
        <h2>互動測試</h2>
        <div class="test-elements">
          <button class="test-button">普通按鈕</button>
          <a href="#" class="test-link">測試連結</a>
          <input type="text" placeholder="輸入框測試" class="test-input">
          <textarea placeholder="文字區域測試" class="test-textarea"></textarea>
        </div>
      </div>

      <div class="test-section">
        <h2>美食元素測試</h2>
        <div class="food-test-grid">
          <div class="restaurant-item test-food-item">
            <span class="food-emoji">🍜</span>
            <p>牛肉麵</p>
          </div>
          <div class="restaurant-item test-food-item">
            <span class="food-emoji">🍣</span>
            <p>壽司</p>
          </div>
          <div class="restaurant-item test-food-item">
            <span class="food-emoji">🍕</span>
            <p>披薩</p>
          </div>
        </div>
      </div>
    </div>
  </div>
</template>

<script>
import { computed } from 'vue'
import { useCursorStore } from '@/stores/cursor'
import { ElMessage } from 'element-plus'

export default {
  name: 'CursorTest',
  setup() {
    const cursorStore = useCursorStore()
    
    const isEnabled = computed(() => cursorStore.isChopsticksEnabled)
    
    const enableCursor = () => {
      cursorStore.enableChopsticks()
      ElMessage.success('筷子游標已啟用')
    }
    
    const disableCursor = () => {
      cursorStore.disableChopsticks()
      ElMessage.success('筷子游標已關閉')
    }
    
    const toggleCursor = () => {
      cursorStore.toggleChopsticks()
      ElMessage.success(`已切換到${isEnabled.value ? '筷子游標' : '系統游標'}`)
    }
    
    return {
      isEnabled,
      enableCursor,
      disableCursor,
      toggleCursor
    }
  }
}
</script>

<style scoped>
.cursor-test {
  max-width: 800px;
  margin: 0 auto;
  padding: 2rem;
}

.test-header {
  text-align: center;
  margin-bottom: 2rem;
}

.test-header h1 {
  color: #333;
  margin-bottom: 0.5rem;
}

.test-content {
  display: flex;
  flex-direction: column;
  gap: 2rem;
}

.test-section {
  background: white;
  padding: 1.5rem;
  border-radius: 12px;
  box-shadow: 0 2px 8px rgba(0, 0, 0, 0.1);
}

.test-section h2 {
  margin-bottom: 1rem;
  color: #333;
}

.control-buttons {
  display: flex;
  gap: 1rem;
  flex-wrap: wrap;
}

.test-elements {
  display: flex;
  flex-direction: column;
  gap: 1rem;
  max-width: 300px;
}

.test-button {
  padding: 0.5rem 1rem;
  background: #007bff;
  color: white;
  border: none;
  border-radius: 4px;
  cursor: pointer;
}

.test-link {
  color: #007bff;
  text-decoration: underline;
}

.test-input,
.test-textarea {
  padding: 0.5rem;
  border: 1px solid #ddd;
  border-radius: 4px;
}

.test-textarea {
  min-height: 80px;
  resize: vertical;
}

.food-test-grid {
  display: grid;
  grid-template-columns: repeat(auto-fit, minmax(120px, 1fr));
  gap: 1rem;
}

.test-food-item {
  background: #f8f9fa;
  padding: 1rem;
  border-radius: 8px;
  text-align: center;
  cursor: pointer;
  transition: all 0.3s ease;
}

.test-food-item:hover {
  background: #e9ecef;
  transform: translateY(-2px);
}

.food-emoji {
  font-size: 2rem;
  display: block;
  margin-bottom: 0.5rem;
}

.test-food-item p {
  margin: 0;
  font-weight: 600;
}

.status-indicator {
  display: inline-block;
  padding: 0.5rem 1rem;
  border-radius: 20px;
  font-weight: 600;
  margin-top: 0.5rem;
  background: #f8f9fa;
  color: #6c757d;
  border: 2px solid #e9ecef;
  transition: all 0.3s ease;
}

.status-indicator.active {
  background: linear-gradient(135deg, #ff6b35, #f7931e);
  color: white;
  border-color: #ff6b35;
  box-shadow: 0 2px 8px rgba(255, 107, 53, 0.3);
}
</style>