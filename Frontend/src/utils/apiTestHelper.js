/**
 * API 測試輔助工具
 * 用於測試清理後的 API 調用是否正常工作
 */

import api from '@/api/api'

/**
 * 測試餐廳管理員相關 API
 */
export const testRestaurantAdminAPIs = async (restaurantId = 1) => {
  const results = {
    tables: { success: false, error: null },
    staff: { success: false, error: null },
    analytics: { success: false, error: null }
  }

  // 測試桌位 API
  try {
    const tablesResponse = await api.get('/restaurant-admin/tables', {
      params: { restaurantId, page: 1, limit: 10 }
    })
    results.tables.success = true
    results.tables.data = tablesResponse.data
  } catch (error) {
    results.tables.error = error.response?.data?.message || error.message
  }

  // 測試員工 API
  try {
    const staffResponse = await api.get('/restaurant-admin/staff', {
      params: { restaurantId, page: 1, limit: 10 }
    })
    results.staff.success = true
    results.staff.data = staffResponse.data
  } catch (error) {
    results.staff.error = error.response?.data?.message || error.message
  }

  // 測試分析 API
  try {
    const analyticsResponse = await api.get('/restaurant-admin/analytics/revenue', {
      params: { 
        restaurantId,
        startDate: new Date(Date.now() - 30 * 24 * 60 * 60 * 1000).toISOString().split('T')[0],
        endDate: new Date().toISOString().split('T')[0]
      }
    })
    results.analytics.success = true
    results.analytics.data = analyticsResponse.data
  } catch (error) {
    results.analytics.error = error.response?.data?.message || error.message
  }

  return results
}

/**
 * 測試會員管理 API
 */
export const testMemberManagementAPIs = async () => {
  const results = {
    memberList: { success: false, error: null },
    tempMembers: { success: false, error: null }
  }

  // 測試會員列表 API
  try {
    const memberResponse = await api.get('/AdminMember', {
      params: { pageNumber: 1, pageSize: 10 }
    })
    results.memberList.success = true
    results.memberList.data = memberResponse.data
  } catch (error) {
    results.memberList.error = error.response?.data?.message || error.message
  }

  // 測試臨時會員 API
  try {
    const tempMemberResponse = await api.get('/AdminMember/temp-members', {
      params: { pageNumber: 1, pageSize: 10 }
    })
    results.tempMembers.success = true
    results.tempMembers.data = tempMemberResponse.data
  } catch (error) {
    results.tempMembers.error = error.response?.data?.message || error.message
  }

  return results
}

/**
 * 生成測試報告
 */
export const generateTestReport = (testResults) => {
  const report = {
    timestamp: new Date().toISOString(),
    summary: {
      total: 0,
      passed: 0,
      failed: 0
    },
    details: []
  }

  // 處理測試結果
  Object.keys(testResults).forEach(category => {
    Object.keys(testResults[category]).forEach(testName => {
      const test = testResults[category][testName]
      report.summary.total++
      
      if (test.success) {
        report.summary.passed++
      } else {
        report.summary.failed++
      }

      report.details.push({
        category,
        testName,
        success: test.success,
        error: test.error,
        hasData: !!test.data
      })
    })
  })

  return report
}

/**
 * 輸出測試報告到控制台
 */
export const logTestReport = (report) => {
  console.group('🧪 API 測試報告')
  console.log(`📊 總計: ${report.summary.total} 項測試`)
  console.log(`✅ 通過: ${report.summary.passed} 項`)
  console.log(`❌ 失敗: ${report.summary.failed} 項`)
  console.log(`📅 測試時間: ${report.timestamp}`)
  
  console.group('📋 詳細結果')
  report.details.forEach(detail => {
    const icon = detail.success ? '✅' : '❌'
    console.log(`${icon} ${detail.category}.${detail.testName}`)
    if (detail.error) {
      console.log(`   錯誤: ${detail.error}`)
    }
    if (detail.hasData) {
      console.log(`   有數據返回: 是`)
    }
  })
  console.groupEnd()
  console.groupEnd()
}

/**
 * 執行完整的 API 測試
 */
export const runFullAPITest = async () => {
  console.log('🚀 開始執行 API 測試...')
  
  try {
    // 執行所有測試
    const [restaurantResults, memberResults] = await Promise.all([
      testRestaurantAdminAPIs(),
      testMemberManagementAPIs()
    ])

    // 合併結果
    const allResults = {
      restaurant: restaurantResults,
      member: memberResults
    }

    // 生成報告
    const report = generateTestReport(allResults)
    logTestReport(report)

    return report
  } catch (error) {
    console.error('❌ API 測試執行失敗:', error)
    throw error
  }
}