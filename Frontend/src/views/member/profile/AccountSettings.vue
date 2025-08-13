<template>
  <div class="account-settings">
    <div class="page-header">
      <h2>帳號設定</h2>
      <p class="text-muted">管理您的帳號安全設定</p>
    </div>

    <div class="settings-sections">
      <!-- 密碼設定 -->
      <div class="settings-card">
        <div class="card">
          <div class="card-header">
            <h4>密碼設定</h4>
          </div>
          <div class="card-body">
            <form @submit.prevent="changePassword">
              <div class="form-group mb-3">
                <label for="currentPassword" class="form-label">目前密碼</label>
                <input
                  type="password"
                  id="currentPassword"
                  v-model="passwordForm.currentPassword"
                  class="form-control"
                  required
                />
              </div>
              <div class="form-group mb-3">
                <label for="newPassword" class="form-label">新密碼</label>
                <input
                  type="password"
                  id="newPassword"
                  v-model="passwordForm.newPassword"
                  class="form-control"
                  required
                />
                <small class="form-text text-muted">密碼至少需要8個字元</small>
              </div>
              <div class="form-group mb-3">
                <label for="confirmPassword" class="form-label">確認新密碼</label>
                <input
                  type="password"
                  id="confirmPassword"
                  v-model="passwordForm.confirmPassword"
                  class="form-control"
                  required
                />
              </div>
              <button type="submit" class="btn btn-primary">更新密碼</button>
            </form>
          </div>
        </div>
      </div>

      <!-- 兩步驟驗證 -->
      <div class="settings-card">
        <div class="card">
          <div class="card-header">
            <h4>兩步驟驗證</h4>
          </div>
          <div class="card-body">
            <div class="d-flex justify-content-between align-items-center">
              <div>
                <p class="mb-1">增強帳號安全性</p>
                <small class="text-muted">使用手機簡訊或驗證應用程式進行二次驗證</small>
              </div>
              <div class="form-check form-switch">
                <input
                  class="form-check-input"
                  type="checkbox"
                  id="twoFactorAuth"
                  v-model="settings.twoFactorEnabled"
                  @change="toggleTwoFactor"
                />
                <label class="form-check-label" for="twoFactorAuth">
                  {{ settings.twoFactorEnabled ? '已啟用' : '已停用' }}
                </label>
              </div>
            </div>
          </div>
        </div>
      </div>

      <!-- 登入記錄 -->
      <div class="settings-card">
        <div class="card">
          <div class="card-header">
            <h4>登入記錄</h4>
          </div>
          <div class="card-body">
            <div class="login-history">
              <div v-for="login in loginHistory" :key="login.id" class="login-record">
                <div class="d-flex justify-content-between">
                  <div>
                    <strong>{{ login.device }}</strong>
                    <br>
                    <small class="text-muted">{{ login.location }}</small>
                  </div>
                  <div class="text-end">
                    <div>{{ formatDate(login.timestamp) }}</div>
                    <small :class="login.current ? 'text-success' : 'text-muted'">
                      {{ login.current ? '目前裝置' : '歷史記錄' }}
                    </small>
                  </div>
                </div>
              </div>
            </div>
            <button class="btn btn-outline-danger mt-3" @click="logoutAllDevices">
              登出所有裝置
            </button>
          </div>
        </div>
      </div>

      <!-- 帳號刪除 -->
      <div class="settings-card">
        <div class="card border-danger">
          <div class="card-header bg-danger text-white">
            <h4>危險區域</h4>
          </div>
          <div class="card-body">
            <h5>刪除帳號</h5>
            <p class="text-muted">
              刪除帳號後將無法復原，所有資料將永久遺失。
            </p>
            <button class="btn btn-danger" @click="showDeleteConfirm = true">
              刪除我的帳號
            </button>
          </div>
        </div>
      </div>
    </div>

    <!-- 刪除確認對話框 -->
    <div v-if="showDeleteConfirm" class="modal d-block" tabindex="-1">
      <div class="modal-dialog">
        <div class="modal-content">
          <div class="modal-header">
            <h5 class="modal-title">確認刪除帳號</h5>
            <button type="button" class="btn-close" @click="showDeleteConfirm = false"></button>
          </div>
          <div class="modal-body">
            <p>您確定要刪除帳號嗎？此操作無法復原。</p>
            <div class="form-group">
              <label for="deleteConfirm" class="form-label">請輸入 "DELETE" 確認：</label>
              <input
                type="text"
                id="deleteConfirm"
                v-model="deleteConfirmText"
                class="form-control"
              />
            </div>
          </div>
          <div class="modal-footer">
            <button type="button" class="btn btn-secondary" @click="showDeleteConfirm = false">
              取消
            </button>
            <button
              type="button"
              class="btn btn-danger"
              :disabled="deleteConfirmText !== 'DELETE'"
              @click="deleteAccount"
            >
              確認刪除
            </button>
          </div>
        </div>
      </div>
    </div>
  </div>
</template>

<script setup>
import { ref, onMounted } from 'vue'

const passwordForm = ref({
  currentPassword: '',
  newPassword: '',
  confirmPassword: ''
})

const settings = ref({
  twoFactorEnabled: false
})

const loginHistory = ref([
  {
    id: 1,
    device: 'Chrome on Windows',
    location: '台北市, 台灣',
    timestamp: new Date(),
    current: true
  }
])

const showDeleteConfirm = ref(false)
const deleteConfirmText = ref('')

onMounted(() => {
  loadAccountSettings()
})

const loadAccountSettings = async () => {
  try {
    // TODO: 從 API 載入帳號設定
    console.log('載入帳號設定')
  } catch (error) {
    console.error('載入帳號設定失敗:', error)
  }
}

const changePassword = async () => {
  if (passwordForm.value.newPassword !== passwordForm.value.confirmPassword) {
    alert('新密碼與確認密碼不符')
    return
  }

  try {
    // TODO: 實作密碼更新 API
    console.log('更新密碼')
    alert('密碼更新成功')
    
    // 清空表單
    passwordForm.value = {
      currentPassword: '',
      newPassword: '',
      confirmPassword: ''
    }
  } catch (error) {
    console.error('更新密碼失敗:', error)
    alert('更新密碼失敗')
  }
}

const toggleTwoFactor = async () => {
  try {
    // TODO: 實作兩步驟驗證切換 API
    console.log('切換兩步驟驗證:', settings.value.twoFactorEnabled)
  } catch (error) {
    console.error('切換兩步驟驗證失敗:', error)
    // 回復狀態
    settings.value.twoFactorEnabled = !settings.value.twoFactorEnabled
  }
}

const logoutAllDevices = async () => {
  if (confirm('確定要登出所有裝置嗎？')) {
    try {
      const { logoutAll } = await import('@/api/member');
      await logoutAll();
      console.log('登出所有裝置成功')
      alert('已登出所有裝置，請重新登入')
      // 清除本地狀態並導向登入頁面
      await authStore.logout();
      router.push('/login');
    } catch (error) {
      console.error('登出所有裝置失敗:', error)
      alert('登出所有裝置失敗，請稍後再試')
    }
  }
}

const deleteAccount = async () => {
  try {
    // TODO: 實作刪除帳號 API
    console.log('刪除帳號')
    alert('帳號已刪除')
    showDeleteConfirm.value = false
  } catch (error) {
    console.error('刪除帳號失敗:', error)
  }
}

const formatDate = (date) => {
  return new Date(date).toLocaleString('zh-TW')
}
</script>

<style scoped>
.account-settings {
  padding: 20px;
}

.page-header {
  margin-bottom: 30px;
}

.settings-sections {
  display: flex;
  flex-direction: column;
  gap: 20px;
}

.settings-card .card {
  border-radius: 8px;
  box-shadow: 0 2px 4px rgba(0,0,0,0.1);
}

.login-history {
  max-height: 300px;
  overflow-y: auto;
}

.login-record {
  padding: 15px;
  border-bottom: 1px solid #eee;
}

.login-record:last-child {
  border-bottom: none;
}

.modal {
  background-color: rgba(0,0,0,0.5);
}
</style>