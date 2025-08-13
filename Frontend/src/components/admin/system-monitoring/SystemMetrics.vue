<template>
  <div class="system-metrics">
    <!-- 載入狀態 -->
    <div v-if="loading" class="loading-container">
      <el-skeleton :rows="3" animated />
    </div>
    
    <!-- 錯誤狀態 -->
    <div v-else-if="error" class="error-container">
      <el-alert
        title="載入系統指標失敗"
        :description="error"
        type="error"
        show-icon
        :closable="false"
      />
    </div>
    
    <!-- 正常顯示 -->
    <div v-else class="metrics-grid">
      <div class="metric-card cpu" :class="getCpuStatusClass()">
        <div class="metric-icon">
          <i class="fas fa-microchip"></i>
        </div>
        <div class="metric-content">
          <div class="metric-value">{{ cpuUsage }}%</div>
          <div class="metric-label">CPU 使用率</div>
        </div>
        <div class="metric-status" :class="getCpuStatusClass()">
          {{ getCpuStatusText() }}
        </div>
      </div>
      
      <div class="metric-card memory" :class="getMemoryStatusClass()">
        <div class="metric-icon">
          <i class="fas fa-memory"></i>
        </div>
        <div class="metric-content">
          <div class="metric-value">{{ memoryUsage }}%</div>
          <div class="metric-label">記憶體使用率</div>
        </div>
        <div class="metric-status" :class="getMemoryStatusClass()">
          {{ getMemoryStatusText() }}
        </div>
      </div>
      
      <div class="metric-card users">
        <div class="metric-icon">
          <i class="fas fa-users"></i>
        </div>
        <div class="metric-content">
          <div class="metric-value">{{ activeUsers }}</div>
          <div class="metric-label">活躍用戶</div>
        </div>
        <div class="metric-status status-info">
          線上中
        </div>
      </div>
    </div>
  </div>
</template>

<script setup>
import { computed } from 'vue'
import { ElSkeleton, ElAlert } from 'element-plus'

// 系統指標組件
const props = defineProps({
  cpuUsage: {
    type: Number,
    default: 0
  },
  memoryUsage: {
    type: Number,
    default: 0
  },
  activeUsers: {
    type: Number,
    default: 0
  },
  loading: {
    type: Boolean,
    default: false
  },
  error: {
    type: String,
    default: null
  }
})

// 計算 CPU 狀態
const getCpuStatusClass = () => {
  if (props.cpuUsage > 90) return 'status-critical'
  if (props.cpuUsage > 70) return 'status-warning'
  if (props.cpuUsage > 50) return 'status-caution'
  return 'status-normal'
}

const getCpuStatusText = () => {
  if (props.cpuUsage > 90) return '嚴重'
  if (props.cpuUsage > 70) return '警告'
  if (props.cpuUsage > 50) return '注意'
  return '正常'
}

// 計算記憶體狀態
const getMemoryStatusClass = () => {
  if (props.memoryUsage > 95) return 'status-critical'
  if (props.memoryUsage > 80) return 'status-warning'
  if (props.memoryUsage > 60) return 'status-caution'
  return 'status-normal'
}

const getMemoryStatusText = () => {
  if (props.memoryUsage > 95) return '嚴重'
  if (props.memoryUsage > 80) return '警告'
  if (props.memoryUsage > 60) return '注意'
  return '正常'
}
</script>

<style scoped lang="scss">
.system-metrics {
  .loading-container,
  .error-container {
    padding: 20px;
    background: var(--dashboard-card-bg, #ffffff);
    border-radius: 8px;
    box-shadow: var(--dashboard-shadow-light, 0 2px 4px rgba(0, 0, 0, 0.05));
  }

  .metrics-grid {
    display: grid;
    grid-template-columns: repeat(auto-fit, minmax(280px, 1fr));
    gap: 20px;
  }

  .metric-card {
    background: var(--dashboard-card-bg, #ffffff);
    border-radius: 12px;
    padding: 24px;
    box-shadow: var(--dashboard-shadow-light, 0 2px 4px rgba(0, 0, 0, 0.05));
    border: 2px solid transparent;
    transition: all 0.3s ease;
    position: relative;
    overflow: hidden;

    &:hover {
      box-shadow: var(--dashboard-shadow-medium, 0 4px 12px rgba(0, 0, 0, 0.1));
      transform: translateY(-2px);
    }

    &::before {
      content: '';
      position: absolute;
      top: 0;
      left: 0;
      right: 0;
      height: 4px;
      background: linear-gradient(90deg, #3498db, #2980b9);
    }

    &.status-normal::before {
      background: linear-gradient(90deg, #67c23a, #5daf34);
    }

    &.status-caution::before {
      background: linear-gradient(90deg, #409eff, #337ecc);
    }

    &.status-warning::before {
      background: linear-gradient(90deg, #e6a23c, #cf9236);
    }

    &.status-critical::before {
      background: linear-gradient(90deg, #f56c6c, #dd6161);
    }

    .metric-icon {
      width: 56px;
      height: 56px;
      background: linear-gradient(45deg, var(--dashboard-admin-primary, #3498db), #2980b9);
      border-radius: 50%;
      display: flex;
      align-items: center;
      justify-content: center;
      color: white;
      font-size: 24px;
      margin: 0 auto 16px;
      box-shadow: 0 4px 12px rgba(52, 152, 219, 0.3);
    }

    .metric-content {
      text-align: center;
      margin-bottom: 12px;

      .metric-value {
        font-size: 32px;
        font-weight: 700;
        color: var(--dashboard-text-primary, #2c3e50);
        line-height: 1;
        margin-bottom: 8px;
      }

      .metric-label {
        font-size: 14px;
        color: var(--dashboard-text-secondary, #5a6c7d);
        font-weight: 500;
      }
    }

    .metric-status {
      text-align: center;
      padding: 6px 12px;
      border-radius: 20px;
      font-size: 12px;
      font-weight: 600;
      text-transform: uppercase;
      letter-spacing: 0.5px;

      &.status-normal {
        background: rgba(103, 194, 58, 0.1);
        color: #67c23a;
      }

      &.status-caution {
        background: rgba(64, 158, 255, 0.1);
        color: #409eff;
      }

      &.status-warning {
        background: rgba(230, 162, 60, 0.1);
        color: #e6a23c;
      }

      &.status-critical {
        background: rgba(245, 108, 108, 0.1);
        color: #f56c6c;
      }

      &.status-info {
        background: rgba(52, 152, 219, 0.1);
        color: #3498db;
      }
    }

    // 特定卡片樣式
    &.cpu .metric-icon {
      background: linear-gradient(45deg, #e74c3c, #c0392b);
      box-shadow: 0 4px 12px rgba(231, 76, 60, 0.3);
    }

    &.memory .metric-icon {
      background: linear-gradient(45deg, #9b59b6, #8e44ad);
      box-shadow: 0 4px 12px rgba(155, 89, 182, 0.3);
    }

    &.users .metric-icon {
      background: linear-gradient(45deg, #1abc9c, #16a085);
      box-shadow: 0 4px 12px rgba(26, 188, 156, 0.3);
    }
  }
}

// 響應式設計
@media (max-width: 768px) {
  .system-metrics {
    .metrics-grid {
      grid-template-columns: 1fr;
      gap: 16px;
    }

    .metric-card {
      padding: 20px;

      .metric-content {
        .metric-value {
          font-size: 28px;
        }
      }
    }
  }
}

// 動畫效果
.metric-card {
  animation: fadeInUp 0.6s ease-out;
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
</style>