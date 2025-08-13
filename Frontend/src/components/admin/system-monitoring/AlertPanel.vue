<template>
  <div class="alert-panel">
    <!-- 載入狀態 -->
    <div v-if="loading" class="loading-container">
      <el-skeleton :rows="4" animated />
    </div>
    
    <!-- 錯誤狀態 -->
    <div v-else-if="error" class="error-container">
      <el-alert
        title="載入警報失敗"
        :description="error"
        type="error"
        show-icon
        :closable="false"
      />
    </div>
    
    <!-- 無警報狀態 -->
    <div v-else-if="!alerts || alerts.length === 0" class="empty-container">
      <el-empty description="目前沒有系統警報" :image-size="80">
        <template #image>
          <i class="fas fa-shield-alt empty-icon"></i>
        </template>
      </el-empty>
    </div>
    
    <!-- 警報列表 -->
    <div v-else class="alert-list">
      <div 
        v-for="alert in alerts" 
        :key="alert.id" 
        class="alert-item" 
        :class="[`severity-${alert.severity}`, { 'alert-animate': true }]"
      >
        <div class="alert-icon">
          <i :class="getAlertIcon(alert.severity)"></i>
        </div>
        <div class="alert-content">
          <div class="alert-header">
            <div class="alert-title">{{ alert.title }}</div>
            <div class="alert-severity" :class="`severity-${alert.severity}`">
              {{ getSeverityText(alert.severity) }}
            </div>
          </div>
          <div class="alert-message">{{ alert.message }}</div>
          <div class="alert-time">
            <i class="fas fa-clock"></i>
            {{ alert.timestamp }}
          </div>
        </div>
        <div class="alert-actions">
          <el-button 
            type="text" 
            size="small"
            @click="dismissAlert(alert.id)"
            class="dismiss-button"
          >
            <i class="fas fa-times"></i>
          </el-button>
        </div>
      </div>
    </div>
  </div>
</template>

<script setup>
import { ElSkeleton, ElAlert, ElEmpty, ElButton } from 'element-plus'

// 警報面板組件
const props = defineProps({
  alerts: {
    type: Array,
    default: () => []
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

const emit = defineEmits(['dismiss'])

const dismissAlert = (alertId) => {
  emit('dismiss', alertId)
}

const getAlertIcon = (severity) => {
  switch (severity) {
    case 'critical': return 'fas fa-exclamation-triangle'
    case 'warning': return 'fas fa-exclamation-circle'
    case 'info': return 'fas fa-info-circle'
    default: return 'fas fa-bell'
  }
}

const getSeverityText = (severity) => {
  switch (severity) {
    case 'critical': return '嚴重'
    case 'warning': return '警告'
    case 'info': return '資訊'
    default: return '一般'
  }
}
</script>

<style scoped lang="scss">
.alert-panel {
  height: 100%;
  display: flex;
  flex-direction: column;

  .loading-container,
  .error-container,
  .empty-container {
    padding: 20px;
    flex: 1;
    display: flex;
    align-items: center;
    justify-content: center;
  }

  .empty-container {
    .empty-icon {
      font-size: 48px;
      color: var(--dashboard-text-muted, #95a5a6);
    }
  }

  .alert-list {
    flex: 1;
    overflow-y: auto;
    padding: 16px;
    max-height: 350px;

    &::-webkit-scrollbar {
      width: 6px;
    }

    &::-webkit-scrollbar-track {
      background: var(--dashboard-bg-light, #f8f9fa);
      border-radius: 3px;
    }

    &::-webkit-scrollbar-thumb {
      background: var(--dashboard-border-light, #e9ecef);
      border-radius: 3px;

      &:hover {
        background: var(--dashboard-text-muted, #95a5a6);
      }
    }
  }

  .alert-item {
    display: flex;
    align-items: flex-start;
    gap: 12px;
    padding: 16px;
    margin-bottom: 12px;
    border-radius: 8px;
    border-left: 4px solid;
    background: var(--dashboard-card-bg, #ffffff);
    box-shadow: var(--dashboard-shadow-light, 0 2px 4px rgba(0, 0, 0, 0.05));
    transition: all 0.3s ease;
    position: relative;
    overflow: hidden;

    &:hover {
      box-shadow: var(--dashboard-shadow-medium, 0 4px 12px rgba(0, 0, 0, 0.1));
      transform: translateX(2px);
    }

    &:last-child {
      margin-bottom: 0;
    }

    &.severity-critical {
      border-color: var(--dashboard-danger-color, #f56c6c);
      background: linear-gradient(135deg, #fff5f5 0%, #ffffff 100%);

      .alert-icon {
        color: var(--dashboard-danger-color, #f56c6c);
        background: rgba(245, 108, 108, 0.1);
      }
    }

    &.severity-warning {
      border-color: var(--dashboard-warning-color, #e6a23c);
      background: linear-gradient(135deg, #fffbf0 0%, #ffffff 100%);

      .alert-icon {
        color: var(--dashboard-warning-color, #e6a23c);
        background: rgba(230, 162, 60, 0.1);
      }
    }

    &.severity-info {
      border-color: var(--dashboard-info-color, #409eff);
      background: linear-gradient(135deg, #f0f9ff 0%, #ffffff 100%);

      .alert-icon {
        color: var(--dashboard-info-color, #409eff);
        background: rgba(64, 158, 255, 0.1);
      }
    }

    .alert-icon {
      width: 40px;
      height: 40px;
      border-radius: 50%;
      display: flex;
      align-items: center;
      justify-content: center;
      font-size: 18px;
      flex-shrink: 0;
    }

    .alert-content {
      flex: 1;
      min-width: 0;

      .alert-header {
        display: flex;
        justify-content: space-between;
        align-items: flex-start;
        margin-bottom: 8px;
        gap: 12px;

        .alert-title {
          font-weight: 600;
          color: var(--dashboard-text-primary, #2c3e50);
          font-size: 14px;
          line-height: 1.4;
          flex: 1;
        }

        .alert-severity {
          padding: 2px 8px;
          border-radius: 12px;
          font-size: 11px;
          font-weight: 600;
          text-transform: uppercase;
          letter-spacing: 0.5px;
          flex-shrink: 0;

          &.severity-critical {
            background: rgba(245, 108, 108, 0.1);
            color: var(--dashboard-danger-color, #f56c6c);
          }

          &.severity-warning {
            background: rgba(230, 162, 60, 0.1);
            color: var(--dashboard-warning-color, #e6a23c);
          }

          &.severity-info {
            background: rgba(64, 158, 255, 0.1);
            color: var(--dashboard-info-color, #409eff);
          }
        }
      }

      .alert-message {
        color: var(--dashboard-text-secondary, #5a6c7d);
        font-size: 13px;
        line-height: 1.5;
        margin-bottom: 8px;
        word-wrap: break-word;
      }

      .alert-time {
        font-size: 12px;
        color: var(--dashboard-text-muted, #95a5a6);
        display: flex;
        align-items: center;
        gap: 4px;

        i {
          font-size: 10px;
        }
      }
    }

    .alert-actions {
      display: flex;
      align-items: flex-start;
      flex-shrink: 0;

      .dismiss-button {
        width: 28px;
        height: 28px;
        border-radius: 50%;
        display: flex;
        align-items: center;
        justify-content: center;
        color: var(--dashboard-text-muted, #95a5a6);
        transition: all 0.2s ease;

        &:hover {
          background: rgba(245, 108, 108, 0.1);
          color: var(--dashboard-danger-color, #f56c6c);
        }

        i {
          font-size: 12px;
        }
      }
    }
  }
}

// 動畫效果
.alert-animate {
  animation: slideInRight 0.4s ease-out;
}

@keyframes slideInRight {
  from {
    opacity: 0;
    transform: translateX(20px);
  }
  to {
    opacity: 1;
    transform: translateX(0);
  }
}

// 響應式設計
@media (max-width: 768px) {
  .alert-panel {
    .alert-list {
      padding: 12px;
    }

    .alert-item {
      padding: 12px;
      gap: 10px;

      .alert-content {
        .alert-header {
          flex-direction: column;
          align-items: flex-start;
          gap: 6px;

          .alert-severity {
            align-self: flex-start;
          }
        }

        .alert-message {
          font-size: 12px;
        }
      }

      .alert-icon {
        width: 36px;
        height: 36px;
        font-size: 16px;
      }
    }
  }
}
</style>