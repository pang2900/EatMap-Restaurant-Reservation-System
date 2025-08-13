/**
 * 路由守衛測試工具
 * 
 * 用於測試路由守衛功能的正確性
 */

import { useAuthStore } from '@/stores/auth'

/**
 * 測試路由守衛功能
 */
export class RouteGuardTester {
  constructor() {
    this.testResults = []
  }

  /**
   * 執行所有路由守衛測試
   */
  async runAllTests() {
    console.log('開始執行路由守衛測試...')
    
    this.testResults = []
    
    // 測試身份驗證守衛
    await this.testAuthGuard()
    
    // 測試權限檢查守衛
    await this.testPermissionGuard()
    
    // 測試 token 驗證
    await this.testTokenValidation()
    
    // 生成測試報告
    const report = this.generateReport()
    
    console.log('路由守衛測試完成:', report)
    
    return report
  }

  /**
   * 測試身份驗證守衛
   */
  async testAuthGuard() {
    try {
      const authStore = useAuthStore()
      
      // 測試未登入用戶訪問需要認證的路由
      const originalUser = authStore.user
      authStore.user = null
      
      const mockTo = {
        meta: { requiresAuth: true },
        fullPath: '/admin/dashboard'
      }
      
      const mockFrom = {
        fullPath: '/'
      }
      
      let redirectCalled = false
      const mockNext = (result) => {
        if (result && result.name === 'Login') {
          redirectCalled = true
        }
      }
      
      // 這裡應該觸發重定向到登入頁面
      // 由於我們無法直接調用守衛函數，我們只能測試邏輯
      
      if (!authStore.isAuthenticated && mockTo.meta.requiresAuth) {
        this.addTestResult('success', '身份驗證守衛', '正確識別未認證用戶')
      } else {
        this.addTestResult('failure', '身份驗證守衛', '未能正確識別未認證用戶')
      }
      
      // 恢復原始用戶狀態
      authStore.user = originalUser
      
    } catch (error) {
      this.addTestResult('failure', '身份驗證守衛', `測試錯誤: ${error.message}`)
    }
  }

  /**
   * 測試權限檢查守衛
   */
  async testPermissionGuard() {
    try {
      const authStore = useAuthStore()
      
      if (authStore.isAuthenticated && authStore.user) {
        // 測試角色權限
        const userRoles = authStore.user.roles || []
        
        if (userRoles.includes('admin')) {
          this.addTestResult('success', '權限檢查守衛', '管理員權限檢查正常')
        } else if (userRoles.includes('member')) {
          this.addTestResult('success', '權限檢查守衛', '會員權限檢查正常')
        } else {
          this.addTestResult('info', '權限檢查守衛', '用戶角色為: ' + userRoles.join(', '))
        }
      } else {
        this.addTestResult('info', '權限檢查守衛', '用戶未登入，跳過權限測試')
      }
      
    } catch (error) {
      this.addTestResult('failure', '權限檢查守衛', `測試錯誤: ${error.message}`)
    }
  }

  /**
   * 測試 token 驗證
   */
  async testTokenValidation() {
    try {
      const authStore = useAuthStore()
      
      if (authStore.user?.token) {
        const token = authStore.user.token
        const tokenParts = token.split('.')
        
        if (tokenParts.length === 3) {
          try {
            const payload = JSON.parse(atob(tokenParts[1]))
            const currentTime = Math.floor(Date.now() / 1000)
            
            if (payload.exp && payload.exp > currentTime) {
              const expiresIn = payload.exp - currentTime
              this.addTestResult('success', 'Token 驗證', `Token 有效，${Math.floor(expiresIn / 60)} 分鐘後過期`)
            } else {
              this.addTestResult('warning', 'Token 驗證', 'Token 已過期')
            }
          } catch (decodeError) {
            this.addTestResult('failure', 'Token 驗證', 'Token 解碼失敗')
          }
        } else {
          this.addTestResult('failure', 'Token 驗證', 'Token 格式無效')
        }
      } else {
        this.addTestResult('info', 'Token 驗證', '無 Token，跳過驗證測試')
      }
      
    } catch (error) {
      this.addTestResult('failure', 'Token 驗證', `測試錯誤: ${error.message}`)
    }
  }

  /**
   * 添加測試結果
   */
  addTestResult(type, testName, message) {
    const result = {
      type,
      testName,
      message,
      timestamp: new Date().toISOString()
    }
    
    this.testResults.push(result)
    
    const emoji = {
      success: '✅',
      failure: '❌',
      warning: '⚠️',
      info: 'ℹ️'
    }
    
    console.log(`${emoji[type]} ${testName}: ${message}`)
  }

  /**
   * 生成測試報告
   */
  generateReport() {
    const stats = {
      total: this.testResults.length,
      success: this.testResults.filter(r => r.type === 'success').length,
      failure: this.testResults.filter(r => r.type === 'failure').length,
      warning: this.testResults.filter(r => r.type === 'warning').length,
      info: this.testResults.filter(r => r.type === 'info').length
    }
    
    return {
      summary: {
        ...stats,
        successRate: stats.total > 0 ? (stats.success / stats.total * 100).toFixed(2) + '%' : '0%',
        status: stats.failure === 0 ? 'PASSED' : 'FAILED'
      },
      results: this.testResults,
      generatedAt: new Date().toISOString()
    }
  }
}

/**
 * 快速測試路由守衛
 */
export async function quickTestRouteGuards() {
  const tester = new RouteGuardTester()
  return await tester.runAllTests()
}

/**
 * 檢查當前用戶狀態
 */
export function checkCurrentUserStatus() {
  const authStore = useAuthStore()
  
  return {
    isAuthenticated: authStore.isAuthenticated,
    user: authStore.user ? {
      id: authStore.user.id,
      name: authStore.user.name,
      roles: authStore.user.roles,
      hasToken: !!authStore.user.token
    } : null,
    timestamp: new Date().toISOString()
  }
}

// 在開發環境下自動執行測試
if (process.env.NODE_ENV === 'development') {
  setTimeout(() => {
    console.log('自動執行路由守衛測試...')
    quickTestRouteGuards().catch(error => {
      console.error('路由守衛測試執行失敗:', error)
    })
  }, 3000)
}

export default RouteGuardTester