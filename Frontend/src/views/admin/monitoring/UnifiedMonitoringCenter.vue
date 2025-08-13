<template>
  <div class="unified-monitoring-center">
    <!-- 頁面操作區 -->
    <div class="page-actions">
      <div class="actions-left">
        <div v-if="lastUpdated" class="last-updated">
          最後更新：{{ formatDateTime(lastUpdated) }}
        </div>
      </div>
      
      <div class="actions-right">
        <el-button 
          type="primary" 
          :icon="autoRefreshEnabled ? 'VideoPause' : 'VideoPlay'"
          @click="handleToggleAutoRefresh"
          :loading="isLoading"
          size="small"
        >
          {{ autoRefreshEnabled ? '停止自動刷新' : '開始自動刷新' }}
        </el-button>
        
        <el-button 
          :icon="Refresh" 
          @click="handleManualRefresh" 
          :loading="isLoading"
          size="small"
        >
          手動刷新
        </el-button>
      </div>
    </div>

    <!-- 載入狀態 -->
    <div v-if="isInitialLoading" class="loading-container">
      <el-skeleton :rows="8" animated />
    </div>

    <!-- 錯誤狀態 -->
    <div v-else-if="error && !hasAnyData" class="error-container">
      <el-empty description="載入監控數據失敗">
        <el-button type="primary" @click="handleRetry">
          重新載入
        </el-button>
      </el-empty>
    </div>

    <!-- 主要內容 -->
    <div v-else class="monitoring-content">
      <!-- 關鍵指標概覽 -->
      <div class="metrics-overview">
        <div class="section-title">
          <h2>
            <i class="fas fa-tachometer-alt"></i>
            關鍵指標概覽
          </h2>
        </div>
        
        <div class="metrics-grid">
          <!-- 總用戶數 -->
          <div class="metric-card primary">
            <div class="metric-icon">
              <i class="fas fa-users"></i>
            </div>
            <div class="metric-content">
              <div class="metric-value">{{ formatNumber(keyMetrics.totalUsers) }}</div>
              <div class="metric-label">總用戶數</div>
              <div class="metric-change">
                <i class="fas fa-arrow-up text-success"></i>
                +{{ keyMetrics.newUsersToday }} 今日新增
              </div>
            </div>
          </div>

          <!-- 活躍用戶 -->
          <div class="metric-card success">
            <div class="metric-icon">
              <i class="fas fa-user-check"></i>
            </div>
            <div class="metric-content">
              <div class="metric-value">{{ formatNumber(keyMetrics.activeUsers) }}</div>
              <div class="metric-label">活躍用戶</div>
              <div class="metric-change">過去7天內活動</div>
            </div>
          </div>

          <!-- 系統健康度 -->
          <div class="metric-card" :class="systemHealthStatus.color">
            <div class="metric-icon">
              <i class="fas fa-heartbeat"></i>
            </div>
            <div class="metric-content">
              <div class="metric-value">{{ systemHealthStatus.text }}</div>
              <div class="metric-label">系統健康度</div>
              <div class="metric-change">
                CPU: {{ keyMetrics.cpuUsage }}% | 記憶體: {{ keyMetrics.memoryUsage }}%
              </div>
            </div>
          </div>

          <!-- 資料庫大小 -->
          <div class="metric-card info">
            <div class="metric-icon">
              <i class="fas fa-database"></i>
            </div>
            <div class="metric-content">
              <div class="metric-value">{{ keyMetrics.databaseSize }}</div>
              <div class="metric-label">資料庫大小</div>
              <div class="metric-change">使用率 {{ databaseInfo.usagePercentage }}%</div>
            </div>
          </div>
        </div>
      </div>

      <!-- 警報中心 -->
      <div v-if="systemAlerts.length > 0" class="alerts-section">
        <div class="section-title">
          <h2>
            <i class="fas fa-exclamation-triangle"></i>
            系統警報
            <el-badge 
              v-if="criticalAlertsCount > 0" 
              :value="criticalAlertsCount" 
              type="danger" 
              class="alert-badge"
            />
          </h2>
        </div>
        
        <div class="alerts-grid">
          <div 
            v-for="alert in systemAlerts.slice(0, 4)" 
            :key="alert.id"
            class="alert-card"
            :class="alert.severity"
          >
            <div class="alert-icon">
              <i :class="getAlertIcon(alert.severity)"></i>
            </div>
            <div class="alert-content">
              <div class="alert-title">{{ alert.title }}</div>
              <div class="alert-message">{{ alert.message }}</div>
              <div class="alert-time">{{ alert.timestamp }}</div>
            </div>
          </div>
        </div>
      </div>

      <!-- 監控面板網格 -->
      <div class="monitoring-panels">
        <!-- 用戶分析面板 -->
        <div class="panel user-analysis-panel">
          <div class="panel-header">
            <h3>
              <i class="fas fa-users-cog"></i>
              用戶分析
            </h3>
            <el-button size="small" @click="refreshUserData" :loading="isLoading">
              刷新
            </el-button>
          </div>
          
          <div class="panel-content">
            <!-- 用戶等級分布 -->
            <div class="chart-container">
              <h4>用戶等級分布</h4>
              <div class="level-distribution">
                <div 
                  v-for="level in userLevelDistribution.slice(0, 5)" 
                  :key="level.level"
                  class="level-item"
                >
                  <div class="level-info">
                    <span class="level-badge">Lv.{{ level.level }}</span>
                    <span class="level-count">{{ level.count }} 人</span>
                  </div>
                  <div class="level-progress">
                    <div 
                      class="progress-bar"
                      :style="{ width: getLevelPercentage(level.count) + '%' }"
                    ></div>
                  </div>
                </div>
              </div>
            </div>

            <!-- 註冊趨勢 -->
            <div class="chart-container">
              <h4>最近註冊趨勢</h4>
              <div class="trend-chart">
                <div 
                  v-for="item in userRegistrationTrend.slice(-7)" 
                  :key="item.date"
                  class="trend-item"
                >
                  <div class="trend-date">{{ formatDate(item.date) }}</div>
                  <div class="trend-bar">
                    <div 
                      class="bar"
                      :style="{ height: getTrendHeight(item.count) + '%' }"
                    ></div>
                  </div>
                  <div class="trend-count">{{ item.count }}</div>
                </div>
              </div>
            </div>
          </div>
        </div>

        <!-- 系統性能面板 -->
        <div class="panel system-performance-panel">
          <div class="panel-header">
            <h3>
              <i class="fas fa-server"></i>
              系統性能
            </h3>
            <el-button size="small" @click="refreshSystemData" :loading="isLoading">
              刷新
            </el-button>
          </div>
          
          <div class="panel-content">
            <!-- 系統資源使用率 -->
            <div class="resource-usage">
              <div class="resource-item">
                <div class="resource-label">
                  <i class="fas fa-microchip"></i>
                  CPU 使用率
                </div>
                <div class="resource-meter">
                  <div class="meter-track">
                    <div 
                      class="meter-fill cpu"
                      :style="{ width: systemMetrics.cpuUsage + '%' }"
                      :class="getCpuStatusClass(systemMetrics.cpuUsage)"
                    ></div>
                  </div>
                  <div class="meter-value">{{ systemMetrics.cpuUsage }}%</div>
                </div>
              </div>

              <div class="resource-item">
                <div class="resource-label">
                  <i class="fas fa-memory"></i>
                  記憶體使用率
                </div>
                <div class="resource-meter">
                  <div class="meter-track">
                    <div 
                      class="meter-fill memory"
                      :style="{ width: systemMetrics.memoryUsage + '%' }"
                      :class="getMemoryStatusClass(systemMetrics.memoryUsage)"
                    ></div>
                  </div>
                  <div class="meter-value">{{ systemMetrics.memoryUsage }}%</div>
                </div>
              </div>
            </div>

            <!-- 系統狀態 -->
            <div class="system-status">
              <div class="status-item">
                <span class="status-label">系統運行時間：</span>
                <span class="status-value">{{ systemStatus.uptime }}</span>
              </div>
              <div class="status-item">
                <span class="status-label">資料庫連接：</span>
                <span 
                  class="status-value"
                  :class="systemStatus.databaseConnection ? 'text-success' : 'text-danger'"
                >
                  {{ systemStatus.databaseConnection ? '正常' : '異常' }}
                </span>
              </div>
              <div class="status-item">
                <span class="status-label">服務狀態：</span>
                <span class="status-services">
                  <span 
                    v-for="service in systemStatus.services" 
                    :key="service.name"
                    class="service-badge"
                    :class="service.status"
                  >
                    {{ service.name }}
                  </span>
                </span>
              </div>
            </div>
          </div>
        </div>
      </div>

      <!-- 最活躍用戶 -->
      <div class="active-users-section">
        <div class="section-title">
          <h2>
            <i class="fas fa-star"></i>
            最活躍用戶
          </h2>
        </div>
        
        <div class="active-users-grid">
          <div 
            v-for="(user, index) in topActiveUsers.slice(0, 6)" 
            :key="user.memberId"
            class="user-card"
          >
            <div class="user-rank">{{ index + 1 }}</div>
            <div class="user-info">
              <div class="user-name">{{ user.nickname }}</div>
              <div class="user-level">Lv.{{ user.level }}</div>
            </div>
            <div class="user-stats">
              <div class="stat-value">{{ user.reservationCount }}</div>
              <div class="stat-label">預約次數</div>
            </div>
          </div>
        </div>
      </div>
    </div>

    <!-- 全域錯誤提示 -->
    <el-alert 
      v-if="error && hasAnyData" 
      title="部分數據載入失敗" 
      type="warning" 
      :description="error" 
      show-icon
      :closable="true" 
      class="error-alert" 
    />
  </div>
</template>

<script setup>
import { ref, computed } from 'vue'
import { ElMessage, ElButton, ElBadge, ElSkeleton, ElEmpty, ElAlert } from 'element-plus'
import { Refresh, VideoPlay, VideoPause } from '@element-plus/icons-vue'
import { useUnifiedMonitoring } from '@/composables/useUnifiedMonitoring'

// ===== 組合式函數初始化 =====
const {
  isLoading,
  isInitialLoading,
  error,
  lastUpdated,
  userMetrics,
  userLevelDistribution,
  userRegistrationTrend,
  topActiveUsers,
  systemMetrics,
  systemStatus,
  databaseInfo,
  systemAlerts,
  unifiedMetrics,
  systemHealthStatus,
  criticalAlertsCount,
  warningAlertsCount,
  fetchAllData,
  refreshUserData,
  refreshSystemData,
  toggleAutoRefresh
} = useUnifiedMonitoring({
  autoRefresh: false,
  showErrorMessage: false
})

// ===== 響應式狀態 =====
const autoRefreshEnabled = ref(false)

// ===== 計算屬性 =====
const keyMetrics = computed(() => unifiedMetrics.value.keyMetrics)

const hasAnyData = computed(() => {
  return userMetrics.value.totalUsers > 0 || 
         systemMetrics.value.activeUsers > 0 || 
         systemAlerts.value.length > 0
})

// ===== 事件處理方法 =====
const handleManualRefresh = async () => {
  try {
    await fetchAllData()
    ElMessage.success('監控數據已更新')
  } catch (err) {
    ElMessage.error('刷新失敗，請稍後再試')
  }
}

const handleToggleAutoRefresh = () => {
  autoRefreshEnabled.value = toggleAutoRefresh()
  ElMessage.info(autoRefreshEnabled.value ? '已開啟自動刷新' : '已關閉自動刷新')
}

const handleRetry = async () => {
  await fetchAllData()
}

// ===== 格式化方法 =====
const formatNumber = (num) => {
  if (num >= 1000000) {
    return (num / 1000000).toFixed(1) + 'M'
  } else if (num >= 1000) {
    return (num / 1000).toFixed(1) + 'K'
  }
  return num.toString()
}

const formatDateTime = (date) => {
  return new Date(date).toLocaleString('zh-TW')
}

const formatDate = (dateStr) => {
  const date = new Date(dateStr)
  return `${date.getMonth() + 1}/${date.getDate()}`
}

const getAlertIcon = (severity) => {
  const iconMap = {
    'critical': 'fas fa-times-circle',
    'warning': 'fas fa-exclamation-triangle',
    'info': 'fas fa-info-circle'
  }
  return iconMap[severity] || 'fas fa-bell'
}

const getCpuStatusClass = (usage) => {
  if (usage > 90) return 'critical'
  if (usage > 70) return 'warning'
  if (usage > 50) return 'caution'
  return 'normal'
}

const getMemoryStatusClass = (usage) => {
  if (usage > 95) return 'critical'
  if (usage > 80) return 'warning'
  if (usage > 60) return 'caution'
  return 'normal'
}

const getLevelPercentage = (count) => {
  const maxCount = Math.max(...userLevelDistribution.value.map(l => l.count))
  return maxCount > 0 ? (count / maxCount) * 100 : 0
}

const getTrendHeight = (count) => {
  const maxCount = Math.max(...userRegistrationTrend.value.slice(-7).map(t => t.count))
  return maxCount > 0 ? (count / maxCount) * 100 : 0
}
</script>

<style scoped lang="scss">
@use '@/styles/variables' as vars;
@use '@/styles/mixins' as mixins;

.unified-monitoring-center {
  padding: 0;

  .page-actions {
    display: flex;
    justify-content: space-between;
    align-items: center;
    margin-bottom: 24px;
    padding: 16px 0;

    .actions-left {
      .last-updated {
        font-size: 14px;
        color: var(--dashboard-text-muted, #95a5a6);
      }
    }

    .actions-right {
      display: flex;
      gap: 12px;
    }
  }

  .loading-container,
  .error-container {
    background: var(--dashboard-card-bg, #ffffff);
    padding: 48px 24px;
    border-radius: 12px;
    box-shadow: var(--dashboard-shadow-light, 0 2px 8px rgba(0, 0, 0, 0.06));
    text-align: center;
  }

  .monitoring-content {
    .section-title {
      margin-bottom: 20px;

      h2 {
        font-size: 20px;
        font-weight: 600;
        color: var(--dashboard-text-primary, #2c3e50);
        margin: 0;
        display: flex;
        align-items: center;
        gap: 10px;

        i {
          color: var(--dashboard-admin-primary, #3498db);
        }

        .alert-badge {
          margin-left: 8px;
        }
      }
    }

    .metrics-overview {
      margin-bottom: 32px;

      .metrics-grid {
        display: grid;
        grid-template-columns: repeat(auto-fit, minmax(280px, 1fr));
        gap: 20px;
      }

      .metric-card {
        background: var(--dashboard-card-bg, #ffffff);
        border-radius: 12px;
        padding: 24px;
        box-shadow: var(--dashboard-shadow-light, 0 2px 8px rgba(0, 0, 0, 0.06));
        display: flex;
        align-items: center;
        gap: 20px;
        transition: all 0.3s ease;
        border-left: 4px solid transparent;

        &:hover {
          transform: translateY(-2px);
          box-shadow: var(--dashboard-shadow-medium, 0 4px 16px rgba(0, 0, 0, 0.1));
        }

        &.primary { border-left-color: var(--dashboard-admin-primary, #3498db); }
        &.success { border-left-color: var(--dashboard-success-color, #67c23a); }
        &.warning { border-left-color: var(--dashboard-warning-color, #e6a23c); }
        &.danger { border-left-color: var(--dashboard-danger-color, #f56c6c); }
        &.info { border-left-color: var(--dashboard-info-color, #409eff); }

        .metric-icon {
          width: 60px;
          height: 60px;
          border-radius: 50%;
          display: flex;
          align-items: center;
          justify-content: center;
          font-size: 24px;
          color: white;
          background: linear-gradient(45deg, var(--dashboard-admin-primary, #3498db), #2980b9);
        }

        .metric-content {
          flex: 1;

          .metric-value {
            font-size: 32px;
            font-weight: 700;
            color: var(--dashboard-text-primary, #2c3e50);
            line-height: 1;
            margin-bottom: 6px;
          }

          .metric-label {
            font-size: 16px;
            color: var(--dashboard-text-secondary, #5a6c7d);
            font-weight: 500;
            margin-bottom: 4px;
          }

          .metric-change {
            font-size: 14px;
            color: var(--dashboard-text-muted, #95a5a6);
          }
        }
      }
    }

    .alerts-section {
      margin-bottom: 32px;

      .alerts-grid {
        display: grid;
        grid-template-columns: repeat(auto-fit, minmax(300px, 1fr));
        gap: 16px;
      }

      .alert-card {
        background: var(--dashboard-card-bg, #ffffff);
        border-radius: 8px;
        padding: 16px;
        box-shadow: var(--dashboard-shadow-light, 0 2px 8px rgba(0, 0, 0, 0.06));
        display: flex;
        align-items: flex-start;
        gap: 12px;
        border-left: 4px solid;

        &.critical {
          border-left-color: var(--dashboard-danger-color, #f56c6c);
          .alert-icon { color: var(--dashboard-danger-color, #f56c6c); }
        }

        &.warning {
          border-left-color: var(--dashboard-warning-color, #e6a23c);
          .alert-icon { color: var(--dashboard-warning-color, #e6a23c); }
        }

        &.info {
          border-left-color: var(--dashboard-info-color, #409eff);
          .alert-icon { color: var(--dashboard-info-color, #409eff); }
        }

        .alert-icon {
          font-size: 20px;
          margin-top: 2px;
        }

        .alert-content {
          flex: 1;

          .alert-title {
            font-weight: 600;
            color: var(--dashboard-text-primary, #2c3e50);
            margin-bottom: 4px;
          }

          .alert-message {
            font-size: 14px;
            color: var(--dashboard-text-secondary, #5a6c7d);
            margin-bottom: 6px;
            line-height: 1.4;
          }

          .alert-time {
            font-size: 12px;
            color: var(--dashboard-text-muted, #95a5a6);
          }
        }
      }
    }

    .monitoring-panels {
      display: grid;
      grid-template-columns: 1fr 1fr;
      gap: 24px;
      margin-bottom: 32px;

      .panel {
        background: var(--dashboard-card-bg, #ffffff);
        border-radius: 12px;
        box-shadow: var(--dashboard-shadow-light, 0 2px 8px rgba(0, 0, 0, 0.06));
        overflow: hidden;

        .panel-header {
          display: flex;
          justify-content: space-between;
          align-items: center;
          padding: 20px 24px;
          border-bottom: 1px solid var(--dashboard-border-light, #e9ecef);
          background: var(--dashboard-bg-light, #f8f9fa);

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
        }

        .panel-content {
          padding: 24px;
        }
      }

      .user-analysis-panel {
        .chart-container {
          margin-bottom: 24px;

          &:last-child {
            margin-bottom: 0;
          }

          h4 {
            font-size: 16px;
            font-weight: 600;
            color: var(--dashboard-text-primary, #2c3e50);
            margin: 0 0 16px 0;
          }
        }

        .level-distribution {
          .level-item {
            display: flex;
            align-items: center;
            gap: 12px;
            margin-bottom: 12px;

            .level-info {
              min-width: 120px;
              display: flex;
              align-items: center;
              gap: 8px;

              .level-badge {
                background: var(--dashboard-admin-primary, #3498db);
                color: white;
                padding: 2px 8px;
                border-radius: 12px;
                font-size: 12px;
                font-weight: 600;
              }

              .level-count {
                font-size: 14px;
                color: var(--dashboard-text-secondary, #5a6c7d);
              }
            }

            .level-progress {
              flex: 1;
              height: 8px;
              background: var(--dashboard-bg-light, #f8f9fa);
              border-radius: 4px;
              overflow: hidden;

              .progress-bar {
                height: 100%;
                background: linear-gradient(45deg, var(--dashboard-admin-primary, #3498db), #2980b9);
                border-radius: 4px;
                transition: width 0.3s ease;
              }
            }
          }
        }

        .trend-chart {
          display: flex;
          align-items: end;
          gap: 8px;
          height: 120px;

          .trend-item {
            flex: 1;
            display: flex;
            flex-direction: column;
            align-items: center;
            gap: 4px;

            .trend-date {
              font-size: 12px;
              color: var(--dashboard-text-muted, #95a5a6);
            }

            .trend-bar {
              flex: 1;
              width: 100%;
              display: flex;
              align-items: end;
              justify-content: center;

              .bar {
                width: 20px;
                background: linear-gradient(to top, var(--dashboard-admin-primary, #3498db), #5dade2);
                border-radius: 2px 2px 0 0;
                min-height: 4px;
                transition: height 0.3s ease;
              }
            }

            .trend-count {
              font-size: 12px;
              font-weight: 600;
              color: var(--dashboard-text-primary, #2c3e50);
            }
          }
        }
      }

      .system-performance-panel {
        .resource-usage {
          margin-bottom: 24px;

          .resource-item {
            display: flex;
            align-items: center;
            gap: 16px;
            margin-bottom: 16px;

            .resource-label {
              min-width: 120px;
              font-size: 14px;
              font-weight: 500;
              color: var(--dashboard-text-secondary, #5a6c7d);
              display: flex;
              align-items: center;
              gap: 6px;

              i {
                color: var(--dashboard-admin-primary, #3498db);
              }
            }

            .resource-meter {
              flex: 1;
              display: flex;
              align-items: center;
              gap: 12px;

              .meter-track {
                flex: 1;
                height: 12px;
                background: var(--dashboard-bg-light, #f8f9fa);
                border-radius: 6px;
                overflow: hidden;

                .meter-fill {
                  height: 100%;
                  border-radius: 6px;
                  transition: width 0.3s ease;

                  &.normal { background: var(--dashboard-success-color, #67c23a); }
                  &.caution { background: var(--dashboard-info-color, #409eff); }
                  &.warning { background: var(--dashboard-warning-color, #e6a23c); }
                  &.critical { background: var(--dashboard-danger-color, #f56c6c); }
                }
              }

              .meter-value {
                min-width: 50px;
                font-size: 14px;
                font-weight: 600;
                color: var(--dashboard-text-primary, #2c3e50);
                text-align: right;
              }
            }
          }
        }

        .system-status {
          .status-item {
            display: flex;
            align-items: center;
            margin-bottom: 12px;

            .status-label {
              min-width: 120px;
              font-size: 14px;
              color: var(--dashboard-text-secondary, #5a6c7d);
            }

            .status-value {
              font-size: 14px;
              font-weight: 500;
              color: var(--dashboard-text-primary, #2c3e50);

              &.text-success { color: var(--dashboard-success-color, #67c23a); }
              &.text-danger { color: var(--dashboard-danger-color, #f56c6c); }
            }

            .status-services {
              display: flex;
              gap: 6px;
              flex-wrap: wrap;

              .service-badge {
                padding: 2px 8px;
                border-radius: 12px;
                font-size: 12px;
                font-weight: 500;

                &.healthy {
                  background: rgba(103, 194, 58, 0.1);
                  color: var(--dashboard-success-color, #67c23a);
                }

                &.warning {
                  background: rgba(230, 162, 60, 0.1);
                  color: var(--dashboard-warning-color, #e6a23c);
                }

                &.error {
                  background: rgba(245, 108, 108, 0.1);
                  color: var(--dashboard-danger-color, #f56c6c);
                }
              }
            }
          }
        }
      }
    }

    .active-users-section {
      .active-users-grid {
        display: grid;
        grid-template-columns: repeat(auto-fit, minmax(200px, 1fr));
        gap: 16px;
      }

      .user-card {
        background: var(--dashboard-card-bg, #ffffff);
        border-radius: 8px;
        padding: 16px;
        box-shadow: var(--dashboard-shadow-light, 0 2px 8px rgba(0, 0, 0, 0.06));
        display: flex;
        align-items: center;
        gap: 12px;
        transition: all 0.3s ease;

        &:hover {
          transform: translateY(-2px);
          box-shadow: var(--dashboard-shadow-medium, 0 4px 16px rgba(0, 0, 0, 0.1));
        }

        .user-rank {
          width: 32px;
          height: 32px;
          background: linear-gradient(45deg, var(--dashboard-admin-primary, #3498db), #2980b9);
          color: white;
          border-radius: 50%;
          display: flex;
          align-items: center;
          justify-content: center;
          font-weight: 600;
          font-size: 14px;
        }

        .user-info {
          flex: 1;

          .user-name {
            font-weight: 600;
            color: var(--dashboard-text-primary, #2c3e50);
            margin-bottom: 2px;
          }

          .user-level {
            font-size: 12px;
            color: var(--dashboard-text-muted, #95a5a6);
          }
        }

        .user-stats {
          text-align: right;

          .stat-value {
            font-size: 18px;
            font-weight: 700;
            color: var(--dashboard-admin-primary, #3498db);
            line-height: 1;
          }

          .stat-label {
            font-size: 12px;
            color: var(--dashboard-text-muted, #95a5a6);
          }
        }
      }
    }
  }

  .error-alert {
    margin-top: 24px;
  }
}

// 響應式設計
@include mixins.media-down(lg) {
  .unified-monitoring-center {
    .monitoring-content {
      .monitoring-panels {
        grid-template-columns: 1fr;
      }

      .metrics-overview .metrics-grid {
        grid-template-columns: repeat(auto-fit, minmax(250px, 1fr));
      }
    }
  }
}

@include mixins.media-down(md) {
  .unified-monitoring-center {
    .page-actions {
      flex-direction: column;
      gap: 12px;
      align-items: stretch;

      .actions-right {
        justify-content: center;
      }
    }

    .monitoring-content {
      .metrics-overview .metrics-grid {
        grid-template-columns: 1fr;
      }

      .alerts-section .alerts-grid {
        grid-template-columns: 1fr;
      }

      .active-users-section .active-users-grid {
        grid-template-columns: repeat(auto-fit, minmax(180px, 1fr));
      }
    }
  }
}

@include mixins.media-down(sm) {
  .unified-monitoring-center {
    .page-actions {
      .actions-right {
        flex-direction: column;
        gap: 8px;

        .el-button {
          width: 100%;
        }
      }
    }

    .monitoring-content {
      .monitoring-panels .panel .panel-content {
        padding: 16px;
      }

      .user-analysis-panel .trend-chart {
        height: 100px;

        .trend-item .trend-bar .bar {
          width: 16px;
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
</style>