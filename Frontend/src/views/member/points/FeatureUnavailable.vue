<template>
  <div class="feature-unavailable">
    <div class="unavailable-container">
      <div class="unavailable-icon">
        <i class="fas fa-tools"></i>
      </div>
      
      <h2 class="unavailable-title">功能暫時無法使用</h2>
      
      <p class="unavailable-message">
        很抱歉，積分系統目前正在維護中，暫時無法提供服務。
      </p>
      
      <div class="unavailable-details">
        <div class="detail-item">
          <i class="fas fa-clock"></i>
          <span>預計恢復時間：系統升級完成後</span>
        </div>
        <div class="detail-item">
          <i class="fas fa-info-circle"></i>
          <span>您的積分資料將會完整保留</span>
        </div>
      </div>
      
      <div class="unavailable-actions">
        <el-button type="primary" @click="goBack">
          <i class="fas fa-arrow-left"></i>
          返回上一頁
        </el-button>
        <el-button @click="goHome">
          <i class="fas fa-home"></i>
          回到首頁
        </el-button>
      </div>
      
      <div class="contact-info">
        <p>如有任何問題，請聯繫客服：</p>
        <p>
          <i class="fas fa-phone"></i>
          客服電話：02-1234-5678
        </p>
        <p>
          <i class="fas fa-envelope"></i>
          客服信箱：support@eatmap.com
        </p>
      </div>
    </div>
  </div>
</template>

<script setup>
import { useRouter } from 'vue-router'

const router = useRouter()

const goBack = () => {
  router.go(-1)
}

const goHome = () => {
  router.push('/member/dashboard')
}
</script>

<style scoped>
.feature-unavailable {
  min-height: 100vh;
  display: flex;
  align-items: center;
  justify-content: center;
  background: linear-gradient(135deg, #f5f7fa 0%, #c3cfe2 100%);
  padding: 20px;
}

.unavailable-container {
  max-width: 500px;
  text-align: center;
  background: white;
  border-radius: 16px;
  padding: 40px;
  box-shadow: 0 10px 30px rgba(0, 0, 0, 0.1);
}

.unavailable-icon {
  font-size: 64px;
  color: #f39c12;
  margin-bottom: 24px;
}

.unavailable-title {
  font-size: 28px;
  font-weight: 600;
  color: #2c3e50;
  margin-bottom: 16px;
}

.unavailable-message {
  font-size: 16px;
  color: #7f8c8d;
  line-height: 1.6;
  margin-bottom: 32px;
}

.unavailable-details {
  background: #f8f9fa;
  border-radius: 8px;
  padding: 20px;
  margin-bottom: 32px;
}

.detail-item {
  display: flex;
  align-items: center;
  justify-content: center;
  gap: 8px;
  margin-bottom: 12px;
  font-size: 14px;
  color: #5a6c7d;
}

.detail-item:last-child {
  margin-bottom: 0;
}

.detail-item i {
  color: #3498db;
  width: 16px;
}

.unavailable-actions {
  display: flex;
  gap: 12px;
  justify-content: center;
  margin-bottom: 32px;
}

.unavailable-actions .el-button {
  padding: 12px 24px;
  font-size: 14px;
}

.contact-info {
  border-top: 1px solid #eee;
  padding-top: 24px;
  font-size: 14px;
  color: #7f8c8d;
}

.contact-info p {
  margin: 8px 0;
  display: flex;
  align-items: center;
  justify-content: center;
  gap: 8px;
}

.contact-info i {
  color: #3498db;
  width: 16px;
}

@media (max-width: 768px) {
  .unavailable-container {
    padding: 24px;
    margin: 0 16px;
  }
  
  .unavailable-title {
    font-size: 24px;
  }
  
  .unavailable-actions {
    flex-direction: column;
  }
  
  .unavailable-actions .el-button {
    width: 100%;
  }
}
</style>