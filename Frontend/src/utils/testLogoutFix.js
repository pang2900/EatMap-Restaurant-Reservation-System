/**
 * 登出修復測試工具
 * 用於測試登出功能是否正常工作
 */

import { useAuthStore } from '@/stores/auth'
import { logout as apiLogout, logoutAll as apiLogoutAll } from '@/api/member'

/**
 * 測試登出功能
 */
export async function testLogout() {
  console.log('🧪 開始測試登出功能...')
  
  const authStore = useAuthStore()
  
  // 檢查當前登入狀態
  console.log('📊 當前登入狀態:', {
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
    // 測試後端 API 登出
    console.log('🔄 測試後端登出 API...')
    await apiLogout()
    console.log('✅ 後端登出 API 調用成功')
    
    // 測試前端狀態清除
    console.log('🔄 測試前端狀態清除...')
    await authStore.logout()
    
    // 檢查登出後狀態
    console.log('📊 登出後狀態:', {
      isAuthenticated: authStore.isAuthenticated,
      user: authStore.user?.name,
      token: authStore.user?.token ? '存在' : '不存在',
      activeRole: authStore.activeRole,
      localStorage_token: localStorage.getItem('token') ? '存在' : '不存在'
    })
    
    console.log('✅ 登出功能測試完成')
    return true
    
  } catch (error) {
    console.error('❌ 登出功能測試失敗:', error)
    return false
  }
}

/**
 * 測試登出所有設備功能
 */
export async function testLogoutAll() {
  console.log('🧪 開始測試登出所有設備功能...')
  
  const authStore = useAuthStore()
  
  if (!authStore.isAuthenticated) {
    console.log('❌ 用戶未登入，無法測試登出所有設備功能')
    return false
  }
  
  try {
    console.log('🔄 測試後端登出所有設備 API...')
    await apiLogoutAll()
    console.log('✅ 後端登出所有設備 API 調用成功')
    
    // 清除前端狀態
    await authStore.logout()
    
    console.log('✅ 登出所有設備功能測試完成')
    return true
    
  } catch (error) {
    console.error('❌ 登出所有設備功能測試失敗:', error)
    return false
  }
}

/**
 * 檢查會話狀態
 */
export function checkSessionState() {
  const authStore = useAuthStore()
  
  const sessionInfo = {
    frontend: {
      isAuthenticated: authStore.isAuthenticated,
      user: authStore.user?.name,
      userId: authStore.user?.id,
      roles: authStore.user?.roles,
      activeRole: authStore.activeRole,
      token: authStore.user?.token ? '存在' : '不存在'
    },
    localStorage: {
      token: localStorage.getItem('token') ? '存在' : '不存在',
      tempToken: localStorage.getItem('tempToken') ? '存在' : '不存在'
    }
  }
  
  console.log('📊 當前會話狀態:', sessionInfo)
  return sessionInfo
}

/**
 * 模擬角色切換後的登出測試
 */
export async function testRoleSwitchLogout() {
  console.log('🧪 開始測試角色切換後的登出功能...')
  
  const authStore = useAuthStore()
  
  if (!authStore.isAuthenticated) {
    console.log('❌ 用戶未登入，無法測試')
    return false
  }
  
  const originalRole = authStore.activeRole
  console.log('📊 原始角色:', originalRole)
  
  // 如果用戶有多個角色，嘗試切換
  const availableRoles = authStore.accessibleRoles
  if (availableRoles.length > 1) {
    const newRole = availableRoles.find(role => role !== originalRole)
    if (newRole) {
      console.log('🔄 切換到角色:', newRole)
      authStore.setActiveRole(newRole)
      
      console.log('📊 切換後狀態:', {
        activeRole: authStore.activeRole,
        isAuthenticated: authStore.isAuthenticated
      })
    }
  }
  
  // 執行登出測試
  return await testLogout()
}

// 在開發環境下將測試函數掛載到 window 對象
if (process.env.NODE_ENV === 'development') {
  window.testLogout = testLogout
  window.testLogoutAll = testLogoutAll
  window.checkSessionState = checkSessionState
  window.testRoleSwitchLogout = testRoleSwitchLogout
  
  console.log('🔧 登出測試工具已載入，可在控制台使用:')
  console.log('  - testLogout() - 測試登出功能')
  console.log('  - testLogoutAll() - 測試登出所有設備')
  console.log('  - checkSessionState() - 檢查會話狀態')
  console.log('  - testRoleSwitchLogout() - 測試角色切換後登出')
}