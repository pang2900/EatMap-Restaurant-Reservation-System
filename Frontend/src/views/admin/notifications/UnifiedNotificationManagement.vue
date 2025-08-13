<template>
  <div class="unified-notification-management">
    <!-- 頁面標題和操作 -->
    <div class="page-header">
      <h2>通知管理</h2>
      <div class="header-actions">
        <el-button type="primary" @click="showSendDialog = true" data-testid="send-notification-btn">
          <el-icon><Message /></el-icon>
          發送推播通知
        </el-button>
        <el-button @click="refreshData" data-testid="refresh-btn">
          <el-icon><Refresh /></el-icon>
          重新整理
        </el-button>
      </div>
    </div>

    <!-- 功能導航標籤 -->
    <el-tabs v-model="activeTab" class="notification-tabs" @tab-change="handleTabChange">
      <el-tab-pane label="通知列表" name="notifications">
        <NotificationList 
          ref="notificationListRef"
          @refresh="refreshNotifications"
        />
      </el-tab-pane>
      <el-tab-pane label="通知模板" name="templates">
        <NotificationTemplates 
          ref="notificationTemplatesRef"
          @refresh="refreshTemplates"
        />
      </el-tab-pane>
    </el-tabs>

    <!-- 發送推播通知對話框 -->
    <el-dialog
      v-model="showSendDialog"
      title="發送推播通知"
      width="600px"
      :before-close="handleSendDialogClose"
    >
      <el-form
        ref="sendFormRef"
        :model="sendForm"
        :rules="sendFormRules"
        label-width="100px"
      >
        <el-form-item label="接收會員" prop="memberId">
          <el-input-number
            v-model="sendForm.memberId"
            :min="1"
            placeholder="請輸入會員ID"
            style="width: 100%"
          />
        </el-form-item>
        <el-form-item label="通知標題" prop="title">
          <el-input
            v-model="sendForm.title"
            placeholder="請輸入通知標題"
            maxlength="100"
            show-word-limit
          />
        </el-form-item>
        <el-form-item label="通知內容" prop="body">
          <el-input
            v-model="sendForm.body"
            type="textarea"
            :rows="4"
            placeholder="請輸入通知內容"
            maxlength="500"
            show-word-limit
          />
        </el-form-item>
        <el-form-item label="通知類型" prop="type">
          <el-select v-model="sendForm.type" placeholder="請選擇通知類型" style="width: 100%">
            <el-option label="系統通知" value="System" />
            <el-option label="預約通知" value="Reservation" />
            <el-option label="積分通知" value="Points" />
          </el-select>
        </el-form-item>
        <el-form-item label="目標ID" prop="targetId">
          <el-input
            v-model="sendForm.targetId"
            placeholder="相關聯的目標ID（可選）"
          />
        </el-form-item>
      </el-form>
      <template #footer>
        <span class="dialog-footer">
          <el-button @click="handleSendDialogClose">取消</el-button>
          <el-button type="primary" @click="sendPushNotification" :loading="sendLoading">
            發送
          </el-button>
        </span>
      </template>
    </el-dialog>
  </div>
</template>

<script setup>
import { ref, onMounted } from 'vue'
import { ElMessage } from 'element-plus'
import { Message, Refresh } from '@element-plus/icons-vue'
import api from '@/api/api'
import NotificationList from './components/NotificationList.vue'
import NotificationTemplates from './components/NotificationTemplates.vue'

// 響應式數據
const activeTab = ref('notifications')
const showSendDialog = ref(false)
const sendLoading = ref(false)

// 子組件引用
const notificationListRef = ref()
const notificationTemplatesRef = ref()

// 發送表單
const sendFormRef = ref()
const sendForm = ref({
  memberId: null,
  title: '',
  body: '',
  type: '',
  targetId: null
})

const sendFormRules = {
  memberId: [
    { required: true, message: '請輸入會員ID', trigger: 'blur' },
    { type: 'number', min: 1, message: '會員ID必須大於0', trigger: 'blur' }
  ],
  title: [
    { required: true, message: '請輸入通知標題', trigger: 'blur' },
    { min: 1, max: 100, message: '標題長度在1到100個字符', trigger: 'blur' }
  ],
  body: [
    { required: true, message: '請輸入通知內容', trigger: 'blur' },
    { min: 1, max: 500, message: '內容長度在1到500個字符', trigger: 'blur' }
  ],
  type: [
    { required: true, message: '請選擇通知類型', trigger: 'change' }
  ]
}

// 標籤切換處理
const handleTabChange = (tabName) => {
  console.log('切換到標籤:', tabName)
}

// 刷新數據
const refreshData = () => {
  if (activeTab.value === 'notifications') {
    refreshNotifications()
  } else if (activeTab.value === 'templates') {
    refreshTemplates()
  }
}

const refreshNotifications = () => {
  if (notificationListRef.value) {
    notificationListRef.value.fetchNotifications()
  }
}

const refreshTemplates = () => {
  if (notificationTemplatesRef.value) {
    notificationTemplatesRef.value.fetchTemplates()
  }
}

// 發送推播通知
const sendPushNotification = async () => {
  if (!sendFormRef.value) return
  
  try {
    await sendFormRef.value.validate()
    sendLoading.value = true
    
    const response = await api.post('/admin/notifications/send-push', sendForm.value)
    if (response.data.success) {
      ElMessage.success('推播通知發送成功')
      showSendDialog.value = false
      resetSendForm()
      // 刷新通知列表
      refreshNotifications()
    }
  } catch (error) {
    if (error.errors) {
      // 表單驗證錯誤
      return
    }
    console.error('發送推播通知失敗:', error)
    ElMessage.error('發送推播通知失敗')
  } finally {
    sendLoading.value = false
  }
}

// 處理發送對話框關閉
const handleSendDialogClose = () => {
  showSendDialog.value = false
  resetSendForm()
}

// 重置發送表單
const resetSendForm = () => {
  if (sendFormRef.value) {
    sendFormRef.value.resetFields()
  }
  sendForm.value = {
    memberId: null,
    title: '',
    body: '',
    type: '',
    targetId: null
  }
}

onMounted(() => {
  // 初始化時刷新當前標籤的數據
  refreshData()
})
</script>

<style scoped>
.unified-notification-management {
  padding: 20px;
}

.page-header {
  display: flex;
  justify-content: space-between;
  align-items: center;
  margin-bottom: 20px;
}

.page-header h2 {
  margin: 0;
  color: #409eff;
  font-size: 24px;
}

.header-actions {
  display: flex;
  gap: 10px;
}

.notification-tabs {
  margin-top: 20px;
}

.notification-tabs :deep(.el-tabs__header) {
  margin-bottom: 20px;
}

.notification-tabs :deep(.el-tabs__nav-wrap) {
  background: #f8f9fa;
  border-radius: 8px;
  padding: 5px;
}

.notification-tabs :deep(.el-tabs__item) {
  border-radius: 6px;
  margin: 0 5px;
  transition: all 0.3s ease;
}

.notification-tabs :deep(.el-tabs__item.is-active) {
  background: white;
  box-shadow: 0 2px 8px rgba(0, 0, 0, 0.1);
}

.dialog-footer {
  display: flex;
  justify-content: flex-end;
  gap: 10px;
}

/* 響應式設計 */
@media (max-width: 768px) {
  .unified-notification-management {
    padding: 10px;
  }
  
  .page-header {
    flex-direction: column;
    gap: 15px;
    align-items: stretch;
  }
  
  .header-actions {
    justify-content: center;
  }
}
</style>