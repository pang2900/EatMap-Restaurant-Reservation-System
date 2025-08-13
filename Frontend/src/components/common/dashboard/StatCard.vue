<template>
  <div :class="statCardClasses">
    <!-- Loading Skeleton -->
    <div v-if="loading" class="stat-skeleton">
      <div class="dashboard-skeleton skeleton-icon"></div>
      <div class="stat-info">
        <div class="dashboard-skeleton skeleton-stat"></div>
        <div class="dashboard-skeleton skeleton-text"></div>
        <div class="dashboard-skeleton skeleton-text" style="width: 60%;"></div>
      </div>
    </div>
    
    <!-- Stat Content -->
    <div v-else class="stat-content">
      <!-- Icon Container -->
      <div :class="iconClasses">
        <i :class="icon" :aria-label="iconAriaLabel"></i>
      </div>
      
      <!-- Stat Information -->
      <div class="stat-info">
        <div class="stat-value" :style="{ color: textColor }">
          {{ formattedValue }}
        </div>
        <div class="stat-label">{{ title }}</div>
        
        <!-- Change Indicator -->
        <div v-if="change" :class="changeClasses">
          <i :class="changeIcon" class="change-icon"></i>
          <span>{{ changeText }}</span>
        </div>
      </div>
    </div>
  </div>
</template>

<script>
import { computed } from 'vue'

export default {
  name: 'StatCard',
  props: {
    /**
     * 統計項目標題
     */
    title: {
      type: String,
      required: true
    },
    /**
     * 統計數值
     */
    value: {
      type: [String, Number],
      required: true
    },
    /**
     * 圖示類別名稱 (Font Awesome 或 Element Plus 圖示)
     */
    icon: {
      type: String,
      required: true
    },
    /**
     * 主題顏色
     */
    color: {
      type: String,
      default: 'primary',
      validator: (value) => ['primary', 'success', 'warning', 'danger', 'info'].includes(value)
    },
    /**
     * 變化數據
     */
    change: {
      type: Object,
      default: null,
      validator: (value) => {
        if (!value) return true
        return (
          typeof value.value === 'number' &&
          ['increase', 'decrease'].includes(value.type) &&
          (value.period === undefined || typeof value.period === 'string')
        )
      }
    },
    /**
     * 載入狀態
     */
    loading: {
      type: Boolean,
      default: false
    },
    /**
     * 數值格式化選項
     */
    format: {
      type: Object,
      default: () => ({
        type: 'number', // 'number', 'currency', 'percentage'
        locale: 'zh-TW',
        minimumFractionDigits: 0,
        maximumFractionDigits: 2
      })
    },
    /**
     * 是否可懸停互動
     */
    hoverable: {
      type: Boolean,
      default: false
    },
    /**
     * 自定義文字顏色
     */
    textColor: {
      type: String,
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
  setup(props, { emit }) {
    // 計算卡片樣式類別
    const statCardClasses = computed(() => {
      const classes = ['stat-card']
      
      if (props.hoverable) {
        classes.push('hoverable')
      }
      
      if (props.loading) {
        classes.push('loading')
      }
      
      if (props.theme) {
        classes.push(`${props.theme}-theme`)
      }
      
      return classes
    })
    
    // 計算圖示容器樣式類別
    const iconClasses = computed(() => {
      return ['stat-icon', props.color]
    })
    
    // 格式化數值
    const formattedValue = computed(() => {
      if (props.loading) return ''
      
      const { type, locale, minimumFractionDigits, maximumFractionDigits } = props.format
      const numValue = typeof props.value === 'string' ? parseFloat(props.value) : props.value
      
      if (isNaN(numValue)) return props.value
      
      try {
        switch (type) {
          case 'currency':
            return new Intl.NumberFormat(locale, {
              style: 'currency',
              currency: 'TWD',
              minimumFractionDigits,
              maximumFractionDigits
            }).format(numValue)
          
          case 'percentage':
            return new Intl.NumberFormat(locale, {
              style: 'percent',
              minimumFractionDigits,
              maximumFractionDigits
            }).format(numValue / 100)
          
          default:
            return new Intl.NumberFormat(locale, {
              minimumFractionDigits,
              maximumFractionDigits
            }).format(numValue)
        }
      } catch (error) {
        console.warn('StatCard: 數值格式化失敗', error)
        return props.value
      }
    })
    
    // 計算變化指標樣式類別
    const changeClasses = computed(() => {
      if (!props.change) return []
      
      return ['stat-change', props.change.type]
    })
    
    // 計算變化圖示
    const changeIcon = computed(() => {
      if (!props.change) return ''
      
      return props.change.type === 'increase' 
        ? 'el-icon-caret-top' 
        : 'el-icon-caret-bottom'
    })
    
    // 計算變化文字
    const changeText = computed(() => {
      if (!props.change) return ''
      
      const { value, type, period } = props.change
      const sign = type === 'increase' ? '+' : '-'
      const periodText = period ? ` ${period}` : ''
      
      return `${sign}${Math.abs(value)}%${periodText}`
    })
    
    // 圖示無障礙標籤
    const iconAriaLabel = computed(() => {
      return `${props.title} 圖示`
    })
    
    // 處理點擊事件
    const handleClick = (event) => {
      if (props.hoverable && !props.loading) {
        emit('click', event)
      }
    }
    
    return {
      statCardClasses,
      iconClasses,
      formattedValue,
      changeClasses,
      changeIcon,
      changeText,
      iconAriaLabel,
      handleClick
    }
  }
}
</script>

<style lang="scss" scoped>
// 組件樣式已在 dashboard.scss 中定義
// 這裡添加特定的調整和動畫效果

.stat-card {
  cursor: default;
  
  &.hoverable {
    cursor: pointer;
    
    &:hover {
      .stat-value {
        transform: scale(1.05);
        transition: transform 0.2s ease;
      }
    }
  }
  
  // 載入骨架屏佈局
  .stat-skeleton {
    display: flex;
    align-items: center;
    gap: 20px;
    
    .stat-info {
      flex: 1;
      display: flex;
      flex-direction: column;
      gap: 8px;
    }
  }
  
  // 數值動畫效果
  .stat-value {
    transition: all 0.3s ease;
    font-variant-numeric: tabular-nums;
  }
  
  // 變化指標動畫
  .stat-change {
    animation: fadeInUp 0.5s ease;
    
    .change-icon {
      animation: bounce 1s ease infinite;
    }
  }
  
  // 圖示懸停效果
  .stat-icon {
    transition: all 0.3s ease;
    
    &:hover {
      transform: scale(1.1);
    }
  }
}

// 動畫定義
@keyframes fadeInUp {
  from {
    opacity: 0;
    transform: translateY(10px);
  }
  to {
    opacity: 1;
    transform: translateY(0);
  }
}

@keyframes bounce {
  0%, 20%, 50%, 80%, 100% {
    transform: translateY(0);
  }
  40% {
    transform: translateY(-3px);
  }
  60% {
    transform: translateY(-2px);
  }
}

// 響應式調整
@media (max-width: 576px) {
  .stat-card {
    .stat-content {
      text-align: center;
      
      .stat-info {
        .stat-change {
          justify-content: center;
        }
      }
    }
  }
}

// 高對比度模式支援
@media (prefers-contrast: high) {
  .stat-card {
    .stat-icon {
      border: 2px solid currentColor;
    }
    
    .stat-change {
      font-weight: bold;
    }
  }
}

// 減少動畫模式支援
@media (prefers-reduced-motion: reduce) {
  .stat-card {
    .stat-value,
    .stat-icon,
    .stat-change {
      transition: none;
      animation: none;
    }
    
    .stat-change .change-icon {
      animation: none;
    }
  }
}
</style>