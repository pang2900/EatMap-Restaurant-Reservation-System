<template>
  <div class="cursor-toggle">
    <el-tooltip 
      :content="isEnabled ? '關閉筷子游標' : '開啟筷子游標'" 
      placement="bottom"
    >
      <el-button
        :type="isEnabled ? 'primary' : 'default'"
        size="small"
        circle
        @click="toggleCursor"
        class="cursor-toggle-btn"
      >
        <span class="cursor-icon">🥢</span>
      </el-button>
    </el-tooltip>
  </div>
</template>

<script>
import { computed } from 'vue'
import { useCursorStore } from '@/stores/cursor'
import { ElMessage } from 'element-plus'

export default {
  name: 'CursorToggle',
  setup() {
    const cursorStore = useCursorStore()
    
    const isEnabled = computed(() => cursorStore.isChopsticksEnabled)
    
    const toggleCursor = () => {
      const wasEnabled = isEnabled.value
      cursorStore.toggleChopsticks()
      
      // 延遲顯示消息，確保狀態已更新
      setTimeout(() => {
        ElMessage({
          message: !wasEnabled ? '筷子游標已開啟 🥢' : '筷子游標已關閉，恢復系統游標',
          type: 'success',
          duration: 2500,
          showClose: true
        })
      }, 100)
    }
    
    return {
      isEnabled,
      toggleCursor
    }
  }
}
</script>

<style scoped>
.cursor-toggle {
  display: inline-block;
}

.cursor-toggle-btn {
  width: 36px;
  height: 36px;
  border-radius: 50%;
  transition: all 0.3s ease;
  position: relative;
  overflow: hidden;
}

.cursor-toggle-btn:hover {
  transform: scale(1.1);
  box-shadow: 0 4px 12px rgba(0, 0, 0, 0.15);
}

.cursor-icon {
  font-size: 16px;
  display: inline-block;
  transition: transform 0.3s ease;
}

.cursor-toggle-btn:hover .cursor-icon {
  transform: rotate(15deg) scale(1.1);
}

/* 當筷子游標啟用時的特殊效果 */
.cursor-toggle-btn.el-button--primary {
  background: linear-gradient(135deg, #ff6b35, #f7931e);
  border-color: #ff6b35;
}

.cursor-toggle-btn.el-button--primary:hover {
  background: linear-gradient(135deg, #e55a2b, #d67d1a);
  border-color: #e55a2b;
}

/* 響應式設計 */
@media (max-width: 768px) {
  .cursor-toggle {
    display: none;
  }
}
</style>