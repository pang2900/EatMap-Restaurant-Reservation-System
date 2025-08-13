<template>
  <div class="verify-email-page">
    <div class="container">
      <div class="row justify-content-center">
        <div class="col-md-6 col-lg-5">
          <div class="verify-email-card">
            <div class="card">
              <div class="card-body">
                <div class="text-center mb-4">
                  <img src="@/images/EatMap-NoBG.png" alt="EatMap" class="logo mb-3" />
                  <h2>信箱驗證</h2>
                </div>

                <!-- 驗證中狀態 -->
                <div v-if="verifying" class="verification-status">
                  <div class="text-center py-4">
                    <div class="spinner-border text-primary mb-3" role="status">
                      <span class="visually-hidden">驗證中...</span>
                    </div>
                    <h4>正在驗證您的信箱</h4>
                    <p class="text-muted">請稍候，我們正在處理您的驗證請求...</p>
                  </div>
                </div>

                <!-- 驗證成功 -->
                <div v-else-if="verificationResult === 'success'" class="verification-success">
                  <div class="text-center py-4">
                    <i class="fas fa-check-circle fa-4x text-success mb-3"></i>
                    <h4 class="text-success">信箱驗證成功！</h4>
                    <p class="text-muted mb-4">
                      恭喜您！您的信箱已成功驗證，現在可以享受 EatMap 的完整功能。
                    </p>
                    
                    <div class="success-actions">
                      <button class="btn btn-primary btn-lg me-3" @click="goToLogin">
                        立即登入
                      </button>
                      <button class="btn btn-outline-primary" @click="goToHome">
                        返回首頁
                      </button>
                    </div>
                  </div>
                </div>

                <!-- 驗證失敗 -->
                <div v-else-if="verificationResult === 'failed'" class="verification-failed">
                  <div class="text-center py-4">
                    <i class="fas fa-times-circle fa-4x text-danger mb-3"></i>
                    <h4 class="text-danger">驗證失敗</h4>
                    <p class="text-muted mb-4">{{ errorMessage }}</p>
                    
                    <div class="failed-actions">
                      <button class="btn btn-primary me-3" @click="resendVerification">
                        <i class="fas fa-envelope me-2"></i>
                        重新發送驗證信
                      </button>
                      <button class="btn btn-outline-secondary" @click="goToLogin">
                        返回登入
                      </button>
                    </div>
                  </div>
                </div>

                <!-- 已驗證狀態 -->
                <div v-else-if="verificationResult === 'already_verified'" class="already-verified">
                  <div class="text-center py-4">
                    <i class="fas fa-info-circle fa-4x text-info mb-3"></i>
                    <h4 class="text-info">信箱已驗證</h4>
                    <p class="text-muted mb-4">
                      您的信箱已經完成驗證，可以直接登入使用所有功能。
                    </p>
                    
                    <div class="verified-actions">
                      <button class="btn btn-primary btn-lg" @click="goToLogin">
                        前往登入
                      </button>
                    </div>
                  </div>
                </div>

                <!-- 無效連結 -->
                <div v-else-if="verificationResult === 'invalid'" class="invalid-link">
                  <div class="text-center py-4">
                    <i class="fas fa-exclamation-triangle fa-4x text-warning mb-3"></i>
                    <h4 class="text-warning">連結無效或已過期</h4>
                    <p class="text-muted mb-4">
                      此驗證連結可能已過期或無效。請重新申請驗證信。
                    </p>
                    
                    <div class="invalid-actions">
                      <button class="btn btn-primary me-3" @click="resendVerification">
                        重新發送驗證信
                      </button>
                      <button class="btn btn-outline-secondary" @click="goToRegister">
                        重新註冊
                      </button>
                    </div>
                  </div>
                </div>

                <!-- 重新發送驗證信表單 -->
                <div v-if="showResendForm" class="resend-form mt-4">
                  <div class="card bg-light">
                    <div class="card-body">
                      <h5>重新發送驗證信</h5>
                      <form @submit.prevent="handleResendVerification">
                        <div class="form-group mb-3">
                          <label for="email" class="form-label">電子信箱</label>
                          <input
                            type="email"
                            id="email"
                            v-model="resendEmail"
                            class="form-control"
                            placeholder="請輸入您的電子信箱"
                            required
                          />
                        </div>
                        <div class="d-flex gap-2">
                          <button
                            type="submit"
                            class="btn btn-primary"
                            :disabled="resendLoading || !resendEmail"
                          >
                            <span v-if="resendLoading">
                              <span class="spinner-border spinner-border-sm me-2"></span>
                              發送中...
                            </span>
                            <span v-else>發送驗證信</span>
                          </button>
                          <button
                            type="button"
                            class="btn btn-outline-secondary"
                            @click="showResendForm = false"
                          >
                            取消
                          </button>
                        </div>
                      </form>
                    </div>
                  </div>
                </div>

                <!-- 重新發送成功提示 -->
                <div v-if="resendSuccess" class="alert alert-success mt-3">
                  <i class="fas fa-check me-2"></i>
                  驗證信已重新發送！請檢查您的信箱（包含垃圾信件匣）。
                </div>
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
import { useRoute, useRouter } from 'vue-router'

const route = useRoute()
const router = useRouter()

const verifying = ref(true)
const verificationResult = ref(null)
const errorMessage = ref('')
const showResendForm = ref(false)
const resendEmail = ref('')
const resendLoading = ref(false)
const resendSuccess = ref(false)

onMounted(() => {
  verifyEmailToken()
})

const verifyEmailToken = async () => {
  const token = route.query.token
  const email = route.query.email
  
  if (!token) {
    verifying.value = false
    verificationResult.value = 'invalid'
    errorMessage.value = '缺少驗證參數'
    return
  }

  try {
    // TODO: 實作信箱驗證 API
    console.log('驗證信箱 token:', { token, email })
    
    // 模擬 API 調用
    await new Promise(resolve => setTimeout(resolve, 2000))
    
    // 模擬不同的驗證結果
    const mockResult = 'success' // 可以是 'success', 'failed', 'already_verified', 'invalid'
    
    verificationResult.value = mockResult
    
    if (mockResult === 'failed') {
      errorMessage.value = '驗證連結已過期，請重新申請驗證信'
    }
    
  } catch (error) {
    console.error('信箱驗證失敗:', error)
    verificationResult.value = 'failed'
    
    if (error.response?.status === 400) {
      errorMessage.value = '驗證參數無效'
    } else if (error.response?.status === 410) {
      errorMessage.value = '驗證連結已過期'
    } else if (error.response?.status === 409) {
      verificationResult.value = 'already_verified'
    } else {
      errorMessage.value = '驗證過程發生錯誤，請稍後再試'
    }
  } finally {
    verifying.value = false
  }
}

const resendVerification = () => {
  showResendForm.value = true
  resendSuccess.value = false
  
  // 如果 URL 中有 email 參數，自動填入
  if (route.query.email) {
    resendEmail.value = route.query.email
  }
}

const handleResendVerification = async () => {
  if (!resendEmail.value) return
  
  resendLoading.value = true
  try {
    // TODO: 實作重新發送驗證信 API
    console.log('重新發送驗證信:', resendEmail.value)
    
    // 模擬 API 調用
    await new Promise(resolve => setTimeout(resolve, 1500))
    
    resendSuccess.value = true
    showResendForm.value = false
    
    // 3秒後隱藏成功訊息
    setTimeout(() => {
      resendSuccess.value = false
    }, 3000)
    
  } catch (error) {
    console.error('重新發送驗證信失敗:', error)
    alert('發送失敗，請稍後再試')
  } finally {
    resendLoading.value = false
  }
}

const goToLogin = () => {
  router.push('/login')
}

const goToHome = () => {
  router.push('/')
}

const goToRegister = () => {
  router.push('/register')
}
</script>

<style scoped>
.verify-email-page {
  min-height: 100vh;
  background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
  display: flex;
  align-items: center;
  padding: 20px 0;
}

.verify-email-card .card {
  border-radius: 15px;
  box-shadow: 0 10px 30px rgba(0,0,0,0.2);
  border: none;
}

.logo {
  max-width: 120px;
  height: auto;
}

.verification-status,
.verification-success,
.verification-failed,
.already-verified,
.invalid-link {
  min-height: 300px;
  display: flex;
  align-items: center;
}

.success-actions,
.failed-actions,
.verified-actions,
.invalid-actions {
  margin-top: 20px;
}

.resend-form {
  border-top: 1px solid #dee2e6;
  padding-top: 20px;
}

.spinner-border {
  width: 3rem;
  height: 3rem;
}

.btn-lg {
  padding: 12px 30px;
  font-size: 1.1rem;
}

@media (max-width: 576px) {
  .verify-email-page {
    padding: 10px;
  }
  
  .logo {
    max-width: 100px;
  }
  
  .success-actions,
  .failed-actions,
  .verified-actions,
  .invalid-actions {
    display: flex;
    flex-direction: column;
    gap: 10px;
  }
  
  .success-actions .btn,
  .failed-actions .btn,
  .verified-actions .btn,
  .invalid-actions .btn {
    width: 100%;
  }
}
</style>