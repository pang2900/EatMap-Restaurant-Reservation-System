<template>
    <div class="profile-page-content">
      <el-card class="profile-card responsive-card" shadow="hover">
          <el-form 
            ref="profileFormRef"
            :model="form" 
            :rules="formRules"
            label-width="100px"
            @submit.prevent="handleUpdate"
          >
            <!-- 頭像上傳區域 -->
            <div class="avatar-section">
              <el-avatar 
                :size="120" 
                :src="imageUrl || defaultAvatar" 
                class="profile-avatar"
                @error="handleAvatarLoadError"
              >
                <img v-if="!imageUrl" :src="defaultAvatar" alt="預設頭像" />
              </el-avatar>
              <div class="avatar-upload">
                <input 
                  ref="fileInputRef"
                  type="file" 
                  accept="image/jpeg,image/png"
                  style="display: none"
                  @change="handleFileSelect"
                />
                <el-button 
                  type="primary" 
                  size="small" 
                  :icon="Upload"
                  @click="triggerFileSelect"
                  :loading="loading"
                >
                  更換頭像
                </el-button>
                <el-button 
                  v-if="imageUrl" 
                  type="danger" 
                  size="small" 
                  plain
                  @click="handleDeleteAvatar"
                  style="margin-left: 8px;"
                >
                  刪除頭像
                </el-button>
                <div class="upload-tip">
                  支援 JPG, PNG 格式，大小不超過 2MB
                </div>
              </div>
            </div>

            <el-divider />

            <!-- 基本資料表單 -->
            <div class="form-section">
              <h3 class="section-title">基本資料</h3>
              
              <el-form-item label="暱稱" prop="nickname">
                <el-input 
                  v-model="form.nickname" 
                  placeholder="請輸入暱稱"
                  :prefix-icon="User"
                />
              </el-form-item>

              <el-form-item label="電話" prop="phone">
                <el-input 
                  v-model="form.phone" 
                  disabled
                  :prefix-icon="Phone"
                />
              </el-form-item>

              <!-- 信箱欄位已移除 -->

              <el-form-item label="生日" prop="birthDate">
                <el-date-picker
                  v-model="form.birthDate"
                  type="date"
                  placeholder="請選擇生日"
                  format="YYYY-MM-DD"
                  value-format="YYYY-MM-DD"
                  style="width: 100%"
                />
              </el-form-item>
            </div>

            <el-divider />

            <!-- 密碼修改區域 -->
            <div class="form-section">
              <h3 class="section-title">修改密碼</h3>
              
              <el-form-item label="舊密碼" prop="oldPassword">
                <el-input 
                  v-model="form.oldPassword" 
                  type="password"
                  placeholder="如不修改請留空"
                  :prefix-icon="Lock"
                  show-password
                />
              </el-form-item>

              <el-form-item label="新密碼" prop="newPassword">
                <el-input 
                  v-model="form.newPassword" 
                  type="password"
                  placeholder="請輸入新密碼"
                  :prefix-icon="Lock"
                  show-password
                />
              </el-form-item>

              <el-form-item label="確認新密碼" prop="confirmPassword">
                <el-input 
                  v-model="form.confirmPassword" 
                  type="password"
                  placeholder="請再次輸入新密碼"
                  :prefix-icon="Lock"
                  show-password
                />
              </el-form-item>
            </div>

            <!-- 操作按鈕 -->
            <div class="form-actions">
              <el-button 
                type="primary" 
                size="large"
                :loading="loading"
                @click="handleUpdate"
                :icon="loading ? '' : Check"
              >
                {{ loading ? '儲存中...' : '儲存變更' }}
              </el-button>
              <el-button 
                size="large"
                @click="resetForm"
                :icon="RefreshLeft"
              >
                重置
              </el-button>
            </div>
          </el-form>
        </el-card>
    </div>
</template>

<script setup>
import { ref, reactive, onMounted } from 'vue'
import { ElMessage, ElMessageBox } from 'element-plus'
import { 
  Upload, 
  User, 
  Phone, 
  Message, 
  Lock, 
  Check, 
  RefreshLeft 
} from '@element-plus/icons-vue'
import { useAuthStore } from '@/stores/auth'
import { uploadAvatar, deleteAvatar } from '@/api/member'
import ResponsiveMemberLayout from '@/components/member/layout/ResponsiveMemberLayout.vue'

const authStore = useAuthStore()
const loading = ref(false)
const imageUrl = ref('')
const profileFormRef = ref()
const fileInputRef = ref()

// 預設頭像 (使用 base64 編碼的 SVG)
const defaultAvatar = 'data:image/svg+xml;base64,PHN2ZyB3aWR0aD0iMTIwIiBoZWlnaHQ9IjEyMCIgdmlld0JveD0iMCAwIDEyMCAxMjAiIGZpbGw9Im5vbmUiIHhtbG5zPSJodHRwOi8vd3d3LnczLm9yZy8yMDAwL3N2ZyI+CiAgPGNpcmNsZSBjeD0iNjAiIGN5PSI2MCIgcj0iNjAiIGZpbGw9IiNFNUU3RUIiLz4KICA8Y2lyY2xlIGN4PSI2MCIgY3k9IjQ1IiByPSIyMCIgZmlsbD0iIzlDQTNBRiIvPgogIDxwYXRoIGQ9Ik0yMCAxMDBDMjAgODAgMzUgNjUgNjAgNjVDODUgNjUgMTAwIDgwIDEwMCAxMDAiIGZpbGw9IiM5Q0EzQUYiLz4KPC9zdmc+'

const form = reactive({
  nickname: '',
  phone: '',
  birthDate: '',
  oldPassword: '',
  newPassword: '',
  confirmPassword: ''
})

// 表單驗證規則
const validateConfirmPassword = (rule, value, callback) => {
  if (value && value !== form.newPassword) {
    callback(new Error('兩次輸入的密碼不一致'))
  } else {
    callback()
  }
}

const formRules = {
  nickname: [
    { required: true, message: '請輸入暱稱', trigger: 'blur' },
    { min: 2, max: 20, message: '暱稱長度應在 2 到 20 個字符', trigger: 'blur' }
  ],
  newPassword: [
    { min: 6, message: '密碼長度至少 6 個字符', trigger: 'blur' }
  ],
  confirmPassword: [
    { validator: validateConfirmPassword, trigger: 'blur' }
  ]
}

// 頭像上傳相關函數
const triggerFileSelect = () => {
  console.log('觸發檔案選擇')
  fileInputRef.value?.click()
}

const handleFileSelect = (event) => {
  const file = event.target.files[0]
  console.log('檔案已選擇:', file)
  
  if (file) {
    validateAndUploadFile(file)
  }
  
  // 清空 input 值，允許重複選擇同一檔案
  event.target.value = ''
}

const validateAndUploadFile = (file) => {
  console.log('validateAndUploadFile 被呼叫，檔案:', file)
  
  const isJPG = file.type === 'image/jpeg' || file.type === 'image/png'
  const isLt2M = file.size / 1024 / 1024 < 2

  console.log('檔案類型:', file.type, '是否為圖片:', isJPG)
  console.log('檔案大小:', file.size, '是否小於2MB:', isLt2M)

  if (!isJPG) {
    ElMessage.error('頭像圖片只能是 JPG/PNG 格式!')
    return false
  }
  if (!isLt2M) {
    ElMessage.error('頭像圖片大小不能超過 2MB!')
    return false
  }

  // 預覽圖片
  imageUrl.value = URL.createObjectURL(file)
  console.log('預覽圖片 URL 已設定:', imageUrl.value)
  
  // 立即上傳檔案
  console.log('準備呼叫 handleAvatarUpload')
  handleAvatarUpload(file)
  
  return false // 阻止自動上傳，手動處理
}

const handleAvatarUpload = async (file) => {
  console.log('handleAvatarUpload 開始執行，檔案:', file)
  try {
    loading.value = true
    console.log('準備呼叫 uploadAvatar API')
    const response = await uploadAvatar(file)
    console.log('uploadAvatar API 回應:', response)
    
    // 檢查 HTTP 狀態碼和後端回應格式
    if (response.status === 200 && response.data && response.data.success) {
      // 更新頭像顯示
      if (response.data.data && response.data.data.avatarUrl) {
        imageUrl.value = response.data.data.avatarUrl
      }
      ElMessage.success(response.data.message || '頭像上傳成功！')
      
      // 重新載入用戶資料以獲取最新的頭像資訊
      await loadProfile()
    } else {
      // 恢復原有頭像
      await loadProfile()
      ElMessage.error(response.data?.message || '頭像上傳失敗')
    }
  } catch (error) {
    console.error('頭像上傳失敗:', error)
    // 恢復原有頭像
    await loadProfile()
    ElMessage.error('頭像上傳失敗，請稍後再試')
  } finally {
    loading.value = false
  }
}



const handleAvatarError = (error) => {
  console.error('頭像上傳失敗:', error)
  ElMessage.error('頭像上傳失敗，請稍後再試')
}

const handleAvatarLoadError = () => {
  // 當頭像圖片載入失敗時，不顯示錯誤訊息，只是回退到預設頭像
  console.log('頭像載入失敗，使用預設頭像')
}

const handleDeleteAvatar = async () => {
  try {
    await ElMessageBox.confirm(
      '確定要刪除頭像嗎？刪除後將顯示預設頭像。',
      '確認刪除',
      {
        confirmButtonText: '確定',
        cancelButtonText: '取消',
        type: 'warning',
      }
    )

    loading.value = true
    const response = await deleteAvatar()
    
    // 檢查 HTTP 狀態碼和後端回應格式
    if (response.status === 200 && response.data && response.data.success) {
      imageUrl.value = ''
      ElMessage.success(response.data.message || '頭像已刪除')
      await loadProfile()
    } else {
      ElMessage.error(response.data?.message || '刪除頭像失敗')
    }
  } catch (error) {
    if (error !== 'cancel') {
      console.error('刪除頭像失敗:', error)
      ElMessage.error('刪除頭像失敗，請稍後再試')
    }
  } finally {
    loading.value = false
  }
}

// 載入用戶資料
const loadProfile = async () => {
  loading.value = true;
  try {
    const response = await authStore.fetchUserProfile();
    if (response.success) {
      const userProfile = response.data;
      form.nickname = userProfile.nickname || '';
      form.phone = userProfile.phone || '';
      form.birthDate = userProfile.birthDate ? userProfile.birthDate.split('T')[0] : '';
      imageUrl.value = userProfile.avatar || '';
    } else {
      ElMessage.error(response.message || '載入用戶資料失敗');
    }
  } catch (err) {
    console.error('載入用戶資料時發生嚴重錯誤:', err);
    ElMessage.error('載入用戶資料時發生網路錯誤，請稍後再試');
  } finally {
    loading.value = false;
  }
};

// 重置表單
const resetForm = () => {
  ElMessageBox.confirm(
    '確定要重置表單嗎？所有未儲存的變更將會遺失。',
    '確認重置',
    {
      confirmButtonText: '確定',
      cancelButtonText: '取消',
      type: 'warning',
    }
  ).then(() => {
    profileFormRef.value.resetFields()
    loadProfile()
    ElMessage.success('表單已重置')
  }).catch(() => {
    // 用戶取消操作
  })
}

// 更新用戶資料
const handleUpdate = async () => {
  if (!profileFormRef.value) return

  try {
    await profileFormRef.value.validate()
  } catch (error) {
    ElMessage.error('請檢查表單內容')
    return
  }

  // 密碼修改提示
  if (form.newPassword) {
    ElMessage.warning('密碼修改功能請前往專門的密碼修改頁面')
    return
  }

  loading.value = true

  const updatePayload = {
    nickname: form.nickname,
    birthDate: form.birthDate || null,
  }

  console.log('Submitting update:', updatePayload)
  
  try {
    await authStore.updateUserProfile(updatePayload)
    ElMessage.success('資料更新成功！')
    await loadProfile()
  } catch (err) {
    console.error('更新資料失敗:', err)
    ElMessage.error('更新資料時發生錯誤，請稍後再試')
  } finally {
    loading.value = false
  }
}

onMounted(loadProfile)
</script>

<style lang="scss" scoped>
@use '@/styles/variables' as vars;
@use '@/styles/mixins' as mx;
@use '@/styles/responsive' as resp;

.profile-page-content {
  max-width: 800px;
  margin: 0 auto;
}

.profile-card {
  @include resp.responsive-card();
  
  @include mx.media-down(md) {
    margin: 0;
  }
}

.avatar-section {
  display: flex;
  flex-direction: column;
  align-items: center;
  padding: vars.$spacing-xl 0;
  
  @include mx.media-down(md) {
    padding: vars.$spacing-lg 0;
  }
  
  .profile-avatar {
    margin-bottom: vars.$spacing-lg;
    border: 3px solid var(--member-secondary);
    box-shadow: vars.$shadow-light;
    transition: vars.$transition-base;
    
    @include mx.media-down(md) {
      width: 100px !important;
      height: 100px !important;
    }
    
    @include mx.media-down(sm) {
      width: 80px !important;
      height: 80px !important;
    }
    
    &:hover {
      transform: scale(1.05);
      box-shadow: vars.$shadow-base;
    }
    
    &:focus {
      outline: 2px solid vars.$member-primary;
      outline-offset: 2px;
    }
  }
  
  .avatar-upload {
    text-align: center;
    
    .el-button {
      @include resp.touch-friendly-button();
    }
    
    .upload-tip {
      margin-top: vars.$spacing-sm;
      font-size: vars.$font-size-sm;
      color: vars.$text-secondary;
      
      @include mx.media-down(sm) {
        font-size: vars.$font-size-xs;
      }
    }
  }
}

.form-section {
  margin-bottom: vars.$spacing-xl;
  
  .section-title {
    margin-bottom: vars.$spacing-lg;
    color: vars.$member-primary;
    font-size: vars.$h4-font-size;
    font-weight: vars.$font-weight-medium;
    border-bottom: 2px solid var(--member-secondary);
    padding-bottom: vars.$spacing-sm;
  }
}

.form-actions {
  display: flex;
  justify-content: center;
  gap: vars.$spacing-md;
  padding-top: vars.$spacing-lg;
  
  @include mx.media-down(md) {
    flex-direction: column;
    gap: vars.$spacing-sm;
  }
  
  .el-button {
    min-width: 120px;
    @include resp.touch-friendly-button();
    
    @include mx.media-down(md) {
      width: 100%;
      min-width: auto;
    }
  }
}

// Element Plus 組件自定義樣式
:deep(.el-form-item__label) {
  font-weight: vars.$font-weight-medium;
  color: vars.$text-primary;
}

:deep(.el-input__wrapper) {
  border-radius: vars.$border-radius-lg;
  transition: vars.$transition-base;
  
  &:hover {
    box-shadow: vars.$shadow-light;
  }
  
  &.is-focus {
    box-shadow: 0 0 0 1px var(--member-primary);
  }
}

:deep(.el-date-editor) {
  width: 100%;
  
  .el-input__wrapper {
    width: 100%;
  }
}

:deep(.el-upload) {
  .el-button {
    border-radius: vars.$border-radius-lg;
    font-weight: vars.$font-weight-medium;
  }
}

:deep(.el-divider) {
  margin: vars.$spacing-xl 0;
  border-color: var(--member-secondary);
}

// 響應式表單樣式
@include resp.responsive-form();

// Element Plus 組件響應式調整
:deep(.el-form-item__label) {
  @include mx.media-down(md) {
    width: 100% !important;
    text-align: left;
    margin-bottom: vars.$spacing-xs;
  }
}

:deep(.el-form-item__content) {
  @include mx.media-down(md) {
    margin-left: 0 !important;
  }
}

:deep(.el-form-item) {
  @include mx.media-down(sm) {
    margin-bottom: vars.$spacing-lg;
  }
}

// 可訪問性增強
.profile-avatar {
  &:focus {
    outline: 2px solid var(--member-primary);
    outline-offset: 2px;
  }
}

// 載入狀態樣式
.el-button.is-loading {
  pointer-events: none;
}

// 表單驗證錯誤樣式增強
:deep(.el-form-item.is-error) {
  .el-input__wrapper {
    box-shadow: 0 0 0 1px vars.$danger-color;
  }
}

// 成功狀態樣式
:deep(.el-form-item.is-success) {
  .el-input__wrapper {
    box-shadow: 0 0 0 1px vars.$success-color;
  }
}
</style>