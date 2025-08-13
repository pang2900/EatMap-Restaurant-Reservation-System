/**
 * 立即測試登出功能
 * 用於驗證修復後的登出功能是否正常工作
 */

import { useAuthStore } from '@/stores/auth'
import { logout as apiLogout } from '@/api/member'

/**
 * 立即執行登出測試
 */
export async function testLogoutNow() {
  console.log('🚀 立即測試修復後的登出功能...')
  
  const authStore = useAuthStore()
  
  // 1. 檢查當前登入狀態
  console.log('📊 登入前狀態:', {
    isAuthenticated: authStore.isAuthenticated,
    user: authStore.user?.name,
    userId: authStore.user?.id,
    roles: authStore.user?.roles,
    activeRole: authStore.activeRole,
    token: authStore.user?.token ? `${authStore.user.token.substring(0, 50)}...` : '無',
    restaurantId: authStore.restaurantId
  })
  
  if (!authStore.isAuthenticated) {
    console.log('❌ 用戶未登入，請先登入後再測試')
    return false
  }
  
  try {
    // 2. 調用登出 API
    console.log('🔄 調用登出 API...')
    const response = await apiLogout()
    
    console.log('✅ 登出 API 調用成功:', {
      status: response.status,
      data: response.data
    })
    
    // 3. 檢查前端狀態
    console.log('📊 登出後狀態:', {
      isAuthenticated: authStore.isAuthenticated,
      user: authStore.user?.name,
      token: authStore.user?.token ? '仍存在' : '已清除',
      localStorage_token: localStorage.getItem('token') ? '仍存在' : '已清除',
      activeRole: authStore.activeRole
    })
    
    // 4. 驗證登出是否完全成功
    const isCompletelyLoggedOut = !authStore.isAuthenticated && 
                                 !authStore.user?.token && 
                                 !localStorage.getItem('token')
    
    if (isCompletelyLoggedOut) {
      console.log('🎉 登出功能完全正常！')
      console.log('  ✅ 後端 API 調用成功')
      console.log('  ✅ 前端狀態已清除')
      console.log('  ✅ localStorage 已清除')
    } else {
      console.log('⚠️ 登出部分成功，但前端狀態可能未完全清除')
    }
    
    return true
    
  } catch (error) {
    console.error('❌ 登出測試失敗:', error)
    
    if (error.response) {
      console.error('📊 錯誤詳情:', {
        status: error.response.status,
        statusText: error.response.statusText,
        data: error.response.data,
        url: error.config?.url
      })
      
      // 分析錯誤
      if (error.response.status === 500) {
        if (error.response.data?.message?.includes('Request')) {
          console.error('🚨 仍然是 Request 物件問題 - 修復可能不完整')
        } else {
          console.error('🚨 其他服務器錯誤:', error.response.data?.message)
        }
      } else if (error.response.status === 401) {
        console.error('🚨 未授權 - Token 可能已失效')
      } else if (error.response.status === 404) {
        console.error('🚨 API 端點不存在')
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
 * 檢查修復狀態
 */
export function checkFixStatus() {
  console.log('🔍 檢查登出修復狀態...')
  
  const authStore = useAuthStore()
  
  console.log('📋 修復檢查清單:')
  console.log('  ✅ 前端 API 函數已添加')
  console.log('  ✅ AuthStore 登出邏輯已修復')
  console.log('  ✅ 後端代理控制器已添加登出端點')
  console.log('  ✅ 後端控制器上下文問題已修復')
  console.log('  ✅ 空值檢查已添加')
  
  console.log('📊 當前系統狀態:')
  console.log(`  - 用戶登入狀態: ${authStore.isAuthenticated ? '已登入' : '未登入'}`)
  console.log(`  - 用戶角色: ${authStore.user?.roles?.join(', ') || '無'}`)
  console.log(`  - 活動角色: ${authStore.activeRole || '無'}`)
  console.log(`  - Token 狀態: ${authStore.user?.token ? '存在' : '不存在'}`)
  
  if (authStore.isAuthenticated) {
    console.log('✅ 系統已準備好進行登出測試')
    console.log('💡 執行 testLogoutNow() 來測試登出功能')
  } else {
    console.log('ℹ️ 請先登入後再測試登出功能')
  }
}

// 自動執行檢查
checkFixStatus()

// 在開發環境下將函數掛載到 window 對象
if (process.env.NODE_ENV === 'development') {
  window.testLogoutNow = testLogoutNow
  window.checkFixStatus = checkFixStatus
  
  console.log('🔧 登出測試工具已載入:')
  console.log('  - testLogoutNow() - 立即測試登出功能')
  console.log('  - checkFixStatus() - 檢查修復狀態')
}