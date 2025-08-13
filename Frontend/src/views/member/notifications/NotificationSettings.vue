<template>
  <div class="notification-settings">
    <div class="page-header">
      <h2>通知設定</h2>
      <p class="text-muted">管理您的通知偏好和接收方式</p>
    </div>

    <div class="settings-sections">
      <!-- 通知方式設定 -->
      <div class="settings-section">
        <div class="card">
          <div class="card-header">
            <h4>通知方式</h4>
            <p class="text-muted mb-0">選擇您希望接收通知的方式</p>
          </div>
          <div class="card-body">
            <div class="notification-methods">
              <div class="method-item">
                <div class="d-flex justify-content-between align-items-center">
                  <div class="method-info">
                    <div class="method-icon">
                      <i class="fas fa-envelope text-primary"></i>
                    </div>
                    <div class="method-details">
                      <strong>電子郵件通知</strong>
                      <br>
                      <small class="text-muted">{{ userEmail }}</small>
                    </div>
                  </div>
                  <div class="form-check form-switch">
                    <input
                      class="form-check-input"
                      type="checkbox"
                      id="emailNotifications"
                      v-model="settings.emailEnabled"
                      @change="updateSetting('emailEnabled')"
                    />
                  </div>
                </div>
              </div>

              <div class="method-item">
                <div class="d-flex justify-content-between align-items-center">
                  <div class="method-info">
                    <div class="method-icon">
                      <i class="fas fa-mobile-alt text-success"></i>
                    </div>
                    <div class="method-details">
                      <strong>簡訊通知</strong>
                      <br>
                      <small class="text-muted">{{ userPhone || '未設定手機號碼' }}</small>
                    </div>
                  </div>
                  <div class="form-check form-switch">
                    <input
                      class="form-check-input"
                      type="checkbox"
                      id="smsNotifications"
                      v-model="settings.smsEnabled"
                      :disabled="!userPhone"
                      @change="updateSetting('smsEnabled')"
                    />
                  </div>
                </div>
                <div v-if="!userPhone" class="mt-2">
                  <router-link to="/member/profile/personal" class="btn btn-sm btn-outline-primary">
                    設定手機號碼
                  </router-link>
                </div>
              </div>

              <div class="method-item">
                <div class="d-flex justify-content-between align-items-center">
                  <div class="method-info">
                    <div class="method-icon">
                      <i class="fas fa-bell text-warning"></i>
                    </div>
                    <div class="method-details">
                      <strong>網站推播通知</strong>
                      <br>
                      <small class="text-muted">在瀏覽器中顯示通知</small>
                    </div>
                  </div>
                  <div class="form-check form-switch">
                    <input
                      class="form-check-input"
                      type="checkbox"
                      id="pushNotifications"
                      v-model="settings.pushEnabled"
                      @change="updatePushNotifications"
                    />
                  </div>
                </div>
              </div>
            </div>
          </div>
        </div>
      </div>

      <!-- 通知類型設定 -->
      <div class="settings-section">
        <div class="card">
          <div class="card-header">
            <h4>通知類型</h4>
            <p class="text-muted mb-0">選擇您想要接收的通知類型</p>
          </div>
          <div class="card-body">
            <div class="notification-types">
              <div v-for="type in notificationTypes" :key="type.key" class="type-item">
                <div class="type-header">
                  <div class="d-flex justify-content-between align-items-center">
                    <div class="type-info">
                      <i :class="type.icon" :style="{ color: type.color }"></i>
                      <strong class="ms-2">{{ type.name }}</strong>
                    </div>
                    <div class="form-check form-switch">
                      <input
                        class="form-check-input"
                        type="checkbox"
                        :id="`type-${type.key}`"
                        v-model="settings.types[type.key].enabled"
                        @change="updateSetting('types')"
                      />
                    </div>
                  </div>
                  <p class="type-description">{{ type.description }}</p>
                </div>

                <div v-if="settings.types[type.key].enabled" class="type-options">
                  <div class="row">
                    <div class="col-md-4" v-if="settings.emailEnabled">
                      <div class="form-check">
                        <input
                          class="form-check-input"
                          type="checkbox"
                          :id="`${type.key}-email`"
                          v-model="settings.types[type.key].email"
                          @change="updateSetting('types')"
                        />
                        <label class="form-check-label" :for="`${type.key}-email`">
                          電子郵件
                        </label>
                      </div>
                    </div>
                    <div class="col-md-4" v-if="settings.smsEnabled && userPhone">
                      <div class="form-check">
                        <input
                          class="form-check-input"
                          type="checkbox"
                          :id="`${type.key}-sms`"
                          v-model="settings.types[type.key].sms"
                          @change="updateSetting('types')"
                        />
                        <label class="form-check-label" :for="`${type.key}-sms`">
                          簡訊
                        </label>
                      </div>
                    </div>
                    <div class="col-md-4" v-if="settings.pushEnabled">
                      <div class="form-check">
                        <input
                          class="form-check-input"
                          type="checkbox"
                          :id="`${type.key}-push`"
                          v-model="settings.types[type.key].push"
                          @change="updateSetting('types')"
                        />
                        <label class="form-check-label" :for="`${type.key}-push`">
                          推播
                        </label>
                      </div>
                    </div>
                  </div>
                </div>
              </div>
            </div>
          </div>
        </div>
      </div>

      <!-- 通知時間設定 -->
      <div class="settings-section">
        <div class="card">
          <div class="card-header">
            <h4>通知時間</h4>
            <p class="text-muted mb-0">設定接收通知的時間範圍</p>
          </div>
          <div class="card-body">
            <div class="time-settings">
              <div class="form-check mb-3">
                <input
                  class="form-check-input"
                  type="checkbox"
                  id="quietHours"
                  v-model="settings.quietHoursEnabled"
                  @change="updateSetting('quietHoursEnabled')"
                />
                <label class="form-check-label" for="quietHours">
                  <strong>啟用勿擾時間</strong>
                  <br>
                  <small class="text-muted">在指定時間內不接收非緊急通知</small>
                </label>
              </div>

              <div v-if="settings.quietHoursEnabled" class="quiet-hours-config">
                <div class="row">
                  <div class="col-md-6">
                    <label for="quietStart" class="form-label">開始時間</label>
                    <input
                      type="time"
                      id="quietStart"
                      v-model="settings.quietHours.start"
                      class="form-control"
                      @change="updateSetting('quietHours')"
                    />
                  </div>
                  <div class="col-md-6">
                    <label for="quietEnd" class="form-label">結束時間</label>
                    <input
                      type="time"
                      id="quietEnd"
                      v-model="settings.quietHours.end"
                      class="form-control"
                      @change="updateSetting('quietHours')"
                    />
                  </div>
                </div>
              </div>
            </div>
          </div>
        </div>
      </div>

      <!-- 頻率設定 -->
      <div class="settings-section">
        <div class="card">
          <div class="card-header">
            <h4>通知頻率</h4>
            <p class="text-muted mb-0">控制通知的發送頻率</p>
          </div>
          <div class="card-body">
            <div class="frequency-settings">
              <div class="form-group mb-3">
                <label for="digestFrequency" class="form-label">摘要通知頻率</label>
                <select
                  id="digestFrequency"
                  v-model="settings.digestFrequency"
                  class="form-select"
                  @change="updateSetting('digestFrequency')"
                >
                  <option value="immediate">立即發送</option>
                  <option value="hourly">每小時</option>
                  <option value="daily">每日</option>
                  <option value="weekly">每週</option>
                  <option value="never">從不</option>
                </select>
                <small class="form-text text-muted">
                  選擇非緊急通知的發送頻率
                </small>
              </div>

              <div class="form-check">
                <input
                  class="form-check-input"
                  type="checkbox"
                  id="marketingEmails"
                  v-model="settings.marketingEnabled"
                  @change="updateSetting('marketingEnabled')"
                />
                <label class="form-check-label" for="marketingEmails">
                  <strong>接收行銷訊息</strong>
                  <br>
                  <small class="text-muted">包含優惠活動、新功能介紹等</small>
                </label>
              </div>
            </div>
          </div>
        </div>
      </div>

      <!-- 測試通知 -->
      <div class="settings-section">
        <div class="card">
          <div class="card-header">
            <h4>測試通知</h4>
            <p class="text-muted mb-0">測試您的通知設定是否正常運作</p>
          </div>
          <div class="card-body">
            <div class="test-notifications">
              <p>發送測試通知以確認設定正確：</p>
              <div class="test-buttons">
                <button
                  class="btn btn-outline-primary me-2"
                  :disabled="!settings.emailEnabled || testLoading.email"
                  @click="sendTestNotification('email')"
                >
                  <span v-if="testLoading.email">
                    <span class="spinner-border spinner-border-sm me-2"></span>
                    發送中...
                  </span>
                  <span v-else>
                    <i class="fas fa-envelope me-2"></i>
                    測試郵件
                  </span>
                </button>
                <button
                  class="btn btn-outline-success me-2"
                  :disabled="!settings.smsEnabled || !userPhone || testLoading.sms"
                  @click="sendTestNotification('sms')"
                >
                  <span v-if="testLoading.sms">
                    <span class="spinner-border spinner-border-sm me-2"></span>
                    發送中...
                  </span>
                  <span v-else>
                    <i class="fas fa-mobile-alt me-2"></i>
                    測試簡訊
                  </span>
                </button>
                <button
                  class="btn btn-outline-warning"
                  :disabled="!settings.pushEnabled || testLoading.push"
                  @click="sendTestNotification('push')"
                >
                  <span v-if="testLoading.push">
                    <span class="spinner-border spinner-border-sm me-2"></span>
                    發送中...
                  </span>
                  <span v-else>
                    <i class="fas fa-bell me-2"></i>
                    測試推播
                  </span>
                </button>
              </div>
            </div>
          </div>
        </div>
      </div>
    </div>
  </div>
</template>

<script setup>
import { ref, onMounted } from 'vue'
import { useAuthStore } from '@/stores/auth'

const authStore = useAuthStore()

const userEmail = ref('user@example.com')
const userPhone = ref('0912345678')

const testLoading = ref({
  email: false,
  sms: false,
  push: false
})

const settings = ref({
  emailEnabled: true,
  smsEnabled: true,
  pushEnabled: false,
  quietHoursEnabled: false,
  quietHours: {
    start: '22:00',
    end: '08:00'
  },
  digestFrequency: 'daily',
  marketingEnabled: true,
  types: {
    reservation: {
      enabled: true,
      email: true,
      sms: true,
      push: true
    },
    payment: {
      enabled: true,
      email: true,
      sms: false,
      push: true
    },
    promotion: {
      enabled: true,
      email: true,
      sms: false,
      push: false
    },
    system: {
      enabled: true,
      email: true,
      sms: false,
      push: true
    },
    review: {
      enabled: true,
      email: false,
      sms: false,
      push: true
    }
  }
})

const notificationTypes = ref([
  {
    key: 'reservation',
    name: '預約通知',
    description: '預約確認、提醒、變更等相關通知',
    icon: 'fas fa-calendar-check',
    color: '#28a745'
  },
  {
    key: 'payment',
    name: '付款通知',
    description: '付款成功、失敗、退款等相關通知',
    icon: 'fas fa-credit-card',
    color: '#007bff'
  },
  {
    key: 'promotion',
    name: '優惠活動',
    description: '限時優惠、折扣券、特別活動等通知',
    icon: 'fas fa-tag',
    color: '#fd7e14'
  },
  {
    key: 'system',
    name: '系統通知',
    description: '帳號安全、系統維護、功能更新等通知',
    icon: 'fas fa-cog',
    color: '#6c757d'
  },
  {
    key: 'review',
    name: '評價提醒',
    description: '提醒您為用餐體驗撰寫評價',
    icon: 'fas fa-star',
    color: '#ffc107'
  }
])

onMounted(() => {
  loadNotificationSettings()
  loadUserInfo()
})

const loadNotificationSettings = async () => {
  try {
    // TODO: 從 API 載入通知設定
    console.log('載入通知設定')
  } catch (error) {
    console.error('載入通知設定失敗:', error)
  }
}

const loadUserInfo = async () => {
  try {
    // TODO: 從 API 載入用戶資訊
    const user = authStore.user
    if (user) {
      userEmail.value = user.email || 'user@example.com'
      userPhone.value = user.phone || ''
    }
  } catch (error) {
    console.error('載入用戶資訊失敗:', error)
  }
}

const updateSetting = async (settingKey) => {
  try {
    // TODO: 實作設定更新 API
    console.log('更新設定:', settingKey, settings.value[settingKey])
    
    // 顯示更新成功訊息
    showSuccessMessage(`${getSettingName(settingKey)} 設定已更新`)
    
  } catch (error) {
    console.error('更新設定失敗:', error)
    alert('設定更新失敗，請稍後再試')
  }
}

const updatePushNotifications = async () => {
  if (settings.value.pushEnabled) {
    // 請求推播通知權限
    if ('Notification' in window) {
      const permission = await Notification.requestPermission()
      if (permission !== 'granted') {
        settings.value.pushEnabled = false
        alert('需要允許推播通知權限才能啟用此功能')
        return
      }
    } else {
      settings.value.pushEnabled = false
      alert('您的瀏覽器不支援推播通知')
      return
    }
  }
  
  await updateSetting('pushEnabled')
}

const sendTestNotification = async (type) => {
  testLoading.value[type] = true
  
  try {
    // TODO: 實作測試通知 API
    console.log('發送測試通知:', type)
    
    // 模擬 API 調用
    await new Promise(resolve => setTimeout(resolve, 2000))
    
    if (type === 'push' && 'Notification' in window && Notification.permission === 'granted') {
      new Notification('EatMap 測試通知', {
        body: '這是一個測試推播通知',
        icon: '/images/EatMap-NoBG.png'
      })
    }
    
    showSuccessMessage(`測試${getNotificationTypeName(type)}已發送`)
    
  } catch (error) {
    console.error('發送測試通知失敗:', error)
    alert('發送測試通知失敗')
  } finally {
    testLoading.value[type] = false
  }
}

const getSettingName = (settingKey) => {
  const names = {
    emailEnabled: '電子郵件通知',
    smsEnabled: '簡訊通知',
    pushEnabled: '推播通知',
    quietHoursEnabled: '勿擾時間',
    quietHours: '勿擾時間',
    digestFrequency: '摘要頻率',
    marketingEnabled: '行銷訊息',
    types: '通知類型'
  }
  return names[settingKey] || '設定'
}

const getNotificationTypeName = (type) => {
  const names = {
    email: '郵件',
    sms: '簡訊',
    push: '推播通知'
  }
  return names[type] || '通知'
}

const showSuccessMessage = (message) => {
  // 可以使用 toast 通知或其他方式顯示成功訊息
  console.log('成功:', message)
}
</script>

<style scoped>
.notification-settings {
  padding: 20px;
}

.page-header {
  margin-bottom: 30px;
}

.settings-sections {
  display: flex;
  flex-direction: column;
  gap: 30px;
}

.settings-section .card {
  border-radius: 8px;
  box-shadow: 0 2px 4px rgba(0,0,0,0.1);
}

.method-item,
.type-item {
  padding: 20px;
  border-bottom: 1px solid #f0f0f0;
}

.method-item:last-child,
.type-item:last-child {
  border-bottom: none;
}

.method-info {
  display: flex;
  align-items: center;
  gap: 15px;
}

.method-icon {
  width: 40px;
  height: 40px;
  display: flex;
  align-items: center;
  justify-content: center;
  background-color: #f8f9fa;
  border-radius: 50%;
  font-size: 1.2rem;
}

.type-header {
  margin-bottom: 15px;
}

.type-description {
  margin: 8px 0 0 0;
  color: #666;
  font-size: 0.9rem;
}

.type-options {
  padding: 15px;
  background-color: #f8f9fa;
  border-radius: 8px;
  margin-top: 15px;
}

.quiet-hours-config {
  padding: 20px;
  background-color: #f8f9fa;
  border-radius: 8px;
  margin-top: 15px;
}

.test-buttons {
  display: flex;
  gap: 10px;
  flex-wrap: wrap;
}

.form-check-input {
  width: 3rem;
  height: 1.5rem;
}

@media (max-width: 768px) {
  .method-info {
    flex-direction: column;
    text-align: center;
    gap: 10px;
  }
  
  .test-buttons {
    flex-direction: column;
  }
  
  .test-buttons .btn {
    width: 100%;
  }
  
  .type-options .row {
    flex-direction: column;
    gap: 10px;
  }
}
</style>