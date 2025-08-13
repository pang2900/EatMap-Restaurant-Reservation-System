/**
 * 測試反饋系統功能
 * 用於驗證用戶反饋機制是否正常工作
 */

import { useFeedbackStore } from '@/stores/feedback'

export function testFeedbackSystem() {
  const feedback = useFeedbackStore()
  
  console.log('🧪 開始測試反饋系統...')
  
  // 測試即時反饋
  console.log('📝 測試即時反饋功能')
  feedback.showSuccess('測試成功訊息')
  feedback.showError('測試錯誤訊息')
  feedback.showWarning('測試警告訊息')
  feedback.showInfo('測試資訊訊息')
  
  // 測試通知系統
  console.log('🔔 測試通知系統')
  feedback.showNotification('系統通知', '這是一個測試通知', 'info')
  feedback.showNotification('成功通知', '操作成功完成', 'success')
  feedback.showNotification('錯誤通知', '發生了一個錯誤', 'error')
  
  // 測試用戶行為追蹤
  console.log('👤 測試用戶行為追蹤')
  feedback.trackUserAction('test_action', {
    testData: 'test_value',
    timestamp: new Date().toISOString()
  })
  
  // 測試頁面載入追蹤
  console.log('⏱️ 測試頁面載入追蹤')
  feedback.trackPageLoad('TestPage', 1500)
  
  // 測試 API 回應追蹤
  console.log('🌐 測試 API 回應追蹤')
  feedback.trackApiResponse('test/endpoint', 800, 'success')
  feedback.trackApiResponse('test/error', 2000, 'error')
  
  // 測試載入狀態
  console.log('⏳ 測試載入狀態管理')
  feedback.setLoading('test_operation', true, '測試載入中...')
  
  setTimeout(() => {
    feedback.setLoading('test_operation', false)
    console.log('✅ 載入狀態測試完成')
  }, 2000)
  
  // 輸出統計數據
  setTimeout(() => {
    console.log('📊 反饋系統統計數據:')
    console.log('- 總通知數:', feedback.notifications.length)
    console.log('- 未讀通知數:', feedback.unreadNotifications.length)
    console.log('- 用戶行為記錄數:', feedback.userActions.length)
    console.log('- 性能指標:', feedback.performanceMetrics)
    
    console.log('✅ 反饋系統測試完成')
  }, 3000)
}

// 測試批量操作反饋
export async function testBatchFeedback() {
  const feedback = useFeedbackStore()
  
  console.log('🔄 測試批量操作反饋')
  
  const operations = [
    () => new Promise(resolve => setTimeout(() => resolve('操作1完成'), 500)),
    () => new Promise(resolve => setTimeout(() => resolve('操作2完成'), 800)),
    () => new Promise((_, reject) => setTimeout(() => reject(new Error('操作3失敗')), 300)),
    () => new Promise(resolve => setTimeout(() => resolve('操作4完成'), 600)),
  ]
  
  const results = await feedback.withBatchFeedback(operations, {
    batchName: 'test_batch',
    successMessage: '批量測試操作完成',
    errorMessage: '批量測試操作失敗'
  })
  
  console.log('📊 批量操作結果:', results)
}

// 測試性能監控
export function testPerformanceMonitoring() {
  const feedback = useFeedbackStore()
  
  console.log('⚡ 測試性能監控')
  
  // 模擬慢速操作
  const slowOperation = () => {
    return new Promise(resolve => {
      setTimeout(() => {
        feedback.trackApiResponse('slow/endpoint', 3500, 'success')
        resolve('慢速操作完成')
      }, 100)
    })
  }
  
  // 模擬錯誤
  const errorOperation = () => {
    feedback.showError('模擬錯誤', { errorCode: 'TEST_ERROR' })
  }
  
  // 執行測試
  slowOperation()
  errorOperation()
  
  // 更新性能指標
  setTimeout(() => {
    feedback.updatePerformanceMetrics()
    console.log('📈 性能指標已更新:', feedback.performanceMetrics)
  }, 1000)
}

// 導出統計數據測試
export function testExportStats() {
  const feedback = useFeedbackStore()
  
  console.log('💾 測試統計數據導出')
  feedback.exportStats()
}

// 清除統計數據測試
export function testClearStats() {
  const feedback = useFeedbackStore()
  
  console.log('🗑️ 測試統計數據清除')
  feedback.clearStats()
}

// 完整測試套件
export async function runFullFeedbackTest() {
  console.log('🚀 開始完整反饋系統測試套件')
  
  // 基本功能測試
  testFeedbackSystem()
  
  // 等待基本測試完成
  await new Promise(resolve => setTimeout(resolve, 4000))
  
  // 批量操作測試
  await testBatchFeedback()
  
  // 性能監控測試
  testPerformanceMonitoring()
  
  // 等待所有測試完成
  await new Promise(resolve => setTimeout(resolve, 2000))
  
  console.log('🎉 完整反饋系統測試套件執行完成')
}

// 在開發環境下自動執行測試
if (process.env.NODE_ENV === 'development') {
  // 延遲執行，確保系統初始化完成
  setTimeout(() => {
    if (window.location.pathname.includes('/admin')) {
      console.log('🔧 開發環境：自動執行反饋系統測試')
      // runFullFeedbackTest() // 取消註釋以自動執行測試
    }
  }, 5000)
}

export default {
  testFeedbackSystem,
  testBatchFeedback,
  testPerformanceMonitoring,
  testExportStats,
  testClearStats,
  runFullFeedbackTest
}