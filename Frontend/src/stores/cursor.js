import { defineStore } from 'pinia'
import { ref, watch } from 'vue'

export const useCursorStore = defineStore('cursor', () => {
  // 筷子游標是否啟用
  const isChopsticksEnabled = ref(true)
  
  // 從 localStorage 讀取設置
  const loadSettings = () => {
    try {
      const saved = localStorage.getItem('chopsticks-cursor-enabled')
      if (saved !== null) {
        isChopsticksEnabled.value = JSON.parse(saved)
      }
    } catch (error) {
      console.warn('Failed to load cursor settings:', error)
      isChopsticksEnabled.value = true
    }
  }
  
  // 保存設置到 localStorage
  const saveSettings = () => {
    try {
      localStorage.setItem('chopsticks-cursor-enabled', JSON.stringify(isChopsticksEnabled.value))
    } catch (error) {
      console.warn('Failed to save cursor settings:', error)
    }
  }
  
  // 應用游標設置到 DOM
  const applyCursorSettings = () => {
    const body = document.body
    const html = document.documentElement
    
    if (isChopsticksEnabled.value) {
      body.classList.add('chopsticks-cursor-active')
      html.classList.add('chopsticks-cursor-active')
    } else {
      body.classList.remove('chopsticks-cursor-active')
      html.classList.remove('chopsticks-cursor-active')
    }
  }
  
  // 切換筷子游標
  const toggleChopsticks = () => {
    isChopsticksEnabled.value = !isChopsticksEnabled.value
    saveSettings()
    applyCursorSettings()
  }
  
  // 啟用筷子游標
  const enableChopsticks = () => {
    isChopsticksEnabled.value = true
    saveSettings()
    applyCursorSettings()
  }
  
  // 禁用筷子游標
  const disableChopsticks = () => {
    isChopsticksEnabled.value = false
    saveSettings()
    applyCursorSettings()
  }
  
  // 監聽設置變化
  watch(isChopsticksEnabled, () => {
    applyCursorSettings()
  }, { immediate: false })
  
  // 初始化時載入設置
  loadSettings()
  
  // 在 DOM 準備好後應用設置
  if (typeof document !== 'undefined') {
    if (document.readyState === 'loading') {
      document.addEventListener('DOMContentLoaded', applyCursorSettings)
    } else {
      applyCursorSettings()
    }
  }
  
  return {
    isChopsticksEnabled,
    toggleChopsticks,
    enableChopsticks,
    disableChopsticks,
    loadSettings,
    saveSettings,
    applyCursorSettings
  }
})