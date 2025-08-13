<template>
  <div class="quick-actions">
    <!-- Header -->
    <div v-if="title || $slots.header" class="card-header">
      <div class="card-title-section">
        <h3 v-if="title" class="card-title">{{ title }}</h3>
        <p v-if="subtitle" class="card-subtitle">{{ subtitle }}</p>
      </div>
      <div v-if="$slots.header" class="card-actions">
        <slot name="header"></slot>
      </div>
    </div>

    <!-- Actions Grid -->
    <div :class="gridClasses">
      <component
        v-for="action in actions"
        :key="action.key"
        :is="getActionComponent(action)"
        :class="actionClasses"
        :to="action.to"
        :href="action.href"
        :disabled="action.disabled || loading"
        :aria-label="action.ariaLabel || action.text"
        @click="handleActionClick(action, $event)"
        @keydown.enter="handleActionClick(action, $event)"
        @keydown.space.prevent="handleActionClick(action, $event)"
      >
        <!-- Action Icon -->
        <div class="action-icon-container">
          <i :class="action.icon" class="action-icon" :aria-hidden="true"></i>
          <div v-if="action.badge" class="action-badge">{{ action.badge }}</div>
        </div>
        
        <!-- Action Text -->
        <span class="action-text">{{ action.text }}</span>
        
        <!-- Action Description (List Layout Only) -->
        <span v-if="layout === 'list' && action.description" class="action-description">
          {{ action.description }}
        </span>
      </component>
    </div>

    <!-- Empty State -->
    <div v-if="!actions.length && !loading" class="actions-empty">
      <i class="el-icon-menu action-empty-icon"></i>
      <p class="action-empty-text">{{ emptyText }}</p>
    </div>

    <!-- Loading State -->
    <div v-if="loading" class="actions-loading">
      <div v-for="n in loadingCount" :key="n" class="action-skeleton">
        <div class="dashboard-skeleton skeleton-icon"></div>
        <div class="dashboard-skeleton skeleton-text"></div>
      </div>
    </div>
  </div>
</template>

<script>
import { computed } from 'vue'

export default {
  name: 'QuickActions',
  props: {
    /**
     * 快速操作列表
     */
    actions: {
      type: Array,
      default: () => [],
      validator: (actions) => {
        return actions.every(action => 
          action.key && 
          action.text && 
          action.icon &&
          (action.onClick || action.to || action.href)
        )
      }
    },
    /**
     * 佈局模式
     */
    layout: {
      type: String,
      default: 'grid',
      validator: (value) => ['grid', 'list'].includes(value)
    },
    /**
     * 網格欄數 (僅在 grid 模式下有效)
     */
    columns: {
      type: Number,
      default: 0,
      validator: (value) => value >= 0 && value <= 6
    },
    /**
     * 組件標題
     */
    title: {
      type: String,
      default: ''
    },
    /**
     * 組件副標題
     */
    subtitle: {
      type: String,
      default: ''
    },
    /**
     * 載入狀態
     */
    loading: {
      type: Boolean,
      default: false
    },
    /**
     * 載入狀態顯示的骨架屏數量
     */
    loadingCount: {
      type: Number,
      default: 6
    },
    /**
     * 空狀態文字
     */
    emptyText: {
      type: String,
      default: '暫無快速操作'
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
  emits: ['action-click'],
  setup(props, { emit }) {
    // 計算網格樣式類別
    const gridClasses = computed(() => {
      const classes = ['actions-grid', `${props.layout}-layout`]
      
      if (props.theme) {
        classes.push(`${props.theme}-theme`)
      }
      
      if (props.customClass) {
        if (typeof props.customClass === 'string') {
          classes.push(props.customClass)
        } else if (Array.isArray(props.customClass)) {
          classes.push(...props.customClass)
        }
      }
      
      return classes
    })
    
    // 計算操作按鈕樣式類別
    const actionClasses = computed(() => {
      const classes = ['action-button']
      
      if (props.layout === 'list') {
        classes.push('list-layout')
      }
      
      return classes
    })
    
    // 獲取操作按鈕的組件類型
    const getActionComponent = (action) => {
      if (action.to) {
        return 'router-link'
      } else if (action.href) {
        return 'a'
      } else {
        return 'button'
      }
    }
    
    // 處理操作點擊事件
    const handleActionClick = (action, event) => {
      if (action.disabled || props.loading) {
        event.preventDefault()
        return
      }
      
      // 觸發自定義事件
      emit('action-click', action, event)
      
      // 執行操作回調
      if (action.onClick && typeof action.onClick === 'function') {
        try {
          action.onClick(event)
        } catch (error) {
          console.error('QuickActions: 操作執行失敗', error)
        }
      }
    }
    
    return {
      gridClasses,
      actionClasses,
      getActionComponent,
      handleActionClick
    }
  }
}
</script>

<style lang="scss" scoped>
// 組件樣式已在 dashboard.scss 中定義
// 這裡添加特定的調整和增強

.quick-actions {
  // 確保標題區域的正確間距
  .card-header {
    margin-bottom: 1rem;
  }
  
  // 網格佈局增強
  .actions-grid {
    &.grid-layout {
      // 動態欄數支援
      @for $i from 1 through 6 {
        &.columns-#{$i} {
          grid-template-columns: repeat(#{$i}, 1fr);
        }
      }
      
      // 響應式網格調整
      @media (max-width: 1200px) {
        grid-template-columns: repeat(auto-fit, minmax(140px, 1fr));
      }
      
      @media (max-width: 768px) {
        grid-template-columns: repeat(2, 1fr);
      }
      
      @media (max-width: 480px) {
        grid-template-columns: 1fr;
      }
    }
    
    &.list-layout {
      gap: 0.5rem;
    }
  }
  
  // 操作按鈕增強
  .action-button {
    position: relative;
    overflow: hidden;
    
    // 波紋效果
    &::before {
      content: '';
      position: absolute;
      top: 50%;
      left: 50%;
      width: 0;
      height: 0;
      border-radius: 50%;
      background: rgba(255, 255, 255, 0.3);
      transform: translate(-50%, -50%);
      transition: width 0.3s ease, height 0.3s ease;
    }
    
    &:active::before {
      width: 200px;
      height: 200px;
    }
    
    // 圖示容器
    .action-icon-container {
      position: relative;
      display: inline-flex;
      align-items: center;
      justify-content: center;
      
      .action-badge {
        position: absolute;
        top: -4px;
        right: -4px;
        min-width: 16px;
        height: 16px;
        padding: 0 4px;
        background: #f56c6c;
        color: white;
        font-size: 10px;
        font-weight: bold;
        border-radius: 8px;
        display: flex;
        align-items: center;
        justify-content: center;
        line-height: 1;
      }
    }
    
    // 文字樣式
    .action-text {
      font-weight: 500;
      line-height: 1.2;
    }
    
    .action-description {
      font-size: 12px;
      color: #909399;
      margin-top: 2px;
      line-height: 1.3;
    }
    
    // 禁用狀態
    &:disabled,
    &[disabled] {
      opacity: 0.5;
      cursor: not-allowed;
      
      &:hover {
        transform: none;
        border-color: #e4e7ed;
        background-color: #ffffff;
      }
    }
    
    // 列表佈局特殊樣式
    &.list-layout {
      .action-icon-container {
        margin-right: 0.75rem;
      }
      
      .action-text {
        flex: 1;
        text-align: left;
      }
      
      .action-description {
        margin-top: 0;
        margin-left: auto;
        text-align: right;
        max-width: 40%;
      }
    }
    
    // 焦點狀態
    &:focus-visible {
      outline: 2px solid var(--el-color-primary);
      outline-offset: 2px;
    }
  }
  
  // 空狀態樣式
  .actions-empty {
    text-align: center;
    padding: 2rem 1rem;
    color: #909399;
    
    .action-empty-icon {
      font-size: 48px;
      margin-bottom: 1rem;
      opacity: 0.5;
    }
    
    .action-empty-text {
      margin: 0;
      font-size: 14px;
    }
  }
  
  // 載入狀態樣式
  .actions-loading {
    display: grid;
    gap: 1rem;
    grid-template-columns: repeat(auto-fit, minmax(120px, 1fr));
    
    .action-skeleton {
      display: flex;
      flex-direction: column;
      align-items: center;
      gap: 0.5rem;
      padding: 1rem;
      border: 1px solid #e4e7ed;
      border-radius: 6px;
      
      .skeleton-icon {
        width: 32px;
        height: 32px;
        border-radius: 4px;
      }
      
      .skeleton-text {
        width: 60px;
        height: 14px;
      }
    }
    
    @media (max-width: 768px) {
      grid-template-columns: repeat(2, 1fr);
    }
    
    @media (max-width: 480px) {
      grid-template-columns: 1fr;
    }
  }
}

// 動畫效果
@keyframes actionPulse {
  0% {
    transform: scale(1);
  }
  50% {
    transform: scale(1.05);
  }
  100% {
    transform: scale(1);
  }
}

// 高對比度模式支援
@media (prefers-contrast: high) {
  .quick-actions {
    .action-button {
      border-width: 2px;
      
      &:hover {
        border-width: 3px;
      }
    }
  }
}

// 減少動畫模式支援
@media (prefers-reduced-motion: reduce) {
  .quick-actions {
    .action-button {
      transition: none;
      
      &::before {
        transition: none;
      }
      
      &:hover {
        transform: none;
      }
    }
  }
}

// 深色模式支援 (如果需要)
@media (prefers-color-scheme: dark) {
  .quick-actions {
    .action-button {
      background: #2d2d2d;
      border-color: #404040;
      color: #ffffff;
      
      &:hover {
        background: #404040;
        border-color: #606060;
      }
    }
    
    .actions-empty {
      color: #cccccc;
    }
  }
}
</style>