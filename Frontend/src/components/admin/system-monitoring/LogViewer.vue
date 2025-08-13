<template>
  <div class="log-viewer">
    <!-- 載入狀態 -->
    <div v-if="loading" class="loading-container">
      <el-skeleton :rows="6" animated />
    </div>
    
    <!-- 錯誤狀態 -->
    <div v-else-if="error" class="error-container">
      <el-alert
        title="載入日誌失敗"
        :description="error"
        type="error"
        show-icon
        :closable="false"
      />
    </div>
    
    <!-- 正常顯示 -->
    <div v-else>
      <!-- 控制面板 -->
      <div class="log-controls">
        <div class="control-group">
          <label class="control-label">日誌等級:</label>
          <el-select v-model="logLevel" size="small" style="width: 120px">
            <el-option label="所有等級" value="all" />
            <el-option label="錯誤" value="error" />
            <el-option label="警告" value="warning" />
            <el-option label="資訊" value="info" />
            <el-option label="除錯" value="debug" />
          </el-select>
        </div>
        
        <div class="control-stats">
          <span class="stats-item">
            總計: <strong>{{ logs.length }}</strong>
          </span>
          <span class="stats-item">
            顯示: <strong>{{ filteredLogs.length }}</strong>
          </span>
          <span class="stats-item error-count" v-if="errorCount > 0">
            錯誤: <strong>{{ errorCount }}</strong>
          </span>
        </div>
      </div>

      <!-- 無日誌狀態 -->
      <div v-if="!logs || logs.length === 0" class="empty-container">
        <el-empty description="目前沒有會員操作日誌" :image-size="80">
          <template #image>
            <i class="fas fa-file-alt empty-icon"></i>
          </template>
        </el-empty>
      </div>

      <!-- 日誌內容 -->
      <div v-else class="log-content">
        <div 
          v-for="log in filteredLogs" 
          :key="log.id" 
          class="log-entry" 
          :class="[`level-${log.level}`, { 'log-animate': true }]"
        >
          <div class="log-header">
            <span class="log-time">
              <i class="fas fa-clock"></i>
              {{ log.timestamp }}
            </span>
            <span class="log-level" :class="`level-${log.level}`">
              <i :class="getLogIcon(log.level)"></i>
              {{ getLevelText(log.level) }}
            </span>
          </div>
          <div class="log-message">{{ log.message }}</div>
          <div v-if="log.operatorName || log.ipAddress" class="log-meta">
            <span v-if="log.operatorName" class="meta-item">
              <i class="fas fa-user"></i>
              {{ log.operatorName }}
            </span>
            <span v-if="log.ipAddress" class="meta-item">
              <i class="fas fa-globe"></i>
              {{ log.ipAddress }}
            </span>
          </div>
        </div>
      </div>
    </div>
  </div>
</template>

<script setup>
import { ref, computed } from 'vue'
import { ElSkeleton, ElAlert, ElEmpty, ElSelect, ElOption } from 'element-plus'

// 日誌檢視器組件
const props = defineProps({
  logs: {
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

const logLevel = ref('all')

const filteredLogs = computed(() => {
  if (logLevel.value === 'all') {
    return props.logs
  }
  return props.logs.filter(log => log.level === logLevel.value)
})

const errorCount = computed(() => {
  return props.logs.filter(log => log.level === 'error').length
})

const emit = defineEmits(['refresh'])

const refreshLogs = () => {
  emit('refresh')
}

const getLogIcon = (level) => {
  switch (level) {
    case 'error': return 'fas fa-exclamation-circle'
    case 'warning': return 'fas fa-exclamation-triangle'
    case 'info': return 'fas fa-info-circle'
    case 'debug': return 'fas fa-bug'
    default: return 'fas fa-circle'
  }
}

const getLevelText = (level) => {
  switch (level) {
    case 'error': return '錯誤'
    case 'warning': return '警告'
    case 'info': return '資訊'
    case 'debug': return '除錯'
    default: return level.toUpperCase()
  }
}
</script>

<style scoped lang="scss">
.log-viewer {
  height: 100%;
  display: flex;
  flex-direction: column;

  .loading-container,
  .error-container {
    padding: 20px;
    flex: 1;
    display: flex;
    align-items: center;
    justify-content: center;
  }

  .log-controls {
    display: flex;
    justify-content: space-between;
    align-items: center;
    padding: 16px;
    background: var(--dashboard-bg-light, #f8f9fa);
    border-bottom: 1px solid var(--dashboard-border-light, #e9ecef);
    gap: 16px;

    .control-group {
      display: flex;
      align-items: center;
      gap: 8px;

      .control-label {
        font-size: 14px;
        color: var(--dashboard-text-secondary, #5a6c7d);
        font-weight: 500;
      }
    }

    .control-stats {
      display: flex;
      align-items: center;
      gap: 16px;

      .stats-item {
        font-size: 12px;
        color: var(--dashboard-text-muted, #95a5a6);

        strong {
          color: var(--dashboard-text-primary, #2c3e50);
        }

        &.error-count strong {
          color: var(--dashboard-danger-color, #f56c6c);
        }
      }
    }
  }

  .empty-container {
    flex: 1;
    display: flex;
    align-items: center;
    justify-content: center;
    padding: 40px 20px;

    .empty-icon {
      font-size: 48px;
      color: var(--dashboard-text-muted, #95a5a6);
    }
  }

  .log-content {
    flex: 1;
    overflow-y: auto;
    background: #1e1e1e;
    font-family: 'Consolas', 'Monaco', 'Courier New', monospace;
    font-size: 13px;
    line-height: 1.4;
    max-height: 350px;

    &::-webkit-scrollbar {
      width: 8px;
    }

    &::-webkit-scrollbar-track {
      background: #2d2d2d;
    }

    &::-webkit-scrollbar-thumb {
      background: #555;
      border-radius: 4px;

      &:hover {
        background: #777;
      }
    }
  }

  .log-entry {
    padding: 12px 16px;
    border-bottom: 1px solid #333;
    transition: background-color 0.2s ease;

    &:hover {
      background: rgba(255, 255, 255, 0.05);
    }

    &:last-child {
      border-bottom: none;
    }

    .log-header {
      display: flex;
      justify-content: space-between;
      align-items: center;
      margin-bottom: 6px;
      gap: 12px;

      .log-time {
        color: #888;
        font-size: 12px;
        display: flex;
        align-items: center;
        gap: 6px;
        flex-shrink: 0;

        i {
          font-size: 10px;
        }
      }

      .log-level {
        padding: 2px 8px;
        border-radius: 12px;
        font-size: 11px;
        font-weight: 600;
        text-transform: uppercase;
        letter-spacing: 0.5px;
        display: flex;
        align-items: center;
        gap: 4px;
        flex-shrink: 0;

        i {
          font-size: 10px;
        }

        &.level-error {
          background: rgba(245, 108, 108, 0.2);
          color: #ff6b6b;
          border: 1px solid rgba(245, 108, 108, 0.3);
        }

        &.level-warning {
          background: rgba(230, 162, 60, 0.2);
          color: #ffa726;
          border: 1px solid rgba(230, 162, 60, 0.3);
        }

        &.level-info {
          background: rgba(64, 158, 255, 0.2);
          color: #42a5f5;
          border: 1px solid rgba(64, 158, 255, 0.3);
        }

        &.level-debug {
          background: rgba(156, 39, 176, 0.2);
          color: #ab47bc;
          border: 1px solid rgba(156, 39, 176, 0.3);
        }
      }
    }

    .log-message {
      color: #e0e0e0;
      word-wrap: break-word;
      white-space: pre-wrap;
      margin-bottom: 6px;
      line-height: 1.5;
    }

    .log-meta {
      display: flex;
      gap: 16px;
      font-size: 11px;
      color: #666;

      .meta-item {
        display: flex;
        align-items: center;
        gap: 4px;

        i {
          font-size: 10px;
        }
      }
    }

    // 不同等級的整體樣式
    &.level-error {
      border-left: 3px solid #ff6b6b;
      background: linear-gradient(90deg, rgba(245, 108, 108, 0.05) 0%, transparent 100%);
    }

    &.level-warning {
      border-left: 3px solid #ffa726;
      background: linear-gradient(90deg, rgba(230, 162, 60, 0.05) 0%, transparent 100%);
    }

    &.level-info {
      border-left: 3px solid #42a5f5;
      background: linear-gradient(90deg, rgba(64, 158, 255, 0.05) 0%, transparent 100%);
    }

    &.level-debug {
      border-left: 3px solid #ab47bc;
      background: linear-gradient(90deg, rgba(156, 39, 176, 0.05) 0%, transparent 100%);
    }
  }
}

// 動畫效果
.log-animate {
  animation: fadeInLeft 0.3s ease-out;
}

@keyframes fadeInLeft {
  from {
    opacity: 0;
    transform: translateX(-10px);
  }
  to {
    opacity: 1;
    transform: translateX(0);
  }
}

// 響應式設計
@media (max-width: 768px) {
  .log-viewer {
    .log-controls {
      flex-direction: column;
      align-items: stretch;
      gap: 12px;

      .control-stats {
        justify-content: space-between;
      }
    }

    .log-content {
      font-size: 12px;
    }

    .log-entry {
      padding: 10px 12px;

      .log-header {
        flex-direction: column;
        align-items: flex-start;
        gap: 6px;

        .log-time {
          font-size: 11px;
        }

        .log-level {
          align-self: flex-start;
        }
      }

      .log-message {
        font-size: 12px;
      }

      .log-meta {
        flex-direction: column;
        gap: 4px;
      }
    }
  }
}
</style>