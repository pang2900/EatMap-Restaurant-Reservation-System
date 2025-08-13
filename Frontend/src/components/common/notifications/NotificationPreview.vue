<template>
  <div class="notification-preview" v-if="visible">
    <el-card class="preview-card" shadow="hover">
      <template #header>
        <div class="preview-header">
          <el-icon class="preview-icon" :class="iconClass">
            <component :is="iconComponent" />
          </el-icon>
          <span class="preview-title">{{ title }}</span>
          <el-button 
            v-if="showCloseButton" 
            class="close-button" 
            link 
            @click="handleClose"
          >
            <el-icon><Close /></el-icon>
          </el-button>
        </div>
      </template>
      
      <div class="preview-content">
        <div class="email-preview">
          <div class="email-header">
            <div class="email-subject">
              <strong>主旨：</strong>{{ emailSubject }}
            </div>
            <div class="email-from">
              <strong>寄件者：</strong>EatMap 預約系統 &lt;noreply@eatmap.com&gt;
            </div>
          </div>
          
          <div class="email-body">
            <div class="greeting">親愛的會員您好，</div>
            <div class="message-content">{{ message }}</div>
            
            <div v-if="reservationDetails" class="reservation-info">
              <h4>預約詳情：</h4>
              <ul>
                <li><strong>餐廳：</strong>{{ reservationDetails.restaurantName }}</li>
                <li><strong>時間：</strong>{{ reservationDetails.dateTime }}</li>
                <li><strong>人數：</strong>{{ reservationDetails.partySize }}人</li>
                <li v-if="reservationDetails.specialRequests">
                  <strong>特殊需求：</strong>{{ reservationDetails.specialRequests }}
                </li>
              </ul>
            </div>
            
            <div v-if="additionalInfo" class="additional-info">
              <p>{{ additionalInfo }}</p>
            </div>
            
            <div class="footer">
              <p>如有任何問題，請聯繫我們的客服團隊。</p>
              <p>感謝您使用 EatMap！</p>
            </div>
          </div>
        </div>
      </div>
      
      <template #footer>
        <div class="preview-footer">
          <div class="info-text">
            <el-text type="info" size="small">
              <el-icon><InfoFilled /></el-icon>
              這是通知預覽，實際通知將在第三階段發送至您的電子郵件
            </el-text>
          </div>
          
          <div v-if="showActionButtons" class="action-buttons">
            <el-button 
              v-if="showConfirmButton" 
              type="primary" 
              size="small" 
              @click="handleConfirm"
            >
              確認
            </el-button>
            <el-button 
              v-if="showCloseButton" 
              size="small" 
              @click="handleClose"
            >
              關閉
            </el-button>
          </div>
        </div>
      </template>
    </el-card>
  </div>
</template>

<script setup>
import { computed, ref, onMounted, onBeforeUnmount } from 'vue';
import { 
  WarningFilled, 
  InfoFilled,
  CircleCheckFilled,
  CircleCloseFilled,
  Close
} from '@element-plus/icons-vue';

const props = defineProps({
  visible: {
    type: Boolean,
    default: false
  },
  type: {
    type: String,
    default: 'info' // success, cancel, confirm, warning, info
  },
  message: {
    type: String,
    required: true
  },
  reservationDetails: {
    type: Object,
    default: null
  },
  additionalInfo: {
    type: String,
    default: null
  },
  showConfirmButton: {
    type: Boolean,
    default: true
  },
  showCloseButton: {
    type: Boolean,
    default: true
  },
  duration: {
    type: Number,
    default: 0 // 0 means no auto-dismiss
  }
});

const emit = defineEmits(['close', 'confirm']);

// Timer for auto-dismiss
let timer = null;

// Handle close button click
const handleClose = () => {
  clearTimeout(timer);
  emit('close');
};

// Handle confirm button click
const handleConfirm = () => {
  clearTimeout(timer);
  emit('confirm');
};

// Set up auto-dismiss timer if duration is provided
onMounted(() => {
  if (props.duration > 0) {
    timer = setTimeout(() => {
      emit('close');
    }, props.duration);
  }
});

// Clean up timer when component is unmounted
onBeforeUnmount(() => {
  if (timer) {
    clearTimeout(timer);
  }
});

const title = computed(() => {
  const titleMap = {
    success: '預約成功通知預覽',
    cancel: '預約取消通知預覽', 
    confirm: '預約確認通知預覽',
    warning: '預約提醒通知預覽'
  };
  return titleMap[props.type] || '通知預覽';
});

const emailSubject = computed(() => {
  const subjectMap = {
    success: '預約成功確認 - EatMap',
    cancel: '預約取消確認 - EatMap',
    confirm: '預約付款確認 - EatMap', 
    warning: '預約提醒 - EatMap'
  };
  return subjectMap[props.type] || 'EatMap 通知';
});

const iconComponent = computed(() => {
  const iconMap = {
    success: CircleCheckFilled,
    cancel: CircleCloseFilled,
    confirm: CircleCheckFilled,
    warning: WarningFilled
  };
  return iconMap[props.type] || InfoFilled;
});

const iconClass = computed(() => {
  const classMap = {
    success: 'success-icon',
    cancel: 'cancel-icon',
    confirm: 'confirm-icon', 
    warning: 'warning-icon'
  };
  return classMap[props.type] || 'info-icon';
});
</script>

<style scoped>
.notification-preview {
  margin: 20px 0;
}

.preview-card {
  max-width: 600px;
  margin: 0 auto;
}

.preview-header {
  display: flex;
  align-items: center;
  gap: 8px;
}

.preview-icon {
  font-size: 20px;
}

.success-icon {
  color: #67c23a;
}

.cancel-icon {
  color: #f56c6c;
}

.confirm-icon {
  color: #409eff;
}

.warning-icon {
  color: #e6a23c;
}

.info-icon {
  color: #909399;
}

.preview-title {
  font-weight: 600;
  font-size: 16px;
}

.preview-content {
  padding: 0;
}

.email-preview {
  border: 1px solid #e4e7ed;
  border-radius: 6px;
  background-color: #fafafa;
  overflow: hidden;
}

.email-header {
  background-color: #f5f7fa;
  padding: 12px 16px;
  border-bottom: 1px solid #e4e7ed;
  font-size: 14px;
}

.email-subject {
  margin-bottom: 4px;
}

.email-from {
  color: #606266;
}

.email-body {
  padding: 20px;
  background-color: white;
  line-height: 1.6;
}

.greeting {
  margin-bottom: 16px;
  font-weight: 500;
}

.message-content {
  margin-bottom: 20px;
  font-size: 16px;
  color: #303133;
}

.reservation-info {
  background-color: #f0f8ff;
  border-left: 4px solid #409eff;
  padding: 16px;
  margin: 16px 0;
  border-radius: 4px;
}

.reservation-info h4 {
  margin: 0 0 12px 0;
  color: #303133;
}

.reservation-info ul {
  margin: 0;
  padding-left: 20px;
}

.reservation-info li {
  margin-bottom: 8px;
  color: #606266;
}

.additional-info {
  background-color: #fff7e6;
  border-left: 4px solid #e6a23c;
  padding: 12px 16px;
  margin: 16px 0;
  border-radius: 4px;
}

.additional-info p {
  margin: 0;
  color: #606266;
}

.footer {
  margin-top: 24px;
  padding-top: 16px;
  border-top: 1px solid #ebeef5;
  color: #909399;
  font-size: 14px;
}

.footer p {
  margin: 4px 0;
}

.preview-footer {
  display: flex;
  align-items: center;
  justify-content: space-between;
  gap: 4px;
}

.preview-header {
  display: flex;
  align-items: center;
  gap: 8px;
  position: relative;
}

.preview-title {
  flex-grow: 1;
}

.close-button {
  position: absolute;
  right: 0;
  top: 50%;
  transform: translateY(-50%);
  padding: 4px;
  margin: 0;
}

.action-buttons {
  display: flex;
  gap: 8px;
}

@media (max-width: 768px) {
  .preview-card {
    margin: 0 10px;
  }
  
  .email-body {
    padding: 16px;
  }
  
  .reservation-info {
    padding: 12px;
  }
}
</style>