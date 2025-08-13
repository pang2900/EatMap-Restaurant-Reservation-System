/**
 * 系統監控 API 測試工具
 * 用於檢查後端 API 是否正常回應
 */

import { systemMonitoringApi } from '@/api/systemMonitoring'

export async function testSystemMonitoringApis() {
  console.log('🧪 開始測試系統監控 API...')
  
  const results = {
    monitoring: null,
    metrics: null,
    alerts: null,
    logs: null,
    status: null
  }

  // 測試完整監控數據 API
  console.log('📊 測試 /admin/system/monitoring')
  try {
    const monitoringResult = await systemMonitoringApi.getSystemMonitoring()
    results.monitoring = monitoringResult
    console.log('✅ 監控數據 API:', monitoringResult.success ? '成功' : '失敗')
    if (monitoringResult.success) {
      console.log('📈 監控數據:', monitoringResult.data)
    } else {
      console.log('❌ 錯誤:', monitoringResult.error)
    }
  } catch (error) {
    results.monitoring = { success: false, error: error.message }
    console.log('❌ 監控數據 API 調用失敗:', error.message)
  }

  // 測試系統指標 API
  console.log('📈 測試 /admin/system/metrics')
  try {
    const metricsResult = await systemMonitoringApi.getSystemMetrics()
    results.metrics = metricsResult
    console.log('✅ 系統指標 API:', metricsResult.success ? '成功' : '失敗')
    if (metricsResult.success) {
      console.log('📊 指標數據:', metricsResult.data)
    } else {
      console.log('❌ 錯誤:', metricsResult.error)
    }
  } catch (error) {
    results.metrics = { success: false, error: error.message }
    console.log('❌ 系統指標 API 調用失敗:', error.message)
  }

  // 測試系統警報 API
  console.log('🚨 測試 /admin/system/alerts')
  try {
    const alertsResult = await systemMonitoringApi.getSystemAlerts()
    results.alerts = alertsResult
    console.log('✅ 系統警報 API:', alertsResult.success ? '成功' : '失敗')
    if (alertsResult.success) {
      console.log('🔔 警報數據:', alertsResult.data)
    } else {
      console.log('❌ 錯誤:', alertsResult.error)
    }
  } catch (error) {
    results.alerts = { success: false, error: error.message }
    console.log('❌ 系統警報 API 調用失敗:', error.message)
  }

  // 測試系統日誌 API
  console.log('📝 測試 /admin/system/logs')
  try {
    const logsResult = await systemMonitoringApi.getSystemLogs(10)
    results.logs = logsResult
    console.log('✅ 系統日誌 API:', logsResult.success ? '成功' : '失敗')
    if (logsResult.success) {
      console.log('📋 日誌數據:', logsResult.data)
    } else {
      console.log('❌ 錯誤:', logsResult.error)
    }
  } catch (error) {
    results.logs = { success: false, error: error.message }
    console.log('❌ 系統日誌 API 調用失敗:', error.message)
  }

  // 測試系統狀態 API
  console.log('🔍 測試 /admin/system/status')
  try {
    const statusResult = await systemMonitoringApi.getSystemStatus()
    results.status = statusResult
    console.log('✅ 系統狀態 API:', statusResult.success ? '成功' : '失敗')
    if (statusResult.success) {
      console.log('⚡ 狀態數據:', statusResult.data)
    } else {
      console.log('❌ 錯誤:', statusResult.error)
    }
  } catch (error) {
    results.status = { success: false, error: error.message }
    console.log('❌ 系統狀態 API 調用失敗:', error.message)
  }

  // 總結測試結果
  console.log('\n📊 測試結果總結:')
  const successCount = Object.values(results).filter(r => r?.success).length
  const totalCount = Object.keys(results).length
  
  console.log(`✅ 成功: ${successCount}/${totalCount}`)
  console.log(`❌ 失敗: ${totalCount - successCount}/${totalCount}`)
  
  if (successCount === 0) {
    console.log('🚨 所有 API 都無法正常回應，可能的原因：')
    console.log('   1. 後端服務未啟動')
    console.log('   2. API 端點未實現')
    console.log('   3. 權限不足')
    console.log('   4. 網路連線問題')
  } else if (successCount < totalCount) {
    console.log('⚠️ 部分 API 無法正常回應，建議檢查後端實現')
  } else {
    console.log('🎉 所有 API 都正常回應！')
  }

  return results
}

// 檢查 API 回應格式
export function validateApiResponse(response, expectedFields = []) {
  if (!response || !response.success) {
    return {
      valid: false,
      message: 'API 回應失敗或格式錯誤'
    }
  }

  if (!response.data) {
    return {
      valid: false,
      message: '缺少 data 欄位'
    }
  }

  const missingFields = expectedFields.filter(field => 
    !(field in response.data)
  )

  if (missingFields.length > 0) {
    return {
      valid: false,
      message: `缺少必要欄位: ${missingFields.join(', ')}`
    }
  }

  return {
    valid: true,
    message: 'API 回應格式正確'
  }
}

// 模擬數據生成器（用於開發測試）
export function generateMockData() {
  return {
    metrics: {
      cpuUsage: Math.floor(Math.random() * 100),
      memoryUsage: Math.floor(Math.random() * 100),
      activeUsers: Math.floor(Math.random() * 1000),
      todayNewMembers: Math.floor(Math.random() * 50),
      todayReservations: Math.floor(Math.random() * 200),
      totalMembers: Math.floor(Math.random() * 10000),
      totalReservations: Math.floor(Math.random() * 50000),
      systemHealth: ['healthy', 'caution', 'warning', 'critical'][Math.floor(Math.random() * 4)]
    },
    alerts: [
      {
        id: 1,
        severity: 'warning',
        message: '系統記憶體使用率較高',
        timestamp: new Date().toISOString()
      },
      {
        id: 2,
        severity: 'info',
        message: '定期備份已完成',
        timestamp: new Date().toISOString()
      }
    ],
    logs: [
      {
        id: 1,
        level: 'info',
        message: '用戶登入成功',
        timestamp: new Date().toISOString(),
        user: 'admin@example.com'
      },
      {
        id: 2,
        level: 'error',
        message: 'API 調用失敗',
        timestamp: new Date().toISOString(),
        endpoint: '/api/restaurants'
      }
    ],
    lastUpdated: new Date().toISOString()
  }
}

// 在瀏覽器控制台中執行測試
if (typeof window !== 'undefined') {
  window.testSystemMonitoringApis = testSystemMonitoringApis
  window.generateMockData = generateMockData
  
  console.log('🔧 系統監控 API 測試工具已載入')
  console.log('💡 在控制台執行 testSystemMonitoringApis() 來測試 API')
  console.log('💡 在控制台執行 generateMockData() 來生成模擬數據')
}

export default {
  testSystemMonitoringApis,
  validateApiResponse,
  generateMockData
}