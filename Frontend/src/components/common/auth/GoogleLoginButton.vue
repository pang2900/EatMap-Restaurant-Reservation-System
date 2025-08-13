<template>
  <div>
    <GoogleLogin :callback="handleLoginSuccess" />
  </div>
</template>

<script setup>
import { useAuthStore } from '@/stores/auth';
import { useRouter } from 'vue-router';

const authStore = useAuthStore();
const router = useRouter();

const handleLoginSuccess = async (response) => {
  console.log('Google Credential Response:', response);

  if (!response || !response.credential) {
    console.error('Invalid Google response:', response);
    alert('Google 登入失敗: 無效的認證回應');
    return;
  }

  const idToken = response.credential;

  try {
    const result = await authStore.handleSocialLogin({
      provider: 'Google',
      idToken: idToken,
    });

    console.log('Auth Store Social Login Result:', result);

    if (result.success) {
      if (result.needsVerification) {
        // isTemp = true 的情況，需要手機驗證
        console.log('Login requires phone verification, redirecting to /register');
        alert(result.message || '請完成手機驗證以啟用您的帳戶');
        router.push('/register');
      } else if (result.needsCompletion) {
        // 新社群用戶，需要補全資料
        console.log('New social user, needs to complete registration.');
        router.push('/register'); // 同樣導向註冊頁，它會處理 tempToken
      } else {
        // 正常登入
        console.log('Login successful, redirecting to member dashboard');
        router.push('/member/dashboard');
      }
    } else {
      const errorMessage = result.message || '未知錯誤';
      console.error('Login failed:', errorMessage);
      alert(`Google 登入失敗: ${errorMessage}`);
    }
  } catch (error) {
    console.error('Login failed with exception:', error.message, error.stack);
    alert(`Google 登入失敗: ${error.message || '請稍後再試'}`);
  }
};
</script>

<style scoped>
/* Add any specific styles for the button here if needed */
</style>