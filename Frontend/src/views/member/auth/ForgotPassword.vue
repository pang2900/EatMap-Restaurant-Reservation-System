
<template>
  <div class="forgot-password-container">
    <el-card class="forgot-password-card">
      <template #header>
        <div class="card-header">
          <h2>忘記密碼</h2>
          <p>請輸入您的手機號碼或信箱以重設密碼。</p>
        </div>
      </template>
      <el-form :model="form" :rules="rules" ref="forgotPasswordForm" label-width="100px">
        <!-- Step 1: 輸入帳號並發送驗證碼 -->
        <template v-if="currentStep === 1">
          <el-form-item label="手機/信箱" prop="account">
            <el-input v-model="form.account" placeholder="請輸入手機號碼或信箱" :prefix-icon="User" />
          </el-form-item>
          <el-form-item>
            <el-button type="primary" @click="sendVerificationCode" :loading="isSendingCode" style="width: 100%;">
              {{ isSendingCode ? `重新發送 (${countdown}s)` : '發送驗證碼' }}
            </el-button>
          </el-form-item>
        </template>

        <!-- Step 2: 輸入驗證碼並驗證 -->
        <template v-if="currentStep === 2">
          <el-form-item label="驗證碼" prop="verificationCode">
            <div style="display: flex; width: 100%;">
              <el-input v-model="form.verificationCode" placeholder="請輸入驗證碼" :prefix-icon="Key" style="flex-grow: 1; margin-right: 10px;" />
              <el-button @click="sendVerificationCode" :disabled="isSendingCode">
                {{ isSendingCode ? `重新發送 (${countdown}s)` : '發送驗證碼' }}
              </el-button>
            </div>
          </el-form-item>
          <el-form-item>
            <el-button type="primary" @click="handleVerifyCode" :loading="loading" style="width: 100%;">驗證</el-button>
          </el-form-item>
        </template>

        <!-- Step 3: 輸入新密碼並重設 -->
        <template v-if="currentStep === 3">
          <el-form-item label="新密碼" prop="newPassword">
            <el-input v-model="form.newPassword" type="password" placeholder="請輸入新密碼" :prefix-icon="Lock" show-password autocomplete="new-password"></el-input>
          </el-form-item>
          <el-form-item label="確認密碼" prop="confirmPassword">
            <el-input v-model="form.confirmPassword" type="password" placeholder="請再次輸入新密碼" :prefix-icon="Lock" show-password autocomplete="new-password"></el-input>
          </el-form-item>
          <el-form-item>
            <el-button type="primary" @click="handleResetPassword" :loading="loading" style="width: 100%;">重設密碼</el-button>
          </el-form-item>
        </template>
      </el-form>
    </el-card>
  </div>
</template>

<script setup>
import { ref, reactive } from 'vue'
import { useRouter } from 'vue-router'
import { ElMessage } from 'element-plus'
import { User, Key, Lock } from '@element-plus/icons-vue'
import { forgotPassword, resetPassword } from '@/api/member' // 移除 verifyResetPasswordCode
import GoogleLoginButton from '@/components/common/auth/GoogleLoginButton.vue'

const router = useRouter()
const forgotPasswordForm = ref(null)
const loading = ref(false)
const isSendingCode = ref(false)
const countdown = ref(60)
let countdownTimer = null
const currentStep = ref(1) // 1: 輸入帳號, 2: 輸入驗證碼, 3: 輸入新密碼

const form = reactive({
  account: '',
  verificationCode: '',
  newPassword: '',
  confirmPassword: ''
})

const validatePass = (rule, value, callback) => {
  if (value === '') {
    callback(new Error('請輸入密碼'))
  } else if (value.length < 6) {
    callback(new Error('密碼至少6個字元'))
  } else {
    if (form.confirmPassword !== '') {
      forgotPasswordForm.value.validateField('confirmPassword')
    }
    callback()
  }
}

const validatePass2 = (rule, value, callback) => {
  if (value === '') {
    callback(new Error('請再次輸入密碼'))
  } else if (value !== form.newPassword) {
    callback(new Error('兩次輸入密碼不一致!'))
  } else {
    callback()
  }
}

const rules = reactive({
  account: [
    { required: true, message: '請輸入手機號碼或信箱', trigger: 'blur' },
    { 
      validator: (rule, value, callback) => {
        if (value.includes('@')) { // 判斷為信箱
          if (!/^[\w.-]+@[\w.-]+\.\w+$/.test(value)) {
            callback(new Error('請輸入有效的信箱地址'))
          } else {
            callback()
          }
        } else { // 判斷為手機號碼
          if (!/^09\d{8}$/.test(value)) {
            callback(new Error('請輸入正確的手機號碼格式'))
          } else {
            callback()
          }
        }
      },
      trigger: 'blur'
    }
  ],
  verificationCode: [
    { required: true, message: '請輸入驗證碼', trigger: 'blur' },
    { len: 6, message: '驗證碼為6位數字', trigger: 'blur' }
  ],
  newPassword: [
    { required: true, validator: validatePass, trigger: 'blur' }
  ],
  confirmPassword: [
    { required: true, validator: validatePass2, trigger: 'blur' }
  ]
})

const sendVerificationCode = async () => {
  if (!form.account) {
    ElMessage.warning('請先輸入手機號碼或信箱')
    return
  }

  try {
    const payload = { EmailOrPhone: form.account };

    await forgotPassword(payload);
    ElMessage.success('驗證碼已發送');
    isSendingCode.value = true;
    countdown.value = 60;
    countdownTimer = setInterval(() => {
      if (countdown.value > 0) {
        countdown.value--;
      } else {
        clearInterval(countdownTimer);
        isSendingCode.value = false;
      }
    }, 1000);
    currentStep.value = 2; // 進入第二階段：輸入驗證碼
  } catch (error) {
    console.error('發送驗證碼錯誤:', error);
    ElMessage.error('發送驗證碼時發生錯誤');
  }
};

const handleVerifyCode = async () => {
  if (!forgotPasswordForm.value) return;

  try {
    // 只驗證 verificationCode 欄位
    await forgotPasswordForm.value.validateField('verificationCode');
    loading.value = true;

    // --- 前端模擬驗證碼檢查 (開發階段使用) ---
    // 假設後端發送的測試驗證碼是 '000000'
    const testVerificationCode = '000000'; 
    if (form.verificationCode !== testVerificationCode) {
      ElMessage.error('驗證碼錯誤，請檢查後再試。');
      return; // 驗證碼不正確，停止流程
    }
    // --- 模擬驗證碼檢查結束 ---

    ElMessage.success('驗證成功！請設定新密碼');
    currentStep.value = 3; // 進入第三階段：設定新密碼

  } catch (error) {
    console.error('驗證碼驗證錯誤:', error);
    ElMessage.error('驗證碼驗證失敗');
  } finally {
    loading.value = false;
  }
};

const handleResetPassword = async () => {
  if (!forgotPasswordForm.value) return
  
  try {
    // 只驗證 newPassword 和 confirmPassword 欄位
    await forgotPasswordForm.value.validateField(['newPassword', 'confirmPassword']);
    loading.value = true

    const payload = {
      Token: form.verificationCode, // 使用驗證碼作為token
      NewPassword: form.newPassword
    };

    await resetPassword(payload);
    ElMessage.success('密碼重設成功，請重新登入');
    router.push('/login');

  } catch (error) {
    console.error('重設密碼錯誤:', error);
    ElMessage.error('重設密碼時發生錯誤');
  } finally {
    loading.value = false;
  }
}
</script>

<style scoped>
.forgot-password-container {
  min-height: 100vh;
  display: flex;
  align-items: center;
  justify-content: center;
  background: linear-gradient(135deg, #f5f5f5 0%, #e0eafc 100%);
}

.forgot-password-card {
  width: 100%;
  max-width: 450px;
  margin: 20px;
}

.card-header {
  text-align: center;
  margin-bottom: 20px;
}

.card-header h2 {
  margin: 0;
  color: #409eff;
}

.card-header p {
  color: #606266;
  font-size: 14px;
}
</style>
