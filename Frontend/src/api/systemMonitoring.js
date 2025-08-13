// src/api/systemMonitoring.js
import api from './api'

/**
 * 系統監控 API
 */
export const systemMonitoringApi = {
  /**
   * 獲取完整的系統監控數據
   */
  async getSystemMonitoring() {
    try {
      const response = await api.get('/admin/system/monitoring')
      return {
        success: true,
        data: response.data.data
      }
    } catch (error) {
      console.error('獲取系統監控數據失敗:', error)
      return {
        success: false,
        error: error.response?.data?.message || '獲取系統監控數據失敗'
      }
    }
  },

  /**
   * 獲取系統指標
   */
  async getSystemMetrics() {
    try {
      const response = await api.get('/admin/system/metrics')
      return {
        success: true,
        data: response.data.data
      }
    } catch (error) {
      console.error('獲取系統指標失敗:', error)
      return {
        success: false,
        error: error.response?.data?.message || '獲取系統指標失敗'
      }
    }
  },

  /**
   * 獲取系統警報
   */
  async getSystemAlerts() {
    try {
      const response = await api.get('/admin/system/alerts')
      return {
        success: true,
        data: response.data.data
      }
    } catch (error) {
      console.error('獲取系統警報失敗:', error)
      return {
        success: false,
        error: error.response?.data?.message || '獲取系統警報失敗'
      }
    }
  },

  /**
   * 獲取系統日誌
   */
  async getSystemLogs(limit = 50) {
    try {
      const response = await api.get('/admin/system/logs', {
        params: { limit }
      })
      return {
        success: true,
        data: response.data.data
      }
    } catch (error) {
      console.error('獲取系統日誌失敗:', error)
      return {
        success: false,
        error: error.response?.data?.message || '獲取系統日誌失敗'
      }
    }
  },

  /**
   * 獲取系統狀態
   */
  async getSystemStatus() {
    try {
      const response = await api.get('/admin/system/status')
      return {
        success: true,
        data: response.data.data
      }
    } catch (error) {
      console.error('獲取系統狀態失敗:', error)
      return {
        success: false,
        error: error.response?.data?.message || '獲取系統狀態失敗'
      }
    }
  },

  /**
   * 獲取資料庫大小信息
   */
  async getDatabaseSize() {
    try {
      const response = await api.get('/admin/system/database-size')
      return {
        success: true,
        data: response.data.data
      }
    } catch (error) {
      console.error('獲取資料庫大小失敗:', error)
      return {
        success: false,
        error: error.response?.data?.message || '獲取資料庫大小失敗'
      }
    }
  },

  /**
   * 獲取資料庫表統計
   */
  async getTableStats() {
    try {
      const response = await api.get('/admin/system/table-stats')
      return {
        success: true,
        data: response.data.data
      }
    } catch (error) {
      console.error('獲取資料庫表統計失敗:', error)
      return {
        success: false,
        error: error.response?.data?.message || '獲取資料庫表統計失敗'
      }
    }
  }
}

export default systemMonitoringApi