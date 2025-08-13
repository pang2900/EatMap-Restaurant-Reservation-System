<!-- D:\iSpanProject\EatMap_FrontEnd\src\views\Register.vue -->
<template>
  <div class="register-container">
    <el-card class="register-card">
      <template #header>
        <div class="card-header">
          <h2>{{ authStore.needsVerification ? '請輸入手機驗證碼' : (isSocialFlow ? '完善您的會員資料' : (isFromReservation ? '完成註冊，管理您的預約' : '會員註冊')) }}</h2>
          <p v-if="isFromReservation && !authStore.needsVerification" class="reservation-tip">
            <el-icon><i class="fas fa-calendar-check"></i></el-icon>
            您的預約已成功建立！完成註冊後即可管理預約並享受會員優惠。
          </p>
        </div>
      </template>

      <!-- 驗證碼輸入介面 -->
      <template v-if="authStore.needsVerification">
        <el-form @submit.prevent="handleVerifyCode">
          <p>驗證碼已發送至：{{ authStore.phoneForVerification }}</p>
          <el-form-item label="驗證碼" prop="verificationCode">
            <el-input v-model="verificationCode" placeholder="請輸入驗證碼" :prefix-icon="Key" />
          </el-form-item>
          <el-form-item>
            <el-button type="primary" @click="handleVerifyCode" :loading="loading" style="width: 100%">驗證</el-button>
          </el-form-item>
        </el-form>
      </template>

      <!-- 註冊表單或社群登入補全資料 -->
      <template v-else>
        <el-form :model="form" :rules="rules" ref="registerForm" label-width="80px" @submit.prevent="handleRegister">
          <p v-if="isSocialFlow" class="social-flow-tip">只需一步，即可完成註冊並享受完整會員服務。</p>

          <!-- 補全資料階段 (第三方登入) -->
          <template v-if="isSocialFlow && !showVerificationInput">
            <el-form-item label="暱稱" prop="nickname">
              <el-input v-model="form.nickname" placeholder="請輸入暱稱" :prefix-icon="User" />
            </el-form-item>
            <el-form-item label="手機號碼" prop="phone">
              <el-input v-model="form.phone" placeholder="請輸入手機號碼" :prefix-icon="Phone" />
            </el-form-item>
            <el-form-item>
              <el-button type="primary" @click="handleRegister" :loading="loading || sendCodeLoading" style="width: 100%">
                {{ loading || sendCodeLoading ? '處理中...' : '發送驗證碼' }}
              </el-button>
            </el-form-item>
          </template>

          <!-- 驗證碼輸入階段 (第三方登入) -->
          <template v-else-if="isSocialFlow && showVerificationInput">
            <p>驗證碼已發送至：{{ form.phone }}</p>
            <el-form-item label="驗證碼" prop="verificationCode">
              <el-input v-model="verificationCode" placeholder="請輸入驗證碼" :prefix-icon="Key" />
            </el-form-item>
            <el-form-item>
              <el-button type="primary" @click="handleRegister" :loading="loading" style="width: 100%">
                {{ loading ? '處理中...' : '完成註冊' }}
              </el-button>
            </el-form-item>
          </template>

          <!-- 一般註冊表單 -->
          <template v-else>
            <el-form-item label="手機號碼" prop="phone">
              <el-input v-model="form.phone" placeholder="請輸入手機號碼" :prefix-icon="Phone" />
            </el-form-item>
            <el-form-item label="信箱" prop="email">
              <el-input v-model="form.email" placeholder="請輸入信箱" :prefix-icon="Message" />
            </el-form-item>
            <el-form-item label="暱稱" prop="nickname">
              <el-input v-model="form.nickname" placeholder="請輸入暱稱" :prefix-icon="User" />
            </el-form-item>
            <el-form-item label="密碼" prop="password">
              <el-input v-model="form.password" type="password" placeholder="請輸入密碼" :prefix-icon="Lock" show-password autocomplete="new-password" />
            </el-form-item>
            <el-form-item label="確認密碼" prop="confirmPassword">
              <el-input v-model="form.confirmPassword" type="password" placeholder="請再次輸入密碼" :prefix-icon="Lock" show-password autocomplete="new-password" />
            </el-form-item>
            <el-form-item>
              <el-button type="primary" @click="handleRegister" :loading="loading" style="width: 100%">
                {{ loading ? '處理中...' : '註冊' }}
              </el-button>
            </el-form-item>
          </template>

          <el-form-item>
            <div class="social-login-divider">
              <span>或使用其他方式</span>
            </div>
          </el-form-item>
          <el-form-item>
            <GoogleLoginButton />
          </el-form-item>
          <el-form-item>
            <el-button type="primary" link @click="$router.push('/login')" style="width: 100%">
              已有帳號？登入
            </el-button>
          </el-form-item>
        </el-form>
      </template>
    </el-card>
  </div>
</template>

<script setup>
import { ref, reactive, computed, onMounted } from 'vue';
import { useRouter, useRoute } from 'vue-router';
import { useAuthStore } from '@/stores/auth';
import { ElMessage } from 'element-plus';
import { Phone, Lock, User, Message, Key } from '@element-plus/icons-vue';
import GoogleLoginButton from '@/components/common/auth/GoogleLoginButton.vue';
import { jwtDecode } from 'jwt-decode';
import { sendVerificationCode as apiSendVerificationCode } from '@/api/member'; // 引入發送驗證碼 API

const router = useRouter();
const route = useRoute();
const authStore = useAuthStore();
const registerForm = ref(null);
const loading = ref(false);
const verificationCode = ref(''); // 驗證碼不再預設為000000
const errorMessage = ref('');
const showVerificationInput = ref(false); // 控制驗證碼輸入框顯示
const sendCodeLoading = ref(false); // 發送驗證碼按鈕的 loading 狀態

// 檢查是否來自預約頁面
const isFromReservation = computed(() => route.query.from === 'reservation');

const form = reactive({
  phone: '',
  email: '',
  nickname: '',
  password: '',
  confirmPassword: '',
});

const isSocialFlow = computed(() => authStore.isAwaitingVerification && authStore.tempToken);

onMounted(() => {
  // 處理從預約頁面跳轉過來的情況
  if (route.query.from === 'reservation') {
    if (route.query.phone) {
      form.phone = route.query.phone;
    }
    if (route.query.message) {
      ElMessage.success(route.query.message);
    }
  }
  
  if (isSocialFlow.value && authStore.tempToken) {
    try {
      const decoded = jwtDecode(authStore.tempToken);
      form.nickname = decoded['http://schemas.microsoft.com/ws/2005/05/identity/claims/name'] || '';
      form.email = decoded.email || '';
    } catch (error) {
      console.error('Failed to decode tempToken:', error);
      ElMessage.error('無法讀取您的社群資料，請返回重試。');
    }
  }
});

const validatePass = (rule, value, callback) => {
  if (value === '') {
    callback(new Error('請輸入密碼'));
  } else if (value.length < 6) {
    callback(new Error('密碼至少6個字元'));
  } else {
    if (form.confirmPassword !== '') {
      registerForm.value.validateField('confirmPassword');
    }
    callback();
  }
};

const validatePass2 = (rule, value, callback) => {
  if (value === '') {
    callback(new Error('請再次輸入密碼'));
  } else if (value !== form.password) {
    callback(new Error('兩次輸入密碼不一致!'));
  } else {
    callback();
  }
};

const rules = {
  phone: [
    { required: true, message: '請輸入手機號碼', trigger: 'blur' },
    { pattern: /^09\d{8}$/, message: '請輸入正確的手機號碼格式', trigger: 'blur' },
  ],
  email: [
    { type: 'email', message: '請輸入有效的信箱地址', trigger: ['blur', 'change'] },
  ],
  nickname: [
    { required: true, message: '請輸入暱稱', trigger: 'blur' },
  ],
  password: [
    { required: true, validator: validatePass, trigger: 'blur', when: () => !isSocialFlow.value },
  ],
  confirmPassword: [
    { required: true, validator: validatePass2, trigger: 'blur', when: () => !isSocialFlow.value },
  ],
};

const handleRegister = async () => {
  if (!registerForm.value) return;
  try {
    await registerForm.value.validate();
    loading.value = true;
    let result;

    if (isSocialFlow.value) {
      if (!showVerificationInput.value) {
        // 第三方登入流程 - 第一次提交 (補全資料並發送驗證碼)
        await sendVerificationCode(); // 發送驗證碼
        showVerificationInput.value = true; // 顯示驗證碼輸入框
      } else {
        // 第三方登入流程 - 第二次提交 (提交驗證碼完成註冊)
        result = await authStore.completeSocialRegistration(form.nickname, form.phone, verificationCode.value);
        if (result.success) {
          ElMessage.success(result.message || '註冊成功，已自動登入');
          router.push('/member'); // 導向會員中心
        } else {
          ElMessage.error(result.message || '註冊失敗，請檢查輸入資料');
        }
      }
    } else {
      // 一般註冊流程
      const registerPayload = {
        nickname: form.nickname,
        loginProvider: 'phone',
        providerKey: form.phone,
        password: form.password,
        phoneNumber: form.phone,
        email: form.email,
      };
      result = await authStore.register(registerPayload);
      if (result.success) {
        ElMessage.success(result.message || '註冊成功，請收取驗證碼');
      } else {
        ElMessage.error(result.message || '註冊失敗，請檢查輸入資料');
      }
    }
  } catch (error) {
    console.error('註冊錯誤:', error);
    ElMessage.error(error.message || '發生未知錯誤，請稍後再試');
  } finally {
    loading.value = false;
  }
};

const sendVerificationCode = async () => {
  if (!form.phone) {
    ElMessage.warning('請先輸入手機號碼。');
    return;
  }
  sendCodeLoading.value = true;
  try {
    // 呼叫後端 API 發送驗證碼
    const response = await apiSendVerificationCode({ phoneNumber: form.phone, type: 'phone' });
    if (response.data.success) {
      ElMessage.success('驗證碼已發送，請檢查您的手機。');
    } else {
      ElMessage.error(response.data.message || '發送驗證碼失敗。');
    }
  } catch (error) {
    console.error('發送驗證碼錯誤:', error);
    ElMessage.error(error.response?.data?.message || '發送驗證碼失敗，請稍後再試。');
  } finally {
    sendCodeLoading.value = false;
  }
};

const handleVerifyCode = async () => {
  loading.value = true;
  try {
    await authStore.verifyCode(verificationCode.value);
    ElMessage.success('驗證成功，已自動登入');
    router.push('/member');
  } catch (error) {
    console.error('驗證錯誤:', error);
    ElMessage.error('驗證失敗');
  } finally {
    loading.value = false;
  }
};
</script>

<style scoped>
.register-container {
  min-height: 100vh;
  display: flex;
  align-items: center;
  justify-content: center;
  background: linear-gradient(135deg, #f5f5f5 0%, #e0eafc 100%);
}

.register-card {
  width: 100%;
  max-width: 400px;
  margin: 20px;
}

.card-header {
  text-align: center;
}

.card-header h2 {
  margin: 0;
  color: #409eff;
}

.reservation-tip {
  display: flex;
  align-items: center;
  gap: 8px;
  background-color: #f0f9ff;
  border: 1px solid #bae6fd;
  border-radius: 8px;
  padding: 12px;
  margin-top: 16px;
  color: #0369a1;
  font-size: 14px;
  line-height: 1.5;
}

.social-login-divider {
  display: flex;
  align-items: center;
  justify-content: center;
  margin: 20px 0;
}

.social-login-divider::before,
.social-login-divider::after {
  content: '';
  flex-grow: 1;
  border-top: 1px solid #dcdfe6;
}

.social-login-divider span {
  padding: 0 10px;
  color: #606266;
  font-size: 14px;
}

.social-flow-tip {
  text-align: center;
  color: #606266;
  margin-bottom: 20px;
}
</style>