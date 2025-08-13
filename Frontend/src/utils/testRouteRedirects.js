/**
 * 路由重定向測試工具
 * 
 * 用於測試和驗證路由重定向功能的正確性
 */

import { redirectManager, DetailedRedirectConfig } from './routeRedirectManager'
import { RouteRedirects } from '@/config/routeStructure'

/**
 * 測試結果類型
 * @readonly
 * @enum {string}
 */
export const TestResultType = {
  SUCCESS: 'success',
  FAILURE: 'failure',
  WARNING: 'warning',
  INFO: 'info'
}

/**
 * 路由重定向測試套件
 */
export class RouteRedirectTestSuite {
  constructor() {
    this.testResults = []
    this.testStats = {
      total: 0,
      passed: 0,
      failed: 0,
      warnings: 0
    }
  }

  /**
   * 執行所有測試
   * @returns {Object} 測試結果
   */
  async runAllTests() {
    console.log('開始執行路由重定向測試...')
    
    this.resetResults()
    
    // 測試基本重定向功能
    await this.testBasicRedirects()
    
    // 測試重定向配置
    await this.testRedirectConfigurations()
    
    // 測試重定向管理器
    await this.testRedirectManager()
    
    // 測試日誌記錄
    await this.testLogging()
    
    // 測試配置驗證
    await this.testConfigValidation()
    
    // 生成測試報告
    const report = this.generateTestReport()
    
    console.log('路由重定向測試完成:', report.summary)
    
    return report
  }

  /**
   * 重置測試結果
   */
  resetResults() {
    this.testResults = []
    this.testStats = {
      total: 0,
      passed: 0,
      failed: 0,
      warnings: 0
    }
  }

  /**
   * 測試基本重定向功能
   */
  async testBasicRedirects() {
    const testCases = [
      {
        name: '通知管理重定向',
        oldPath: '/admin/system/notification-management',
        expectedTarget: '/admin/notifications'
      },
      {
        name: '用戶管理重定向',
        oldPath: '/admin/member-management',
        expectedTarget: '/admin/users'
      },
      {
        name: '預約管理重定向',
        oldPath: '/admin/reservations',
        expectedTarget: '/admin/operations/reservations'
      },
      {
        name: '不存在的路徑',
        oldPath: '/admin/non-existent-path',
        expectedTarget: null
      }
    ]

    for (const testCase of testCases) {
      try {
        const redirectConfig = redirectManager.checkRedirect(testCase.oldPath)
        
        if (testCase.expectedTarget === null) {
          // 期望沒有重定向
          if (redirectConfig === null) {
            this.addTestResult(TestResultType.SUCCESS, testCase.name, '正確識別無重定向路徑')
          } else {
            this.addTestResult(TestResultType.FAILURE, testCase.name, `意外的重定向: ${redirectConfig.target}`)
          }
        } else {
          // 期望有重定向
          if (redirectConfig && redirectConfig.target === testCase.expectedTarget) {
            this.addTestResult(TestResultType.SUCCESS, testCase.name, `重定向目標正確: ${redirectConfig.target}`)
          } else {
            this.addTestResult(TestResultType.FAILURE, testCase.name, 
              `重定向目標錯誤: 期望 ${testCase.expectedTarget}, 實際 ${redirectConfig?.target || 'null'}`)
          }
        }
      } catch (error) {
        this.addTestResult(TestResultType.FAILURE, testCase.name, `測試執行錯誤: ${error.message}`)
      }
    }
  }

  /**
   * 測試重定向配置
   */
  async testRedirectConfigurations() {
    const configs = Object.entries(DetailedRedirectConfig)
    
    for (const [path, config] of configs) {
      try {
        // 測試配置完整性
        if (!config.target) {
          this.addTestResult(TestResultType.FAILURE, `配置 ${path}`, '缺少目標路徑')
          continue
        }
        
        if (!config.type) {
          this.addTestResult(TestResultType.FAILURE, `配置 ${path}`, '缺少重定向類型')
          continue
        }
        
        if (!config.reason) {
          this.addTestResult(TestResultType.WARNING, `配置 ${path}`, '缺少重定向原因')
        }
        
        if (!config.description) {
          this.addTestResult(TestResultType.WARNING, `配置 ${path}`, '缺少描述')
        }
        
        // 測試日期格式
        if (config.implementedAt && isNaN(Date.parse(config.implementedAt))) {
          this.addTestResult(TestResultType.FAILURE, `配置 ${path}`, '實施日期格式錯誤')
        }
        
        if (config.removeAt && isNaN(Date.parse(config.removeAt))) {
          this.addTestResult(TestResultType.FAILURE, `配置 ${path}`, '移除日期格式錯誤')
        }
        
        // 檢查是否即將過期
        if (config.removeAt) {
          const removeDate = new Date(config.removeAt)
          const warningDate = new Date()
          warningDate.setMonth(warningDate.getMonth() + 1)
          
          if (removeDate <= warningDate) {
            this.addTestResult(TestResultType.WARNING, `配置 ${path}`, 
              `即將在 ${config.removeAt} 移除`)
          }
        }
        
        this.addTestResult(TestResultType.SUCCESS, `配置 ${path}`, '配置驗證通過')
        
      } catch (error) {
        this.addTestResult(TestResultType.FAILURE, `配置 ${path}`, `驗證錯誤: ${error.message}`)
      }
    }
  }

  /**
   * 測試重定向管理器
   */
  async testRedirectManager() {
    try {
      // 測試統計功能
      const stats = redirectManager.getStats()
      if (typeof stats.totalConfigurations === 'number') {
        this.addTestResult(TestResultType.SUCCESS, '重定向管理器', '統計功能正常')
      } else {
        this.addTestResult(TestResultType.FAILURE, '重定向管理器', '統計功能異常')
      }
      
      // 測試歷史記錄功能
      const history = redirectManager.getHistory(10)
      if (Array.isArray(history)) {
        this.addTestResult(TestResultType.SUCCESS, '重定向管理器', '歷史記錄功能正常')
      } else {
        this.addTestResult(TestResultType.FAILURE, '重定向管理器', '歷史記錄功能異常')
      }
      
      // 測試配置驗證功能
      const validation = redirectManager.validateRedirectConfig()
      if (typeof validation.isValid === 'boolean') {
        this.addTestResult(TestResultType.SUCCESS, '重定向管理器', '配置驗證功能正常')
      } else {
        this.addTestResult(TestResultType.FAILURE, '重定向管理器', '配置驗證功能異常')
      }
      
      // 測試報告生成功能
      const report = redirectManager.generateReport()
      if (report && report.summary) {
        this.addTestResult(TestResultType.SUCCESS, '重定向管理器', '報告生成功能正常')
      } else {
        this.addTestResult(TestResultType.FAILURE, '重定向管理器', '報告生成功能異常')
      }
      
    } catch (error) {
      this.addTestResult(TestResultType.FAILURE, '重定向管理器', `測試錯誤: ${error.message}`)
    }
  }

  /**
   * 測試日誌記錄
   */
  async testLogging() {
    try {
      const initialHistoryLength = redirectManager.getHistory().length
      
      // 模擬重定向事件
      redirectManager.logRedirect({
        timestamp: new Date().toISOString(),
        fromPath: '/admin/test-from',
        toPath: '/admin/test-to',
        type: 'test',
        reason: 'testing',
        description: '測試重定向事件'
      })
      
      const newHistoryLength = redirectManager.getHistory().length
      
      if (newHistoryLength > initialHistoryLength) {
        this.addTestResult(TestResultType.SUCCESS, '日誌記錄', '重定向事件記錄正常')
      } else {
        this.addTestResult(TestResultType.FAILURE, '日誌記錄', '重定向事件記錄失敗')
      }
      
    } catch (error) {
      this.addTestResult(TestResultType.FAILURE, '日誌記錄', `測試錯誤: ${error.message}`)
    }
  }

  /**
   * 測試配置驗證
   */
  async testConfigValidation() {
    try {
      const validation = redirectManager.validateRedirectConfig()
      
      if (validation.errors.length === 0) {
        this.addTestResult(TestResultType.SUCCESS, '配置驗證', '所有配置驗證通過')
      } else {
        this.addTestResult(TestResultType.FAILURE, '配置驗證', 
          `發現 ${validation.errors.length} 個錯誤: ${validation.errors.join(', ')}`)
      }
      
      if (validation.warnings.length > 0) {
        this.addTestResult(TestResultType.WARNING, '配置驗證', 
          `發現 ${validation.warnings.length} 個警告: ${validation.warnings.join(', ')}`)
      }
      
    } catch (error) {
      this.addTestResult(TestResultType.FAILURE, '配置驗證', `驗證錯誤: ${error.message}`)
    }
  }

  /**
   * 添加測試結果
   * @param {TestResultType} type - 結果類型
   * @param {string} testName - 測試名稱
   * @param {string} message - 結果訊息
   */
  addTestResult(type, testName, message) {
    const result = {
      type,
      testName,
      message,
      timestamp: new Date().toISOString()
    }
    
    this.testResults.push(result)
    this.testStats.total++
    
    switch (type) {
      case TestResultType.SUCCESS:
        this.testStats.passed++
        break
      case TestResultType.FAILURE:
        this.testStats.failed++
        break
      case TestResultType.WARNING:
        this.testStats.warnings++
        break
    }
    
    // 在開發環境下輸出到控制台
    if (process.env.NODE_ENV === 'development') {
      const emoji = {
        [TestResultType.SUCCESS]: '✅',
        [TestResultType.FAILURE]: '❌',
        [TestResultType.WARNING]: '⚠️',
        [TestResultType.INFO]: 'ℹ️'
      }
      
      console.log(`${emoji[type]} ${testName}: ${message}`)
    }
  }

  /**
   * 生成測試報告
   * @returns {Object} 測試報告
   */
  generateTestReport() {
    const successRate = this.testStats.total > 0 
      ? (this.testStats.passed / this.testStats.total * 100).toFixed(2)
      : 0
    
    return {
      summary: {
        total: this.testStats.total,
        passed: this.testStats.passed,
        failed: this.testStats.failed,
        warnings: this.testStats.warnings,
        successRate: `${successRate}%`,
        status: this.testStats.failed === 0 ? 'PASSED' : 'FAILED'
      },
      results: this.testResults,
      generatedAt: new Date().toISOString(),
      
      // 按類型分組的結果
      resultsByType: {
        success: this.testResults.filter(r => r.type === TestResultType.SUCCESS),
        failure: this.testResults.filter(r => r.type === TestResultType.FAILURE),
        warning: this.testResults.filter(r => r.type === TestResultType.WARNING),
        info: this.testResults.filter(r => r.type === TestResultType.INFO)
      }
    }
  }

  /**
   * 導出測試報告為 JSON
   * @returns {string} JSON 格式的測試報告
   */
  exportReport() {
    const report = this.generateTestReport()
    return JSON.stringify(report, null, 2)
  }
}

/**
 * 快速測試函數
 * @returns {Promise<Object>} 測試結果
 */
export async function quickTest() {
  const testSuite = new RouteRedirectTestSuite()
  return await testSuite.runAllTests()
}

/**
 * 測試特定重定向
 * @param {string} path - 要測試的路徑
 * @returns {Object} 測試結果
 */
export function testSpecificRedirect(path) {
  const redirectConfig = redirectManager.checkRedirect(path)
  
  return {
    path,
    hasRedirect: redirectConfig !== null,
    config: redirectConfig,
    timestamp: new Date().toISOString()
  }
}

/**
 * 批量測試重定向
 * @param {Array<string>} paths - 要測試的路徑列表
 * @returns {Array<Object>} 測試結果列表
 */
export function batchTestRedirects(paths) {
  return paths.map(path => testSpecificRedirect(path))
}

/**
 * 驗證重定向鏈
 * @param {string} startPath - 起始路徑
 * @param {number} maxDepth - 最大深度（防止循環）
 * @returns {Object} 重定向鏈資訊
 */
export function validateRedirectChain(startPath, maxDepth = 10) {
  const chain = []
  let currentPath = startPath
  let depth = 0
  
  while (depth < maxDepth) {
    const redirectConfig = redirectManager.checkRedirect(currentPath)
    
    if (!redirectConfig) {
      // 沒有更多重定向
      break
    }
    
    chain.push({
      from: currentPath,
      to: redirectConfig.target,
      type: redirectConfig.type,
      reason: redirectConfig.reason
    })
    
    // 檢查是否形成循環
    if (chain.some(item => item.from === redirectConfig.target)) {
      return {
        startPath,
        chain,
        hasLoop: true,
        loopAt: redirectConfig.target,
        isValid: false
      }
    }
    
    currentPath = redirectConfig.target
    depth++
  }
  
  return {
    startPath,
    chain,
    hasLoop: false,
    finalTarget: currentPath,
    isValid: true,
    depth: chain.length
  }
}

// 創建全局測試套件實例
export const globalTestSuite = new RouteRedirectTestSuite()

// 在開發環境下自動執行測試
if (process.env.NODE_ENV === 'development') {
  // 延遲執行，確保所有模組都已載入
  setTimeout(() => {
    console.log('自動執行路由重定向測試...')
    quickTest().then(report => {
      if (report.summary.failed > 0) {
        console.warn('路由重定向測試發現問題，請檢查配置')
      }
    }).catch(error => {
      console.error('路由重定向測試執行失敗:', error)
    })
  }, 2000)
}

export default RouteRedirectTestSuite