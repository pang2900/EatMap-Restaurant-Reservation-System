<template>
  <div :class="emptyStateClasses">
    <!-- Empty Icon -->
    <div class="empty-icon-container">
      <i :class="iconClass" class="empty-icon" :aria-hidden="true"></i>
      <div v-if="animated" class="icon-animation"></div>
    </div>
    
    <!-- Empty Content -->
    <div class="empty-content">
      <h3 class="empty-title">{{ title }}</h3>
      <p v-if="description" class="empty-description">{{ description }}</p>
      
      <!-- Custom Content Slot -->
      <div v-if="$slots.content" class="empty-custom-content">
        <slot name="content"></slot>
      </div>
    </div>
    
    <!-- Action Button -->
    <div v-if="hasAction" class="empty-actions">
      <slot name="actions">
        <button
          v-if="actionText"
          type="button"
          class="empty-action"
          :disabled="actionLoading"
          @click="handleAction"
        >
          <i v-if="actionLoading" class="el-icon-loading action-loading-icon"></i>
          <i v-else-if="actionIcon" :class="actionIcon" class="action-icon"></i>
          <span>{{ actionText }}</span>
        </button>
      </slot>
    </div>
    
    <!-- Secondary Actions -->
    <div v-if="$slots.secondaryActions" class="empty-secondary-actions">
      <slot name="secondaryActions"></slot>
    </div>
  </div>
</template>

<script>
import { computed } from 'vue'

export default {
  name: 'EmptyState',
  props: {
    /**
     * 空狀態圖示
     */
    icon: {
      type: String,
      default: 'el-icon-box'
    },
    /**
     * 空狀態標題
     */
    title: {
      type: String,
      required: true
    },
    /**
     * 空狀態描述
     */
    description: {
      type: String,
      default: ''
    },
    /**
     * 主要操作按鈕文字
     */
    actionText: {
      type: String,
      default: ''
    },
    /**
     * 主要操作按鈕圖示
     */
    actionIcon: {
      type: String,
      default: ''
    },
    /**
     * 操作按鈕載入狀態
     */
    actionLoading: {
      type: Boolean,
      default: false
    },
    /**
     * 空狀態類型
     */
    type: {
      type: String,
      default: 'default',
      validator: (value) => ['default', 'no-data', 'no-results', 'error', 'network', 'permission'].includes(value)
    },
    /**
     * 是否顯示動畫效果
     */
    animated: {
      type: Boolean,
      default: true
    },
    /**
     * 自定義大小
     */
    size: {
      type: String,
      default: 'medium',
      validator: (value) => ['small', 'medium', 'large'].includes(value)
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
  emits: ['action'],
  setup(props, { emit, slots }) {
    // 預設圖示映射
    const defaultIcons = {
      'default': 'el-icon-box',
      'no-data': 'el-icon-document-remove',
      'no-results': 'el-icon-search',
      'error': 'el-icon-warning-outline',
      'network': 'el-icon-connection',
      'permission': 'el-icon-lock'
    }
    
    // 計算空狀態樣式類別
    const emptyStateClasses = computed(() => {
      const classes = ['empty-state', `empty-${props.type}`, `size-${props.size}`]
      
      if (props.animated) {
        classes.push('animated')
      }
      
      if (props.theme) {
        classes.push(`${props.theme}-theme`)
      }
      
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
    
    // 計算圖示類別
    const iconClass = computed(() => {
      return props.icon || defaultIcons[props.type] || defaultIcons.default
    })
    
    // 檢查是否有操作按鈕
    const hasAction = computed(() => {
      return props.actionText || slots.actions
    })
    
    // 處理操作按鈕點擊
    const handleAction = (event) => {
      if (!props.actionLoading) {
        emit('action', event)
      }
    }
    
    return {
      emptyStateClasses,
      iconClass,
      hasAction,
      handleAction
    }
  }
}
</script>

<style lang="scss" scoped>
// 組件樣式已在 dashboard.scss 中定義
// 這裡添加特定的調整和增強

.empty-state {
  display: flex;
  flex-direction: column;
  align-items: center;
  justify-content: center;
  text-align: center;
  min-height: 200px;
  
  // 不同尺寸變體
  &.size-small {
    min-height: 120px;
    padding: 1rem;
    
    .empty-icon {
      font-size: 48px;
    }
    
    .empty-title {
      font-size: 16px;
    }
    
    .empty-description {
      font-size: 12px;
    }
  }
  
  &.size-medium {
    min-height: 200px;
    padding: 1.5rem;
    
    .empty-icon {
      font-size: 64px;
    }
    
    .empty-title {
      font-size: 18px;
    }
    
    .empty-description {
      font-size: 14px;
    }
  }
  
  &.size-large {
    min-height: 300px;
    padding: 2rem;
    
    .empty-icon {
      font-size: 96px;
    }
    
    .empty-title {
      font-size: 24px;
    }
    
    .empty-description {
      font-size: 16px;
    }
  }
  
  // 圖示容器
  .empty-icon-container {
    position: relative;
    margin-bottom: 1.5rem;
    
    .empty-icon {
      color: #c0c4cc;
      transition: all 0.3s ease;
    }
    
    // 動畫效果
    .icon-animation {
      position: absolute;
      top: 50%;
      left: 50%;
      width: 120%;
      height: 120%;
      border: 2px solid transparent;
      border-top-color: #e4e7ed;
      border-radius: 50%;
      transform: translate(-50%, -50%);
      animation: iconRotate 3s linear infinite;
      opacity: 0.3;
    }
  }
  
  // 內容區域
  .empty-content {
    margin-bottom: 1.5rem;
    max-width: 400px;
    
    .empty-title {
      margin: 0 0 0.5rem 0;
      font-weight: 500;
      color: #303133;
      line-height: 1.4;
    }
    
    .empty-description {
      margin: 0;
      color: #606266;
      line-height: 1.6;
    }
    
    .empty-custom-content {
      margin-top: 1rem;
    }
  }
  
  // 操作按鈕區域
  .empty-actions {
    margin-bottom: 1rem;
    
    .empty-action {
      display: inline-flex;
      align-items: center;
      gap: 0.5rem;
      padding: 0.75rem 1.5rem;
      background: #409eff;
      color: white;
      border: none;
      border-radius: 6px;
      font-size: 14px;
      font-weight: 500;
      cursor: pointer;
      transition: all 0.3s ease;
      
      &:hover:not(:disabled) {
        background: #337ecc;
        transform: translateY(-1px);
        box-shadow: 0 4px 8px rgba(64, 158, 255, 0.3);
      }
      
      &:active:not(:disabled) {
        transform: translateY(0);
      }
      
      &:disabled {
        opacity: 0.6;
        cursor: not-allowed;
      }
      
      .action-loading-icon {
        animation: spin 1s linear infinite;
      }
      
      .action-icon {
        font-size: 16px;
      }
    }
  }
  
  // 次要操作區域
  .empty-secondary-actions {
    display: flex;
    gap: 0.5rem;
    flex-wrap: wrap;
    justify-content: center;
  }
  
  // 不同類型的樣式變體
  &.empty-no-data {
    .empty-icon {
      color: #909399;
    }
  }
  
  &.empty-no-results {
    .empty-icon {
      color: #e6a23c;
    }
  }
  
  &.empty-error {
    .empty-icon {
      color: #f56c6c;
    }
    
    .empty-title {
      color: #f56c6c;
    }
  }
  
  &.empty-network {
    .empty-icon {
      color: #909399;
    }
    
    .empty-title {
      color: #909399;
    }
  }
  
  &.empty-permission {
    .empty-icon {
      color: #e6a23c;
    }
    
    .empty-title {
      color: #e6a23c;
    }
  }
  
  // 動畫效果
  &.animated {
    .empty-icon-container {
      animation: fadeInUp 0.6s ease;
    }
    
    .empty-content {
      animation: fadeInUp 0.6s ease 0.2s both;
    }
    
    .empty-actions {
      animation: fadeInUp 0.6s ease 0.4s both;
    }
    
    .empty-secondary-actions {
      animation: fadeInUp 0.6s ease 0.6s both;
    }
  }
}

// 動畫定義
@keyframes iconRotate {
  from {
    transform: translate(-50%, -50%) rotate(0deg);
  }
  to {
    transform: translate(-50%, -50%) rotate(360deg);
  }
}

@keyframes fadeInUp {
  from {
    opacity: 0;
    transform: translateY(20px);
  }
  to {
    opacity: 1;
    transform: translateY(0);
  }
}

@keyframes spin {
  from {
    transform: rotate(0deg);
  }
  to {
    transform: rotate(360deg);
  }
}

// 響應式調整
@media (max-width: 768px) {
  .empty-state {
    padding: 1rem;
    
    &.size-large {
      min-height: 200px;
      
      .empty-icon {
        font-size: 64px;
      }
      
      .empty-title {
        font-size: 18px;
      }
      
      .empty-description {
        font-size: 14px;
      }
    }
    
    .empty-content {
      max-width: 300px;
    }
    
    .empty-actions .empty-action {
      padding: 0.625rem 1.25rem;
      font-size: 13px;
    }
    
    .empty-secondary-actions {
      flex-direction: column;
      align-items: center;
    }
  }
}

// 高對比度模式支援
@media (prefers-contrast: high) {
  .empty-state {
    .empty-icon {
      color: #000000;
    }
    
    .empty-title {
      color: #000000;
      font-weight: bold;
    }
    
    .empty-description {
      color: #333333;
    }
    
    .empty-action {
      border: 2px solid #000000;
    }
  }
}

// 減少動畫模式支援
@media (prefers-reduced-motion: reduce) {
  .empty-state {
    &.animated {
      .empty-icon-container,
      .empty-content,
      .empty-actions,
      .empty-secondary-actions {
        animation: none;
      }
    }
    
    .empty-icon-container .icon-animation {
      animation: none;
    }
    
    .empty-actions .empty-action {
      transition: none;
      
      &:hover:not(:disabled) {
        transform: none;
      }
      
      .action-loading-icon {
        animation: none;
      }
    }
  }
}

// 深色模式支援 (如果需要)
@media (prefers-color-scheme: dark) {
  .empty-state {
    .empty-title {
      color: #ffffff;
    }
    
    .empty-description {
      color: #cccccc;
    }
    
    .empty-icon {
      color: #666666;
    }
  }
}
</style>