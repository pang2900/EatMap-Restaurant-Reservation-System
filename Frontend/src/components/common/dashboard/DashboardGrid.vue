<template>
  <div :class="gridClasses" :style="gridStyles">
    <slot></slot>
  </div>
</template>

<script>
import { computed } from 'vue'

export default {
  name: 'DashboardGrid',
  props: {
    /**
     * 網格欄數 (桌面版)
     */
    columns: {
      type: Number,
      default: 12,
      validator: (value) => value >= 1 && value <= 24
    },
    /**
     * 平板版欄數
     */
    tabletColumns: {
      type: Number,
      default: 0,
      validator: (value) => value >= 0 && value <= 24
    },
    /**
     * 手機版欄數
     */
    mobileColumns: {
      type: Number,
      default: 0,
      validator: (value) => value >= 0 && value <= 12
    },
    /**
     * 網格間距
     */
    gap: {
      type: [String, Number],
      default: '24px'
    },
    /**
     * 行間距 (如果與欄間距不同)
     */
    rowGap: {
      type: [String, Number],
      default: ''
    },
    /**
     * 欄間距 (如果與行間距不同)
     */
    columnGap: {
      type: [String, Number],
      default: ''
    },
    /**
     * 是否啟用響應式
     */
    responsive: {
      type: Boolean,
      default: true
    },
    /**
     * 網格佈局模式
     */
    layout: {
      type: String,
      default: 'grid',
      validator: (value) => ['grid', 'flex', 'masonry'].includes(value)
    },
    /**
     * 最小欄寬 (用於 auto-fit)
     */
    minColumnWidth: {
      type: [String, Number],
      default: '300px'
    },
    /**
     * 最大欄寬 (用於 auto-fit)
     */
    maxColumnWidth: {
      type: [String, Number],
      default: '1fr'
    },
    /**
     * 垂直對齊方式
     */
    alignItems: {
      type: String,
      default: 'stretch',
      validator: (value) => ['start', 'end', 'center', 'stretch', 'baseline'].includes(value)
    },
    /**
     * 水平對齊方式
     */
    justifyItems: {
      type: String,
      default: 'stretch',
      validator: (value) => ['start', 'end', 'center', 'stretch'].includes(value)
    },
    /**
     * 內容對齊方式
     */
    justifyContent: {
      type: String,
      default: 'start',
      validator: (value) => ['start', 'end', 'center', 'stretch', 'space-around', 'space-between', 'space-evenly'].includes(value)
    },
    /**
     * 是否自動填充
     */
    autoFit: {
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
  setup(props) {
    // 格式化尺寸值
    const formatSize = (value) => {
      if (typeof value === 'number') {
        return `${value}px`
      }
      return value
    }
    
    // 計算網格樣式類別
    const gridClasses = computed(() => {
      const classes = ['dashboard-grid']
      
      // 添加佈局模式
      classes.push(`layout-${props.layout}`)
      
      // 添加響應式類別
      if (props.responsive) {
        classes.push('responsive')
      }
      
      // 添加自動填充類別
      if (props.autoFit) {
        classes.push('auto-fit')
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
    
    // 計算網格樣式
    const gridStyles = computed(() => {
      const styles = {}
      
      // 設置對齊方式
      if (props.alignItems !== 'stretch') {
        styles.alignItems = props.alignItems
      }
      
      if (props.justifyItems !== 'stretch') {
        styles.justifyItems = props.justifyItems
      }
      
      if (props.justifyContent !== 'start') {
        styles.justifyContent = props.justifyContent
      }
      
      // 根據佈局模式設置樣式
      switch (props.layout) {
        case 'grid':
          // 設置網格模板
          if (props.autoFit) {
            styles.gridTemplateColumns = `repeat(auto-fit, minmax(${formatSize(props.minColumnWidth)}, ${formatSize(props.maxColumnWidth)}))`
          } else {
            styles.gridTemplateColumns = `repeat(${props.columns}, 1fr)`
          }
          
          // 設置間距
          if (props.rowGap || props.columnGap) {
            if (props.rowGap) styles.rowGap = formatSize(props.rowGap)
            if (props.columnGap) styles.columnGap = formatSize(props.columnGap)
          } else {
            styles.gap = formatSize(props.gap)
          }
          break
          
        case 'flex':
          styles.display = 'flex'
          styles.flexWrap = 'wrap'
          styles.gap = formatSize(props.gap)
          break
          
        case 'masonry':
          // CSS Grid Masonry (實驗性功能)
          styles.gridTemplateColumns = `repeat(${props.columns}, 1fr)`
          styles.gridTemplateRows = 'masonry'
          styles.gap = formatSize(props.gap)
          break
      }
      
      return styles
    })
    
    return {
      gridClasses,
      gridStyles
    }
  }
}
</script>

<style lang="scss" scoped>
.dashboard-grid {
  width: 100%;
  
  // 基礎網格佈局
  &.layout-grid {
    display: grid;
  }
  
  // Flex 佈局
  &.layout-flex {
    display: flex;
    flex-wrap: wrap;
    
    > * {
      flex: 1 1 auto;
      min-width: 0;
    }
  }
  
  // Masonry 佈局 (實驗性)
  &.layout-masonry {
    display: grid;
    
    // 降級支援 (如果瀏覽器不支援 masonry)
    @supports not (grid-template-rows: masonry) {
      display: flex;
      flex-direction: column;
      flex-wrap: wrap;
      align-content: flex-start;
      max-height: 100vh; // 需要設定高度才能換欄
    }
  }
  
  // 響應式支援
  &.responsive {
    // 平板斷點 (768px - 1024px)
    @media (max-width: 1024px) and (min-width: 768px) {
      &.layout-grid {
        grid-template-columns: repeat(var(--tablet-columns, 8), 1fr) !important;
      }
      
      gap: 20px !important;
    }
    
    // 手機斷點 (< 768px)
    @media (max-width: 767px) {
      &.layout-grid {
        grid-template-columns: repeat(var(--mobile-columns, 1), 1fr) !important;
      }
      
      &.layout-flex {
        flex-direction: column;
        
        > * {
          flex: none;
          width: 100%;
        }
      }
      
      gap: 16px !important;
    }
    
    // 小手機斷點 (< 480px)
    @media (max-width: 479px) {
      gap: 12px !important;
    }
  }
  
  // 自動填充模式
  &.auto-fit {
    &.layout-grid {
      // 確保在小螢幕上至少有一欄
      @media (max-width: 767px) {
        grid-template-columns: 1fr !important;
      }
    }
  }
  
  // 特殊網格變體
  &.equal-height {
    > * {
      height: 100%;
    }
  }
  
  &.center-items {
    place-items: center;
  }
  
  &.stretch-items {
    > * {
      align-self: stretch;
    }
  }
}

// 網格項目工具類別
:deep(.grid-item) {
  // 跨欄支援
  &.span-2 { grid-column: span 2; }
  &.span-3 { grid-column: span 3; }
  &.span-4 { grid-column: span 4; }
  &.span-6 { grid-column: span 6; }
  &.span-8 { grid-column: span 8; }
  &.span-12 { grid-column: span 12; }
  
  // 跨行支援
  &.row-span-2 { grid-row: span 2; }
  &.row-span-3 { grid-row: span 3; }
  &.row-span-4 { grid-row: span 4; }
  
  // 響應式跨欄
  @media (max-width: 1024px) {
    &.span-4,
    &.span-6,
    &.span-8 {
      grid-column: span 2;
    }
    
    &.span-12 {
      grid-column: span 4;
    }
  }
  
  @media (max-width: 767px) {
    &.span-2,
    &.span-3,
    &.span-4,
    &.span-6,
    &.span-8,
    &.span-12 {
      grid-column: span 1;
    }
  }
  
  // 對齊方式
  &.align-start { align-self: start; }
  &.align-end { align-self: end; }
  &.align-center { align-self: center; }
  &.align-stretch { align-self: stretch; }
  
  &.justify-start { justify-self: start; }
  &.justify-end { justify-self: end; }
  &.justify-center { justify-self: center; }
  &.justify-stretch { justify-self: stretch; }
}

// 特殊佈局模式
.dashboard-grid {
  // 卡片網格模式
  &.card-grid {
    > * {
      background: #ffffff;
      border: 1px solid #e4e7ed;
      border-radius: 8px;
      padding: 1rem;
      box-shadow: 0 2px 4px rgba(0, 0, 0, 0.1);
      transition: all 0.3s ease;
      
      &:hover {
        box-shadow: 0 4px 8px rgba(0, 0, 0, 0.15);
        transform: translateY(-2px);
      }
    }
  }
  
  // 緊湊模式
  &.compact {
    gap: 8px !important;
    
    @media (max-width: 767px) {
      gap: 4px !important;
    }
  }
  
  // 寬鬆模式
  &.spacious {
    gap: 32px !important;
    
    @media (max-width: 1024px) {
      gap: 24px !important;
    }
    
    @media (max-width: 767px) {
      gap: 20px !important;
    }
  }
}

// 動畫效果
.dashboard-grid {
  > * {
    animation: fadeInUp 0.6s ease;
    animation-fill-mode: both;
    
    // 錯開動畫時間
    @for $i from 1 through 12 {
      &:nth-child(#{$i}) {
        animation-delay: #{$i * 0.1}s;
      }
    }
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

// 減少動畫模式支援
@media (prefers-reduced-motion: reduce) {
  .dashboard-grid {
    > * {
      animation: none;
    }
    
    &.card-grid > *:hover {
      transform: none;
    }
  }
}

// 高對比度模式支援
@media (prefers-contrast: high) {
  .dashboard-grid.card-grid > * {
    border-width: 2px;
    border-color: #000000;
  }
}

// 列印樣式
@media print {
  .dashboard-grid {
    display: block !important;
    
    > * {
      display: block;
      margin-bottom: 1rem;
      break-inside: avoid;
    }
  }
}
</style>