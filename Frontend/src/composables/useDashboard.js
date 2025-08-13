import { ref, computed, onMounted, onUnmounted, watch, nextTick } from 'vue'
import { ElMessage, ElLoading } from 'element-plus'
import { useRouter } from 'vue-router'

/**
 * Dashboard 統一管理 Composable
 * 提供統一的載入狀態、錯誤處理、數據格式化、響應式佈局管理和主題系統
 * 
 * @param {Object} options 配置選項
 * @param {boolean} options.autoDetectScreen 是否自動檢測螢幕尺寸
 * @param {boolean} options.showErrorMessage 是否顯示錯誤訊息
 * @param {number} options.retryAttempts 重試次數
 * @param {number} options.retryDelay 重試延遲(毫秒)
 * @param {boolean} options.useLoadingScreen 是否使用全屏載入
 * @param {string} options.loadingText 載入文字
 * @param {boolean} options.enableErrorRecovery 是否啟用錯誤恢復
 * @param {string} options.defaultTheme 預設主題 ('member' | 'admin')
 * @param {boolean} options.enableThemeTransition 是否啟用主題切換動畫
 * @returns {Object} Dashboard 管理方法和狀態
 */
export function useDashboard(options = {}) {
  const {
    autoDetectScreen = true,
    showErrorMessage = true,
    retryAttempts = 3,
    retryDelay = 1000,
    useLoadingScreen = false,
    loadingText = '載入中...',
    enableErrorRecovery = true,
    defaultTheme = 'member',
    enableThemeTransition = true
  } = options
  
  const router = useRouter()
  
  // ===== 載入狀態管理 =====
  const isLoading = ref(false)
  const loadingStates = ref({})
  const loadingInstance = ref(null)
  
  // ===== 錯誤處理狀態 =====
  const error = ref(null)
  const errorHistory = ref([])
  const retryCount = ref(0)
  const lastErrorTime = ref(null)
  
  // ===== 響應式螢幕檢測 =====
  const screenWidth = ref(window.innerWidth)
  const screenHeight = ref(window.innerHeight)
  
  // ===== 主題系統狀態 =====
  const currentTheme = ref(defaultTheme)
  const isThemeTransitioning = ref(false)
  const themeHistory = ref([defaultTheme])
  
  // 響應式斷點 (基於現有的 mixins.scss)
  const breakpoints = {
    xs: 0,
    sm: 576,
    md: 768,
    lg: 992,
    xl: 1200,
    xxl: 1400
  }
  
  // ===== Computed Properties =====
  
  // 當前螢幕尺寸類型
  const screenSize = computed(() => {
    const width = screenWidth.value
    if (width >= breakpoints.xxl) return 'xxl'
    if (width >= breakpoints.xl) return 'xl'
    if (width >= breakpoints.lg) return 'lg'
    if (width >= breakpoints.md) return 'md'
    if (width >= breakpoints.sm) return 'sm'
    return 'xs'
  })
  
  // 設備類型檢測
  const deviceType = computed(() => {
    const width = screenWidth.value
    if (width < breakpoints.md) return 'mobile'
    if (width < breakpoints.lg) return 'tablet'
    return 'desktop'
  })
  
  // 是否為移動設備
  const isMobile = computed(() => deviceType.value === 'mobile')
  const isTablet = computed(() => deviceType.value === 'tablet')
  const isDesktop = computed(() => deviceType.value === 'desktop')
  
  // 響應式佈局配置
  const layoutConfig = computed(() => {
    const device = deviceType.value
    
    switch (device) {
      case 'mobile':
        return {
          columns: 1,
          gap: '16px',
          padding: '16px',
          cardPadding: '16px',
          statCardLayout: 'vertical',
          showSidebar: false,
          compactMode: true
        }
      case 'tablet':
        return {
          columns: 2,
          gap: '20px',
          padding: '20px',
          cardPadding: '20px',
          statCardLayout: 'horizontal',
          showSidebar: true,
          compactMode: false
        }
      default: // desktop
        return {
          columns: 3,
          gap: '24px',
          padding: '24px',
          cardPadding: '24px',
          statCardLayout: 'horizontal',
          showSidebar: true,
          compactMode: false
        }
    }
  })
  
  // 是否有任何載入狀態
  const hasAnyLoading = computed(() => {
    return isLoading.value || Object.values(loadingStates.value).some(state => state)
  })
  
  // 是否有錯誤
  const hasError = computed(() => !!error.value)
  
  // 是否可以重試
  const canRetry = computed(() => retryCount.value < retryAttempts)
  
  // 主題相關計算屬性
  const themeConfig = computed(() => {
    const theme = currentTheme.value
    
    const configs = {
      member: {
        name: 'member',
        displayName: '會員主題',
        primary: '#409eff',
        secondary: '#e0eafc',
        accent: '#667eea',
        light: '#f0f7ff',
        gradient: 'linear-gradient(135deg, #667eea 0%, #409eff 100%)',
        className: 'member-theme'
      },
      admin: {
        name: 'admin',
        displayName: '管理員主題',
        primary: '#2c3e50',
        secondary: '#34495e',
        accent: '#3498db',
        light: '#ecf0f1',
        gradient: 'linear-gradient(135deg, #2c3e50 0%, #3498db 100%)',
        className: 'admin-theme'
      }
    }
    
    return configs[theme] || configs.member
  })
  
  // 主題類別名稱
  const themeClass = computed(() => themeConfig.value.className)
  
  // 是否為會員主題
  const isMemberTheme = computed(() => currentTheme.value === 'member')
  
  // 是否為管理員主題
  const isAdminTheme = computed(() => currentTheme.value === 'admin')
  
  // Dashboard 容器類別
  const dashboardClasses = computed(() => {
    const classes = ['dashboard-container', themeClass.value]
    
    if (isThemeTransitioning.value && enableThemeTransition) {
      classes.push('theme-transitioning')
    }
    
    return classes
  })
  
  // 錯誤統計
  const errorStats = computed(() => {
    const history = errorHistory.value
    const now = Date.now()
    const oneHourAgo = now - 60 * 60 * 1000
    
    return {
      total: history.length,
      lastHour: history.filter(err => err.timestamp > oneHourAgo).length,
      lastError: history[history.length - 1] || null,
      mostCommonType: getMostCommonErrorType(history)
    }
  })
  
  // ===== 載入狀態管理方法 =====
  
  /**
   * 設置全局載入狀態
   * @param {boolean} loading 載入狀態
   * @param {string} text 載入文字
   */
  const setLoading = (loading, text = loadingText) => {
    isLoading.value = loading
    
    if (useLoadingScreen) {
      if (loading && !loadingInstance.value) {
        loadingInstance.value = ElLoading.service({
          lock: true,
          text,
          background: 'rgba(255, 255, 255, 0.8)'
        })
      } else if (!loading && loadingInstance.value) {
        loadingInstance.value.close()
        loadingInstance.value = null
      }
    }
  }
  
  /**
   * 設置特定區域的載入狀態
   * @param {string} key 載入狀態的鍵值
   * @param {boolean} loading 載入狀態
   */
  const setLoadingState = (key, loading) => {
    loadingStates.value[key] = loading
  }
  
  /**
   * 獲取特定區域的載入狀態
   * @param {string} key 載入狀態的鍵值
   * @returns {boolean} 載入狀態
   */
  const getLoadingState = (key) => {
    return loadingStates.value[key] || false
  }
  
  /**
   * 清除所有載入狀態
   */
  const clearAllLoading = () => {
    isLoading.value = false
    loadingStates.value = {}
    
    if (loadingInstance.value) {
      loadingInstance.value.close()
      loadingInstance.value = null
    }
  }
  
  // ===== 錯誤處理方法 =====
  
  /**
   * 處理錯誤
   * @param {Error|string} err 錯誤對象或錯誤訊息
   * @param {string} context 錯誤上下文
   * @param {Object} options 錯誤處理選項
   */
  const handleError = (err, context = '', options = {}) => {
    const {
      showMessage = showErrorMessage,
      logError = true,
      addToHistory = true
    } = options
    
    const errorInfo = {
      message: typeof err === 'string' ? err : err.message || '未知錯誤',
      context,
      timestamp: Date.now(),
      type: err.name || 'Error',
      stack: err.stack || null
    }
    
    // 設置當前錯誤
    error.value = errorInfo
    lastErrorTime.value = errorInfo.timestamp
    
    // 添加到錯誤歷史
    if (addToHistory) {
      errorHistory.value.push(errorInfo)
      
      // 限制錯誤歷史長度
      if (errorHistory.value.length > 50) {
        errorHistory.value = errorHistory.value.slice(-50)
      }
    }
    
    // 記錄錯誤
    if (logError) {
      console.error(`Dashboard error ${context}:`, err)
    }
    
    // 顯示錯誤訊息
    if (showMessage) {
      ElMessage.error({
        message: errorInfo.message,
        duration: 5000,
        showClose: true
      })
    }
    
    // 特殊錯誤處理
    handleSpecialErrors(err, errorInfo)
  }
  
  /**
   * 處理特殊錯誤類型
   * @param {Error} originalError 原始錯誤
   * @param {Object} errorInfo 錯誤信息
   */
  const handleSpecialErrors = (originalError, errorInfo) => {
    // 401 未授權錯誤
    if (originalError?.response?.status === 401) {
      ElMessage.warning('登入已過期，請重新登入')
      router.push('/login')
      return
    }
    
    // 403 權限不足錯誤
    if (originalError?.response?.status === 403) {
      ElMessage.warning('權限不足，無法執行此操作')
      return
    }
    
    // 網路錯誤
    if (originalError?.code === 'NETWORK_ERROR' || !navigator.onLine) {
      ElMessage.warning('網路連線異常，請檢查網路設定')
      return
    }
    
    // 服務器錯誤
    if (originalError?.response?.status >= 500) {
      ElMessage.error('服務器暫時無法回應，請稍後再試')
      return
    }
  }
  
  /**
   * 重試機制
   * @param {Function} retryFunction 重試函數
   * @param {Object} options 重試選項
   * @returns {Promise} 重試結果
   */
  const retry = async (retryFunction, options = {}) => {
    const {
      maxAttempts = retryAttempts,
      delay = retryDelay,
      exponentialBackoff = true
    } = options
    
    if (retryCount.value >= maxAttempts) {
      const message = `重試次數已達上限 (${maxAttempts})`
      handleError(message, 'retry limit exceeded')
      return { success: false, message }
    }
    
    retryCount.value++
    
    // 計算延遲時間
    const currentDelay = exponentialBackoff 
      ? delay * Math.pow(2, retryCount.value - 1)
      : delay
    
    // 延遲執行
    if (currentDelay > 0) {
      await new Promise(resolve => setTimeout(resolve, currentDelay))
    }
    
    try {
      clearError()
      const result = await retryFunction()
      
      // 重試成功，重置計數器
      if (result?.success !== false) {
        retryCount.value = 0
      }
      
      return result
    } catch (err) {
      handleError(err, 'retry attempt failed')
      return { success: false, message: err.message }
    }
  }
  
  /**
   * 清除錯誤狀態
   */
  const clearError = () => {
    error.value = null
    lastErrorTime.value = null
  }
  
  /**
   * 清除錯誤歷史
   */
  const clearErrorHistory = () => {
    errorHistory.value = []
  }
  
  /**
   * 重置重試計數器
   */
  const resetRetryCount = () => {
    retryCount.value = 0
  }
  
  // ===== 數據格式化方法 =====
  
  /**
   * 格式化數字
   * @param {number} value 數值
   * @param {Object} options 格式化選項
   * @returns {string} 格式化後的字符串
   */
  const formatNumber = (value, options = {}) => {
    const {
      decimals = 0,
      separator = ',',
      prefix = '',
      suffix = ''
    } = options
    
    if (value == null || isNaN(value)) return '0'
    
    const formatted = Number(value).toLocaleString('zh-TW', {
      minimumFractionDigits: decimals,
      maximumFractionDigits: decimals
    })
    
    return `${prefix}${formatted}${suffix}`
  }
  
  /**
   * 格式化百分比
   * @param {number} value 數值 (0-1 或 0-100)
   * @param {Object} options 格式化選項
   * @returns {string} 格式化後的百分比
   */
  const formatPercentage = (value, options = {}) => {
    const {
      decimals = 1,
      isDecimal = false // true: 0-1, false: 0-100
    } = options
    
    if (value == null || isNaN(value)) return '0%'
    
    const percentage = isDecimal ? value * 100 : value
    return `${percentage.toFixed(decimals)}%`
  }
  
  /**
   * 格式化日期
   * @param {Date|string|number} date 日期
   * @param {string} format 格式類型
   * @returns {string} 格式化後的日期
   */
  const formatDate = (date, format = 'datetime') => {
    if (!date) return ''
    
    const dateObj = new Date(date)
    if (isNaN(dateObj.getTime())) return ''
    
    const options = {
      date: { year: 'numeric', month: '2-digit', day: '2-digit' },
      time: { hour: '2-digit', minute: '2-digit' },
      datetime: { 
        year: 'numeric', 
        month: '2-digit', 
        day: '2-digit',
        hour: '2-digit', 
        minute: '2-digit' 
      },
      relative: null // 特殊處理
    }
    
    if (format === 'relative') {
      return formatRelativeTime(dateObj)
    }
    
    return dateObj.toLocaleDateString('zh-TW', options[format] || options.datetime)
  }
  
  /**
   * 格式化相對時間
   * @param {Date} date 日期對象
   * @returns {string} 相對時間字符串
   */
  const formatRelativeTime = (date) => {
    const now = new Date()
    const diff = now - date
    const seconds = Math.floor(diff / 1000)
    const minutes = Math.floor(seconds / 60)
    const hours = Math.floor(minutes / 60)
    const days = Math.floor(hours / 24)
    
    if (seconds < 60) return '剛剛'
    if (minutes < 60) return `${minutes} 分鐘前`
    if (hours < 24) return `${hours} 小時前`
    if (days < 7) return `${days} 天前`
    
    return formatDate(date, 'date')
  }
  
  /**
   * 格式化文件大小
   * @param {number} bytes 字節數
   * @returns {string} 格式化後的文件大小
   */
  const formatFileSize = (bytes) => {
    if (bytes === 0) return '0 B'
    
    const k = 1024
    const sizes = ['B', 'KB', 'MB', 'GB', 'TB']
    const i = Math.floor(Math.log(bytes) / Math.log(k))
    
    return `${parseFloat((bytes / Math.pow(k, i)).toFixed(2))} ${sizes[i]}`
  }
  
  // ===== 響應式螢幕檢測方法 =====
  
  /**
   * 更新螢幕尺寸
   */
  const updateScreenSize = () => {
    screenWidth.value = window.innerWidth
    screenHeight.value = window.innerHeight
  }
  
  /**
   * 檢查是否符合指定斷點
   * @param {string} breakpoint 斷點名稱
   * @param {string} direction 方向 ('up' | 'down' | 'only')
   * @returns {boolean} 是否符合條件
   */
  const matchBreakpoint = (breakpoint, direction = 'up') => {
    const width = screenWidth.value
    const value = breakpoints[breakpoint]
    
    if (value === undefined) return false
    
    switch (direction) {
      case 'up':
        return width >= value
      case 'down':
        return width < value
      case 'only':
        const nextBreakpoint = getNextBreakpoint(breakpoint)
        return width >= value && (nextBreakpoint ? width < breakpoints[nextBreakpoint] : true)
      default:
        return false
    }
  }
  
  /**
   * 獲取下一個斷點
   * @param {string} current 當前斷點
   * @returns {string|null} 下一個斷點名稱
   */
  const getNextBreakpoint = (current) => {
    const keys = Object.keys(breakpoints)
    const currentIndex = keys.indexOf(current)
    return currentIndex >= 0 && currentIndex < keys.length - 1 ? keys[currentIndex + 1] : null
  }
  
  // ===== 主題管理方法 =====
  
  /**
   * 設置主題
   * @param {string} theme 主題名稱 ('member' | 'admin')
   * @param {Object} options 設置選項
   */
  const setTheme = async (theme, options = {}) => {
    const {
      animate = enableThemeTransition,
      updateHistory = true,
      updateCSSVariables = true
    } = options
    
    if (!['member', 'admin'].includes(theme)) {
      console.warn(`Invalid theme: ${theme}. Using default theme: member`)
      theme = 'member'
    }
    
    if (theme === currentTheme.value) return
    
    // 開始主題切換動畫
    if (animate) {
      isThemeTransitioning.value = true
    }
    
    // 更新主題
    const previousTheme = currentTheme.value
    currentTheme.value = theme
    
    // 更新主題歷史
    if (updateHistory) {
      themeHistory.value.push(theme)
      
      // 限制歷史長度
      if (themeHistory.value.length > 10) {
        themeHistory.value = themeHistory.value.slice(-10)
      }
    }
    
    // 更新 CSS 自定義屬性
    if (updateCSSVariables) {
      updateThemeCSSVariables(theme)
    }
    
    // 等待動畫完成
    if (animate) {
      await new Promise(resolve => setTimeout(resolve, 300))
      isThemeTransitioning.value = false
    }
    
    // 觸發主題變更事件
    console.log(`Theme changed from ${previousTheme} to ${theme}`)
  }
  
  /**
   * 切換主題
   */
  const toggleTheme = async () => {
    const newTheme = currentTheme.value === 'member' ? 'admin' : 'member'
    await setTheme(newTheme)
  }
  
  /**
   * 重置為預設主題
   */
  const resetTheme = async () => {
    await setTheme(defaultTheme)
  }
  
  /**
   * 更新 CSS 自定義屬性
   * @param {string} theme 主題名稱
   */
  const updateThemeCSSVariables = (theme) => {
    const config = themeConfig.value
    const root = document.documentElement
    
    if (!root) return
    
    try {
      root.style.setProperty('--dashboard-theme-primary', config.primary)
      root.style.setProperty('--dashboard-theme-secondary', config.secondary)
      root.style.setProperty('--dashboard-theme-accent', config.accent)
      root.style.setProperty('--dashboard-theme-light', config.light)
      root.style.setProperty('--dashboard-theme-gradient', config.gradient)
    } catch (error) {
      console.warn('Failed to update CSS variables:', error)
    }
  }
  
  /**
   * 獲取主題顏色
   * @param {string} colorType 顏色類型 ('primary' | 'secondary' | 'accent' | 'light')
   * @returns {string} 顏色值
   */
  const getThemeColor = (colorType = 'primary') => {
    return themeConfig.value[colorType] || themeConfig.value.primary
  }
  
  /**
   * 檢查主題是否可用
   * @param {string} theme 主題名稱
   * @returns {boolean} 是否可用
   */
  const isThemeAvailable = (theme) => {
    return ['member', 'admin'].includes(theme)
  }
  
  /**
   * 獲取所有可用主題
   * @returns {Array} 主題列表
   */
  const getAvailableThemes = () => {
    return [
      {
        name: 'member',
        displayName: '會員主題',
        description: '適用於會員用戶的清新藍色主題',
        primary: '#409eff'
      },
      {
        name: 'admin',
        displayName: '管理員主題',
        description: '適用於管理員的專業深色主題',
        primary: '#2c3e50'
      }
    ]
  }
  
  // ===== 工具方法 =====
  
  /**
   * 獲取最常見的錯誤類型
   * @param {Array} history 錯誤歷史
   * @returns {string|null} 最常見的錯誤類型
   */
  const getMostCommonErrorType = (history) => {
    if (history.length === 0) return null
    
    const typeCount = history.reduce((acc, err) => {
      acc[err.type] = (acc[err.type] || 0) + 1
      return acc
    }, {})
    
    return Object.keys(typeCount).reduce((a, b) => 
      typeCount[a] > typeCount[b] ? a : b
    )
  }
  
  /**
   * 防抖函數
   * @param {Function} func 要防抖的函數
   * @param {number} delay 延遲時間
   * @returns {Function} 防抖後的函數
   */
  const debounce = (func, delay) => {
    let timeoutId
    return (...args) => {
      clearTimeout(timeoutId)
      timeoutId = setTimeout(() => func.apply(null, args), delay)
    }
  }
  
  /**
   * 節流函數
   * @param {Function} func 要節流的函數
   * @param {number} delay 延遲時間
   * @returns {Function} 節流後的函數
   */
  const throttle = (func, delay) => {
    let lastCall = 0
    return (...args) => {
      const now = Date.now()
      if (now - lastCall >= delay) {
        lastCall = now
        return func.apply(null, args)
      }
    }
  }
  
  // ===== 事件監聽器 =====
  
  // 螢幕尺寸變化監聽器
  const debouncedUpdateScreenSize = debounce(updateScreenSize, 150)
  
  // ===== 生命週期 =====
  
  onUnmounted(() => {
    // 清理事件監聽器
    if (autoDetectScreen) {
      window.removeEventListener('resize', debouncedUpdateScreenSize)
    }
    
    // 清理載入實例
    clearAllLoading()
  })
  
  // ===== 生命週期初始化 =====
  
  onMounted(() => {
    if (autoDetectScreen) {
      // 初始化螢幕尺寸
      updateScreenSize()
      
      // 監聽螢幕尺寸變化
      window.addEventListener('resize', debouncedUpdateScreenSize)
    }
    
    // 初始化主題 CSS 變數
    updateThemeCSSVariables(currentTheme.value)
  })
  
  // ===== 返回的 API =====
  
  return {
    // 載入狀態
    isLoading: readonly(isLoading),
    loadingStates: readonly(loadingStates),
    hasAnyLoading,
    setLoading,
    setLoadingState,
    getLoadingState,
    clearAllLoading,
    
    // 錯誤處理
    error: readonly(error),
    errorHistory: readonly(errorHistory),
    hasError,
    canRetry,
    errorStats,
    handleError,
    retry,
    clearError,
    clearErrorHistory,
    resetRetryCount,
    
    // 響應式螢幕檢測
    screenWidth: readonly(screenWidth),
    screenHeight: readonly(screenHeight),
    screenSize,
    deviceType,
    isMobile,
    isTablet,
    isDesktop,
    layoutConfig,
    matchBreakpoint,
    updateScreenSize,
    
    // 主題系統
    currentTheme: readonly(currentTheme),
    themeConfig,
    themeClass,
    dashboardClasses,
    isMemberTheme,
    isAdminTheme,
    isThemeTransitioning: readonly(isThemeTransitioning),
    setTheme,
    toggleTheme,
    resetTheme,
    getThemeColor,
    isThemeAvailable,
    getAvailableThemes,
    
    // 數據格式化
    formatNumber,
    formatPercentage,
    formatDate,
    formatRelativeTime,
    formatFileSize,
    
    // 工具方法
    debounce,
    throttle
  }
}

// 只讀響應式引用的輔助函數
function readonly(ref) {
  return computed(() => ref.value)
}