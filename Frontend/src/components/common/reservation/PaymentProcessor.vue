<template>
  <div class="payment-processor">
    <!-- 支付處理對話框 -->
    <el-dialog
      v-model="dialogVisible"
      :title="dialogTitle"
      width="500px"
      :close-on-click-modal="false"
      :close-on-press-escape="false"
      :show-close="!processing"
    >
      <div class="payment-content">
        <!-- 處理中狀態 -->
        <div v-if="processing" class="processing-state">
          <el-skeleton :rows="3" animated />
          <div class="processing-text">
            <i class="el-icon-loading"></i>
            <span>{{ processingText }}</span>
          </div>
        </div>
        
        <!-- 支付選項 -->
        <div v-else-if="step === 'options'" class="payment-options">
          <div class="payment-info">
            <h3>預約詳情</h3>
            <div class="info-item">
              <span class="label">餐廳：</span>
              <span class="value">{{ reservation?.restaurantName }}</span>
            </div>
            <div class="info-item">
              <span class="label">日期時間：</span>
              <span class="value">{{ formatDateTime(reservation?.reservationTime) }}</span>
            </div>
            <div class="info-item">
              <span class="label">人數：</span>
              <span class="value">{{ reservation?.partySize }} 人</span>
            </div>
            <div class="info-item payment-amount">
              <span class="label">訂金金額：</span>
              <span class="value">NT$ {{ paymentAmount }}</span>
            </div>
          </div>
          
          <div class="payment-methods">
            <h3>選擇支付方式</h3>
            <el-radio-group v-model="selectedPaymentMethod">
              <el-radio v-for="method in paymentMethods" :key="method.id" :value="method.id">
                {{ method.name }}
              </el-radio>
            </el-radio-group>
          </div>
          
          <div class="payment-actions">
            <el-button @click="cancelPayment">稍後支付</el-button>
            <el-button type="primary" @click="proceedToPayment" :disabled="!selectedPaymentMethod">
              立即支付
            </el-button>
          </div>
        </div>
        
        <!-- 支付結果 -->
        <div v-else-if="step === 'result'" class="payment-result">
          <div v-if="paymentSuccess" class="result-success">
            <el-result
              icon="success"
              title="支付成功"
              sub-title="您的預約訂金已支付成功，預約已確認"
            >
              <template #extra>
                <el-button type="primary" @click="closeDialog">查看預約詳情</el-button>
              </template>
            </el-result>
          </div>
          <div v-else class="result-error">
            <el-result
              icon="error"
              title="支付失敗"
              :sub-title="errorMessage || '處理支付時發生錯誤，請稍後再試'"
            >
              <template #extra>
                <el-button @click="resetPayment">重新嘗試</el-button>
                <el-button type="primary" @click="closeDialog">稍後支付</el-button>
              </template>
            </el-result>
          </div>
        </div>
      </div>
    </el-dialog>
    
    <!-- 支付重定向表單 (隱藏) -->
    <form
      v-if="redirectForm.url"
      ref="redirectForm"
      :action="redirectForm.url"
      method="post"
      target="_blank"
      style="display: none;"
    >
      <input
        v-for="(value, key) in redirectForm.params"
        :key="key"
        type="hidden"
        :name="key"
        :value="value"
      />
    </form>
  </div>
</template>

<script setup>
import { ref, computed, watch, onMounted, onUnmounted, nextTick } from 'vue';
import { useReservationStore } from '@/stores/reservation';

// Props
const props = defineProps({
  reservation: {
    type: Object,
    default: null
  },
  visible: {
    type: Boolean,
    default: false
  }
});

// Emits
const emit = defineEmits(['close', 'payment-success', 'payment-error']);

// Stores
const reservationStore = useReservationStore();

// 響應式狀態
const dialogVisible = ref(false);
const step = ref('options'); // options, result
const processing = ref(false);
const processingText = ref('處理中...');
const paymentSuccess = ref(false);
const errorMessage = ref('');
const selectedPaymentMethod = ref('');
const paymentMethods = ref([
  { id: 'ecpay', name: '綠界支付' },
  { id: 'linepay', name: 'LINE Pay' }
]);
const paymentAmount = ref(0);
const redirectForm = ref({
  url: '',
  params: {}
});
const paymentCheckInterval = ref(null);
const currentPaymentId = ref(null);

// 計算屬性
const dialogTitle = computed(() => {
  if (step.value === 'options') {
    return '支付預約訂金';
  } else if (step.value === 'result') {
    return paymentSuccess.value ? '支付成功' : '支付失敗';
  }
  return '支付處理';
});

// 監聽visible變化
watch(() => props.visible, (newValue) => {
  dialogVisible.value = newValue;
  if (newValue) {
    resetPaymentProcessor();
    loadPaymentMethods();
    calculatePaymentAmount();
  }
});

// 監聽dialogVisible變化
watch(() => dialogVisible.value, (newValue) => {
  if (!newValue) {
    emit('close');
  }
});

// 格式化日期時間
const formatDateTime = (dateTimeString) => {
  if (!dateTimeString) return '';
  const date = new Date(dateTimeString);
  return date.toLocaleString('zh-TW', {
    year: 'numeric',
    month: '2-digit',
    day: '2-digit',
    hour: '2-digit',
    minute: '2-digit'
  });
};

// 重置支付處理器狀態
const resetPaymentProcessor = () => {
  step.value = 'options';
  processing.value = false;
  processingText.value = '處理中...';
  paymentSuccess.value = false;
  errorMessage.value = '';
  selectedPaymentMethod.value = '';
  redirectForm.value = { url: '', params: {} };
  clearPaymentCheckInterval();
};

// 加載支付方式
const loadPaymentMethods = async () => {
  try {
    processing.value = true;
    processingText.value = '載入支付方式...';
    
    // 模擬API調用
    await new Promise(resolve => setTimeout(resolve, 1000));
    
    // 如果只有一種支付方式，自動選擇
    if (paymentMethods.value.length === 1) {
      selectedPaymentMethod.value = paymentMethods.value[0].id;
    }
  } catch (error) {
    console.error('載入支付方式失敗:', error);
    errorMessage.value = '無法載入支付方式，請稍後再試';
    step.value = 'result';
    paymentSuccess.value = false;
  } finally {
    processing.value = false;
  }
};

// 計算支付金額
const calculatePaymentAmount = async () => {
  if (!props.reservation) return;
  
  try {
    // 如果預約已有支付記錄，使用該記錄的金額
    if (props.reservation.payment) {
      paymentAmount.value = props.reservation.payment.amount;
      return;
    }
    
    // 否則計算訂金金額（通常是總金額的10%）
    const estimatedAmount = props.reservation.estimatedAmount || 0;
    if (estimatedAmount > 0) {
      paymentAmount.value = Math.round(estimatedAmount * 0.1); // 10% 訂金
    } else {
      // 預設訂金金額
      paymentAmount.value = 500;
    }
  } catch (error) {
    console.error('計算支付金額失敗:', error);
    paymentAmount.value = 500; // 預設金額
  }
};

// 取消支付
const cancelPayment = () => {
  dialogVisible.value = false;
};

// 繼續支付流程
const proceedToPayment = async () => {
  if (!props.reservation || !selectedPaymentMethod.value) return;
  
  try {
    processing.value = true;
    processingText.value = '創建支付訂單...';
    
    // 創建支付訂單
    const paymentData = {
      reservationId: props.reservation.id,
      amount: paymentAmount.value,
      paymentMethod: selectedPaymentMethod.value
    };
    
    const response = await reservationStore.createPaymentOrder(props.reservation.id, paymentAmount.value);
    
    // 保存支付ID用於後續查詢
    currentPaymentId.value = response.paymentId;
    
    // 準備重定向到綠界支付頁面
    processingText.value = '準備跳轉到支付頁面...';
    
    // 獲取支付URL和參數
    const paymentUrl = response.paymentUrl;
    
    if (!paymentUrl) {
      throw new Error('未獲取到支付URL');
    }
    
    // 如果是直接URL重定向
    if (!response.formParams) {
      window.open(paymentUrl, '_blank');
    } 
    // 如果需要表單提交
    else {
      redirectForm.value = {
        url: paymentUrl,
        params: response.formParams
      };
      
      // 等待DOM更新後提交表單
      await nextTick();
      document.querySelector('form[target="_blank"]').submit();
    }
    
    // 開始定期檢查支付狀態
    startPaymentStatusCheck();
    
  } catch (error) {
    console.error('處理支付失敗:', error);
    processing.value = false;
    step.value = 'result';
    paymentSuccess.value = false;
    errorMessage.value = error.response?.data?.message || '創建支付訂單失敗，請稍後再試';
  }
};

// 開始定期檢查支付狀態
const startPaymentStatusCheck = () => {
  if (!currentPaymentId.value) return;
  
  processingText.value = '等待支付完成...';
  
  // 清除可能存在的舊計時器
  clearPaymentCheckInterval();
  
  // 設置新的計時器，每5秒檢查一次
  paymentCheckInterval.value = setInterval(async () => {
    try {
      // 模擬支付狀態檢查
      // 實際應該調用 API 檢查支付狀態
      const mockSuccess = Math.random() > 0.3; // 70% 成功率
      
      if (mockSuccess) {
        clearPaymentCheckInterval();
        processing.value = false;
        step.value = 'result';
        paymentSuccess.value = true;
        emit('payment-success', { paymentId: currentPaymentId.value });
        
        // 重新獲取預約詳情以更新狀態
        if (props.reservation) {
          await reservationStore.fetchReservationById(props.reservation.id);
        }
      }
      
    } catch (error) {
      console.error('檢查支付狀態失敗:', error);
      // 錯誤時不停止檢查，繼續等待
    }
  }, 5000);
  
  // 30秒後自動停止檢查（避免無限等待）
  setTimeout(() => {
    if (paymentCheckInterval.value) {
      clearPaymentCheckInterval();
      processing.value = false;
      step.value = 'result';
      paymentSuccess.value = false;
      errorMessage.value = '支付超時，請稍後查看支付狀態';
      emit('payment-error', { message: '支付超時' });
    }
  }, 30000);
};

// 清除支付狀態檢查計時器
const clearPaymentCheckInterval = () => {
  if (paymentCheckInterval.value) {
    clearInterval(paymentCheckInterval.value);
    paymentCheckInterval.value = null;
  }
};

// 重置支付流程
const resetPayment = () => {
  resetPaymentProcessor();
};

// 關閉對話框
const closeDialog = () => {
  dialogVisible.value = false;
};

// 組件掛載時
onMounted(() => {
  // 如果初始visible為true，初始化支付處理器
  if (props.visible) {
    resetPaymentProcessor();
    loadPaymentMethods();
    calculatePaymentAmount();
  }
});

// 組件卸載時清除計時器
onUnmounted(() => {
  clearPaymentCheckInterval();
});
</script>

<style scoped>
.payment-processor {
  font-family: 'PingFang TC', 'Microsoft YaHei', sans-serif;
}

.payment-content {
  padding: 10px 0;
}

.processing-state {
  padding: 20px 0;
}

.processing-text {
  display: flex;
  align-items: center;
  justify-content: center;
  margin-top: 20px;
  font-size: 16px;
  color: #606266;
}

.processing-text i {
  margin-right: 8px;
  font-size: 20px;
}

.payment-options {
  display: flex;
  flex-direction: column;
  gap: 24px;
}

.payment-info, .payment-methods {
  border-bottom: 1px solid #ebeef5;
  padding-bottom: 20px;
}

.payment-info h3, .payment-methods h3 {
  margin: 0 0 16px 0;
  font-size: 16px;
  color: #303133;
  font-weight: 600;
}

.info-item {
  margin-bottom: 12px;
  display: flex;
  align-items: center;
}

.label {
  font-weight: 500;
  color: #606266;
  width: 100px;
  flex-shrink: 0;
}

.value {
  color: #303133;
}

.payment-amount {
  margin-top: 16px;
  font-size: 18px;
}

.payment-amount .value {
  color: #f56c6c;
  font-weight: bold;
}

.payment-methods .el-radio-group {
  display: flex;
  flex-direction: column;
  gap: 12px;
}

.payment-actions {
  display: flex;
  justify-content: flex-end;
  gap: 12px;
  margin-top: 20px;
}

.payment-result {
  padding: 20px 0;
}

@media (max-width: 768px) {
  .info-item {
    flex-direction: column;
    align-items: flex-start;
  }
  
  .label {
    width: 100%;
    margin-bottom: 4px;
  }
  
  .payment-actions {
    flex-direction: column;
    gap: 8px;
  }
  
  .payment-actions .el-button {
    width: 100%;
  }
}
</style>