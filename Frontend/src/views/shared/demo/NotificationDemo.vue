<template>
  <div class="notification-demo-container">
    <!-- 頂部橫幅 -->
    <div class="hero-section">
      <div class="container">
        <div class="hero-content">
          <h1 class="hero-title">🔔 通知系統演示</h1>
          <p class="hero-subtitle">查看導航欄右側的通知按鈕，體驗完整的通知功能</p>
          <div class="hero-badges">
            <span class="badge badge-success">✅ 已整合到Navbar</span>
            <span class="badge badge-info">🚀 實時更新</span>
            <span class="badge badge-warning">📱 響應式設計</span>
          </div>
        </div>
      </div>
    </div>

    <!-- 主要內容 -->
    <div class="main-content">
      <div class="container">
        <!-- 快速測試區 -->
        <div class="test-section">
          <h2>🧪 快速測試</h2>
          <div class="test-buttons">
            <button class="btn btn-primary" @click="testCreateNotification">
              <i class="fas fa-plus"></i>
              創建測試通知
            </button>
            <button class="btn btn-success" @click="goToNotificationCenter">
              <i class="fas fa-bell"></i>
              前往通知中心
            </button>
            <button class="btn btn-info" @click="checkUnreadCount">
              <i class="fas fa-hashtag"></i>
              檢查未讀數量
            </button>
            <button class="btn btn-warning" @click="simulateLogin">
              <i class="fas fa-user"></i>
              {{ isAuthenticated ? '已登入' : '模擬登入' }}
            </button>
          </div>
        </div>

        <!-- 功能展示區 -->
        <div class="features-section">
          <h2>✨ 功能特色</h2>
          <div class="features-grid">
            <div class="feature-card">
              <div class="feature-icon">🔔</div>
              <h3>實時通知</h3>
              <p>每30秒自動檢查未讀通知數量，確保信息及時更新</p>
            </div>
            <div class="feature-card">
              <div class="feature-icon">📱</div>
              <h3>響應式設計</h3>
              <p>桌面版顯示完整按鈕，手機版自動調整為圓形圖標</p>
            </div>
            <div class="feature-card">
              <div class="feature-icon">🎨</div>
              <h3>視覺效果</h3>
              <p>未讀通知時按鈕會發光，徽章顯示數量，動畫效果豐富</p>
            </div>
            <div class="feature-card">
              <div class="feature-icon">⚡</div>
              <h3>快速跳轉</h3>
              <p>點擊按鈕直接跳轉到通知中心，操作簡單直觀</p>
            </div>
          </div>
        </div>

        <!-- 狀態顯示區 -->
        <div class="status-section">
          <h2>📊 當前狀態</h2>
          <div class="status-grid">
            <div class="status-card">
              <div class="status-label">登入狀態</div>
              <div class="status-value"
                :class="{ 'status-success': isAuthenticated, 'status-danger': !isAuthenticated }">
                {{ isAuthenticated ? '✅ 已登入' : '❌ 未登入' }}
              </div>
            </div>
            <div class="status-card">
              <div class="status-label">未讀通知</div>
              <div class="status-value status-info">
                🔢 {{ unreadCount }} 則
              </div>
            </div>
            <div class="status-card">
              <div class="status-label">API狀態</div>
              <div class="status-value"
                :class="{ 'status-success': apiStatus === 'success', 'status-warning': apiStatus !== 'success' }">
                {{ apiStatus === 'success' ? '✅ 正常' : '⏳ 待測試' }}
              </div>
            </div>
            <div class="status-card">
              <div class="status-label">用戶角色</div>
              <div class="status-value status-info">
                👤 {{ userRoles.join(', ') || '訪客' }}
              </div>
            </div>
          </div>
        </div>

        <!-- 使用說明區 -->
        <div class="instructions-section">
          <h2>📖 使用說明</h2>
          <div class="instructions-list">
            <div class="instruction-item">
              <div class="instruction-number">1</div>
              <div class="instruction-content">
                <h4>查看導航欄</h4>
                <p>請查看頁面頂部導航欄右側，如果您已登入，應該可以看到通知按鈕</p>
              </div>
            </div>
            <div class="instruction-item">
              <div class="instruction-number">2</div>
              <div class="instruction-content">
                <h4>測試通知功能</h4>
                <p>點擊上方的"創建測試通知"按鈕，然後觀察導航欄通知按鈕的變化</p>
              </div>
            </div>
            <div class="instruction-item">
              <div class="instruction-number">3</div>
              <div class="instruction-content">
                <h4>點擊通知按鈕</h4>
                <p>點擊導航欄的通知按鈕，會直接跳轉到通知中心頁面</p>
              </div>
            </div>
            <div class="instruction-item">
              <div class="instruction-number">4</div>
              <div class="instruction-content">
                <h4>管理通知</h4>
                <p>在通知中心可以查看所有通知、標記為已讀、刪除通知等操作</p>
              </div>
            </div>
          </div>
        </div>
      </div>
    </div>
  </div>
</template>

<script setup>
import { ref, computed, onMounted } from 'vue'
import { useRouter } from 'vue-router'
import { useAuthStore } from '@/stores/auth'
import notificationApi from '@/api/notification'
import api from '@/api/api'

const router = useRouter()
const authStore = useAuthStore()

const unreadCount = ref(0)
const apiStatus = ref('pending')

const isAuthenticated = computed(() => authStore.isAuthenticated)
const userRoles = computed(() => authStore.user?.roles || [])

const testCreateNotification = async () => {
  try {
    const testData = {
      memberId: authStore.user?.id || 1,
      title: '🎉 測試通知',
      body: '這是一個測試通知，用於演示通知系統功能。請查看導航欄右側的通知按鈕！',
      type: 'System',
      targetId: null
    }

    const response = await api.post('/admin/notifications/send-push', testData)
    if (response.data.success) {
      showMessage('success', '✅ 測試通知創建成功！請查看導航欄的通知按鈕')
      // 延遲1秒後更新未讀數量
      setTimeout(() => {
        checkUnreadCount()
      }, 1000)
    }
  } catch (error) {
    console.error('創建測試通知失敗:', error)
    showMessage('error', '❌ 創建測試通知失敗，請確保您有管理員權限或已登入')
  }
}

const goToNotificationCenter = () => {
  if (isAuthenticated.value) {
    router.push('/member/notifications')
  } else {
    showMessage('warning', '⚠️ 請先登入才能查看通知中心')
    router.push('/login')
  }
}

const checkUnreadCount = async () => {
  try {
    const response = await notificationApi.getUnreadCount()
    if (response.data.success) {
      unreadCount.value = response.data.data.unreadCount
      apiStatus.value = 'success'
      showMessage('info', `📊 目前有 ${unreadCount.value} 則未讀通知`)
    }
  } catch (error) {
    console.error('檢查未讀數量失敗:', error)
    apiStatus.value = 'error'
    showMessage('error', '❌ 檢查未讀數量失敗，請確保已登入')
  }
}

const simulateLogin = () => {
  if (!isAuthenticated.value) {
    router.push('/login')
    showMessage('info', '🔐 請登入以體驗完整的通知功能')
  } else {
    showMessage('success', '✅ 您已經登入了！')
  }
}

// 簡單的消息提示函數
const showMessage = (type, message) => {
  // 創建一個簡單的提示元素
  const toast = document.createElement('div')
  toast.className = `toast toast-${type}`
  toast.textContent = message
  toast.style.cssText = `
    position: fixed;
    top: 100px;
    right: 20px;
    background: ${type === 'success' ? '#67c23a' : type === 'error' ? '#f56c6c' : type === 'warning' ? '#e6a23c' : '#409eff'};
    color: white;
    padding: 12px 20px;
    border-radius: 8px;
    box-shadow: 0 4px 12px rgba(0,0,0,0.15);
    z-index: 9999;
    animation: slideIn 0.3s ease;
    max-width: 300px;
    word-wrap: break-word;
  `

  document.body.appendChild(toast)

  setTimeout(() => {
    toast.style.animation = 'slideOut 0.3s ease'
    setTimeout(() => {
      document.body.removeChild(toast)
    }, 300)
  }, 3000)
}

onMounted(() => {
  if (isAuthenticated.value) {
    checkUnreadCount()
  }
})
</script>

<style scoped>
.notification-demo-container {
  padding: 20px;
  max-width: 1200px;
  margin: 0 auto;
}

.demo-card {
  box-shadow: 0 4px 12px rgba(0, 0, 0, 0.1);
}

.card-header {
  display: flex;
  justify-content: space-between;
  align-items: center;
}

.card-header h2 {
  margin: 0;
  color: #409eff;
}

.demo-content {
  padding: 20px 0;
}

.demo-section {
  margin-bottom: 30px;
  padding: 20px;
  border: 1px solid #ebeef5;
  border-radius: 8px;
  background-color: #fafafa;
}

.demo-section h3 {
  margin-top: 0;
  color: #303133;
  border-bottom: 2px solid #409eff;
  padding-bottom: 10px;
}

.button-preview {
  display: flex;
  gap: 30px;
  justify-content: center;
  margin-top: 20px;
}

.preview-item {
  text-align: center;
}

.preview-item h4 {
  margin-bottom: 15px;
  color: #606266;
}

.desktop-preview {
  padding: 20px;
  background: linear-gradient(135deg, rgba(12, 46, 100, 0.6), rgba(12, 46, 100, 0.8));
  border-radius: 10px;
  display: flex;
  justify-content: center;
  align-items: center;
  min-height: 60px;
}

.mobile-preview {
  padding: 15px;
  background: linear-gradient(135deg, rgba(12, 46, 100, 0.6), rgba(12, 46, 100, 0.8));
  border-radius: 10px;
  display: flex;
  justify-content: center;
  align-items: center;
  min-height: 60px;
  width: 200px;
}

/* 模擬手機版樣式 */
.mobile-preview :deep(.notification-btn) {
  display: none !important;
}

.mobile-preview :deep(.notification-btn-mobile) {
  display: flex !important;
}

.el-alert ul {
  margin: 10px 0;
  padding-left: 20px;
}

.el-alert li {
  margin: 5px 0;
}

.el-card {
  height: 100%;
}

.el-card .fas {
  margin-right: 8px;
  color: #409eff;
}

/* 響應式設計 */
@media (max-width: 768px) {
  .button-preview {
    flex-direction: column;
    align-items: center;
  }

  .el-row {
    flex-direction: column;
  }

  .el-col {
    margin-bottom: 15px;
  }
}
</style>