/**
 * API Connection Test Utility
 * 用於測試前端與後端的連接狀態
 */

const API_BASE_URL = import.meta.env.VITE_API_BASEURL || '/api'

/**
 * 測試 API 連接
 */
export const testApiConnection = async () => {
  const results = {
    baseUrl: API_BASE_URL,
    timestamp: new Date().toISOString(),
    tests: []
  }

  // 測試基本連接
  try {
    const response = await fetch(`${API_BASE_URL}/health`, {
      method: 'GET',
      headers: {
        'Content-Type': 'application/json'
      }
    })
    
    results.tests.push({
      name: 'Health Check',
      url: `${API_BASE_URL}/health`,
      status: response.status,
      success: response.ok,
      message: response.ok ? 'API 連接正常' : `HTTP ${response.status}`
    })
  } catch (error) {
    results.tests.push({
      name: 'Health Check',
      url: `${API_BASE_URL}/health`,
      status: 0,
      success: false,
      message: `連接失敗: ${error.message}`
    })
  }

  // 測試餐廳分類 API
  try {
    const response = await fetch(`${API_BASE_URL}/customer/restaurants/Categories`, {
      method: 'GET',
      headers: {
        'Content-Type': 'application/json'
      }
    })
    
    results.tests.push({
      name: 'Restaurant Categories',
      url: `${API_BASE_URL}/customer/restaurants/Categories`,
      status: response.status,
      success: response.ok,
      message: response.ok ? '餐廳分類 API 正常' : `HTTP ${response.status}`
    })
  } catch (error) {
    results.tests.push({
      name: 'Restaurant Categories',
      url: `${API_BASE_URL}/customer/restaurants/Categories`,
      status: 0,
      success: false,
      message: `連接失敗: ${error.message}`
    })
  }

  // 測試餐廳列表 API
  try {
    const response = await fetch(`${API_BASE_URL}/customer/restaurants`, {
      method: 'GET',
      headers: {
        'Content-Type': 'application/json'
      }
    })
    
    results.tests.push({
      name: 'Restaurant List',
      url: `${API_BASE_URL}/customer/restaurants`,
      status: response.status,
      success: response.ok,
      message: response.ok ? '餐廳列表 API 正常' : `HTTP ${response.status}`
    })
  } catch (error) {
    results.tests.push({
      name: 'Restaurant List',
      url: `${API_BASE_URL}/customer/restaurants`,
      status: 0,
      success: false,
      message: `連接失敗: ${error.message}`
    })
  }

  return results
}

/**
 * 在控制台輸出測試結果
 */
export const logApiTestResults = async () => {
  console.log('🔍 開始 API 連接測試...')
  const results = await testApiConnection()
  
  console.log(`📊 API 測試結果 (${results.timestamp})`)
  console.log(`🌐 Base URL: ${results.baseUrl}`)
  console.log('─'.repeat(50))
  
  results.tests.forEach(test => {
    const icon = test.success ? '✅' : '❌'
    console.log(`${icon} ${test.name}`)
    console.log(`   URL: ${test.url}`)
    console.log(`   Status: ${test.status}`)
    console.log(`   Message: ${test.message}`)
    console.log('')
  })
  
  const successCount = results.tests.filter(t => t.success).length
  const totalCount = results.tests.length
  
  console.log(`📈 測試結果: ${successCount}/${totalCount} 通過`)
  
  return results
}

export default {
  testApiConnection,
  logApiTestResults
}