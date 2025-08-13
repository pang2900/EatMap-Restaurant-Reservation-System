/**
 * 登出上下文修復測試工具
 * 用於測試修復後的登出功能是否正常工作
 */

import { useAuthStore } from '@/stores/auth'
import { logout as apiLogout, logoutAll as apiLogoutAll } from '@/api/member'

/**
 * 測試修復後的登出功能
 */
export async function testLogoutContextFix() {
  console.log('🧪 開始測試修復後的登出功能...')
  
  const authStore = useAuthStore()
  
  // 1. 檢查當前狀態
  console.log('📊 當前狀態:', {
    isAuthenticated: authStore.isAuthenticated,
    user: authStore.user?.name,
    token: authStore.user?.token ? '存在' : '不存在',
    activeRole: authStore.activeRole
  })
  
  if (!authStore.isAuthenticated) {
    console.log('❌ 用戶未登入，無法測試登出功能')
    return false
  }
  
  try {
    // 2. 測試登出 API
    console.log('🔄 測試登出 API...')
    const response = await apiLogout()
    
    console.log('✅ 登出 API 調用成功:', response.data)
    
    // 3. 檢查前端狀態是否已清除
    console.log('📊 登出後前端狀態:', {
      isAuthenticated: authStore.isAuthenticated,
      user: authStore.user?.name,
      token: authStore.user?.token ? '存在' : '不存在',
      localStorage_token: localStorage.getItem('token') ? '存在' : '不存在'
    })
    
    return true
    
  } catch (error) {
    console.error('❌ 登出功能測試失敗:', error)
    
    if (error.response) {
      console.error('📊 錯誤詳情:', {
        status: error.response.status,
        statusText: error.response.statusText,
        data: error.response.data
      })
      
      // 分析錯誤類型
      if (error.response.status === 500) {
        console.error('🚨 500 服務器錯誤 - 可能的原因:')
        console.error('  - Request 物件為 null')
        console.error('  - 控制器上下文問題')
        console.error('  - 依賴注入問題')
        
        if (error.response.data?.message?.includes('Request')) {
          console.error('  ⚠️  確認是 Request 物件問題')
        }
      }
    }
    
    return false
  }
}

/**
 * 測試登出所有設備功能
 */
export async function testLogoutAllContextFix() {
  console.log('🧪 開始測試修復後的登出所有設備功能...')
  
  const authStore = useAuthStore()
  
  if (!authStore.isAuthenticated) {
    console.log('❌ 用戶未登入，無法測試登出所有設備功能')
    return false
  }
  
  try {
    console.log('🔄 測試登出所有設備 API...')
    const response = await apiLogoutAll()
    
    console.log('✅ 登出所有設備 API 調用成功:', response.data)
    
    return true
    
  } catch (error) {
    console.error('❌ 登出所有設備功能測試失敗:', error)
    
    if (error.response) {
      console.error('📊 錯誤詳情:', {
        status: error.response.status,
        data: error.response.data
      })
    }
    
    return false
  }
}

/**
 * 比較修復前後的行為
 */
export async function compareLogoutBehavior() {
  console.log('🔍 比較修復前後的登出行為...')
  
  const authStore = useAuthStore()
  
  if (!authStore.isAuthenticated) {
    console.log('❌ 用戶未登入，無法進行比較測試')
    return false
  }
  
  console.log('📊 修復前的問題:')
  console.log('  - NullReferenceException: Request 物件為 null')
  console.log('  - 控制器間調用導致上下文丟失')
  console.log('  - 登出功能完全無法使用')
  
  console.log('🔧 修復後的改善:')
  console.log('  - 直接在代理控制器中實現登出邏輯')
  console.log('  - 添加了完整的空值檢查')
  console.log('  - 使用 HttpContext.RequestServices 獲取服務')
  
  // 執行實際測試
  const result = await testLogoutContextFix()
  
  if (result) {
    console.log('✅ 修復成功 - 登出功能正常工作')
  } else {
    console.log('❌ 修復失敗 - 仍有問題需要解決')
  }
  
  return result
}

/**
 * 檢查 API 端點響應格式
 */
export async function checkApiResponseFormat() {
  console.log('🔍 檢查 API 端點響應格式...')
  
  const authStore = useAuthStore()
  
  if (!authStore.isAuthenticated) {
    console.log('❌ 用戶未登入，無法檢查響應格式')
    return false
  }
  
  try {
    const response = await apiLogout()
    
    console.log('📋 API 響應分析:', {
      status: response.status,
      statusText: response.statusText,
      data: response.data,
      dataType: typeof response.data,
      hasSuccess: 'success' in (response.data || {}),
      hasMessage: 'message' in (response.data || {}),
      successValue: response.data?.success,
      messageValue: response.data?.message
    })
    
    // 檢查響應格式是否符合預期
    const isValidFormat = response.data && 
                         typeof response.data === 'object' &&
                         'success' in response.data &&
                         'message' in response.data
    
    console.log(isValidFormat ? '✅ 響應格式正確' : '❌ 響應格式不正確')
    
    return isValidFormat
    
  } catch (error) {
    console.error('❌ 檢查響應格式失敗:', error)
    return false
  }
}

// 在開發環境下將測試函數掛載到 window 對象
if (process.env.NODE_ENV === 'development') {
  window.testLogoutContextFix = testLogoutContextFix
  window.testLogoutAllContextFix = testLogoutAllContextFix
  window.compareLogoutBehavior = compareLogoutBehavior
  window.checkApiResponseFormat = checkApiResponseFormat
  
  console.log('🔧 登出上下文修復測試工具已載入，可在控制台使用:')
  console.log('  - testLogoutContextFix() - 測試修復後的登出功能')
  console.log('  - testLogoutAllContextFix() - 測試修復後的登出所有設備功能')
  console.log('  - compareLogoutBehavior() - 比較修復前後的行為')
  console.log('  - checkApiResponseFormat() - 檢查 API 響應格式')
}