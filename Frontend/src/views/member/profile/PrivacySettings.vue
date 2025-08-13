<template>
  <div class="privacy-settings">
    <div class="page-header">
      <h2>隱私設定</h2>
      <p class="text-muted">管理您的隱私偏好和資料使用設定</p>
    </div>

    <div class="privacy-sections">
      <!-- 個人資料可見性 -->
      <div class="privacy-card">
        <div class="card">
          <div class="card-header">
            <h4>個人資料可見性</h4>
          </div>
          <div class="card-body">
            <div class="privacy-option">
              <div class="d-flex justify-content-between align-items-center mb-3">
                <div>
                  <strong>顯示真實姓名</strong>
                  <br>
                  <small class="text-muted">在評論和預約中顯示您的真實姓名</small>
                </div>
                <div class="form-check form-switch">
                  <input
                    class="form-check-input"
                    type="checkbox"
                    id="showRealName"
                    v-model="privacySettings.showRealName"
                    @change="updatePrivacySetting('showRealName')"
                  />
                </div>
              </div>
            </div>

            <div class="privacy-option">
              <div class="d-flex justify-content-between align-items-center mb-3">
                <div>
                  <strong>顯示聯絡資訊</strong>
                  <br>
                  <small class="text-muted">允許餐廳查看您的聯絡電話</small>
                </div>
                <div class="form-check form-switch">
                  <input
                    class="form-check-input"
                    type="checkbox"
                    id="showContact"
                    v-model="privacySettings.showContact"
                    @change="updatePrivacySetting('showContact')"
                  />
                </div>
              </div>
            </div>

            <div class="privacy-option">
              <div class="d-flex justify-content-between align-items-center">
                <div>
                  <strong>顯示預約歷史</strong>
                  <br>
                  <small class="text-muted">在個人檔案中顯示預約記錄</small>
                </div>
                <div class="form-check form-switch">
                  <input
                    class="form-check-input"
                    type="checkbox"
                    id="showReservationHistory"
                    v-model="privacySettings.showReservationHistory"
                    @change="updatePrivacySetting('showReservationHistory')"
                  />
                </div>
              </div>
            </div>
          </div>
        </div>
      </div>

      <!-- 通知設定 -->
      <div class="privacy-card">
        <div class="card">
          <div class="card-header">
            <h4>通知設定</h4>
          </div>
          <div class="card-body">
            <div class="privacy-option">
              <div class="d-flex justify-content-between align-items-center mb-3">
                <div>
                  <strong>電子郵件通知</strong>
                  <br>
                  <small class="text-muted">接收預約確認和重要更新</small>
                </div>
                <div class="form-check form-switch">
                  <input
                    class="form-check-input"
                    type="checkbox"
                    id="emailNotifications"
                    v-model="privacySettings.emailNotifications"
                    @change="updatePrivacySetting('emailNotifications')"
                  />
                </div>
              </div>
            </div>

            <div class="privacy-option">
              <div class="d-flex justify-content-between align-items-center mb-3">
                <div>
                  <strong>簡訊通知</strong>
                  <br>
                  <small class="text-muted">接收預約提醒簡訊</small>
                </div>
                <div class="form-check form-switch">
                  <input
                    class="form-check-input"
                    type="checkbox"
                    id="smsNotifications"
                    v-model="privacySettings.smsNotifications"
                    @change="updatePrivacySetting('smsNotifications')"
                  />
                </div>
              </div>
            </div>

            <div class="privacy-option">
              <div class="d-flex justify-content-between align-items-center">
                <div>
                  <strong>推廣訊息</strong>
                  <br>
                  <small class="text-muted">接收優惠活動和推廣資訊</small>
                </div>
                <div class="form-check form-switch">
                  <input
                    class="form-check-input"
                    type="checkbox"
                    id="promotionalMessages"
                    v-model="privacySettings.promotionalMessages"
                    @change="updatePrivacySetting('promotionalMessages')"
                  />
                </div>
              </div>
            </div>
          </div>
        </div>
      </div>

      <!-- 資料使用 -->
      <div class="privacy-card">
        <div class="card">
          <div class="card-header">
            <h4>資料使用</h4>
          </div>
          <div class="card-body">
            <div class="privacy-option">
              <div class="d-flex justify-content-between align-items-center mb-3">
                <div>
                  <strong>個人化推薦</strong>
                  <br>
                  <small class="text-muted">使用您的偏好資料提供個人化餐廳推薦</small>
                </div>
                <div class="form-check form-switch">
                  <input
                    class="form-check-input"
                    type="checkbox"
                    id="personalizedRecommendations"
                    v-model="privacySettings.personalizedRecommendations"
                    @change="updatePrivacySetting('personalizedRecommendations')"
                  />
                </div>
              </div>
            </div>

            <div class="privacy-option">
              <div class="d-flex justify-content-between align-items-center mb-3">
                <div>
                  <strong>使用分析</strong>
                  <br>
                  <small class="text-muted">協助改善服務品質的匿名使用統計</small>
                </div>
                <div class="form-check form-switch">
                  <input
                    class="form-check-input"
                    type="checkbox"
                    id="usageAnalytics"
                    v-model="privacySettings.usageAnalytics"
                    @change="updatePrivacySetting('usageAnalytics')"
                  />
                </div>
              </div>
            </div>

            <div class="privacy-option">
              <div class="d-flex justify-content-between align-items-center">
                <div>
                  <strong>第三方整合</strong>
                  <br>
                  <small class="text-muted">允許與合作夥伴分享必要資訊</small>
                </div>
                <div class="form-check form-switch">
                  <input
                    class="form-check-input"
                    type="checkbox"
                    id="thirdPartyIntegration"
                    v-model="privacySettings.thirdPartyIntegration"
                    @change="updatePrivacySetting('thirdPartyIntegration')"
                  />
                </div>
              </div>
            </div>
          </div>
        </div>
      </div>

      <!-- 資料下載與刪除 -->
      <div class="privacy-card">
        <div class="card">
          <div class="card-header">
            <h4>資料管理</h4>
          </div>
          <div class="card-body">
            <div class="row">
              <div class="col-md-6">
                <h5>下載我的資料</h5>
                <p class="text-muted">
                  下載您在 EatMap 上的所有個人資料副本
                </p>
                <button class="btn btn-outline-primary" @click="downloadData">
                  <i class="fas fa-download me-2"></i>
                  下載資料
                </button>
              </div>
              <div class="col-md-6">
                <h5>清除瀏覽記錄</h5>
                <p class="text-muted">
                  清除您的餐廳瀏覽和搜尋記錄
                </p>
                <button class="btn btn-outline-warning" @click="clearBrowsingHistory">
                  <i class="fas fa-trash me-2"></i>
                  清除記錄
                </button>
              </div>
            </div>
          </div>
        </div>
      </div>
    </div>

    <!-- 隱私政策連結 -->
    <div class="privacy-footer mt-4">
      <div class="card">
        <div class="card-body text-center">
          <p class="mb-2">
            了解更多關於我們如何保護您的隱私
          </p>
          <a href="/privacy-policy" class="btn btn-link">
            查看隱私政策
          </a>
          <a href="/terms-of-service" class="btn btn-link">
            服務條款
          </a>
        </div>
      </div>
    </div>
  </div>
</template>

<script setup>
import { ref, onMounted } from 'vue'

const privacySettings = ref({
  // 個人資料可見性
  showRealName: true,
  showContact: false,
  showReservationHistory: true,
  
  // 通知設定
  emailNotifications: true,
  smsNotifications: true,
  promotionalMessages: false,
  
  // 資料使用
  personalizedRecommendations: true,
  usageAnalytics: true,
  thirdPartyIntegration: false
})

onMounted(() => {
  loadPrivacySettings()
})

const loadPrivacySettings = async () => {
  try {
    // TODO: 從 API 載入隱私設定
    console.log('載入隱私設定')
  } catch (error) {
    console.error('載入隱私設定失敗:', error)
  }
}

const updatePrivacySetting = async (settingKey) => {
  try {
    // TODO: 實作隱私設定更新 API
    console.log('更新隱私設定:', settingKey, privacySettings.value[settingKey])
    
    // 顯示更新成功訊息
    const settingNames = {
      showRealName: '顯示真實姓名',
      showContact: '顯示聯絡資訊',
      showReservationHistory: '顯示預約歷史',
      emailNotifications: '電子郵件通知',
      smsNotifications: '簡訊通知',
      promotionalMessages: '推廣訊息',
      personalizedRecommendations: '個人化推薦',
      usageAnalytics: '使用分析',
      thirdPartyIntegration: '第三方整合'
    }
    
    const settingName = settingNames[settingKey]
    const status = privacySettings.value[settingKey] ? '已啟用' : '已停用'
    
    // 可以使用 toast 通知替代 alert
    console.log(`${settingName} ${status}`)
    
  } catch (error) {
    console.error('更新隱私設定失敗:', error)
    // 回復設定
    privacySettings.value[settingKey] = !privacySettings.value[settingKey]
    alert('更新設定失敗，請稍後再試')
  }
}

const downloadData = async () => {
  try {
    // TODO: 實作資料下載 API
    console.log('下載個人資料')
    alert('資料下載請求已提交，我們將在24小時內將資料發送到您的信箱')
  } catch (error) {
    console.error('下載資料失敗:', error)
    alert('下載請求失敗，請稍後再試')
  }
}

const clearBrowsingHistory = async () => {
  if (confirm('確定要清除所有瀏覽記錄嗎？此操作無法復原。')) {
    try {
      // TODO: 實作清除瀏覽記錄 API
      console.log('清除瀏覽記錄')
      alert('瀏覽記錄已清除')
    } catch (error) {
      console.error('清除瀏覽記錄失敗:', error)
      alert('清除失敗，請稍後再試')
    }
  }
}
</script>

<style scoped>
.privacy-settings {
  padding: 20px;
}

.page-header {
  margin-bottom: 30px;
}

.privacy-sections {
  display: flex;
  flex-direction: column;
  gap: 20px;
}

.privacy-card .card {
  border-radius: 8px;
  box-shadow: 0 2px 4px rgba(0,0,0,0.1);
}

.privacy-option {
  padding: 10px 0;
  border-bottom: 1px solid #f0f0f0;
}

.privacy-option:last-child {
  border-bottom: none;
}

.form-check-input {
  width: 3rem;
  height: 1.5rem;
}

.privacy-footer {
  border-top: 1px solid #eee;
  padding-top: 20px;
}

.btn-link {
  text-decoration: none;
}

.btn-link:hover {
  text-decoration: underline;
}
</style>