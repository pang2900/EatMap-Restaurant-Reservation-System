<template>
  <div 
    :class="cardClasses"
    :role="hoverable ? 'button' : undefined"
    :tabindex="hoverable ? 0 : undefined"
    @click="handleClick"
    @keydown.enter="handleClick"
    @keydown.space.prevent="handleClick"
  >
    <!-- Loading Overlay -->
    <div v-if="loading" class="dashboard-loading"></div>
    
    <!-- Card Header -->
    <div v-if="hasHeader" class="card-header">
      <div class="card-title-section">
        <h3 v-if="title" class="card-title">{{ title }}</h3>
        <p v-if="subtitle" class="card-subtitle">{{ subtitle }}</p>
      </div>
      <div v-if="$slots.actions || headerActions" class="card-actions">
        <slot name="actions"></slot>
      </div>
    </div>

    <!-- Card Content -->
    <div class="card-content">
      <slot></slot>
    </div>

    <!-- Card Footer -->
    <div v-if="$slots.footer" class="card-footer">
      <slot name="footer"></slot>
    </div>
  </div>
</template>

<script>
import { computed } from 'vue'

export default {
  name: 'DashboardCard',
  props: {
    /**
     * 卡片標題
     */
    title: {
      type: String,
      default: ''
    },
    /**
     * 卡片副標題
     */
    subtitle: {
      type: String,
      default: ''
    },
    /**
     * 是否顯示標題區域的操作按鈕
     */
    headerActions: {
      type: Boolean,
      default: false
    },
    /**
     * 卡片內邊距大小
     */
    padding: {
      type: String,
      default: 'md',
      validator: (value) => ['sm', 'md', 'lg'].includes(value)
    },
    /**
     * 卡片陰影層級
     */
    shadow: {
      type: String,
      default: 'light',
      validator: (value) => ['light', 'base', 'dark'].includes(value)
    },
    /**
     * 是否可懸停互動
     */
    hoverable: {
      type: Boolean,
      default: false
    },
    /**
     * 載入狀態
     */
    loading: {
      type: Boolean,
      default: false
    },
    /**
     * 自定義 CSS 類別
     */
    customClass: {
      type: [String, Array, Object],
      default: ''
    },
    /**
     * 主題類型
     */
    theme: {
      type: String,
      default: '',
      validator: (value) => !value || ['member', 'admin'].includes(value)
    }
  },
  emits: ['click'],
  setup(props, { emit, slots }) {
    // 計算卡片樣式類別
    const cardClasses = computed(() => {
      const classes = ['dashboard-card']
      
      // 添加內邊距類別
      if (props.padding !== 'md') {
        classes.push(`card-${props.padding}`)
      }
      
      // 添加陰影類別
      if (props.shadow !== 'light') {
        classes.push(`shadow-${props.shadow}`)
      }
      
      // 添加互動類別
      if (props.hoverable) {
        classes.push('hoverable')
      }
      
      // 添加載入類別
      if (props.loading) {
        classes.push('loading')
      }
      
      // 添加主題類別
      if (props.theme) {
        classes.push(`${props.theme}-theme`)
      }
      
      // 添加自定義類別
      if (props.customClass) {
        if (typeof props.customClass === 'string') {
          classes.push(props.customClass)
        } else if (Array.isArray(props.customClass)) {
          classes.push(...props.customClass)
        } else if (typeof props.customClass === 'object') {
          Object.keys(props.customClass).forEach(key => {
            if (props.customClass[key]) {
              classes.push(key)
            }
          })
        }
      }
      
      return classes
    })
    
    // 檢查是否有標題區域
    const hasHeader = computed(() => {
      return props.title || props.subtitle || slots.actions || props.headerActions
    })
    
    // 處理點擊事件
    const handleClick = (event) => {
      if (props.hoverable && !props.loading) {
        emit('click', event)
      }
    }
    
    return {
      cardClasses,
      hasHeader,
      handleClick
    }
  }
}
</script>

<style lang="scss" scoped>
// 組件樣式已在 dashboard.scss 中定義
// 這裡只需要確保樣式被正確應用

.dashboard-card {
  // 確保無障礙支援
  &[role="button"] {
    outline: none;
    
    &:focus-visible {
      outline: 2px solid var(--el-color-primary);
      outline-offset: 2px;
    }
  }
  
  // 確保載入狀態下的指標顯示
  &.loading {
    position: relative;
    
    .card-content {
      transition: opacity 0.3s ease;
    }
  }
}

// 標題區域的響應式調整
.card-header {
  .card-title-section {
    flex: 1;
    min-width: 0;
  }
  
  .card-title {
    word-break: break-word;
    hyphens: auto;
  }
  
  .card-subtitle {
    word-break: break-word;
    hyphens: auto;
  }
}

// 內容區域確保正確的溢出處理
.card-content {
  word-wrap: break-word;
  overflow-wrap: break-word;
}

// 響應式調整
@media (max-width: 768px) {
  .card-header {
    .card-actions {
      margin-top: 0.5rem;
    }
  }
}
</style>