<template>
  <div class="login-container">
    <div class="login-card fade-in">
      <div class="card-header">
        <h2>會員登入</h2>
        <p>歡迎回來，請選擇您的登入方式</p>
      </div>

      <div class="card-body">
        <form @submit.prevent="handleLogin">
          <!-- 手機號碼 -->
          <div class="form-group">
            <label for="phone" class="form-label">手機號碼</label>
            <div class="input-group">
              <span class="input-group-text">
                📱
              </span>
              <input type="tel" class="form-control" :class="{ 'is-invalid': errors.phone }" id="phone"
                placeholder="請輸入手機號碼 (例：0912345678)" autocomplete="username" v-model="formData.phone"
                @blur="validatePhone" @input="clearError('phone')" required>
            </div>
            <div v-if="errors.phone" class="invalid-feedback">
              {{ errors.phone }}
            </div>
            <div class="form-hint">
              ℹ️
              請輸入台灣手機號碼，格式：09xxxxxxxx
            </div>
          </div>

          <!-- 登入方式選擇 -->
          <div class="form-group">
            <label class="form-label">登入方式</label>
            <div class="radio-group">
              <div class="radio-option">
                <input type="radio" id="password-login" name="loginMethod" value="password"
                  v-model="formData.loginMethod">
                <label for="password-login">密碼登入</label>
              </div>
              <div class="radio-option">
                <input type="radio" id="sms-login" name="loginMethod" value="sms" v-model="formData.loginMethod">
                <label for="sms-login">簡訊驗證</label>
              </div>
            </div>
          </div>

          <!-- 密碼輸入 -->
          <div class="form-group" v-show="formData.loginMethod === 'password'">
            <label for="password" class="form-label">密碼</label>
            <div class="password-wrapper">
              <div class="input-group">
                <span class="input-group-text">
                  🔒
                </span>
                <input :type="showPassword ? 'text' : 'password'" class="form-control"
                  :class="{ 'is-invalid': errors.password }" id="password" placeholder="請輸入密碼"
                  autocomplete="current-password" v-model="formData.password" @blur="validatePassword"
                  @input="clearError('password')" :required="formData.loginMethod === 'password'">
              </div>
              <button type="button" class="show-password-btn" @click="togglePasswordVisibility" tabindex="-1">
                {{ showPassword ? '🙈' : '👁️' }}
              </button>
            </div>
            <div v-if="errors.password" class="invalid-feedback">
              {{ errors.password }}
            </div>
            <div class="form-hint">
              ℹ️
              密碼長度至少6個字元
            </div>
          </div>

          <!-- 驗證碼輸入 -->
          <div class="form-group" v-show="formData.loginMethod === 'sms'">
            <label for="verification" class="form-label">驗證碼</label>
            <div class="verification-input">
              <div class="input-group" style="flex: 1;">
                <span class="input-group-text">
                  🔑
                </span>
                <input type="text" class="form-control" :class="{ 'is-invalid': errors.verificationCode }"
                  id="verification" placeholder="請輸入6位數驗證碼" maxlength="6" v-model="formData.verificationCode"
                  @blur="validateVerificationCode" @input="clearError('verificationCode')"
                  :required="formData.loginMethod === 'sms'">
              </div>
              <button type="button" class="btn btn-outline-primary countdown-btn"
                :disabled="isSendingCode || !formData.phone || errors.phone" @click="sendVerificationCode">
                {{ isSendingCode ? `重新發送 (${countdown}s)` : '發送驗證碼' }}
              </button>
            </div>
            <div v-if="errors.verificationCode" class="invalid-feedback">
              {{ errors.verificationCode }}
            </div>
            <div class="form-hint">
              ℹ️
              請輸入收到的6位數驗證碼
            </div>
          </div>

          <!-- 登入按鈕 -->
          <button type="submit" class="btn btn-primary w-100 mb-3" :disabled="isLoading">
            <span v-if="isLoading" class="loading-spinner me-2"></span>
            {{ isLoading ? '登入中...' : '登入' }}
          </button>

          <!-- 分隔線 -->
          <div class="divider">
            <span>或者使用</span>
          </div>

          <!-- 社群登入 -->
          <div class="social-login-section">
            <button type="button" class="google-login-btn" @click="handleGoogleLogin">
              <div class="google-icon">
                <svg width="20" height="20" viewBox="0 0 24 24">
                  <path fill="#4285F4"
                    d="M22.56 12.25c0-.78-.07-1.53-.2-2.25H12v4.26h5.92c-.26 1.37-1.04 2.53-2.21 3.31v2.77h3.57c2.08-1.92 3.28-4.74 3.28-8.09z" />
                  <path fill="#34A853"
                    d="M12 23c2.97 0 5.46-.98 7.28-2.66l-3.57-2.77c-.98.66-2.23 1.06-3.71 1.06-2.86 0-5.29-1.93-6.16-4.53H2.18v2.84C3.99 20.53 7.7 23 12 23z" />
                  <path fill="#FBBC05"
                    d="M5.84 14.09c-.22-.66-.35-1.36-.35-2.09s.13-1.43.35-2.09V7.07H2.18C1.43 8.55 1 10.22 1 12s.43 3.45 1.18 4.93l2.85-2.22.81-.62z" />
                  <path fill="#EA4335"
                    d="M12 5.38c1.62 0 3.06.56 4.21 1.64l3.15-3.15C17.45 2.09 14.97 1 12 1 7.7 1 3.99 3.47 2.18 7.07l3.66 2.84c.87-2.6 3.3-4.53 6.16-4.53z" />
                </svg>
              </div>
              <span>使用 Google 帳號登入</span>
            </button>
          </div>

          <!-- 底部連結 -->
          <div class="footer-links">
            <a href="#" @click.prevent="handleForgotPassword">忘記密碼？</a>
            <a href="#" @click.prevent="handleRegister">還沒有帳號？立即註冊</a>
          </div>
        </form>
      </div>
    </div>

    <!-- 消息提示 -->
    <div v-if="message.show"
      :class="['alert', `alert-${getAlertType()}`, 'alert-dismissible', 'fade', 'show', 'position-fixed', 'centered-alert']">
      {{ message.text }}
      <button type="button" class="btn-close" @click="hideMessage"></button>
    </div>
  </div>
</template>

<script setup>
import { ref, reactive, onUnmounted } from 'vue'
import { useRouter } from 'vue-router'
import { useAuthStore } from '@/stores/auth'
import { sendVerificationCode as apiSendVerificationCode } from '@/api/member'
import { ROLES } from '@/utils/permissions';
// 移除GoogleLoginButton組件，使用自定義按鈕

const router = useRouter()
const authStore = useAuthStore()

const formData = reactive({
  phone: '',
  password: '',
  verificationCode: '',
  loginMethod: 'password'
})

const isLoading = ref(false)
const isSendingCode = ref(false)
const countdown = ref(60)
const countdownTimer = ref(null)
const showPassword = ref(false)

// 錯誤狀態管理
const errors = reactive({
  phone: '',
  password: '',
  verificationCode: ''
})

const message = reactive({
  show: false,
  text: '',
  type: 'info'
})

const showMessage = (text, type = 'info') => {
  message.text = text;
  message.type = type;
  message.show = true;
  setTimeout(() => {
    hideMessage();
  }, 3000);
};

const hideMessage = () => {
  message.show = false;
};

const getAlertType = () => {
  return message.type;
};

// 表單驗證函數
const validatePhone = () => {
  const phoneRegex = /^09\d{8}$/;
  if (!formData.phone.trim()) {
    errors.phone = '請輸入手機號碼';
    return false;
  }
  if (!phoneRegex.test(formData.phone)) {
    errors.phone = '請輸入正確的手機號碼格式 (09xxxxxxxx)';
    return false;
  }
  errors.phone = '';
  return true;
};

const validatePassword = () => {
  if (formData.loginMethod !== 'password') return true;

  if (!formData.password.trim()) {
    errors.password = '請輸入密碼';
    return false;
  }
  if (formData.password.length < 6) {
    errors.password = '密碼長度至少需要6個字元';
    return false;
  }
  errors.password = '';
  return true;
};

const validateVerificationCode = () => {
  if (formData.loginMethod !== 'sms') return true;

  if (!formData.verificationCode.trim()) {
    errors.verificationCode = '請輸入驗證碼';
    return false;
  }
  if (formData.verificationCode.length !== 6) {
    errors.verificationCode = '驗證碼必須為6位數';
    return false;
  }
  if (!/^\d{6}$/.test(formData.verificationCode)) {
    errors.verificationCode = '驗證碼只能包含數字';
    return false;
  }
  errors.verificationCode = '';
  return true;
};

const clearError = (field) => {
  errors[field] = '';
};

const validateForm = () => {
  let isValid = true;

  // 驗證手機號碼
  if (!validatePhone()) {
    isValid = false;
  }

  // 根據登入方式驗證對應欄位
  if (formData.loginMethod === 'password') {
    if (!validatePassword()) {
      isValid = false;
    }
  } else if (formData.loginMethod === 'sms') {
    if (!validateVerificationCode()) {
      isValid = false;
    }
  }

  return isValid;
};

// 密碼顯示切換
const togglePasswordVisibility = () => {
  showPassword.value = !showPassword.value;
};

const sendVerificationCode = async () => {
  // 驗證手機號碼
  if (!validatePhone()) {
    showMessage('請先輸入正確的手機號碼', 'warning')
    return
  }

  isSendingCode.value = true
  countdown.value = 60

  countdownTimer.value = setInterval(() => {
    countdown.value--

    if (countdown.value <= 0) {
      clearInterval(countdownTimer.value)
      isSendingCode.value = false
    }
  }, 1000)

  try {
    await apiSendVerificationCode({ contact: formData.phone, type: 'phone' })
    showMessage('驗證碼已發送', 'success')
  } catch (error) {
    showMessage('發送驗證碼失敗', 'error')
  }
}

const handleLogin = async () => {
  if (isLoading.value) return

  if (!validateForm()) {
    showMessage('請檢查並修正表單錯誤', 'warning');
    return
  }

  isLoading.value = true

  try {
    let result;
    if (formData.loginMethod === 'password') {
      result = await authStore.login({
        loginProvider: 'phone',
        providerKey: formData.phone,
        password: formData.password
      });
    } else if (formData.loginMethod === 'sms') {
      result = await authStore.verifyCode(formData.verificationCode);
    }

    if (result && result.success) {
      if (result.needsVerification) {
        // 登入成功，但需要手機驗證 (isTemp=true 的情況)
        showMessage('偵測到此帳戶尚未驗證，請完成手機驗證。', 'info');
        router.push('/member/auth/register'); // 導向統一的驗證頁面
      } else {
        // 正常登入成功
        showMessage('登入成功，正在跳轉...', 'success');
        setTimeout(() => {
          let redirectTo = authStore.redirectUrl;

          // 如果沒有指定重定向路徑，根據用戶角色智能重定向
          if (!redirectTo) {
            const userRoles = result.user?.roles || [];
            console.log('User roles for redirect:', userRoles);

            // 根據最高權限角色重定向
            if (userRoles.includes(ROLES.ADMIN)) {
              redirectTo = { name: 'AdminDashboard' };
            } else if (userRoles.includes(ROLES.RESTAURANT_ADMIN)) {
              redirectTo = { name: 'RestaurantDashboard' };
            } else if (userRoles.includes(ROLES.MEMBER)) {
              redirectTo = { name: 'MemberDashboard' };
            } else {
              redirectTo = { name: 'Home' };
            }
          }

          // 處理特殊情況
          if (typeof redirectTo === 'string') {
            if (redirectTo === '/member' || redirectTo === '/member/center') {
              redirectTo = { name: 'MemberDashboard' };
            }
          }

          // 清除重定向 URL
          authStore.redirectUrl = null;
          console.log('Redirecting to:', redirectTo);
          router.push(redirectTo);
        }, 1000);
      }
    } else {
      showMessage(result.message || '登入過程中發生錯誤', 'error');
    }
  } catch (error) {
    showMessage(error.message || '登入過程中發生錯誤', 'error');
  } finally {
    isLoading.value = false;
  }
}

// Google登入處理
const handleGoogleLogin = async () => {
  showMessage('正在啟動 Google 登入...', 'info');

  try {
    // 檢查 Google API 是否已載入
    if (typeof window.google === 'undefined' || !window.google.accounts) {
      showMessage('Google 登入服務尚未載入，請稍後再試', 'warning');
      return;
    }

    // 創建自定義的 Google 登入彈出視窗
    const popup = createGoogleLoginPopup();
    
    // 在彈出視窗中初始化 Google 登入
    window.google.accounts.id.initialize({
      client_id: '312655292585-d1114fm2sjoqvd52ho3n9lkh6t9p157a.apps.googleusercontent.com',
      callback: (response) => {
        // 關閉彈出視窗
        closeGoogleLoginPopup();
        // 處理登入回調
        handleGoogleCallback(response);
      },
      auto_select: false,
      cancel_on_tap_outside: false
    });

    // 在彈出視窗中渲染 Google 登入按鈕
    const buttonContainer = popup.querySelector('#google-signin-container');
    window.google.accounts.id.renderButton(buttonContainer, {
      theme: 'filled_blue',
      size: 'large',
      type: 'standard',
      shape: 'rectangular',
      text: 'signin_with',
      logo_alignment: 'left',
      width: 300
    });

  } catch (error) {
    console.error('Google login error:', error);
    showMessage('Google 登入過程中發生錯誤', 'error');
  }
};

// 創建自定義的 Google 登入彈出視窗
const createGoogleLoginPopup = () => {
  // 創建遮罩層
  const overlay = document.createElement('div');
  overlay.id = 'google-login-overlay';
  overlay.style.cssText = `
    position: fixed;
    top: 0;
    left: 0;
    width: 100%;
    height: 100%;
    background: rgba(0, 0, 0, 0.5);
    z-index: 10000;
    display: flex;
    justify-content: center;
    align-items: center;
    animation: fadeIn 0.3s ease-out;
  `;

  // 創建彈出視窗
  const popup = document.createElement('div');
  popup.style.cssText = `
    background: white;
    border-radius: 16px;
    padding: 2rem;
    box-shadow: 0 20px 40px rgba(0, 0, 0, 0.15);
    max-width: 400px;
    width: 90%;
    text-align: center;
    animation: slideIn 0.3s ease-out;
    position: relative;
  `;

  // 添加標題
  const title = document.createElement('h3');
  title.textContent = '選擇 Google 帳號登入';
  title.style.cssText = `
    margin: 0 0 1.5rem 0;
    color: #333;
    font-size: 1.2rem;
    font-weight: 600;
  `;

  // 創建 Google 登入按鈕容器
  const buttonContainer = document.createElement('div');
  buttonContainer.id = 'google-signin-container';
  buttonContainer.style.cssText = `
    margin: 1rem 0;
    display: flex;
    justify-content: center;
  `;

  // 創建關閉按鈕
  const closeButton = document.createElement('button');
  closeButton.innerHTML = '&times;';
  closeButton.style.cssText = `
    position: absolute;
    top: 1rem;
    right: 1rem;
    background: none;
    border: none;
    font-size: 1.5rem;
    cursor: pointer;
    color: #666;
    width: 30px;
    height: 30px;
    display: flex;
    align-items: center;
    justify-content: center;
    border-radius: 50%;
    transition: all 0.2s;
  `;
  
  closeButton.onmouseover = () => {
    closeButton.style.background = '#f0f0f0';
    closeButton.style.color = '#333';
  };
  
  closeButton.onmouseout = () => {
    closeButton.style.background = 'none';
    closeButton.style.color = '#666';
  };

  closeButton.onclick = closeGoogleLoginPopup;

  // 創建取消按鈕
  const cancelButton = document.createElement('button');
  cancelButton.textContent = '取消';
  cancelButton.style.cssText = `
    margin-top: 1rem;
    padding: 0.5rem 1.5rem;
    background: #f8f9fa;
    border: 1px solid #dee2e6;
    border-radius: 6px;
    cursor: pointer;
    color: #6c757d;
    transition: all 0.2s;
  `;
  
  cancelButton.onmouseover = () => {
    cancelButton.style.background = '#e9ecef';
  };
  
  cancelButton.onclick = closeGoogleLoginPopup;

  // 組裝彈出視窗
  popup.appendChild(closeButton);
  popup.appendChild(title);
  popup.appendChild(buttonContainer);
  popup.appendChild(cancelButton);
  overlay.appendChild(popup);

  // 添加 CSS 動畫
  const style = document.createElement('style');
  style.textContent = `
    @keyframes fadeIn {
      from { opacity: 0; }
      to { opacity: 1; }
    }
    @keyframes slideIn {
      from { 
        opacity: 0;
        transform: scale(0.9) translateY(-20px);
      }
      to { 
        opacity: 1;
        transform: scale(1) translateY(0);
      }
    }
    @keyframes fadeOut {
      from { opacity: 1; }
      to { opacity: 0; }
    }
  `;
  document.head.appendChild(style);

  // 添加到頁面
  document.body.appendChild(overlay);

  // 點擊遮罩層關閉彈出視窗
  overlay.onclick = (e) => {
    if (e.target === overlay) {
      closeGoogleLoginPopup();
    }
  };

  return popup;
};

// 關閉 Google 登入彈出視窗
const closeGoogleLoginPopup = () => {
  const overlay = document.getElementById('google-login-overlay');
  if (overlay) {
    overlay.style.animation = 'fadeOut 0.3s ease-out';
    setTimeout(() => {
      if (document.body.contains(overlay)) {
        document.body.removeChild(overlay);
      }
    }, 300);
  }
};

// Google 登入回調處理
const handleGoogleCallback = async (response) => {
  console.log('Google Credential Response:', response);
  
  if (!response || !response.credential) {
    showMessage('Google 登入失敗: 無效的認證回應', 'error');
    return;
  }

  try {
    const result = await authStore.handleSocialLogin({
      provider: 'Google',
      idToken: response.credential,
    });

    console.log('Auth Store Social Login Result:', result);

    if (result.success) {
      if (result.needsVerification) {
        showMessage(result.message || '請完成手機驗證以啟用您的帳戶', 'info');
        router.push('/register');
      } else if (result.needsCompletion) {
        showMessage(result.message || '請補全資料以啟用帳戶', 'info');
        router.push('/register');
      } else {
        showMessage('Google 登入成功！', 'success');
        
        // 根據用戶角色導向不同頁面
        if (result.roles && result.roles.includes('RestaurantAdmin')) {
          router.push('/restaurant-admin/dashboard');
        } else {
          router.push('/member/dashboard');
        }
      }
    } else {
      showMessage(`Google 登入失敗: ${result.message}`, 'error');
    }
  } catch (error) {
    console.error('Google login processing error:', error);
    showMessage(`Google 登入處理失敗: ${error.message}`, 'error');
  }
};

const handleForgotPassword = () => {
  router.push('/forgot-password');
};

const handleRegister = () => {
  router.push('/register');
};

onUnmounted(() => {
  if (countdownTimer.value) {
    clearInterval(countdownTimer.value);
  }
});
</script>

<style scoped>
/* 引入外部字體和圖標 */
@import url('https://fonts.googleapis.com/css2?family=Noto+Sans+TC:wght@300;400;500;600;700&display=swap');
@import url('https://cdnjs.cloudflare.com/ajax/libs/font-awesome/6.4.0/css/all.min.css');

* {
  font-family: 'Noto Sans TC', sans-serif;
}

body {
  background: linear-gradient(135deg, #0f1419 0%, #1a2332 50%, #2a3441 100%);
  min-height: 100vh;
  margin: 0;
  padding: 0;
  position: relative;
  overflow-x: hidden;
}

body::before {
  content: '';
  position: fixed;
  top: 0;
  left: 0;
  width: 100%;
  height: 100%;
  background: radial-gradient(circle at 20% 50%, rgba(0, 149, 255, 0.1) 0%, transparent 50%),
    radial-gradient(circle at 80% 20%, rgba(0, 195, 255, 0.1) 0%, transparent 50%),
    radial-gradient(circle at 40% 80%, rgba(0, 149, 255, 0.05) 0%, transparent 50%);
  pointer-events: none;
  z-index: 1;
}

.login-container {
  min-height: 100vh;
  display: flex;
  align-items: flex-start;
  justify-content: center;
  padding: 5rem 1rem 3rem;
  position: relative;
  z-index: 2;
  background: linear-gradient(135deg, #0f1419 0%, #1a2332 50%, #2a3441 100%);
}

.login-card {
  background: rgba(255, 255, 255, 0.98);
  backdrop-filter: blur(20px);
  border-radius: 20px;
  box-shadow:
    0 25px 50px rgba(0, 0, 0, 0.25),
    0 0 0 1px rgba(255, 255, 255, 0.3),
    inset 0 1px 0 rgba(255, 255, 255, 0.4);
  width: 100%;
  max-width: 440px;
  overflow: hidden;
  position: relative;
}

.login-card::before {
  content: '';
  position: absolute;
  top: 0;
  left: 0;
  right: 0;
  height: 4px;
  background: linear-gradient(90deg, #0095ff, #00c3ff, #0095ff);
  background-size: 200% 100%;
  animation: shimmer 2s infinite;
}

@keyframes shimmer {
  0% {
    background-position: -200% 0;
  }

  100% {
    background-position: 200% 0;
  }
}

.card-header {
  background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
  padding: 2.5rem 2rem 2rem;
  text-align: center;
  color: white;
  position: relative;
  overflow: hidden;
}

.card-header::before {
  content: '';
  position: absolute;
  top: -50%;
  left: -50%;
  width: 200%;
  height: 200%;
  background: radial-gradient(circle, rgba(255, 255, 255, 0.1) 0%, transparent 70%);
  animation: rotate 10s linear infinite;
}

@keyframes rotate {
  0% {
    transform: rotate(0deg);
  }

  100% {
    transform: rotate(360deg);
  }
}

.card-header h2 {
  margin: 0;
  font-size: 1.8rem;
  font-weight: 600;
  position: relative;
  z-index: 1;
}

.card-header p {
  margin: 0.5rem 0 0;
  opacity: 0.9;
  font-size: 0.95rem;
  position: relative;
  z-index: 1;
}

.card-body {
  padding: 2.5rem;
  background: linear-gradient(180deg, rgba(255, 255, 255, 1) 0%, rgba(248, 250, 252, 1) 100%);
}

.form-group {
  margin-bottom: 1.5rem;
}

.form-label {
  font-weight: 500;
  color: #2c3e50;
  margin-bottom: 0.5rem;
  font-size: 0.95rem;
}

.form-control {
  border: 2px solid #e2e8f0;
  border-radius: 12px;
  padding: 0.875rem 1.25rem;
  font-size: 0.95rem;
  transition: all 0.3s cubic-bezier(0.4, 0, 0.2, 1);
  background: rgba(255, 255, 255, 0.8);
  backdrop-filter: blur(10px);
}

.form-control:focus {
  border-color: #667eea;
  box-shadow:
    0 0 0 3px rgba(102, 126, 234, 0.1),
    0 4px 12px rgba(102, 126, 234, 0.15);
  background: rgba(255, 255, 255, 0.95);
  transform: translateY(-1px);
}

.input-group {
  position: relative;
}

.input-group-text {
  background: linear-gradient(135deg, rgba(255, 255, 255, 0.9), rgba(248, 250, 252, 0.9));
  border: 2px solid #e2e8f0;
  border-right: none;
  border-radius: 12px 0 0 12px;
  color: #64748b;
  display: flex;
  align-items: center;
  justify-content: center;
  padding: 0.875rem 1.25rem;
  min-width: 55px;
  font-size: 1.3rem;
  line-height: 1;
  backdrop-filter: blur(10px);
}

.input-group .form-control {
  border-left: none;
  border-radius: 0;
}

.input-group .form-control:last-child {
  border-radius: 0 12px 12px 0;
}

.input-group:focus-within .input-group-text {
  border-color: #667eea;
  background: linear-gradient(135deg, rgba(255, 255, 255, 0.95), rgba(248, 250, 252, 0.95));
  transform: translateY(-1px);
}

.btn-primary {
  background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
  border: none;
  border-radius: 12px;
  padding: 1rem 2rem;
  font-weight: 600;
  font-size: 1rem;
  transition: all 0.3s cubic-bezier(0.4, 0, 0.2, 1);
  position: relative;
  overflow: hidden;
  box-shadow: 0 4px 15px rgba(102, 126, 234, 0.4);
}

.btn-primary::before {
  content: '';
  position: absolute;
  top: 0;
  left: -100%;
  width: 100%;
  height: 100%;
  background: linear-gradient(90deg, transparent, rgba(255, 255, 255, 0.2), transparent);
  transition: left 0.5s;
}

.btn-primary:hover::before {
  left: 100%;
}

.btn-primary:hover {
  transform: translateY(-3px);
  box-shadow: 0 8px 25px rgba(102, 126, 234, 0.5);
  background: linear-gradient(135deg, #5a67d8 0%, #6b46c1 100%);
}

.btn-outline-primary {
  border: 2px solid #0095ff;
  color: #0095ff;
  border-radius: 8px;
  padding: 0.75rem 1.5rem;
  font-weight: 500;
  transition: all 0.3s ease;
  background: transparent;
}

.btn-outline-primary:hover {
  background: #0095ff;
  color: white;
  transform: translateY(-2px);
  box-shadow: 0 8px 20px rgba(0, 149, 255, 0.3);
}

.btn-social {
  border: 2px solid #e8ecef;
  border-radius: 8px;
  padding: 0.75rem;
  transition: all 0.3s ease;
  background: white;
  color: #495057;
  font-weight: 500;
}

.btn-social:hover {
  transform: translateY(-2px);
  box-shadow: 0 8px 20px rgba(0, 0, 0, 0.1);
}

.btn-social.google:hover {
  border-color: #dc3545;
  color: #dc3545;
}

/* 移除 Facebook 相關樣式 */

.radio-group {
  display: flex;
  gap: 1rem;
  background: linear-gradient(135deg, rgba(248, 250, 252, 0.8), rgba(241, 245, 249, 0.8));
  border-radius: 12px;
  padding: 0.75rem;
  margin-bottom: 1.5rem;
  backdrop-filter: blur(10px);
  border: 1px solid rgba(226, 232, 240, 0.5);
}

.radio-option {
  flex: 1;
}

.radio-option input[type="radio"] {
  display: none;
}

.radio-option label {
  display: block;
  padding: 0.75rem 1.25rem;
  border-radius: 8px;
  text-align: center;
  cursor: pointer;
  transition: all 0.3s cubic-bezier(0.4, 0, 0.2, 1);
  font-size: 0.9rem;
  font-weight: 500;
  color: #64748b;
  background: transparent;
}

.radio-option input[type="radio"]:checked+label {
  background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
  color: white;
  box-shadow: 0 4px 12px rgba(102, 126, 234, 0.4);
  transform: translateY(-1px);
}

.verification-input {
  display: flex;
  gap: 0.5rem;
  align-items: center;
}

.verification-input .form-control {
  flex: 1;
}

.countdown-btn {
  white-space: nowrap;
  min-width: 120px;
}

.divider {
  display: flex;
  align-items: center;
  margin: 2rem 0;
  color: #64748b;
  font-size: 0.9rem;
  font-weight: 500;
}

.divider::before,
.divider::after {
  content: '';
  flex: 1;
  height: 1px;
  background: linear-gradient(90deg, transparent, #e2e8f0, transparent);
}

.divider span {
  padding: 0 1.5rem;
  background: rgba(255, 255, 255, 0.8);
  backdrop-filter: blur(10px);
  border-radius: 20px;
}

.footer-links {
  display: flex;
  justify-content: space-between;
  align-items: center;
  margin-top: 2rem;
  padding: 1.5rem 0;
  border-top: 1px solid rgba(226, 232, 240, 0.6);
  background: linear-gradient(135deg, rgba(248, 250, 252, 0.3), rgba(241, 245, 249, 0.3));
  border-radius: 0 0 16px 16px;
  margin-left: -2.5rem;
  margin-right: -2.5rem;
  padding-left: 2.5rem;
  padding-right: 2.5rem;
  backdrop-filter: blur(10px);
}

.footer-links a {
  color: #667eea;
  text-decoration: none;
  font-size: 0.9rem;
  font-weight: 500;
  transition: all 0.3s cubic-bezier(0.4, 0, 0.2, 1);
  padding: 0.75rem 1.25rem;
  border-radius: 10px;
  position: relative;
  overflow: hidden;
}

.footer-links a::before {
  content: '';
  position: absolute;
  top: 0;
  left: -100%;
  width: 100%;
  height: 100%;
  background: linear-gradient(90deg, transparent, rgba(102, 126, 234, 0.1), transparent);
  transition: left 0.5s;
}

.footer-links a:hover::before {
  left: 100%;
}

.footer-links a:hover {
  color: #5a67d8;
  background: rgba(102, 126, 234, 0.08);
  transform: translateY(-2px);
  box-shadow: 0 4px 12px rgba(102, 126, 234, 0.2);
}

.loading-spinner {
  display: inline-block;
  width: 20px;
  height: 20px;
  border: 2px solid #ffffff;
  border-radius: 50%;
  border-top-color: transparent;
  animation: spin 1s ease-in-out infinite;
}

@keyframes spin {
  to {
    transform: rotate(360deg);
  }
}

.fade-in {
  animation: fadeIn 0.5s ease-in-out;
}

@keyframes fadeIn {
  from {
    opacity: 0;
    transform: translateY(20px);
  }

  to {
    opacity: 1;
    transform: translateY(0);
  }
}

.alert {
  padding: 0.75rem 1.25rem;
  margin-bottom: 1rem;
  border: 1px solid transparent;
  border-radius: 0.25rem;
}

.alert-success {
  color: #155724;
  background-color: #d4edda;
  border-color: #c3e6cb;
}

.alert-danger {
  color: #721c24;
  background-color: #f8d7da;
  border-color: #f5c6cb;
}

.alert-warning {
  color: #856404;
  background-color: #fff3cd;
  border-color: #ffeaa7;
}

.alert-info {
  color: #0c5460;
  background-color: #d1ecf1;
  border-color: #bee5eb;
}

/* 置中的提醒訊息 */
.centered-alert {
  top: 50% !important;
  left: 50% !important;
  right: auto !important;
  transform: translate(-50%, -50%) !important;
  z-index: 9999 !important;
  min-width: 300px !important;
  max-width: 500px !important;
  text-align: center !important;
  box-shadow: 0 8px 32px rgba(0, 0, 0, 0.15) !important;
  border-radius: 12px !important;
  font-weight: 500 !important;
  animation: alertFadeIn 0.3s ease-out !important;
}

@keyframes alertFadeIn {
  from {
    opacity: 0;
    transform: translate(-50%, -50%) scale(0.9);
  }
  to {
    opacity: 1;
    transform: translate(-50%, -50%) scale(1);
  }
}

/* 成功提醒特殊樣式 */
.centered-alert.alert-success {
  background: linear-gradient(135deg, #d4edda 0%, #c3e6cb 100%) !important;
  border: 2px solid #28a745 !important;
  color: #155724 !important;
  font-size: 1.1rem !important;
}

/* 錯誤提醒特殊樣式 */
.centered-alert.alert-danger {
  background: linear-gradient(135deg, #f8d7da 0%, #f5c6cb 100%) !important;
  border: 2px solid #dc3545 !important;
  color: #721c24 !important;
}

/* 警告提醒特殊樣式 */
.centered-alert.alert-warning {
  background: linear-gradient(135deg, #fff3cd 0%, #ffeaa7 100%) !important;
  border: 2px solid #ffc107 !important;
  color: #856404 !important;
}

/* 資訊提醒特殊樣式 */
.centered-alert.alert-info {
  background: linear-gradient(135deg, #d1ecf1 0%, #bee5eb 100%) !important;
  border: 2px solid #17a2b8 !important;
  color: #0c5460 !important;
}

.btn-close {
  float: right;
  font-size: 1.5rem;
  font-weight: 700;
  line-height: 1;
  color: #000;
  text-shadow: 0 1px 0 #fff;
  opacity: 0.5;
  background: none;
  border: none;
  padding: 0;
  cursor: pointer;
}

.btn-close:hover {
  opacity: 0.75;
}

.position-fixed {
  position: fixed !important;
}

.w-100 {
  width: 100% !important;
}

.mb-3 {
  margin-bottom: 1rem !important;
}

.me-2 {
  margin-right: 0.5rem !important;
}

.g-2 {
  gap: 0.5rem !important;
}

.row {
  display: flex;
  flex-wrap: wrap;
  margin-right: -0.5rem;
  margin-left: -0.5rem;
}

.col-6 {
  flex: 0 0 auto;
  width: 50%;
}

.col-12 {
  flex: 0 0 auto;
  width: 100%;
}

/* 表單驗證樣式 */
.form-control.is-invalid {
  border-color: #dc3545;
  box-shadow: 0 0 0 0.2rem rgba(220, 53, 69, 0.25);
}

.invalid-feedback {
  display: block;
  width: 100%;
  margin-top: 0.25rem;
  font-size: 0.875rem;
  color: #dc3545;
}

.form-hint {
  margin-top: 0.25rem;
  font-size: 0.8rem;
  color: #6c757d;
  display: flex;
  align-items: center;
  gap: 0.25rem;
}

/* 密碼輸入框包裝器 */
.password-wrapper {
  display: flex;
  align-items: center;
  gap: 8px;
}

.password-wrapper .input-group {
  flex: 1;
}

/* 顯示/隱藏密碼按鈕 */
.show-password-btn {
  background: #ffffff;
  border: 2px solid #dee2e6;
  border-radius: 6px;
  color: #495057;
  cursor: pointer;
  padding: 8px 12px;
  font-size: 1.2rem;
  font-weight: 500;
  transition: all 0.3s ease;
  white-space: nowrap;
  min-width: 45px;
  box-shadow: 0 1px 3px rgba(0, 0, 0, 0.1);
  display: flex;
  align-items: center;
  justify-content: center;
}

.show-password-btn:hover {
  background: #f8f9fa;
  border-color: #adb5bd;
  color: #343a40;
  box-shadow: 0 2px 5px rgba(0, 0, 0, 0.15);
}

.show-password-btn:focus {
  outline: none;
  box-shadow: 0 0 0 2px rgba(0, 149, 255, 0.25);
}

.show-password-btn:active {
  background: #dee2e6;
  transform: translateY(1px);
}

/* 驗證碼按鈕禁用狀態 */
.countdown-btn:disabled {
  opacity: 0.6;
  cursor: not-allowed;
}

/* 社群登入區域美化 */
.social-login-section {
  margin: 1.5rem 0;
  display: flex;
  justify-content: center;
  align-items: center;
}

/* Google登入按鈕 */
.google-login-btn {
  display: flex;
  align-items: center;
  justify-content: center;
  width: 100%;
  max-width: 400px;
  margin: 0 auto;
  padding: 1rem 1.5rem;
  background: #ffffff;
  border: 2px solid #e2e8f0;
  border-radius: 12px;
  color: #374151;
  font-weight: 500;
  font-size: 0.95rem;
  cursor: pointer;
  transition: all 0.3s cubic-bezier(0.4, 0, 0.2, 1);
  box-shadow: 0 2px 8px rgba(0, 0, 0, 0.08);
  gap: 12px;
}

.google-login-btn:hover {
  background: #f8fafc;
  border-color: #cbd5e1;
  transform: translateY(-2px);
  box-shadow: 0 8px 25px rgba(0, 0, 0, 0.12);
}

.google-login-btn:active {
  transform: translateY(0);
  box-shadow: 0 2px 8px rgba(0, 0, 0, 0.08);
}

.google-login-btn .google-icon {
  display: flex;
  align-items: center;
  justify-content: center;
  width: 20px;
  height: 20px;
}

.google-login-btn .google-icon svg {
  width: 20px;
  height: 20px;
}

.google-login-btn span {
  font-weight: 500;
  color: #374151;
}

@media (max-width: 768px) {
  .login-container {
    padding: 3rem 1rem 2rem;
  }

  .card-header {
    padding: 1.5rem 1.5rem 1rem;
  }

  .card-body {
    padding: 1.5rem;
  }

  .footer-links {
    flex-direction: column;
    gap: 1rem;
    text-align: center;
    margin-left: -1.5rem;
    margin-right: -1.5rem;
    padding-left: 1.5rem;
    padding-right: 1.5rem;
  }

  /* 手機版 Google 登入按鈕 */
  .google-login-btn {
    max-width: none;
    width: 100%;
    padding: 1.2rem 1rem;
    font-size: 0.9rem;
  }

  /* 手機版置中提醒 */
  .centered-alert {
    min-width: 280px !important;
    max-width: 90vw !important;
    margin: 0 1rem !important;
    font-size: 1rem !important;
  }

  .centered-alert.alert-success {
    font-size: 1rem !important;
  }
}
</style>