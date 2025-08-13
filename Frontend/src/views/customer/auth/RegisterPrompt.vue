<template>
  <div class="register-prompt">
    <div class="prompt-container">
      <!-- Header Section -->
      <div class="prompt-header">
        <div class="prompt-icon">
          <i class="fas fa-user-plus"></i>
        </div>
        <h2 class="prompt-title">加入我們的美食社群</h2>
        <p class="prompt-subtitle">註冊成為會員，開啟您的專屬美食之旅</p>
      </div>

      <!-- Benefits Section -->
      <div class="registration-benefits">
        <div class="benefit-highlight">
          <div class="highlight-icon">
            <i class="fas fa-gift"></i>
          </div>
          <div class="highlight-content">
            <h3 class="highlight-title">新會員專享好禮</h3>
            <div class="highlight-offers">
              <div class="offer-item">
                <span class="offer-icon">🎁</span>
                <span class="offer-text">註冊即送 200 積分</span>
              </div>
              <div class="offer-item">
                <span class="offer-icon">💰</span>
                <span class="offer-text">首次預約 9 折優惠</span>
              </div>
              <div class="offer-item">
                <span class="offer-icon">🎂</span>
                <span class="offer-text">生日月專屬優惠券</span>
              </div>
            </div>
          </div>
        </div>

        <!-- Features Preview -->
        <div class="features-preview">
          <h4 class="features-title">會員專屬功能</h4>
          <div class="features-grid">
            <div class="feature-item">
              <div class="feature-icon reservation">
                <i class="fas fa-calendar-check"></i>
              </div>
              <div class="feature-content">
                <h5 class="feature-name">快速預約</h5>
                <p class="feature-desc">24小時線上預約系統</p>
              </div>
            </div>
            <div class="feature-item">
              <div class="feature-icon favorites">
                <i class="fas fa-heart"></i>
              </div>
              <div class="feature-content">
                <h5 class="feature-name">收藏管理</h5>
                <p class="feature-desc">建立個人餐廳清單</p>
              </div>
            </div>
            <div class="feature-item">
              <div class="feature-icon points">
                <i class="fas fa-coins"></i>
              </div>
              <div class="feature-content">
                <h5 class="feature-name">積分回饋</h5>
                <p class="feature-desc">用餐累積積分獎勵</p>
              </div>
            </div>
            <div class="feature-item">
              <div class="feature-icon reviews">
                <i class="fas fa-star"></i>
              </div>
              <div class="feature-content">
                <h5 class="feature-name">評價分享</h5>
                <p class="feature-desc">分享用餐體驗心得</p>
              </div>
            </div>
          </div>
        </div>
      </div>

      <!-- Registration Steps -->
      <div class="registration-preview">
        <h4 class="preview-title">註冊只需 30 秒</h4>
        <div class="registration-steps">
          <div class="step-item">
            <div class="step-number">1</div>
            <div class="step-content">
              <h5 class="step-title">基本資料</h5>
              <p class="step-desc">填寫姓名、電子郵件</p>
            </div>
          </div>
          <div class="step-item">
            <div class="step-number">2</div>
            <div class="step-content">
              <h5 class="step-title">設定密碼</h5>
              <p class="step-desc">建立安全的登入密碼</p>
            </div>
          </div>
          <div class="step-item">
            <div class="step-number">3</div>
            <div class="step-content">
              <h5 class="step-title">完成註冊</h5>
              <p class="step-desc">驗證信箱即可開始使用</p>
            </div>
          </div>
        </div>
      </div>

      <!-- Social Proof -->
      <div class="social-proof">
        <div class="stats-container">
          <div class="stat-item">
            <div class="stat-number">50,000+</div>
            <div class="stat-label">活躍會員</div>
          </div>
          <div class="stat-item">
            <div class="stat-number">1,200+</div>
            <div class="stat-label">合作餐廳</div>
          </div>
          <div class="stat-item">
            <div class="stat-number">4.8</div>
            <div class="stat-label">用戶評分</div>
          </div>
        </div>
        <div class="testimonials">
          <div class="testimonial-item">
            <div class="testimonial-content">"註冊後預約變得超級方便，積分制度也很實用！"</div>
            <div class="testimonial-author">- 王小明，黃金會員</div>
          </div>
        </div>
      </div>

      <!-- Action Buttons -->
      <div class="action-buttons">
        <el-button type="primary" size="large" @click="handleRegister">
          <i class="fas fa-user-plus me-2"></i>
          立即註冊
        </el-button>
        <div class="login-option">
          <span class="login-text">已經有帳號了？</span>
          <el-button type="primary" link @click="handleLogin">立即登入</el-button>
        </div>
      </div>

      <!-- Security Notice -->
      <div class="security-notice">
        <div class="security-items">
          <div class="security-item">
            <i class="fas fa-shield-alt"></i>
            <span>資料加密保護</span>
          </div>
          <div class="security-item">
            <i class="fas fa-user-secret"></i>
            <span>隱私權保障</span>
          </div>
          <div class="security-item">
            <i class="fas fa-lock"></i>
            <span>安全交易環境</span>
          </div>
        </div>
        <p class="privacy-text">
          我們重視您的隱私權，註冊即表示同意我們的
          <a href="/privacy" target="_blank">隱私權政策</a>
          和
          <a href="/terms" target="_blank">服務條款</a>
        </p>
      </div>
    </div>
  </div>
</template>

<script setup>
import { ElButton } from 'element-plus';
import { useRouter } from 'vue-router';

const router = useRouter();

// Emits
const emit = defineEmits(['register', 'login']);

// Methods
const handleRegister = () => {
  emit('register');
  router.push('/register');
};

const handleLogin = () => {
  emit('login');
  router.push('/login');
};
</script>

<style scoped>
.register-prompt {
  background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
  min-height: 100vh;
  padding: 40px 20px;
  display: flex;
  align-items: center;
  justify-content: center;
}

.prompt-container {
  background: white;
  border-radius: 20px;
  padding: 40px;
  max-width: 800px;
  width: 100%;
  box-shadow: 0 20px 60px rgba(0, 0, 0, 0.1);
}

.prompt-header {
  text-align: center;
  margin-bottom: 40px;
}

.prompt-icon {
  font-size: 64px;
  color: #667eea;
  margin-bottom: 20px;
}

.prompt-title {
  font-size: 32px;
  font-weight: 700;
  color: #333;
  margin-bottom: 12px;
}

.prompt-subtitle {
  font-size: 18px;
  color: #666;
  line-height: 1.6;
}

.registration-benefits {
  margin-bottom: 40px;
}

.benefit-highlight {
  background: linear-gradient(135deg, #667eea, #764ba2);
  border-radius: 16px;
  padding: 24px;
  color: white;
  margin-bottom: 32px;
  display: flex;
  align-items: center;
  gap: 20px;
}

.highlight-icon {
  font-size: 48px;
  opacity: 0.9;
}

.highlight-title {
  font-size: 24px;
  font-weight: 600;
  margin-bottom: 16px;
}

.highlight-offers {
  display: flex;
  flex-direction: column;
  gap: 8px;
}

.offer-item {
  display: flex;
  align-items: center;
  gap: 12px;
  font-size: 16px;
}

.offer-icon {
  font-size: 20px;
}

.features-preview {
  margin-bottom: 32px;
}

.features-title {
  font-size: 20px;
  font-weight: 600;
  color: #333;
  margin-bottom: 20px;
  text-align: center;
}

.features-grid {
  display: grid;
  grid-template-columns: repeat(auto-fit, minmax(180px, 1fr));
  gap: 20px;
}

.feature-item {
  display: flex;
  align-items: center;
  gap: 12px;
  padding: 16px;
  background: #f8f9fa;
  border-radius: 12px;
  transition: transform 0.2s ease;
}

.feature-item:hover {
  transform: translateY(-2px);
}

.feature-icon {
  width: 40px;
  height: 40px;
  border-radius: 10px;
  display: flex;
  align-items: center;
  justify-content: center;
  color: white;
  font-size: 18px;
}

.feature-icon.reservation {
  background: #409EFF;
}

.feature-icon.favorites {
  background: #F56C6C;
}

.feature-icon.points {
  background: #E6A23C;
}

.feature-icon.reviews {
  background: #67C23A;
}

.feature-name {
  font-size: 14px;
  font-weight: 600;
  color: #333;
  margin-bottom: 4px;
}

.feature-desc {
  font-size: 12px;
  color: #666;
  margin: 0;
}

.registration-preview {
  margin-bottom: 40px;
}

.preview-title {
  font-size: 20px;
  font-weight: 600;
  color: #333;
  margin-bottom: 20px;
  text-align: center;
}

.registration-steps {
  display: flex;
  justify-content: space-between;
  gap: 20px;
}

.step-item {
  flex: 1;
  display: flex;
  align-items: center;
  gap: 12px;
  padding: 16px;
  background: #f8f9fa;
  border-radius: 12px;
}

.step-number {
  width: 32px;
  height: 32px;
  border-radius: 50%;
  background: #667eea;
  color: white;
  display: flex;
  align-items: center;
  justify-content: center;
  font-weight: 600;
  flex-shrink: 0;
}

.step-title {
  font-size: 14px;
  font-weight: 600;
  color: #333;
  margin-bottom: 4px;
}

.step-desc {
  font-size: 12px;
  color: #666;
  margin: 0;
}

.social-proof {
  margin-bottom: 40px;
}

.stats-container {
  display: flex;
  justify-content: space-around;
  margin-bottom: 24px;
  padding: 20px;
  background: #f8f9fa;
  border-radius: 12px;
}

.stat-item {
  text-align: center;
}

.stat-number {
  font-size: 24px;
  font-weight: 700;
  color: #667eea;
  margin-bottom: 4px;
}

.stat-label {
  font-size: 14px;
  color: #666;
}

.testimonials {
  text-align: center;
}

.testimonial-item {
  padding: 20px;
  background: #f8f9fa;
  border-radius: 12px;
  border-left: 4px solid #667eea;
}

.testimonial-content {
  font-size: 16px;
  color: #333;
  font-style: italic;
  margin-bottom: 8px;
}

.testimonial-author {
  font-size: 14px;
  color: #666;
}

.action-buttons {
  text-align: center;
  margin-bottom: 32px;
}

.action-buttons .el-button {
  width: 200px;
  margin-bottom: 16px;
}

.login-option {
  display: flex;
  align-items: center;
  justify-content: center;
  gap: 8px;
}

.login-text {
  font-size: 14px;
  color: #666;
}

.security-notice {
  text-align: center;
  padding-top: 24px;
  border-top: 1px solid #eee;
}

.security-items {
  display: flex;
  justify-content: center;
  gap: 32px;
  margin-bottom: 16px;
}

.security-item {
  display: flex;
  align-items: center;
  gap: 8px;
  font-size: 14px;
  color: #666;
}

.security-item i {
  color: #67C23A;
}

.privacy-text {
  font-size: 12px;
  color: #999;
  margin: 0;
}

.privacy-text a {
  color: #667eea;
  text-decoration: none;
}

.privacy-text a:hover {
  text-decoration: underline;
}

@media (max-width: 768px) {
  .register-prompt {
    padding: 20px 16px;
  }

  .prompt-container {
    padding: 24px;
  }

  .prompt-title {
    font-size: 24px;
  }

  .benefit-highlight {
    flex-direction: column;
    text-align: center;
  }

  .features-grid {
    grid-template-columns: 1fr;
  }

  .registration-steps {
    flex-direction: column;
  }

  .stats-container {
    flex-direction: column;
    gap: 16px;
  }

  .security-items {
    flex-direction: column;
    gap: 12px;
  }
}
</style>