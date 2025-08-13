<template>
  <div class="login-prompt">
    <div class="prompt-content">
      <div class="prompt-icon">
        <i class="fas fa-user-circle"></i>
      </div>
      
      <h3 class="prompt-title">需要登入才能繼續</h3>
      <p class="prompt-message">
        {{ message || '登入後即可享受完整的餐廳預約和會員服務' }}
      </p>
      
      <div class="benefits-list">
        <div class="benefit-item">
          <i class="fas fa-calendar-check"></i>
          <span>線上預約餐廳</span>
        </div>
        <div class="benefit-item">
          <i class="fas fa-heart"></i>
          <span>收藏喜愛餐廳</span>
        </div>
        <div class="benefit-item">
          <i class="fas fa-star"></i>
          <span>撰寫餐廳評價</span>
        </div>
        <div class="benefit-item">
          <i class="fas fa-coins"></i>
          <span>累積會員積分</span>
        </div>
      </div>
      
      <div class="prompt-actions">
        <el-button type="primary" size="large" @click="handleLogin">
          <i class="fas fa-sign-in-alt me-2"></i>
          立即登入
        </el-button>
        <el-button size="large" @click="handleRegister">
          <i class="fas fa-user-plus me-2"></i>
          註冊新帳號
        </el-button>
      </div>
      
      <div class="guest-option">
        <el-button type="primary" link @click="continueAsGuest" v-if="allowGuest">
          <i class="fas fa-eye me-2"></i>
          以訪客身份繼續瀏覽
        </el-button>
      </div>
    </div>
  </div>
</template>

<script setup>
import { ElButton } from 'element-plus';

// Props
const props = defineProps({
  message: {
    type: String,
    default: ''
  },
  allowGuest: {
    type: Boolean,
    default: false
  }
});

// Emits
const emit = defineEmits(['login', 'register', 'guest']);

// 方法
const handleLogin = () => {
  emit('login');
};

const handleRegister = () => {
  emit('register');
};

const continueAsGuest = () => {
  emit('guest');
};
</script>

<style scoped>
.login-prompt {
  padding: 20px;
}

.prompt-content {
  text-align: center;
  max-width: 400px;
  margin: 0 auto;
}

.prompt-icon {
  font-size: 64px;
  color: #409EFF;
  margin-bottom: 20px;
}

.prompt-title {
  font-size: 24px;
  font-weight: 600;
  color: #333;
  margin-bottom: 12px;
}

.prompt-message {
  font-size: 16px;
  color: #666;
  line-height: 1.5;
  margin-bottom: 24px;
}

.benefits-list {
  display: grid;
  grid-template-columns: 1fr 1fr;
  gap: 16px;
  margin-bottom: 32px;
  text-align: left;
}

.benefit-item {
  display: flex;
  align-items: center;
  gap: 12px;
  padding: 12px;
  background: #f8f9fa;
  border-radius: 8px;
  font-size: 14px;
}

.benefit-item i {
  color: #409EFF;
  width: 16px;
}

.prompt-actions {
  display: flex;
  flex-direction: column;
  gap: 12px;
  margin-bottom: 20px;
}

.prompt-actions .el-button {
  width: 100%;
}

.guest-option {
  padding-top: 16px;
  border-top: 1px solid #eee;
}

@media (max-width: 480px) {
  .benefits-list {
    grid-template-columns: 1fr;
  }
}
</style>