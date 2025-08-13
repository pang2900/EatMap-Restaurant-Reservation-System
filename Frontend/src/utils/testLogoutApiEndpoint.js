/**
 * 登出 API 端點測試工具
 * 用於測試登出 API 端點是否正確配置
 */

import { logout as apiLogout, logoutAll as apiLogoutAll } from '@/api/member'
import { useAuthStore } from '@/stores/auth'

/**
 * 測試登出 API 端點
 */
export async function testLogoutApiEndpoint() {
  console.log('🧪 開始測試登出 API 端點...')
  
  const authStore = useAuthStore()
  
  if (!authStore.isAuthenticated) {
    console.log('❌ 用戶未登入，無法測試登出 API')
    return false
  }
  
  try {
    console.log('🔄 測試 /api/MemberAccount/logout 端點...')
    
    // 測試登出 API
    const response = await apiLogout()
    console.log('✅ 登出 API 調用成功:', response.data)
    
    return true
    
  } catch (error) {
    console.error('❌ 登出 API 測試失敗:', error)
    
    if (error.response) {
      console.error('HTTP 狀態碼:', error.response.status)
      console.error('錯誤訊息:', error.response.data)
      
      if (error.response.status === 404) {
        console.error('🚨 404 錯誤 - API 端點不存在或路徑錯誤')
        console.error('請檢查後端是否有以下端點:')
        console.error('  - POST /api/MemberAccount/logout')
        console.error('  - POST /api/member/auth/logout')
      }
    }
    
    return false
  }
}

/**
 * 測試登出所有設備 API 端點
 */
export async function testLogoutAllApiEndpoint() {
  console.log('🧪 開始測試登出所有設備 API 端點...')
  
  const authStore = useAuthStore()
  
  if (!authStore.isAuthenticated) {
    console.log('❌ 用戶未登入，無法測試登出所有設備 API')
    return false
  }
  
  try {
    console.log('🔄 測試 /api/MemberAccount/logout-all 端點...')
    
    // 測試登出所有設備 API
    const response = await apiLogoutAll()
    console.log('✅ 登出所有設備 API 調用成功:', response.data)
    
    return true
    
  } catch (error) {
    console.error('❌ 登出所有設備 API 測試失敗:', error)
    
    if (error.response) {
      console.error('HTTP 狀態碼:', error.response.status)
      console.error('錯誤訊息:', error.response.data)
      
      if (error.response.status === 404) {
        console.error('🚨 404 錯誤 - API 端點不存在或路徑錯誤')
        console.error('請檢查後端是否有以下端點:')
        console.error('  - POST /api/MemberAccount/logout-all')
        console.error('  - POST /api/member/auth/logout-all')
      }
    }
    
    return false
  }
}

/**
 * 檢查 API 端點可用性（不實際調用）
 */
export async function checkApiEndpointAvailability() {
  console.log('🔍 檢查 API 端點可用性...')
  
  const endpoints = [
    '/api/MemberAccount/logout',
    '/api/MemberAccount/logout-all',
    '/api/member/auth/logout',
    '/api/member/auth/logout-all'
  ]
  
  const results = {}
  
  for (const endpoint of endpoints) {
    try {
      // 使用 OPTIONS 請求檢查端點是否存在
      const response = await fetch(`${import.meta.env.VITE_API_BASE_URL || '/api'}${endpoint}`, {
        method: 'OPTIONS',
        headers: {
          'Content-Type': 'application/json'
        }
      })
      
      results[endpoint] = {
        available: response.status !== 404,
        status: response.status,
        statusText: response.statusText
      }
      
      console.log(`${results[endpoint].available ? '✅' : '❌'} ${endpoint}: ${response.status} ${response.statusText}`)
      
    } catch (error) {
      results[endpoint] = {
        available: false,
        error: error.message
      }
      
      console.log(`❌ ${endpoint}: ${error.message}`)
    }
  }
  
  return results
}

/**
 * 完整的登出功能測試
 */
export async function runCompleteLogoutTest() {
  console.log('🚀 開始完整的登出功能測試...')
  
  const authStore = useAuthStore()
  
  // 1. 檢查登入狀態
  console.log('📊 當前登入狀態:', {
    isAuthenticated: authStore.isAuthenticated,
    user: authStore.user?.name,
    token: authStore.user?.token ? '存在' : '不存在'
  })
  
  if (!authStore.isAuthenticated) {
    console.log('❌ 用戶未登入，無法進行完整測試')
    return false
  }
  
  // 2. 檢查 API 端點可用性
  console.log('\n🔍 步驟 1: 檢查 API 端點可用性')
  await checkApiEndpointAvailability()
  
  // 3. 測試登出 API
  console.log('\n🧪 步驟 2: 測試登出 API')
  const logoutResult = await testLogoutApiEndpoint()
  
  if (logoutResult) {
    console.log('✅ 完整的登出功能測試成功')
    
    // 檢查登出後狀態
    console.log('📊 登出後狀態:', {
      isAuthenticated: authStore.isAuthenticated,
      user: authStore.user?.name,
      token: authStore.user?.token ? '存在' : '不存在',
      localStorage_token: localStorage.getItem('token') ? '存在' : '不存在'
    })
    
    return true
  } else {
    console.log('❌ 完整的登出功能測試失敗')
    return false
  }
}

// 在開發環境下將測試函數掛載到 window 對象
if (process.env.NODE_ENV === 'development') {
  window.testLogoutApiEndpoint = testLogoutApiEndpoint
  window.testLogoutAllApiEndpoint = testLogoutAllApiEndpoint
  window.checkApiEndpointAvailability = checkApiEndpointAvailability
  window.runCompleteLogoutTest = runCompleteLogoutTest
  
  console.log('🔧 登出 API 測試工具已載入，可在控制台使用:')
  console.log('  - testLogoutApiEndpoint() - 測試登出 API 端點')
  console.log('  - testLogoutAllApiEndpoint() - 測試登出所有設備 API 端點')
  console.log('  - checkApiEndpointAvailability() - 檢查 API 端點可用性')
  console.log('  - runCompleteLogoutTest() - 運行完整登出測試')
}