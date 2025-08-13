<template>
  <div class="reservation-container">
    <div v-if="pageLoading" class="loading-container">
      <el-skeleton :rows="6" animated />
    </div>

    <div v-else-if="restaurant">
      <ReservationForm :restaurantId="restaurantId" :restaurant="restaurant" :initialData="initialFormData"
        @submit="handleReservationSubmit" />
    </div>

    <div v-else class="loading-container">
      <el-skeleton :rows="6" animated />
      <p class="text-center mt-3">正在載入餐廳資訊...</p>
    </div>

    <!-- 通知預覽 -->
    <div v-if="showNotificationPreview" class="notification-overlay">
      <NotificationPreview v-if="notificationData" :type="notificationData.type" :message="notificationData.message"
        :reservation-details="notificationData.reservationDetails" :additional-info="notificationData.additionalInfo" />
      <div class="redirect-info">
        <el-text type="info">3秒後將自動跳轉...</el-text>
      </div>
    </div>

    <!-- 支付選項對話框 (暫時禁用) -->
    <!--
    <el-dialog
      v-model="showPaymentDialog"
      title="預約訂金支付"
      width="90%"
      max-width="500px"
      center
    >
      <div class="payment-dialog-content">
        <p>為確保您的預約，需支付10%訂金（約 {{ depositAmount }} 元）。</p>
        <p>請選擇支付方式：</p>
        
        <div class="payment-options">
          <el-button type="primary" @click="handlePayNow" :loading="paymentLoading">
            立即支付
          </el-button>
          <el-button @click="handlePayLater">稍後支付</el-button>
        </div>
        
        <div class="payment-note">
          <p>
            <el-icon><InfoFilled /></el-icon>
            您也可以稍後在「我的預約」頁面中完成支付。
          </p>
        </div>
      </div>
    </el-dialog>
    -->

    <!-- 預約後選擇對話框 -->
    <el-dialog v-model="showPostReservationDialog" title="預約成功！" width="90%" max-width="500px" center
      :close-on-click-modal="false" :close-on-press-escape="false" :show-close="false">
      <div class="post-reservation-content">
        <div class="success-icon">
          <el-icon size="48" color="#67C23A">
            <i class="fas fa-check-circle"></i>
          </el-icon>
        </div>

        <h3 class="success-title">您的預約已成功建立！</h3>

        <div class="reservation-summary" v-if="currentReservation && restaurant">
          <p><strong>餐廳：</strong>{{ restaurant.name }}</p>
          <p><strong>時間：</strong>{{ currentReservation.reservationDate }} {{ currentReservation.reservationTime }}</p>
          <p><strong>人數：</strong>{{ currentReservation.partySize }} 人</p>
        </div>

        <div class="temp-account-info">
          <p class="info-text">
            <el-icon>
              <InfoFilled />
            </el-icon>
            我們已為您建立臨時帳戶，您可以選擇：
          </p>
        </div>

        <div class="action-buttons">
          <el-button type="primary" size="large" @click="handleCompleteRegistration" class="action-btn">
            <i class="fas fa-user-plus me-2"></i>
            完成註冊
          </el-button>

          <el-button type="success" size="large" @click="handleViewReservation" class="action-btn"
            v-if="currentReservation">
            <i class="fas fa-calendar-check me-2"></i>
            查看我的預約
          </el-button>

          <el-button size="large" @click="handleGoHome" class="action-btn">
            <i class="fas fa-home me-2"></i>
            回到首頁
          </el-button>
        </div>

        <div class="benefits-info">
          <p class="benefits-text">
            完成註冊後您將享有：會員積分、預約管理、專屬優惠等更多服務！
          </p>
        </div>
      </div>
    </el-dialog>

    <!-- 預約查看對話框 -->
    <el-dialog v-model="showReservationViewDialog" title="您的預約詳情" width="80%" max-width="400px" center>
      <div class="reservation-view-content" v-if="currentReservation && restaurant">
        <div class="reservation-header">
          <div class="status-badge success">
            <i class="fas fa-check-circle"></i>
            預約成功
          </div>
        </div>

        <div class="reservation-details">
          <div class="detail-section">
            <h4 class="section-title">
              <i class="fas fa-utensils me-2"></i>
              餐廳資訊
            </h4>
            <div class="detail-item">
              <span class="label">餐廳名稱：</span>
              <span class="value">{{ restaurant.name }}</span>
            </div>
            <div class="detail-item" v-if="restaurant.address">
              <span class="label">餐廳地址：</span>
              <span class="value">{{ restaurant.address }}</span>
            </div>
            <div class="detail-item" v-if="restaurant.phone">
              <span class="label">餐廳電話：</span>
              <span class="value">{{ restaurant.phone }}</span>
            </div>
          </div>

          <div class="detail-section">
            <h4 class="section-title">
              <i class="fas fa-calendar-alt me-2"></i>
              預約資訊
            </h4>
            <div class="detail-item">
              <span class="label">預約日期：</span>
              <span class="value highlight">{{ currentReservation.reservationDate }}</span>
            </div>
            <div class="detail-item">
              <span class="label">預約時間：</span>
              <span class="value highlight">{{ currentReservation.reservationTime }}</span>
            </div>
            <div class="detail-item">
              <span class="label">用餐人數：</span>
              <span class="value">{{ currentReservation.partySize }} 人</span>
            </div>
            <div class="detail-item" v-if="currentReservation.specialRequests">
              <span class="label">特殊需求：</span>
              <span class="value">{{ currentReservation.specialRequests }}</span>
            </div>
          </div>

          <div class="detail-section">
            <h4 class="section-title">
              <i class="fas fa-user me-2"></i>
              聯絡資訊
            </h4>
            <div class="detail-item">
              <span class="label">聯絡人：</span>
              <span class="value">{{ currentReservation.nickname }}</span>
            </div>
            <div class="detail-item">
              <span class="label">聯絡電話：</span>
              <span class="value">{{ currentReservation.phoneNumber }}</span>
            </div>
          </div>
        </div>

        <div class="important-notice">
          <div class="notice-header">
            <i class="fas fa-exclamation-triangle"></i>
            重要提醒
          </div>
          <ul class="notice-list">
            <li>請準時到達餐廳，遲到超過15分鐘可能會取消預約</li>
            <li>如需修改或取消預約，請提前24小時聯絡餐廳</li>
            <li>完成註冊後可在線上管理您的所有預約</li>
          </ul>
        </div>

        <div class="screenshot-reminder">
          <div class="reminder-header">
            <i class="fas fa-camera"></i>
            貼心小提醒
          </div>
          <div class="reminder-content">
            <p><strong>建議您截圖保存此預約資訊！</strong></p>
            <p>由於您使用的是臨時帳戶，建議截圖保存預約詳情，以便到店時出示。</p>
            <div class="screenshot-tips">
              <div class="tip-item">
                <i class="fas fa-mobile-alt"></i>
                <span>手機：同時按住電源鍵 + 音量下鍵</span>
              </div>
              <div class="tip-item">
                <i class="fas fa-desktop"></i>
                <span>電腦：按 Ctrl + Shift + S 或使用截圖工具</span>
              </div>
            </div>
          </div>
        </div>

        <div class="temp-account-reminder">
          <div class="reminder-content">
            <i class="fas fa-info-circle"></i>
            <div class="reminder-text">
              <p><strong>您目前使用的是臨時帳戶</strong></p>
              <p>完成註冊後即可享受會員積分、預約管理、專屬優惠等更多服務！</p>
            </div>
          </div>
        </div>
      </div>

      <template #footer>
        <div class="dialog-footer">
          <div class="footer-left">
            <el-button @click="showScreenshotHelper" type="warning" plain>
              <i class="fas fa-camera me-2"></i>
              截圖助手
            </el-button>
          </div>
          <div class="footer-right">
            <el-button @click="closeReservationView">
              關閉
            </el-button>
            <el-button type="primary" @click="goToRegisterFromView">
              <i class="fas fa-user-plus me-2"></i>
              完成註冊
            </el-button>
            <el-button @click="goToHomeFromView">
              <i class="fas fa-home me-2"></i>
              回到首頁
            </el-button>
          </div>
        </div>
      </template>
    </el-dialog>

    <!-- 截圖助手對話框 -->
    <el-dialog v-model="showScreenshotHelperDialog" title="截圖助手" width="90%" max-width="500px" center>
      <div class="screenshot-helper-content">
        <div class="helper-icon">
          <i class="fas fa-camera" style="font-size: 48px; color: #fb923c;"></i>
        </div>

        <h3 class="helper-title">準備截圖您的預約資訊</h3>

        <div class="helper-instructions">
          <div class="instruction-item">
            <div class="step-number">1</div>
            <div class="step-content">
              <h4>準備截圖工具</h4>
              <p>確保您知道如何在您的設備上截圖</p>
            </div>
          </div>

          <div class="instruction-item">
            <div class="step-number">2</div>
            <div class="step-content">
              <h4>點擊開始倒計時</h4>
              <p>我們會給您3秒時間準備截圖</p>
            </div>
          </div>

          <div class="instruction-item">
            <div class="step-number">3</div>
            <div class="step-content">
              <h4>執行截圖</h4>
              <p>倒計時結束後立即截圖保存預約資訊</p>
            </div>
          </div>
        </div>

        <div class="screenshot-shortcuts">
          <h4>常用截圖快捷鍵：</h4>
          <div class="shortcut-list">
            <div class="shortcut-item">
              <i class="fab fa-windows"></i>
              <span><strong>Windows:</strong> Win + Shift + S</span>
            </div>
            <div class="shortcut-item">
              <i class="fab fa-apple"></i>
              <span><strong>Mac:</strong> Cmd + Shift + 4</span>
            </div>
            <div class="shortcut-item">
              <i class="fas fa-mobile-alt"></i>
              <span><strong>手機:</strong> 電源鍵 + 音量下鍵</span>
            </div>
          </div>
        </div>
      </div>

      <template #footer>
        <div class="helper-footer">
          <el-button @click="closeScreenshotHelper">
            取消
          </el-button>
          <el-button type="primary" @click="startScreenshotCountdown">
            <i class="fas fa-stopwatch me-2"></i>
            開始倒計時
          </el-button>
        </div>
      </template>
    </el-dialog>
  </div>
</template>

<script setup>
import { ref, computed, onMounted } from 'vue';
import { useRoute, useRouter } from 'vue-router';
import { ElMessage } from 'element-plus';
import { useAuthStore } from '@/stores/auth';
import { useReservationStore } from '@/stores/reservation';
import { handleError } from '@/utils/errorHandler';
import { InfoFilled } from '@element-plus/icons-vue';
import { fetchRestaurant } from '@/api/restaurant';
import NotificationPreview from '@/components/common/notifications/NotificationPreview.vue';
import ReservationForm from '@/components/common/reservation/ReservationForm.vue';

const route = useRoute();
const router = useRouter();
const authStore = useAuthStore();
const reservationStore = useReservationStore();

// 狀態
const pageLoading = ref(true);
const paymentLoading = ref(false);
const showNotificationPreview = ref(false);
const showPaymentDialog = ref(false);
const showPostReservationDialog = ref(false);
const showReservationViewDialog = ref(false);
const showScreenshotHelperDialog = ref(false);
const restaurant = ref(null);
const notificationData = ref(null);
const currentReservation = ref(null);
const restaurantId = computed(() => {
  const id = route.params.restaurantId;
  console.log('Reservation.vue - restaurantId from route:', id, typeof id);
  return id;
});

// 初始表單數據
const initialFormData = computed(() => {
  // 從URL查詢參數獲取初始值
  const { date, time, guests } = route.query;

  const data = {
    reservationDate: date || '',
    reservationTime: time || '',
    partySize: guests ? parseInt(guests) : 2,
    contactPhone: authStore.user?.phone || '',
    specialRequests: ''
  };

  console.log('Initial form data:', data);
  console.log('Route query:', route.query);

  return data;
});

// 計算訂金金額（假設每人平均消費500元，訂金為10%）
const depositAmount = computed(() => {
  if (!currentReservation.value) return 0;
  const estimatedAmount = currentReservation.value.partySize * 500;
  return Math.round(estimatedAmount * 0.1);
});

// 處理預約提交
const handleReservationSubmit = async (reservationData) => {
  try {
    // 驗證必要資料
    if (!reservationData.contactPhone || reservationData.contactPhone.trim() === '') {
      ElMessage.error('請輸入聯絡電話');
      return;
    }

    if (!authStore.isAuthenticated && (!reservationData.contactName || reservationData.contactName.trim() === '')) {
      ElMessage.error('請輸入聯絡人姓名');
      return;
    }

    // 準備統一預約資料
    const unifiedReservationData = {
      restaurantId: parseInt(reservationData.restaurantId), // 確保是數字
      reservationDate: reservationData.date,
      reservationTime: reservationData.time,
      partySize: reservationData.partySize,
      specialRequests: reservationData.specialRequests || '',
      // 根據登入狀態使用不同的欄位名稱
      ...(authStore.isAuthenticated
        ? {
          contactPhone: reservationData.contactPhone, // 已登入用戶使用 contactPhone
          nickname: reservationData.contactName       // 臨時：也發送 nickname 以防後端識別失敗
        }
        : {
          phoneNumber: reservationData.contactPhone,  // 未登入用戶使用 phoneNumber
          nickname: reservationData.contactName       // 未登入用戶使用 nickname
        }
      )
    };

    console.log('提交預約資料:', unifiedReservationData);

    // 調用統一預約 API
    const response = await reservationStore.createUnifiedReservation(unifiedReservationData);

    // 設定當前預約資料
    currentReservation.value = response.data;

    console.log('預約建立成功:', response);

    // 如果是新建立的臨時會員且有 tempToken，更新認證狀態
    if (response.data.isNewMember && response.data.tempToken) {
      // 儲存臨時 token 到 localStorage (API 層已處理)
      // 可以選擇性地更新 authStore 狀態，讓用戶可以查看預約
      console.log('臨時會員建立成功，token 已儲存');
    }

    // 顯示成功通知
    showReservationSuccessNotification();

  } catch (error) {
    console.error('預約建立失敗:', error);
    handleError(error, '建立預約');

    // 顯示錯誤訊息
    ElMessage.error(error.userMessage || error.message || '預約建立失敗，請稍後再試');
  }
};

// 處理立即支付 (暫時禁用)
const handlePayNow = async () => {
  ElMessage.info('支付功能目前正在維護中，您的預約已成功建立。');
  // if (!currentReservation.value || !currentReservation.value.id) {
  //   ElMessage.error('預約資訊不完整，無法處理支付');
  //   return;
  // }

  // try {
  //   paymentLoading.value = true;

  //   // 計算預估消費金額（假設每人平均消費500元）
  //   const estimatedAmount = currentReservation.value.partySize * 500;

  //   // 建立付款訂單
  //   const paymentResponse = await createPaymentOrder({
  //     reservationId: currentReservation.value.id,
  //     amount: estimatedAmount,
  //     returnUrl: `${window.location.origin}/member/reservations`
  //   });

  //   // 如果有付款URL，跳轉到付款頁面
  //   if (paymentResponse.data && paymentResponse.data.paymentUrl) {
  //     window.location.href = paymentResponse.data.paymentUrl;
  //   } else {
  //     ElMessage.error('無法獲取支付連結，請稍後在「我的預約」中進行支付');
  //     showPaymentDialog.value = false;
  //     showPaymentSuccessNotification();
  //   }
  // } catch (error) {
  //   handleError(error, '建立支付訂單');
  //   showPaymentDialog.value = false;
  //   showPaymentErrorNotification();
  // } finally {
  //   paymentLoading.value = false;
  // }
};

// 處理稍後支付
const handlePayLater = () => {
  showPaymentDialog.value = false;
  ElMessage.info('您可以稍後在「我的預約」中完成訂金支付');
  showReservationSuccessNotification();
};

// 顯示預約成功通知
const showReservationSuccessNotification = () => {
  if (!currentReservation.value || !restaurant.value) return;

  showNotificationPreview.value = true;

  // 根據用戶類型顯示不同的訊息
  const isNewMember = currentReservation.value.isNewMember;
  const isExistingMember = currentReservation.value.isExistingMember;

  let additionalInfo = '請記得在用餐前24小時內完成訂金支付，否則預約可能會被取消。';

  if (isNewMember) {
    additionalInfo = '我們已為您建立臨時帳戶，您可以選擇完成註冊以享受更多會員優惠，或繼續瀏覽其他餐廳。';
  } else if (!authStore.isAuthenticated) {
    additionalInfo = '建議您註冊會員以便管理預約和享受會員優惠。';
  }

  notificationData.value = {
    type: 'success',
    message: isNewMember ? '預約成功！已為您建立臨時帳戶' : '您的預約已成功建立！',
    reservationDetails: {
      restaurantName: restaurant.value.name,
      dateTime: `${currentReservation.value.reservationDate} ${currentReservation.value.reservationTime}`,
      partySize: currentReservation.value.partySize,
      specialRequests: currentReservation.value.specialRequests
    },
    additionalInfo
  };

  // 根據用戶類型決定後續行為
  if (authStore.isAuthenticated) {
    // 已登入會員：3秒後跳轉到我的預約
    setTimeout(() => {
      router.push({ name: 'MyReservations' });
    }, 3000);
  } else if (isNewMember) {
    // 新建立的臨時會員：顯示選擇對話框
    setTimeout(() => {
      showPostReservationOptions();
    }, 3000);
  } else {
    // 非會員：3秒後跳轉回餐廳詳情
    setTimeout(() => {
      router.push({ name: 'RestaurantDetailMain', params: { id: restaurantId.value } });
    }, 3000);
  }
};

// 顯示預約後選擇對話框
const showPostReservationOptions = () => {
  showNotificationPreview.value = false;
  showPostReservationDialog.value = true;
};

// 處理完成註冊選擇
const handleCompleteRegistration = () => {
  showPostReservationDialog.value = false;
  // 跳轉到註冊頁面，並帶上預約成功的提示
  router.push({
    name: 'Register',
    query: {
      from: 'reservation',
      phone: currentReservation.value?.phoneNumber,
      message: '完成註冊後即可管理您的預約並享受會員優惠！'
    }
  });
};

// 處理回到首頁選擇
const handleGoHome = () => {
  showPostReservationDialog.value = false;
  router.push({ name: 'Home' });
};

// 處理查看預約選擇（顯示預約詳情表單）
const handleViewReservation = () => {
  showPostReservationDialog.value = false;
  // 顯示預約查看表單，不跳轉頁面
  if (currentReservation.value) {
    showReservationViewDialog.value = true;
  } else {
    ElMessage.info('無法載入預約資訊，請先完成註冊');
    handleCompleteRegistration();
  }
};

// 關閉預約查看表單
const closeReservationView = () => {
  showReservationViewDialog.value = false;
};

// 從預約查看表單跳轉到註冊
const goToRegisterFromView = () => {
  showReservationViewDialog.value = false;
  handleCompleteRegistration();
};

// 從預約查看表單回到首頁
const goToHomeFromView = () => {
  showReservationViewDialog.value = false;
  handleGoHome();
};

// 顯示截圖助手
const showScreenshotHelper = () => {
  showScreenshotHelperDialog.value = true;
};

// 關閉截圖助手
const closeScreenshotHelper = () => {
  showScreenshotHelperDialog.value = false;
};

// 開始截圖倒計時
const startScreenshotCountdown = () => {
  showScreenshotHelperDialog.value = false;

  // 給用戶3秒時間準備
  let countdown = 3;
  const countdownInterval = setInterval(() => {
    if (countdown > 0) {
      ElMessage.info(`截圖倒計時：${countdown} 秒`);
      countdown--;
    } else {
      clearInterval(countdownInterval);
      ElMessage.success('現在可以截圖了！請使用您設備的截圖功能');

      // 可選：閃爍效果提醒用戶
      document.body.style.animation = 'flash 0.5s ease-in-out 2';
      setTimeout(() => {
        document.body.style.animation = '';
      }, 1000);
    }
  }, 1000);
};

// 顯示支付成功通知
const showPaymentSuccessNotification = () => {
  if (!currentReservation.value || !restaurant.value) return;

  showNotificationPreview.value = true;
  notificationData.value = {
    type: 'success',
    message: '您的預約訂金已成功支付！',
    reservationDetails: {
      restaurantName: restaurant.value.name,
      dateTime: `${currentReservation.value.reservationDate} ${currentReservation.value.reservationTime}`,
      partySize: currentReservation.value.partySize,
      specialRequests: currentReservation.value.specialRequests
    },
    additionalInfo: '您的預約已確認，期待您的光臨！'
  };

  // 3秒後自動跳轉
  setTimeout(() => {
    router.push({ name: 'MyReservations' });
  }, 3000);
};

// 顯示支付錯誤通知
const showPaymentErrorNotification = () => {
  if (!currentReservation.value || !restaurant.value) return;

  showNotificationPreview.value = true;
  notificationData.value = {
    type: 'warning',
    message: '支付處理過程中發生錯誤',
    reservationDetails: {
      restaurantName: restaurant.value.name,
      dateTime: `${currentReservation.value.reservationDate} ${currentReservation.value.reservationTime}`,
      partySize: currentReservation.value.partySize,
      specialRequests: currentReservation.value.specialRequests
    },
    additionalInfo: '您的預約已建立，但訂金支付未完成。您可以稍後在「我的預約」中再次嘗試支付。'
  };

  // 3秒後自動跳轉
  setTimeout(() => {
    router.push({ name: 'MyReservations' });
  }, 3000);
};

// 載入餐廳資訊
onMounted(async () => {
  console.log('Reservation.vue - onMounted, restaurantId:', restaurantId.value);

  if (restaurantId.value) {
    try {
      console.log('Reservation.vue - 開始載入餐廳資訊');
      const response = await fetchRestaurant(restaurantId.value);
      restaurant.value = response.data;
      console.log('Reservation.vue - 餐廳資訊載入成功:', restaurant.value);
    } catch (error) {
      console.error('Reservation.vue - 載入餐廳資訊失敗:', error);
      handleError(error, '載入餐廳資訊');
      ElMessage.error('載入餐廳資訊失敗，請稍後再試');
      router.back(); // 載入失敗則返回上一頁
    } finally {
      pageLoading.value = false;
    }
  } else {
    console.error('Reservation.vue - 缺少餐廳ID');
    ElMessage.error('缺少餐廳ID，無法載入預約頁面');
    router.back(); // 缺少ID則返回上一頁
    pageLoading.value = false;
  }
});

</script>

<style scoped>
.reservation-container {
  min-height: 100vh;
  display: flex;
  align-items: center;
  justify-content: center;
  padding: 70px;
}

.reservation-card {
  width: 100%;
  max-width: 500px;
}

.deposit-info {
  background-color: #f0f8ff;
  border-left: 4px solid #409eff;
  padding: 10px 15px;
  margin-bottom: 20px;
  font-size: 14px;
}

.notification-overlay {
  position: fixed;
  top: 0;
  left: 0;
  right: 0;
  bottom: 0;
  background-color: rgba(0, 0, 0, 0.5);
  display: flex;
  flex-direction: column;
  align-items: center;
  justify-content: center;
  z-index: 2000;
  padding: 20px;
}

.redirect-info {
  margin-top: 20px;
  text-align: center;
  color: white;
}

/* 預約後選擇對話框樣式 */
.post-reservation-content {
  text-align: center;
  padding: 20px;
}

.success-icon {
  margin-bottom: 20px;
}

.success-title {
  color: #67C23A;
  margin-bottom: 20px;
  font-weight: 600;
}

.reservation-summary {
  background-color: #f8f9fa;
  border-radius: 8px;
  padding: 16px;
  margin-bottom: 20px;
  text-align: left;
}

.reservation-summary p {
  margin: 8px 0;
  color: #333;
}

.temp-account-info {
  margin-bottom: 24px;
}

.info-text {
  display: flex;
  align-items: center;
  justify-content: center;
  gap: 8px;
  color: #409eff;
  font-weight: 500;
  margin-bottom: 16px;
}

.action-buttons {
  display: flex;
  flex-direction: column;
  gap: 12px;
  margin-bottom: 20px;
}

.action-btn {
  width: 100%;
  height: 48px;
  font-size: 16px;
  font-weight: 500;
  border-radius: 8px;
  transition: all 0.3s ease;
}

.action-btn:hover {
  transform: translateY(-1px);
  box-shadow: 0 4px 12px rgba(0, 0, 0, 0.15);
}

.benefits-info {
  background-color: #fff7e6;
  border: 1px solid #ffd591;
  border-radius: 8px;
  padding: 12px;
  margin-top: 16px;
}

.benefits-text {
  color: #d48806;
  font-size: 14px;
  margin: 0;
  line-height: 1.5;
}

/* 預約查看對話框樣式 */
.reservation-view-content {
  padding: 12px;
}

.reservation-header {
  text-align: center;
  margin-bottom: 20px;
}

.status-badge {
  display: inline-flex;
  align-items: center;
  gap: 6px;
  padding: 6px 12px;
  border-radius: 16px;
  font-weight: 500;
  font-size: 13px;
}

.status-badge.success {
  background-color: #f0f9ff;
  color: #059669;
  border: 1px solid #a7f3d0;
}

.reservation-details {
  margin-bottom: 20px;
}

.detail-section {
  margin-bottom: 14px;
  padding: 10px;
  background-color: #f8f9fa;
  border-radius: 6px;
}

.section-title {
  display: flex;
  align-items: center;
  color: #374151;
  font-size: 15px;
  font-weight: 600;
  margin-bottom: 10px;
  padding-bottom: 6px;
  border-bottom: 1px solid #e5e7eb;
}

.detail-item {
  display: flex;
  justify-content: space-between;
  align-items: center;
  padding: 6px 0;
  border-bottom: 1px solid #f3f4f6;
}

.detail-item:last-child {
  border-bottom: none;
}

.detail-item .label {
  color: #6b7280;
  font-weight: 500;
  min-width: 100px;
}

.detail-item .value {
  color: #111827;
  font-weight: 500;
  text-align: right;
  flex: 1;
}

.detail-item .value.highlight {
  color: #059669;
  font-weight: 600;
}

.important-notice {
  background-color: #fef3c7;
  border: 1px solid #f59e0b;
  border-radius: 6px;
  padding: 10px;
  margin-bottom: 12px;
}

.notice-header {
  display: flex;
  align-items: center;
  gap: 6px;
  color: #92400e;
  font-weight: 600;
  margin-bottom: 8px;
  font-size: 14px;
}

.notice-list {
  margin: 0;
  padding-left: 16px;
  color: #92400e;
  font-size: 13px;
}

.notice-list li {
  margin-bottom: 6px;
  line-height: 1.4;
}

.screenshot-reminder {
  background-color: #fef7ed;
  border: 1px solid #fb923c;
  border-radius: 6px;
  padding: 10px;
  margin-bottom: 12px;
}

.screenshot-reminder .reminder-header {
  display: flex;
  align-items: center;
  gap: 8px;
  color: #ea580c;
  font-weight: 600;
  margin-bottom: 12px;
  font-size: 16px;
}

.screenshot-reminder .reminder-content p {
  margin: 0 0 8px 0;
  color: #9a3412;
  line-height: 1.4;
  font-size: 13px;
}

.screenshot-tips {
  background-color: #fff7ed;
  border-radius: 4px;
  padding: 8px;
  margin-top: 8px;
}

.tip-item {
  display: flex;
  align-items: center;
  gap: 8px;
  margin-bottom: 6px;
  color: #9a3412;
  font-size: 12px;
}

.tip-item:last-child {
  margin-bottom: 0;
}

.tip-item i {
  color: #fb923c;
  width: 16px;
  text-align: center;
  font-size: 12px;
}

.temp-account-reminder {
  background-color: #eff6ff;
  border: 1px solid #3b82f6;
  border-radius: 6px;
  padding: 10px;
}

.reminder-content {
  display: flex;
  align-items: flex-start;
  gap: 10px;
}

.reminder-content i {
  color: #3b82f6;
  font-size: 16px;
  margin-top: 2px;
}

.reminder-text p {
  margin: 0 0 6px 0;
  color: #1e40af;
  line-height: 1.4;
  font-size: 14px;
}

.reminder-text p:last-child {
  margin-bottom: 0;
}

.dialog-footer {
  display: flex;
  justify-content: space-between;
  align-items: center;
  gap: 12px;
}

.footer-left {
  flex: 0 0 auto;
}

.footer-right {
  display: flex;
  gap: 12px;
}

/* 截圖助手對話框樣式 */
.screenshot-helper-content {
  text-align: center;
  padding: 20px;
}

.helper-icon {
  margin-bottom: 20px;
}

.helper-title {
  color: #374151;
  margin-bottom: 24px;
  font-weight: 600;
}

.helper-instructions {
  text-align: left;
  margin-bottom: 24px;
}

.instruction-item {
  display: flex;
  align-items: flex-start;
  gap: 16px;
  margin-bottom: 20px;
}

.step-number {
  flex-shrink: 0;
  width: 32px;
  height: 32px;
  background-color: #fb923c;
  color: white;
  border-radius: 50%;
  display: flex;
  align-items: center;
  justify-content: center;
  font-weight: 600;
  font-size: 14px;
}

.step-content h4 {
  margin: 0 0 8px 0;
  color: #374151;
  font-size: 16px;
  font-weight: 600;
}

.step-content p {
  margin: 0;
  color: #6b7280;
  line-height: 1.5;
}

.screenshot-shortcuts {
  background-color: #f9fafb;
  border-radius: 8px;
  padding: 16px;
  text-align: left;
}

.screenshot-shortcuts h4 {
  margin: 0 0 12px 0;
  color: #374151;
  font-size: 14px;
  font-weight: 600;
}

.shortcut-list {
  display: flex;
  flex-direction: column;
  gap: 8px;
}

.shortcut-item {
  display: flex;
  align-items: center;
  gap: 12px;
  color: #6b7280;
  font-size: 14px;
}

.shortcut-item i {
  width: 20px;
  text-align: center;
  color: #9ca3af;
}

.helper-footer {
  display: flex;
  justify-content: center;
  gap: 12px;
}

/* 閃爍動畫 */
@keyframes flash {

  0%,
  100% {
    background-color: transparent;
  }

  50% {
    background-color: rgba(251, 146, 60, 0.1);
  }
}

@media (max-width: 768px) {
  .reservation-container {
    padding: 20px;
  }

  .post-reservation-content {
    padding: 16px;
  }

  .action-btn {
    height: 44px;
    font-size: 15px;
  }

  .reservation-view-content {
    padding: 10px;
  }

  .detail-section {
    padding: 8px;
    margin-bottom: 10px;
  }

  .detail-item {
    flex-direction: column;
    align-items: flex-start;
    gap: 2px;
    padding: 4px 0;
  }

  .detail-item .value {
    text-align: left;
  }

  .important-notice,
  .temp-account-reminder,
  .screenshot-reminder {
    padding: 8px;
    margin-bottom: 10px;
  }

  .screenshot-tips {
    padding: 6px;
    margin-top: 6px;
  }

  .tip-item {
    font-size: 11px;
    gap: 6px;
    margin-bottom: 4px;
  }

  .dialog-footer {
    flex-direction: column;
    gap: 16px;
  }

  .footer-left,
  .footer-right {
    width: 100%;
  }

  .footer-right {
    flex-direction: column;
  }

  .dialog-footer .el-button {
    width: 100%;
  }

  .screenshot-helper-content {
    padding: 16px;
  }

  .shortcut-list {
    gap: 12px;
  }

  .shortcut-item {
    flex-direction: column;
    align-items: flex-start;
    gap: 4px;
  }
}
</style>