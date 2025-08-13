/**
 * 登出錯誤調試工具
 * 用於診斷和調試登出過程中的錯誤
 */

import { useAuthStore } from '@/stores/auth'
import { logout as apiLogout } from '@/api/member'

/**
 * 調試登出錯誤
 */
export async function debugLogoutError() {
  console.log('🔍 開始調試登出錯誤...')
  
  const authStore = useAuthStore()
  
  // 1. 檢查當前狀態
  console.log('📊 當前狀態:', {
    isAuthenticated: authStore.isAuthenticated,
    user: authStore.user,
    token: authStore.user?.token,
    tokenLength: authStore.user?.token?.length,
    tokenPreview: authStore.user?.token?.substring(0, 50) + '...'
  })
  
  if (!authStore.isAuthenticated || !authStore.user?.token) {
    console.log('❌ 用戶未登入或沒有有效 token')
    return false
  }
  
  // 2. 檢查 token 格式
  const token = authStore.user.token
  const tokenParts = token.split('.')
  
  console.log('🔍 Token 分析:', {
    parts: tokenParts.length,
    isValidJWT: tokenParts.length === 3,
    header: tokenParts[0]?.substring(0, 20) + '...',
    payload: tokenParts[1]?.substring(0, 20) + '...',
    signature: tokenParts[2]?.substring(0, 20) + '...'
  })
  
  // 3. 解析 JWT payload
  try {
    const payload = JSON.parse(atob(tokenParts[1]))
    console.log('📋 JWT Payload:', {
      sub: payload.sub,
      exp: payload.exp,
      iat: payload.iat,
      expiredAt: new Date(payload.exp * 1000).toISOString(),
      isExpired: payload.exp < Math.floor(Date.now() / 1000),
      roles: payload.role
    })
  } catch (error) {
    console.error('❌ 無法解析 JWT payload:', error)
  }
  
  // 4. 測試 API 調用
  try {
    console.log('🔄 測試登出 API 調用...')
    
    const response = await apiLogout()
    console.log('✅ 登出 API 調用成功:', response.data)
    
    return true
    
  } catch (error) {
    console.error('❌ 登出 API 調用失敗:', error)
    
    if (error.response) {
      console.error('📊 錯誤詳情:', {
        status: error.response.status,
        statusText: error.response.statusText,
        data: error.response.data,
        headers: error.response.headers
      })
      
      // 分析常見錯誤
      if (error.response.status === 401) {
        console.error('🚨 401 未授權 - 可能原因:')
        console.error('  - Token 已過期')
        console.error('  - Token 格式錯誤')
        console.error('  - 會話已失效')
      } else if (error.response.status === 404) {
        console.error('🚨 404 未找到 - 可能原因:')
        console.error('  - API 端點不存在')
        console.error('  - 路由配置錯誤')
      } else if (error.response.status === 500) {
        console.error('🚨 500 服務器錯誤 - 可能原因:')
        console.error('  - 後端代碼異常')
        console.error('  - 資料庫連接問題')
        console.error('  - 依賴注入問題')
      }
    } else if (error.request) {
      console.error('🚨 網路錯誤 - 無法連接到服務器')
    } else {
      console.error('🚨 未知錯誤:', error.message)
    }
    
    return false
  }
}

/**
 * 檢查 Authorization Header
 */
export function checkAuthorizationHeader() {
  const authStore = useAuthStore()
  
  if (!authStore.user?.token) {
    console.log('❌ 沒有 token')
    return null
  }
  
  const token = authStore.user.token
  const authHeader = `Bearer ${token}`
  
  console.log('📋 Authorization Header 分析:', {
    header: authHeader.substring(0, 50) + '...',
    length: authHeader.length,
    startsWithBearer: authHeader.startsWith('Bearer '),
    tokenPart: authHeader.substring('Bearer '.length).trim().substring(0, 50) + '...'
  })
  
  return authHeader
}

/**
 * 模擬後端 token 解析
 */
export function simulateBackendTokenParsing() {
  const authStore = useAuthStore()
  
  if (!authStore.user?.token) {
    console.log('❌ 沒有 token')
    return null
  }
  
  const token = authStore.user.token
  const authHeader = `Bearer ${token}`
  
  console.log('🔄 模擬後端 token 解析...')
  
  // 模擬後端邏輯
  if (authHeader && authHeader.startsWith('Bearer ')) {
    const extractedToken = authHeader.substring('Bearer '.length).trim()
    
    console.log('📋 後端解析結果:', {
      hasAuthHeader: !!authHeader,
      startsWithBearer: authHeader.startsWith('Bearer '),
      extractedToken: extractedToken.substring(0, 50) + '...',
      tokenLength: extractedToken.length,
      isEmpty: extractedToken === '',
      isWhitespace: extractedToken.trim() === ''
    })
    
    return extractedToken
  } else {
    console.log('❌ Authorization header 格式錯誤')
    return null
  }
}

/**
 * 完整的登出錯誤診斷
 */
export async function runCompleteLogoutDiagnosis() {
  console.log('🚀 開始完整的登出錯誤診斷...')
  
  // 1. 檢查基本狀態
  console.log('\n📊 步驟 1: 檢查基本狀態')
  await debugLogoutError()
  
  // 2. 檢查 Authorization Header
  console.log('\n🔍 步驟 2: 檢查 Authorization Header')
  checkAuthorizationHeader()
  
  // 3. 模擬後端解析
  console.log('\n🔄 步驟 3: 模擬後端 token 解析')
  simulateBackendTokenParsing()
  
  // 4. 檢查網路連接
  console.log('\n🌐 步驟 4: 檢查網路連接')
  try {
          const response = await fetch(`${import.meta.env.VITE_API_BASE_URL || '/api'}/health`, {
      method: 'GET'
    })
    console.log('✅ 網路連接正常:', response.status)
  } catch (error) {
    console.error('❌ 網路連接失敗:', error.message)
  }
  
  console.log('\n✅ 登出錯誤診斷完成')
}

// 在開發環境下將診斷函數掛載到 window 對象
if (process.env.NODE_ENV === 'development') {
  window.debugLogoutError = debugLogoutError
  window.checkAuthorizationHeader = checkAuthorizationHeader
  window.simulateBackendTokenParsing = simulateBackendTokenParsing
  window.runCompleteLogoutDiagnosis = runCompleteLogoutDiagnosis
  
  console.log('🔧 登出錯誤調試工具已載入，可在控制台使用:')
  console.log('  - debugLogoutError() - 調試登出錯誤')
  console.log('  - checkAuthorizationHeader() - 檢查 Authorization Header')
  console.log('  - simulateBackendTokenParsing() - 模擬後端 token 解析')
  console.log('  - runCompleteLogoutDiagnosis() - 運行完整診斷')
}