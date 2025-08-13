import { defineStore } from 'pinia'

export const useAdminSystemStore = defineStore('adminSystem', {
  state: () => ({
    systemMetrics: {
      cpuUsage: 0,
      memoryUsage: 0,
      diskUsage: 0,
      activeUsers: 0,
      totalRequests: 0,
      errorRate: 0
    },
    systemLogs: [],
    alerts: [],
    settings: {},
    loading: false,
    error: null
  }),

  getters: {
    criticalAlerts: (state) => {
      return state.alerts.filter(alert => alert.severity === 'critical')
    },

    recentLogs: (state) => {
      return state.systemLogs.slice(0, 100) // 最近100條日誌
    },

    systemHealth: (state) => {
      const { cpuUsage, memoryUsage, diskUsage, errorRate } = state.systemMetrics
      
      if (cpuUsage > 90 || memoryUsage > 90 || diskUsage > 90 || errorRate > 5) {
        return 'critical'
      } else if (cpuUsage > 70 || memoryUsage > 70 || diskUsage > 70 || errorRate > 2) {
        return 'warning'
      } else {
        return 'healthy'
      }
    }
  },

  actions: {
    async fetchSystemMetrics() {
      this.loading = true
      try {
        const response = await fetch('/api/admin/system/metrics')
        if (response.ok) {
          const metrics = await response.json()
          this.systemMetrics = metrics
        }
      } catch (error) {
        this.error = error.message
      } finally {
        this.loading = false
      }
    },

    async fetchSystemLogs(filters = {}) {
      this.loading = true
      try {
        const queryParams = new URLSearchParams(filters)
        const response = await fetch(`/api/admin/system/logs?${queryParams}`)
        if (response.ok) {
          const logs = await response.json()
          this.systemLogs = logs
        }
      } catch (error) {
        this.error = error.message
      } finally {
        this.loading = false
      }
    },

    async fetchAlerts() {
      try {
        const response = await fetch('/api/admin/system/alerts')
        if (response.ok) {
          const alerts = await response.json()
          this.alerts = alerts
        }
      } catch (error) {
        this.error = error.message
      }
    },

    async dismissAlert(alertId) {
      try {
        const response = await fetch(`/api/admin/system/alerts/${alertId}/dismiss`, {
          method: 'POST'
        })
        
        if (response.ok) {
          this.alerts = this.alerts.filter(alert => alert.id !== alertId)
        }
      } catch (error) {
        this.error = error.message
      }
    },

    async fetchSystemSettings() {
      this.loading = true
      try {
        const response = await fetch('/api/admin/system/settings')
        if (response.ok) {
          const settings = await response.json()
          this.settings = settings
        }
      } catch (error) {
        this.error = error.message
      } finally {
        this.loading = false
      }
    },

    async updateSystemSettings(settings) {
      this.loading = true
      try {
        const response = await fetch('/api/admin/system/settings', {
          method: 'PUT',
          headers: {
            'Content-Type': 'application/json'
          },
          body: JSON.stringify(settings)
        })
        
        if (response.ok) {
          const updatedSettings = await response.json()
          this.settings = updatedSettings
          return updatedSettings
        }
      } catch (error) {
        this.error = error.message
        throw error
      } finally {
        this.loading = false
      }
    },

    async restartService(serviceName) {
      this.loading = true
      try {
        const response = await fetch(`/api/admin/system/services/${serviceName}/restart`, {
          method: 'POST'
        })
        
        if (response.ok) {
          return await response.json()
        }
      } catch (error) {
        this.error = error.message
        throw error
      } finally {
        this.loading = false
      }
    },

    // 定期更新系統指標
    startMetricsPolling(interval = 30000) {
      this.fetchSystemMetrics()
      this.fetchAlerts()
      
      setInterval(() => {
        this.fetchSystemMetrics()
        this.fetchAlerts()
      }, interval)
    },

    clearError() {
      this.error = null
    }
  }
})