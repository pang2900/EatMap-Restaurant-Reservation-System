<template>
  <div class="reset-password-page">
    <div class="container">
      <div class="row justify-content-center">
        <div class="col-md-6 col-lg-5">
          <div class="reset-password-card">
            <div class="card">
              <div class="card-body">
                <div class="text-center mb-4">
                  <img src="@/images/EatMap-NoBG.png" alt="EatMap" class="logo mb-3" />
                  <h2>重設密碼</h2>
                  <p class="text-muted">請輸入您的新密碼</p>
                </div>

                <div v-if="!isValidToken" class="invalid-token">
                  <div class="alert alert-danger text-center">
                    <i class="fas fa-exclamation-triangle fa-2x mb-3"></i>
                    <h4>連結已失效</h4>
                    <p>此重設密碼連結已過期或無效，請重新申請。</p>
                    <router-link to="/forgot-password" class="btn btn-primary">
                      重新申請
                    </router-link>
                  </div>
                </div>

                <form v-else @submit.prevent="handleResetPassword" class="reset-form">
                  <div class="form-group mb-3">
                    <label for="newPassword" class="form-label">新密碼</label>
                    <div class="input-group">
                      <input
                        :type="showPassword ? 'text' : 'password'"
                        id="newPassword"
                        v-model="resetForm.newPassword"
                        class="form-control"
                        :class="{ 'is-invalid': errors.newPassword }"
                        placeholder="請輸入新密碼"
                        required
                      />
                      <button
                        type="button"
                        class="btn btn-outline-secondary"
                        @click="togglePasswordVisibility"
                      >
                        <i :class="showPassword ? 'fas fa-eye-slash' : 'fas fa-eye'"></i>
                      </button>
                    </div>
                    <div v-if="errors.newPassword" class="invalid-feedback">
                      {{ errors.newPassword }}
                    </div>
                    <div class="password-strength mt-2">
                      <div class="strength-bar">
                        <div 
                          class="strength-fill" 
                          :class="passwordStrengthClass"
                          :style="{ width: passwordStrengthWidth }"
                        ></div>
                      </div>
                      <small class="text-muted">{{ passwordStrengthText }}</small>
                    </div>
                  </div>

                  <div class="form-group mb-3">
                    <label for="confirmPassword" class="form-label">確認新密碼</label>
                    <input
                      type="password"
                      id="confirmPassword"
                      v-model="resetForm.confirmPassword"
                      class="form-control"
                      :class="{ 'is-invalid': errors.confirmPassword }"
                      placeholder="請再次輸入新密碼"
                      required
                    />
                    <div v-if="errors.confirmPassword" class="invalid-feedback">
                      {{ errors.confirmPassword }}
                    </div>
                  </div>

                  <div class="password-requirements mb-4">
                    <h6>密碼要求：</h6>
                    <ul class="requirements-list">
                      <li :class="{ 'valid': hasMinLength }">
                        <i :class="hasMinLength ? 'fas fa-check text-success' : 'fas fa-times text-danger'"></i>
                        至少 8 個字元
                      </li>
                      <li :class="{ 'valid': hasUpperCase }">
                        <i :class="hasUpperCase ? 'fas fa-check text-success' : 'fas fa-times text-danger'"></i>
                        包含大寫字母
                      </li>
                      <li :class="{ 'valid': hasLowerCase }">
                        <i :class="hasLowerCase ? 'fas fa-check text-success' : 'fas fa-times text-danger'"></i>
                        包含小寫字母
                      </li>
                      <li :class="{ 'valid': hasNumber }">
                        <i :class="hasNumber ? 'fas fa-check text-success' : 'fas fa-times text-danger'"></i>
                        包含數字
                      </li>
                    </ul>
                  </div>

                  <button
                    type="submit"
                    class="btn btn-primary w-100"
                    :disabled="!isFormValid || loading"
                  >
                    <span v-if="loading">
                      <span class="spinner-border spinner-border-sm me-2"></span>
                      重設中...
                    </span>
                    <span v-else>重設密碼</span>
                  </button>
                </form>

                <div class="text-center mt-4">
                  <router-link to="/login" class="text-decoration-none">
                    <i class="fas fa-arrow-left me-2"></i>
                    返回登入
                  </router-link>
                </div>
              </div>
            </div>
          </div>
        </div>
      </div>
    </div>

    <!-- 成功對話框 -->
    <div v-if="showSuccessModal" class="modal d-block" tabindex="-1">
      <div class="modal-dialog modal-dialog-centered">
        <div class="modal-content">
          <div class="modal-body text-center py-4">
            <i class="fas fa-check-circle fa-3x text-success mb-3"></i>
            <h4>密碼重設成功！</h4>
            <p class="text-muted">您的密碼已成功更新，請使用新密碼登入。</p>
            <button class="btn btn-primary" @click="goToLogin">
              前往登入
            </button>
          </div>
        </div>
      </div>
    </div>
  </div>
</template>

<script setup>
import { ref, computed, onMounted } from 'vue'
import { useRoute, useRouter } from 'vue-router'

const route = useRoute()
const router = useRouter()

const loading = ref(false)
const showPassword = ref(false)
const isValidToken = ref(true)
const showSuccessModal = ref(false)

const resetForm = ref({
  newPassword: '',
  confirmPassword: ''
})

const errors = ref({
  newPassword: '',
  confirmPassword: ''
})

// 密碼強度檢查
const hasMinLength = computed(() => resetForm.value.newPassword.length >= 8)
const hasUpperCase = computed(() => /[A-Z]/.test(resetForm.value.newPassword))
const hasLowerCase = computed(() => /[a-z]/.test(resetForm.value.newPassword))
const hasNumber = computed(() => /\d/.test(resetForm.value.newPassword))

const passwordStrength = computed(() => {
  let strength = 0
  if (hasMinLength.value) strength++
  if (hasUpperCase.value) strength++
  if (hasLowerCase.value) strength++
  if (hasNumber.value) strength++
  return strength
})

const passwordStrengthClass = computed(() => {
  const classes = ['weak', 'fair', 'good', 'strong']
  return classes[passwordStrength.value - 1] || 'weak'
})

const passwordStrengthWidth = computed(() => {
  return `${(passwordStrength.value / 4) * 100}%`
})

const passwordStrengthText = computed(() => {
  const texts = ['密碼強度：弱', '密碼強度：普通', '密碼強度：良好', '密碼強度：強']
  return texts[passwordStrength.value - 1] || '請輸入密碼'
})

const isFormValid = computed(() => {
  return hasMinLength.value && 
         hasUpperCase.value && 
         hasLowerCase.value && 
         hasNumber.value &&
         resetForm.value.newPassword === resetForm.value.confirmPassword &&
         resetForm.value.newPassword.length > 0
})

onMounted(() => {
  validateResetToken()
})

const validateResetToken = async () => {
  const token = route.query.token
  
  if (!token) {
    isValidToken.value = false
    return
  }

  try {
    // 簡單的token格式驗證
    if (token.length < 6) {
      isValidToken.value = false
      return
    }
    
    // 假設token有效（實際應用中可能需要向後端驗證）
    isValidToken.value = true
    
  } catch (error) {
    console.error('Token 驗證失敗:', error)
    isValidToken.value = false
  }
}

const togglePasswordVisibility = () => {
  showPassword.value = !showPassword.value
}

const validateForm = () => {
  errors.value = {
    newPassword: '',
    confirmPassword: ''
  }

  // 驗證新密碼
  if (!resetForm.value.newPassword) {
    errors.value.newPassword = '請輸入新密碼'
  } else if (!isFormValid.value) {
    errors.value.newPassword = '密碼不符合要求'
  }

  // 驗證確認密碼
  if (!resetForm.value.confirmPassword) {
    errors.value.confirmPassword = '請確認新密碼'
  } else if (resetForm.value.newPassword !== resetForm.value.confirmPassword) {
    errors.value.confirmPassword = '兩次輸入的密碼不一致'
  }

  return !errors.value.newPassword && !errors.value.confirmPassword
}

const handleResetPassword = async () => {
  if (!validateForm()) return

  loading.value = true
  try {
    const token = route.query.token
    
    // 調用重設密碼 API
    const { resetPassword } = await import('@/api/member')
    await resetPassword({
      Token: token,
      NewPassword: resetForm.value.newPassword
    })
    
    showSuccessModal.value = true
    
  } catch (error) {
    console.error('重設密碼失敗:', error)
    
    if (error.response?.status === 400) {
      errors.value.newPassword = '密碼重設失敗，請檢查密碼要求'
    } else if (error.response?.status === 410) {
      isValidToken.value = false
    } else {
      alert('重設密碼失敗，請稍後再試')
    }
  } finally {
    loading.value = false
  }
}

const goToLogin = () => {
  router.push('/login')
}
</script>

<style scoped>
.reset-password-page {
  min-height: 100vh;
  background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
  display: flex;
  align-items: center;
  padding: 20px 0;
}

.reset-password-card .card {
  border-radius: 15px;
  box-shadow: 0 10px 30px rgba(0,0,0,0.2);
  border: none;
}

.logo {
  max-width: 120px;
  height: auto;
}

.reset-form {
  margin-top: 20px;
}

.password-strength {
  margin-top: 8px;
}

.strength-bar {
  height: 4px;
  background-color: #e9ecef;
  border-radius: 2px;
  overflow: hidden;
  margin-bottom: 5px;
}

.strength-fill {
  height: 100%;
  transition: all 0.3s ease;
}

.strength-fill.weak {
  background-color: #dc3545;
}

.strength-fill.fair {
  background-color: #fd7e14;
}

.strength-fill.good {
  background-color: #ffc107;
}

.strength-fill.strong {
  background-color: #28a745;
}

.password-requirements {
  background-color: #f8f9fa;
  padding: 15px;
  border-radius: 8px;
}

.requirements-list {
  list-style: none;
  padding: 0;
  margin: 0;
}

.requirements-list li {
  padding: 5px 0;
  font-size: 0.9rem;
}

.requirements-list li.valid {
  color: #28a745;
}

.invalid-token {
  text-align: center;
  padding: 20px;
}

.modal {
  background-color: rgba(0,0,0,0.5);
}

.input-group .btn {
  border-left: none;
}

.btn-outline-secondary {
  border-color: #ced4da;
}

@media (max-width: 576px) {
  .reset-password-page {
    padding: 10px;
  }
  
  .logo {
    max-width: 100px;
  }
  
  .password-requirements {
    font-size: 0.85rem;
  }
}
</style>