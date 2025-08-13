<script setup>
import { ElButton } from 'element-plus';
import { useRouter } from 'vue-router';

const router = useRouter();

// 方法
const handleRegister = () => {
  router.push('/register');
};

const handleLogin = () => {
  router.push('/login');
};
</script>

<template>
  <div class="auth-benefits">
    <div class="benefits-container">
      <!-- 標題區域 -->
      <div class="benefits-header">
        <h2 class="benefits-title">加入會員，享受更多優惠！</h2>
        <p class="benefits-subtitle">
          註冊成為會員，解鎖專屬功能和優惠，讓您的用餐體驗更加精彩
        </p>
      </div>

      <!-- 會員等級展示 -->
      <div class="membership-levels">
        <h3 class="section-title">會員等級制度</h3>
        <div class="levels-grid">
          <div class="level-card bronze">
            <div class="level-icon">
              <i class="fas fa-medal"></i>
            </div>
            <h4 class="level-name">青銅會員</h4>
            <div class="level-requirement">註冊即可獲得</div>
            <ul class="level-benefits">
              <li>基本預約功能</li>
              <li>積分累積</li>
              <li>生日優惠券</li>
            </ul>
          </div>
          
          <div class="level-card silver">
            <div class="level-icon">
              <i class="fas fa-medal"></i>
            </div>
            <h4 class="level-name">白銀會員</h4>
            <div class="level-requirement">累積 1,000 積分</div>
            <ul class="level-benefits">
              <li>優先預約權</li>
              <li>積分 1.2 倍累積</li>
              <li>專屬優惠活動</li>
              <li>免費取消預約</li>
            </ul>
          </div>
          
          <div class="level-card gold">
            <div class="level-icon">
              <i class="fas fa-crown"></i>
            </div>
            <h4 class="level-name">黃金會員</h4>
            <div class="level-requirement">累積 3,000 積分</div>
            <ul class="level-benefits">
              <li>VIP 預約通道</li>
              <li>積分 1.5 倍累積</li>
              <li>專屬客服服務</li>
              <li>餐廳折扣優惠</li>
              <li>生日免費升級</li>
            </ul>
          </div>
          
          <div class="level-card platinum">
            <div class="level-icon">
              <i class="fas fa-gem"></i>
            </div>
            <h4 class="level-name">白金會員</h4>
            <div class="level-requirement">累積 10,000 積分</div>
            <ul class="level-benefits">
              <li>最高優先級預約</li>
              <li>積分 2 倍累積</li>
              <li>專屬禮賓服務</li>
              <li>高級餐廳優惠</li>
              <li>免費座位升級</li>
              <li>專屬活動邀請</li>
            </ul>
          </div>
        </div>
      </div>

      <!-- 主要功能優惠 -->
      <div class="main-benefits">
        <h3 class="section-title">會員專屬功能</h3>
        <div class="benefits-grid">
          <div class="benefit-card">
            <div class="benefit-icon reservation">
              <i class="fas fa-calendar-check"></i>
            </div>
            <h4 class="benefit-title">線上預約</h4>
            <p class="benefit-description">
              24小時線上預約系統，輕鬆預訂心儀餐廳，支援即時確認和修改
            </p>
            <ul class="benefit-features">
              <li>即時預約確認</li>
              <li>預約提醒通知</li>
              <li>彈性修改取消</li>
            </ul>
          </div>
          
          <div class="benefit-card">
            <div class="benefit-icon favorites">
              <i class="fas fa-heart"></i>
            </div>
            <h4 class="benefit-title">收藏管理</h4>
            <p class="benefit-description">
              建立個人餐廳收藏清單，追蹤喜愛餐廳的最新動態和優惠資訊
            </p>
            <ul class="benefit-features">
              <li>無限收藏餐廳</li>
              <li>收藏餐廳通知</li>
              <li>個人化推薦</li>
            </ul>
          </div>
          
          <div class="benefit-card">
            <div class="benefit-icon points">
              <i class="fas fa-coins"></i>
            </div>
            <h4 class="benefit-title">積分回饋</h4>
            <p class="benefit-description">
              每次用餐都能累積積分，積分可兌換優惠券、免費餐點或升級服務
            </p>
            <ul class="benefit-features">
              <li>用餐積分累積</li>
              <li>評價額外積分</li>
              <li>積分兌換優惠</li>
            </ul>
          </div>
          
          <div class="benefit-card">
            <div class="benefit-icon reviews">
              <i class="fas fa-star"></i>
            </div>
            <h4 class="benefit-title">評價系統</h4>
            <p class="benefit-description">
              分享用餐體驗，幫助其他用戶做出更好的選擇，同時獲得積分獎勵
            </p>
            <ul class="benefit-features">
              <li>撰寫詳細評價</li>
              <li>上傳用餐照片</li>
              <li>評價積分獎勵</li>
            </ul>
          </div>
          
          <div class="benefit-card">
            <div class="benefit-icon notifications">
              <i class="fas fa-bell"></i>
            </div>
            <h4 class="benefit-title">專屬通知</h4>
            <p class="benefit-description">
              接收個人化的餐廳推薦、優惠活動和預約提醒，不錯過任何好康
            </p>
            <ul class="benefit-features">
              <li>個人化推薦</li>
              <li>優惠活動通知</li>
              <li>預約提醒服務</li>
            </ul>
          </div>
          
          <div class="benefit-card">
            <div class="benefit-icon analytics">
              <i class="fas fa-chart-line"></i>
            </div>
            <h4 class="benefit-title">用餐統計</h4>
            <p class="benefit-description">
              追蹤個人用餐習慣和偏好，獲得更精準的餐廳推薦和個人化服務
            </p>
            <ul class="benefit-features">
              <li>用餐歷史記錄</li>
              <li>偏好分析報告</li>
              <li>消費統計圖表</li>
            </ul>
          </div>
        </div>
      </div>

      <!-- 特殊優惠活動 -->
      <div class="special-offers">
        <h3 class="section-title">限時優惠活動</h3>
        <div class="offers-grid">
          <div class="offer-card new-member">
            <div class="offer-badge">新會員專享</div>
            <div class="offer-content">
              <h4 class="offer-title">註冊送 200 積分</h4>
              <p class="offer-description">
                立即註冊成為會員，即可獲得 200 積分歡迎禮，可直接兌換優惠券使用
              </p>
              <div class="offer-validity">有效期限：註冊後 30 天內</div>
            </div>
          </div>
          
          <div class="offer-card first-booking">
            <div class="offer-badge">首次預約</div>
            <div class="offer-content">
              <h4 class="offer-title">首次預約 9 折優惠</h4>
              <p class="offer-description">
                新會員首次透過平台預約用餐，享有 9 折優惠，最高折抵 NT$500
              </p>
              <div class="offer-validity">有效期限：註冊後 60 天內</div>
            </div>
          </div>
          
          <div class="offer-card referral">
            <div class="offer-badge">推薦好友</div>
            <div class="offer-content">
              <h4 class="offer-title">推薦好友雙重獎勵</h4>
              <p class="offer-description">
                成功推薦好友註冊，您和好友都可獲得 100 積分獎勵，無上限累積
              </p>
              <div class="offer-validity">長期有效</div>
            </div>
          </div>
        </div>
      </div>

      <!-- 行動呼籲 -->
      <div class="cta-section">
        <div class="cta-content">
          <h3 class="cta-title">準備好開始您的美食之旅了嗎？</h3>
          <p class="cta-description">
            立即註冊成為會員，享受專屬優惠和便利服務
          </p>
          <div class="cta-actions">
            <el-button type="primary" size="large" @click="handleRegister">
              <i class="fas fa-user-plus me-2"></i>
              立即註冊
            </el-button>
            <el-button size="large" @click="handleLogin">
              <i class="fas fa-sign-in-alt me-2"></i>
              已有帳號？登入
            </el-button>
          </div>
        </div>
      </div>
    </div>
  </div>
</template>

<style scoped>
.auth-benefits {
  background: linear-gradient(135deg, #f5f7fa 0%, #c3cfe2 100%);
  min-height: 100vh;
  padding: 40px 20px;
}

.benefits-container {
  max-width: 1200px;
  margin: 0 auto;
}

.benefits-header {
  text-align: center;
  margin-bottom: 60px;
}

.benefits-title {
  font-size: 42px;
  font-weight: 700;
  color: #333;
  margin-bottom: 16px;
}

.benefits-subtitle {
  font-size: 18px;
  color: #666;
  line-height: 1.6;
  max-width: 600px;
  margin: 0 auto;
}

.section-title {
  font-size: 32px;
  font-weight: 600;
  color: #333;
  text-align: center;
  margin-bottom: 40px;
}

/* 會員等級 */
.membership-levels {
  margin-bottom: 80px;
}

.levels-grid {
  display: grid;
  grid-template-columns: repeat(auto-fit, minmax(280px, 1fr));
  gap: 24px;
}

.level-card {
  background: white;
  border-radius: 16px;
  padding: 32px 24px;
  text-align: center;
  box-shadow: 0 8px 30px rgba(0, 0, 0, 0.1);
  transition: transform 0.3s, box-shadow 0.3s;
  border: 1px solid transparent;
}

.level-card:hover {
  transform: translateY(-10px);
  box-shadow: 0 12px 40px rgba(0, 0, 0, 0.15);
}

.level-icon {
  font-size: 48px;
  margin-bottom: 16px;
}

.level-card.bronze .level-icon { color: #cd7f32; }
.level-card.silver .level-icon { color: #c0c0c0; }
.level-card.gold .level-icon { color: #ffd700; }
.level-card.platinum .level-icon { color: #e5e4e2; }

.level-name {
  font-size: 24px;
  font-weight: 600;
  margin-bottom: 8px;
}

.level-requirement {
  font-size: 14px;
  color: #888;
  margin-bottom: 16px;
}

.level-benefits {
  list-style: none;
  padding: 0;
  margin: 0;
  text-align: left;
}

.level-benefits li {
  margin-bottom: 8px;
  color: #555;
  position: relative;
  padding-left: 20px;
}

.level-benefits li::before {
  content: '\f00c';
  font-family: 'Font Awesome 5 Free';
  font-weight: 900;
  color: #2ecc71;
  position: absolute;
  left: 0;
}

/* 主要功能 */
.main-benefits {
  margin-bottom: 80px;
}

.benefits-grid {
  display: grid;
  grid-template-columns: repeat(auto-fit, minmax(320px, 1fr));
  gap: 24px;
}

.benefit-card {
  background: white;
  border-radius: 16px;
  padding: 32px;
  display: flex;
  flex-direction: column;
  align-items: center;
  text-align: center;
  box-shadow: 0 8px 30px rgba(0, 0, 0, 0.08);
  transition: transform 0.3s, box-shadow 0.3s;
}

.benefit-card:hover {
  transform: translateY(-10px);
  box-shadow: 0 12px 40px rgba(0, 0, 0, 0.12);
}

.benefit-icon {
  width: 80px;
  height: 80px;
  border-radius: 50%;
  display: flex;
  align-items: center;
  justify-content: center;
  font-size: 36px;
  color: white;
  margin-bottom: 24px;
}

.benefit-icon.reservation { background: linear-gradient(45deg, #3498db, #2980b9); }
.benefit-icon.favorites { background: linear-gradient(45deg, #e74c3c, #c0392b); }
.benefit-icon.points { background: linear-gradient(45deg, #f1c40f, #f39c12); }
.benefit-icon.reviews { background: linear-gradient(45deg, #9b59b6, #8e44ad); }
.benefit-icon.notifications { background: linear-gradient(45deg, #1abc9c, #16a085); }
.benefit-icon.analytics { background: linear-gradient(45deg, #34495e, #2c3e50); }

.benefit-title {
  font-size: 22px;
  font-weight: 600;
  margin-bottom: 12px;
}

.benefit-description {
  font-size: 16px;
  color: #666;
  margin-bottom: 20px;
  flex-grow: 1;
}

.benefit-features {
  list-style: none;
  padding: 0;
  margin: 0;
  text-align: left;
  font-size: 14px;
  color: #777;
}

.benefit-features li {
  margin-bottom: 6px;
  position: relative;
  padding-left: 18px;
}

.benefit-features li::before {
  content: '\f058';
  font-family: 'Font Awesome 5 Free';
  font-weight: 900;
  color: #3498db;
  position: absolute;
  left: 0;
}

/* 特殊優惠 */
.special-offers {
  margin-bottom: 80px;
}

.offers-grid {
  display: grid;
  grid-template-columns: repeat(auto-fit, minmax(300px, 1fr));
  gap: 24px;
}

.offer-card {
  background: white;
  border-radius: 16px;
  overflow: hidden;
  box-shadow: 0 8px 30px rgba(0, 0, 0, 0.1);
  position: relative;
  border-left: 5px solid;
}

.offer-card.new-member { border-color: #2ecc71; }
.offer-card.first-booking { border-color: #3498db; }
.offer-card.referral { border-color: #f39c12; }

.offer-badge {
  position: absolute;
  top: 16px;
  right: -1px;
  background-color: inherit;
  border-color: inherit;
  color: white;
  padding: 6px 12px;
  border-radius: 8px 0 0 8px;
  font-weight: 600;
  font-size: 14px;
}

.offer-card.new-member .offer-badge { background-color: #2ecc71; }
.offer-card.first-booking .offer-badge { background-color: #3498db; }
.offer-card.referral .offer-badge { background-color: #f39c12; }

.offer-content {
  padding: 24px;
}

.offer-title {
  font-size: 20px;
  font-weight: 600;
  margin-bottom: 8px;
}

.offer-description {
  font-size: 16px;
  color: #666;
  margin-bottom: 16px;
}

.offer-validity {
  font-size: 14px;
  color: #888;
}

/* 行動呼籲 */
.cta-section {
  background: url('/src/images/heroes_02.jpg') no-repeat center center;
  background-size: cover;
  border-radius: 16px;
  padding: 80px 40px;
  text-align: center;
  position: relative;
  overflow: hidden;
}

.cta-section::before {
  content: '';
  position: absolute;
  top: 0;
  left: 0;
  width: 100%;
  height: 100%;
  background: rgba(0, 0, 0, 0.6);
  z-index: 1;
}

.cta-content {
  position: relative;
  z-index: 2;
}

.cta-title {
  font-size: 36px;
  font-weight: 700;
  color: white;
  margin-bottom: 16px;
}

.cta-description {
  font-size: 18px;
  color: #f0f0f0;
  margin-bottom: 32px;
}

.cta-actions {
  display: flex;
  justify-content: center;
  gap: 16px;
}
</style>
