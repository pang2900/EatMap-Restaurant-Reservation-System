<template>
  <div class="system-monitoring">
    <!-- 頁面標題 -->
    <div class="page-header">
      <h2 class="page-title">
        <i class="fas fa-desktop"></i>
        系統監控
      </h2>
      <div class="header-actions">
        <el-button type="primary" :icon="isAutoRefreshEnabled ? 'VideoPause' : 'VideoPlay'" @click="toggleAutoRefresh"
          :loading="hasAnyLoading">
          {{ isAutoRefreshEnabled ? '停止自動刷新' : '開始自動刷新' }}
        </el-button>
        <el-button :icon="Refresh" @click="handleManualRefresh" :loading="isRefreshing">
          手動刷新
        </el-button>
      </div>
    </div>

    <!-- 載入狀態 -->
    <div v-if="isInitialLoading" class="loading-container">
      <el-skeleton :rows="8" animated />
    </div>

    <!-- 錯誤狀態 -->
    <div v-else-if="hasError && !hasAnyData" class="error-container">
      <el-empty description="載入系統監控數據失敗">
        <el-button type="primary" @click="handleRetry">
          重新載入
        </el-button>
      </el-empty>
    </div>

    <!-- 主要內容 -->
    <div v-else class="monitoring-content">
      <!-- 系統指標卡片 -->
      <div class="metrics-section">
        <div class="section-header">
          <h3>
            <i class="fas fa-chart-line"></i>
            系統指標
          </h3>
          <div class="section-actions">
            <el-tag :type="systemHealthTagType" size="small" class="health-tag">
              {{ systemHealthText }}
            </el-tag>
            <span class="last-updated">
              最後更新: {{ formattedLastUpdate }}
            </span>
          </div>
        </div>

        <SystemMetrics :cpu-usage="metrics.cpuUsage" :memory-usage="metrics.memoryUsage"
          :active-users="metrics.activeUsers" :loading="isLoadingMetrics" :error="metricsError" />

        <!-- 業務指標卡片 -->
        <div class="business-metrics">
          <div class="metric-card">
            <div class="metric-icon">
              <i class="fas fa-user-plus"></i>
            </div>
            <div class="metric-content">
              <div class="metric-value">{{ formattedMetrics.todayNewMembers }}</div>
              <div class="metric-label">今日新增會員</div>
            </div>
          </div>

          <div class="metric-card">
            <div class="metric-icon">
              <i class="fas fa-calendar-check"></i>
            </div>
            <div class="metric-content">
              <div class="metric-value">{{ formattedMetrics.todayReservations }}</div>
              <div class="metric-label">今日預約數</div>
            </div>
          </div>
        </div>
      </div>

      <!-- 監控面板網格 -->
      <div class="monitoring-grid">
        <!-- 警報面板 -->
        <div class="grid-item alerts-panel">
          <div class="panel-header">
            <h3>
              <i class="fas fa-exclamation-triangle"></i>
              系統警報
              <el-badge v-if="criticalAlertsCount > 0" :value="criticalAlertsCount" type="danger" class="alert-badge" />
            </h3>
            <div class="panel-actions">
              <el-button size="small" @click="refreshAlerts" :loading="isLoadingAlerts">
                刷新
              </el-button>
            </div>
          </div>

          <AlertPanel :alerts="alerts" :loading="isLoadingAlerts" :error="alertsError" @dismiss="handleDismissAlert" />
        </div>

        <!-- 日誌檢視器 -->
        <div class="grid-item logs-panel">
          <div class="panel-header">
            <h3>
              <i class="fas fa-file-alt"></i>
              會員操作日誌
              <el-badge v-if="errorLogsCount > 0" :value="errorLogsCount" type="warning" class="log-badge" />
            </h3>
            <div class="panel-actions">
              <el-button size="small" @click="refreshLogs" :loading="isLoadingLogs">
                刷新
              </el-button>
            </div>
          </div>

          <LogViewer :logs="recentLogs" :loading="isLoadingLogs" :error="logsError" @refresh="handleRefreshLogs" />
        </div>
      </div>

      <!-- 系統狀態摘要 -->
      <div class="status-summary">
        <div class="summary-card">
          <h4>系統狀態摘要</h4>
          <div class="summary-grid">
            <div class="summary-item">
              <span class="summary-label">CPU 使用率:</span>
              <span class="summary-value" :class="getCpuStatusClass()">
                {{ formattedMetrics.cpuUsage }}
              </span>
            </div>
            <div class="summary-item">
              <span class="summary-label">記憶體使用率:</span>
              <span class="summary-value" :class="getMemoryStatusClass()">
                {{ formattedMetrics.memoryUsage }}
              </span>
            </div>
            <div class="summary-item">
              <span class="summary-label">活躍用戶:</span>
              <span class="summary-value">{{ formattedMetrics.activeUsers }}</span>
            </div>
            <div class="summary-item">
              <span class="summary-label">系統健康度:</span>
              <span class="summary-value" :class="getHealthStatusClass()">
                {{ systemHealthText }}
              </span>
            </div>
            <div class="summary-item">
              <span class="summary-label">警報數量:</span>
              <span class="summary-value" :class="getAlertsStatusClass()">
                {{ activeAlertsCount }}
              </span>
            </div>
            <div class="summary-item">
              <span class="summary-label">自動刷新:</span>
              <span class="summary-value" :class="isAutoRefreshEnabled ? 'status-active' : 'status-inactive'">
                {{ isAutoRefreshEnabled ? '已啟用' : '已停用' }}
              </span>
            </div>
          </div>
        </div>
      </div>
    </div>

    <!-- 全域錯誤提示 -->
    <el-alert v-if="hasError && hasAnyData" title="部分數據載入失敗" type="warning" :description="errorMessage" show-icon
      :closable="true" class="error-alert" />
  </div>
</template>

<script setup>
import { ref, computed, onMounted, onUnmounted, watch } from 'vue'
import { ElMessage, ElButton, ElTag, ElBadge, ElSkeleton, ElEmpty, ElAlert } from 'element-plus'
import { Refresh, VideoPlay, VideoPause } from '@element-plus/icons-vue'

// 導入組件
import SystemMetrics from '@/components/admin/system-monitoring/SystemMetrics.vue'
import AlertPanel from '@/components/admin/system-monitoring/AlertPanel.vue'
import LogViewer from '@/components/admin/system-monitoring/LogViewer.vue'

// 導入組合式函數
import { useSystemMonitoring } from '@/composables/useSystemMonitoring'

// ===== 組合式函數初始化 =====

// 系統監控 - 啟用自動刷新，每30秒刷新一次
const {
  isLoading,
  isInitialLoading,
  error,
  metrics,
  alerts,
  logs: recentLogs,
  formattedMetrics,
  systemHealthText,
  systemHealthTagType,
  criticalAlertsCount,
  errorLogsCount,
  formattedLastUpdate,
  isAutoRefreshEnabled,
  fetchMonitoringData,
  fetchMetrics,
  fetchAlerts,
  fetchLogs,
  refreshAll,
  startAutoRefresh,
  stopAutoRefresh,
  toggleAutoRefresh
} = useSystemMonitoring({
  autoFetch: true,
  autoRefresh: false, // 手動控制自動刷新
  refreshInterval: 30000, // 30秒
  showErrorMessage: false // 統一在頁面層處理錯誤訊息
})

// ===== 響應式狀態 =====

// 頁面狀態
const isRefreshing = ref(false)

// 載入狀態別名
const isLoadingMetrics = computed(() => isLoading.value)
const isLoadingAlerts = computed(() => isLoading.value)
const isLoadingLogs = computed(() => isLoading.value)

// 錯誤狀態別名
const metricsError = computed(() => error.value)
const alertsError = computed(() => error.value)
const logsError = computed(() => error.value)

// ===== 計算屬性 =====

// 是否有任何載入狀態
const hasAnyLoading = computed(() => {
  return isLoading.value || isRefreshing.value
})

// 是否有錯誤
const hasError = computed(() => {
  return !!error.value
})

// 是否有任何數據
const hasAnyData = computed(() => {
  return metrics.value.activeUsers > 0 || alerts.value.length > 0 || recentLogs.value.length > 0
})

// 錯誤訊息
const errorMessage = computed(() => {
  return error.value || ''
})

// 活躍警報數量
const activeAlertsCount = computed(() => {
  return alerts.value.length
})

// ===== 狀態樣式方法 =====

const getCpuStatusClass = () => {
  const usage = metrics.value.cpuUsage
  if (usage > 80) return 'status-critical'
  if (usage > 60) return 'status-warning'
  if (usage > 40) return 'status-caution'
  return 'status-normal'
}

const getMemoryStatusClass = () => {
  const usage = metrics.value.memoryUsage
  if (usage > 85) return 'status-critical'
  if (usage > 70) return 'status-warning'
  if (usage > 50) return 'status-caution'
  return 'status-normal'
}

const getHealthStatusClass = () => {
  const cpuUsage = metrics.value.cpuUsage
  const memoryUsage = metrics.value.memoryUsage

  if (cpuUsage > 80 || memoryUsage > 85) return 'status-critical'
  if (cpuUsage > 60 || memoryUsage > 70) return 'status-warning'
  return 'status-normal'
}

const getAlertsStatusClass = () => {
  const count = activeAlertsCount.value
  if (count > 5) return 'status-critical'
  if (count > 2) return 'status-warning'
  if (count > 0) return 'status-caution'
  return 'status-normal'
}

// ===== 事件處理方法 =====

/**
 * 處理手動刷新
 */
const handleManualRefresh = async () => {
  isRefreshing.value = true
  try {
    await refreshAll()
    ElMessage.success('數據已更新')
  } catch (err) {
    ElMessage.error('刷新失敗，請稍後再試')
  } finally {
    isRefreshing.value = false
  }
}

/**
 * 處理重試
 */
const handleRetry = async () => {
  await fetchMonitoringData()
}

/**
 * 處理警報忽略
 */
const handleDismissAlert = async (alertId) => {
  const index = alerts.value.findIndex(alert => alert.id === alertId)
  if (index !== -1) {
    alerts.value.splice(index, 1)
    ElMessage.success('警報已忽略')
  }
}

/**
 * 處理日誌刷新
 */
const handleRefreshLogs = async () => {
  try {
    await fetchLogs()
    ElMessage.success('日誌已刷新')
  } catch (err) {
    ElMessage.error('刷新日誌失敗')
  }
}

/**
 * 刷新警報
 */
const refreshAlerts = async () => {
  try {
    await fetchAlerts()
    ElMessage.success('警報已刷新')
  } catch (err) {
    ElMessage.error('刷新警報失敗')
  }
}

/**
 * 刷新日誌
 */
const refreshLogs = async () => {
  await handleRefreshLogs()
}

// ===== 生命週期 =====

// 組合式函數已經處理了 onMounted 和 onUnmounted

// ===== 監聽器 =====

// 監聽錯誤狀態，顯示錯誤訊息
watch(error, (newError) => {
  if (newError && hasAnyData.value) {
    ElMessage.error(newError)
  }
})

</script>

<style scoped lang="scss">
@use '@/styles/variables' as vars;
@use '@/styles/mixins' as mixins;

.system-monitoring {
  padding: 0;
  background-color: var(--dashboard-bg, #f8f9fa);
  min-height: 100vh;

  .page-header {
    display: flex;
    justify-content: space-between;
    align-items: center;
    margin-bottom: 24px;
    padding: 20px 24px;
    background: var(--dashboard-card-bg, #ffffff);
    border-radius: 8px;
    box-shadow: var(--dashboard-shadow-light, 0 2px 4px rgba(0, 0, 0, 0.05));

    .page-title {
      font-size: 24px;
      font-weight: 600;
      color: var(--dashboard-text-primary, #2c3e50);
      margin: 0;
      display: flex;
      align-items: center;
      gap: 12px;

      i {
        color: var(--dashboard-admin-primary, #3498db);
      }
    }

    .header-actions {
      display: flex;
      gap: 12px;
    }
  }

  .loading-container {
    padding: 24px;
    background: var(--dashboard-card-bg, #ffffff);
    border-radius: 8px;
    box-shadow: var(--dashboard-shadow-light, 0 2px 4px rgba(0, 0, 0, 0.05));
  }

  .error-container {
    padding: 48px 24px;
    background: var(--dashboard-card-bg, #ffffff);
    border-radius: 8px;
    box-shadow: var(--dashboard-shadow-light, 0 2px 4px rgba(0, 0, 0, 0.05));
    text-align: center;
  }

  .monitoring-content {
    .metrics-section {
      margin-bottom: 24px;

      .section-header {
        display: flex;
        justify-content: space-between;
        align-items: center;
        margin-bottom: 16px;
        padding: 0 4px;

        h3 {
          font-size: 18px;
          font-weight: 600;
          color: var(--dashboard-text-primary, #2c3e50);
          margin: 0;
          display: flex;
          align-items: center;
          gap: 8px;

          i {
            color: var(--dashboard-admin-primary, #3498db);
          }
        }

        .section-actions {
          display: flex;
          align-items: center;
          gap: 12px;

          .health-tag {
            font-weight: 600;
          }

          .last-updated {
            font-size: 12px;
            color: var(--dashboard-text-muted, #95a5a6);
          }
        }
      }

      .business-metrics {
        display: grid;
        grid-template-columns: repeat(auto-fit, minmax(250px, 1fr));
        gap: 16px;
        margin-top: 16px;

        .metric-card {
          background: var(--dashboard-card-bg, #ffffff);
          border-radius: 8px;
          padding: 20px;
          box-shadow: var(--dashboard-shadow-light, 0 2px 4px rgba(0, 0, 0, 0.05));
          display: flex;
          align-items: center;
          gap: 16px;
          transition: all 0.3s ease;

          &:hover {
            box-shadow: var(--dashboard-shadow-medium, 0 4px 12px rgba(0, 0, 0, 0.1));
            transform: translateY(-2px);
          }

          .metric-icon {
            width: 48px;
            height: 48px;
            background: linear-gradient(45deg, var(--dashboard-admin-primary, #3498db), #2980b9);
            border-radius: 50%;
            display: flex;
            align-items: center;
            justify-content: center;
            color: white;
            font-size: 20px;
          }

          .metric-content {
            flex: 1;

            .metric-value {
              font-size: 28px;
              font-weight: 700;
              color: var(--dashboard-text-primary, #2c3e50);
              line-height: 1;
              margin-bottom: 4px;
            }

            .metric-label {
              font-size: 14px;
              color: var(--dashboard-text-secondary, #5a6c7d);
              font-weight: 500;
            }
          }
        }
      }
    }

    .monitoring-grid {
      display: grid;
      grid-template-columns: 1fr 1fr;
      gap: 24px;
      margin-bottom: 24px;

      .grid-item {
        background: var(--dashboard-card-bg, #ffffff);
        border-radius: 8px;
        box-shadow: var(--dashboard-shadow-light, 0 2px 4px rgba(0, 0, 0, 0.05));
        overflow: hidden;

        .panel-header {
          display: flex;
          justify-content: space-between;
          align-items: center;
          padding: 16px 20px;
          border-bottom: 1px solid var(--dashboard-border-light, #e9ecef);
          background: var(--dashboard-bg-light, #f8f9fa);

          h3 {
            font-size: 16px;
            font-weight: 600;
            color: var(--dashboard-text-primary, #2c3e50);
            margin: 0;
            display: flex;
            align-items: center;
            gap: 8px;

            i {
              color: var(--dashboard-admin-primary, #3498db);
            }

            .alert-badge,
            .log-badge {
              margin-left: 8px;
            }
          }

          .panel-actions {
            display: flex;
            gap: 8px;
          }
        }
      }

      .alerts-panel {
        min-height: 400px;
      }

      .logs-panel {
        min-height: 400px;
      }
    }

    .status-summary {
      .summary-card {
        background: var(--dashboard-card-bg, #ffffff);
        border-radius: 8px;
        padding: 24px;
        box-shadow: var(--dashboard-shadow-light, 0 2px 4px rgba(0, 0, 0, 0.05));

        h4 {
          font-size: 18px;
          font-weight: 600;
          color: var(--dashboard-text-primary, #2c3e50);
          margin: 0 0 20px 0;
        }

        .summary-grid {
          display: grid;
          grid-template-columns: repeat(auto-fit, minmax(200px, 1fr));
          gap: 16px;

          .summary-item {
            display: flex;
            justify-content: space-between;
            align-items: center;
            padding: 12px 16px;
            background: var(--dashboard-bg-light, #f8f9fa);
            border-radius: 6px;
            border-left: 4px solid var(--dashboard-border-light, #e9ecef);

            .summary-label {
              font-size: 14px;
              color: var(--dashboard-text-secondary, #5a6c7d);
              font-weight: 500;
            }

            .summary-value {
              font-size: 14px;
              font-weight: 600;

              &.status-normal {
                color: var(--dashboard-success-color, #67c23a);
              }

              &.status-caution {
                color: var(--dashboard-info-color, #409eff);
              }

              &.status-warning {
                color: var(--dashboard-warning-color, #e6a23c);
              }

              &.status-critical {
                color: var(--dashboard-danger-color, #f56c6c);
              }

              &.status-active {
                color: var(--dashboard-success-color, #67c23a);
              }

              &.status-inactive {
                color: var(--dashboard-text-muted, #95a5a6);
              }

              &.status-unknown {
                color: var(--dashboard-text-muted, #95a5a6);
              }
            }
          }
        }
      }
    }
  }

  .error-alert {
    margin-top: 16px;
  }
}

// 響應式設計
@include mixins.media-down(lg) {
  .system-monitoring {
    .monitoring-content {
      .monitoring-grid {
        grid-template-columns: 1fr;
      }

      .metrics-section {
        .business-metrics {
          grid-template-columns: 1fr;
        }
      }

      .status-summary {
        .summary-card {
          .summary-grid {
            grid-template-columns: 1fr;
          }
        }
      }
    }
  }
}

@include mixins.media-down(md) {
  .system-monitoring {
    .page-header {
      flex-direction: column;
      gap: 16px;
      align-items: stretch;

      .header-actions {
        justify-content: center;
      }
    }

    .monitoring-content {
      .metrics-section {
        .section-header {
          flex-direction: column;
          gap: 12px;
          align-items: stretch;

          .section-actions {
            justify-content: space-between;
          }
        }
      }
    }
  }
}

@include mixins.media-down(sm) {
  .system-monitoring {
    .page-header {
      padding: 16px;

      .page-title {
        font-size: 20px;
      }

      .header-actions {
        flex-direction: column;
        gap: 8px;

        .el-button {
          width: 100%;
        }
      }
    }

    .monitoring-content {
      .metrics-section {
        .business-metrics {
          .metric-card {
            padding: 16px;

            .metric-content {
              .metric-value {
                font-size: 24px;
              }
            }
          }
        }
      }

      .monitoring-grid {
        .grid-item {
          .panel-header {
            padding: 12px 16px;

            h3 {
              font-size: 14px;
            }
          }
        }
      }

      .status-summary {
        .summary-card {
          padding: 16px;

          .summary-grid {
            .summary-item {
              padding: 8px 12px;
              flex-direction: column;
              gap: 4px;
              text-align: center;
            }
          }
        }
      }
    }
  }
}

// 動畫效果
.monitoring-content {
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

// 載入狀態動畫
.loading-container {
  animation: pulse 1.5s ease-in-out infinite;
}

@keyframes pulse {

  0%,
  100% {
    opacity: 1;
  }

  50% {
    opacity: 0.8;
  }
}
</style>