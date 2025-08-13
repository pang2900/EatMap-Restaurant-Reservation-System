import { useFeedbackStore } from '@/stores/feedback'
import { onMounted, onUnmounted } from 'vue'

export function useFeedback() {
  const feedbackStore = useFeedbackStore()

  // 頁面載入時間追蹤
  const trackPageLoad = (pageName) => {
    const startTime = performance.now()
    
    onMounted(() => {
      const loadTime = performance.now() - startTime
      feedbackStore.trackPageLoad(pageName, loadTime)
    })
  }

  // API 調用包裝器，自動追蹤回應時間和錯誤
  const withFeedback = async (apiCall, options = {}) => {
    const {
      loadingKey = 'default',
      loadingMessage = '處理中...',
      successMessage = '',
      errorMessage = '操作失敗',
      showSuccess = true,
      showError = true
    } = options

    const startTime = performance.now()
    feedbackStore.setLoading(loadingKey, true, loadingMessage)

    try {
      const result = await apiCall()
      const responseTime = performance.now() - startTime
      
      feedbackStore.trackApiResponse(loadingKey, responseTime, 'success')
      feedbackStore.setLoading(loadingKey, false)

      if (showSuccess && successMessage) {
        feedbackStore.showSuccess(successMessage)
      }

      return { success: true, data: result }
    } catch (error) {
      const responseTime = performance.now() - startTime
      
      feedbackStore.trackApiResponse(loadingKey, responseTime, 'error')
      feedbackStore.setLoading(loadingKey, false)

      if (showError) {
        const message = error.response?.data?.message || errorMessage
        feedbackStore.showError(message, { errorCode: error.response?.status })
      }

      return { success: false, error }
    }
  }

  // 用戶互動追蹤
  const trackClick = (element, data = {}) => {
    feedbackStore.trackUserAction('click', {
      element,
      ...data
    })
  }

  const trackFormSubmit = (formName, data = {}) => {
    feedbackStore.trackUserAction('form_submit', {
      form: formName,
      ...data
    })
  }

  const trackNavigation = (from, to) => {
    feedbackStore.trackUserAction('navigation', {
      from,
      to
    })
  }

  // 性能監控
  const monitorPerformance = () => {
    // 監控頁面可見性變化
    const handleVisibilityChange = () => {
      feedbackStore.trackUserAction('visibility_change', {
        hidden: document.hidden
      })
    }

    // 監控網路狀態變化
    const handleOnline = () => {
      feedbackStore.trackUserAction('network_change', { online: true })
      feedbackStore.showInfo('網路連線已恢復')
    }

    const handleOffline = () => {
      feedbackStore.trackUserAction('network_change', { online: false })
      feedbackStore.showWarning('網路連線中斷')
    }

    // 監控錯誤
    const handleError = (event) => {
      feedbackStore.trackUserAction('javascript_error', {
        message: event.error?.message,
        filename: event.filename,
        lineno: event.lineno,
        colno: event.colno
      })
    }

    // 監控未處理的 Promise 拒絕
    const handleUnhandledRejection = (event) => {
      feedbackStore.trackUserAction('unhandled_rejection', {
        reason: event.reason?.toString()
      })
    }

    onMounted(() => {
      document.addEventListener('visibilitychange', handleVisibilityChange)
      window.addEventListener('online', handleOnline)
      window.addEventListener('offline', handleOffline)
      window.addEventListener('error', handleError)
      window.addEventListener('unhandledrejection', handleUnhandledRejection)
    })

    onUnmounted(() => {
      document.removeEventListener('visibilitychange', handleVisibilityChange)
      window.removeEventListener('online', handleOnline)
      window.removeEventListener('offline', handleOffline)
      window.removeEventListener('error', handleError)
      window.removeEventListener('unhandledrejection', handleUnhandledRejection)
    })
  }

  // 批量操作反饋
  const withBatchFeedback = async (operations, options = {}) => {
    const {
      batchName = 'batch_operation',
      showProgress = true,
      successMessage = '批量操作完成',
      errorMessage = '批量操作失敗'
    } = options

    const total = operations.length
    let completed = 0
    let errors = 0

    feedbackStore.setLoading(batchName, true, `處理中 (0/${total})`)

    const results = []

    for (const operation of operations) {
      try {
        const result = await operation()
        results.push({ success: true, data: result })
        completed++
      } catch (error) {
        results.push({ success: false, error })
        errors++
      }

      if (showProgress) {
        feedbackStore.setLoading(batchName, true, `處理中 (${completed + errors}/${total})`)
      }
    }

    feedbackStore.setLoading(batchName, false)

    if (errors === 0) {
      feedbackStore.showSuccess(successMessage)
    } else if (completed === 0) {
      feedbackStore.showError(errorMessage)
    } else {
      feedbackStore.showWarning(`部分操作失敗：成功 ${completed} 個，失敗 ${errors} 個`)
    }

    feedbackStore.trackUserAction('batch_operation', {
      name: batchName,
      total,
      completed,
      errors
    })

    return results
  }

  return {
    // Store 方法
    ...feedbackStore,

    // 增強方法
    trackPageLoad,
    withFeedback,
    trackClick,
    trackFormSubmit,
    trackNavigation,
    monitorPerformance,
    withBatchFeedback
  }
}