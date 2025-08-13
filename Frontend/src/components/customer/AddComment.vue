<template>
  <div class="add-comment-container">
               <el-button
             v-if="authStore.isAuthenticated"
             type="primary"
             @click="() => { showDialog = true; loadDraft(); }"
             class="add-comment-btn"
             :icon="Plus"
           >
             新增評論
           </el-button>
    <el-button 
      v-else
      type="primary" 
      @click="handleLoginRequired"
      class="add-comment-btn"
      :icon="Plus"
    >
      登入後新增評論
    </el-button>

    <el-dialog 
      v-model="showDialog" 
      :title="`${restaurantName}`"
      width="600px"
      :before-close="handleClose"
    >
      <el-form 
        ref="commentFormRef" 
        :model="commentForm" 
        :rules="rules"
        label-width="100px"
      >


        <!-- 標題 -->
        <el-form-item label="標題" prop="title">
          <el-input 
            v-model="commentForm.title" 
            placeholder="請輸入標題"
            maxlength="100"
            show-word-limit
          />
        </el-form-item>

        <!-- 評論內容 -->
        <el-form-item label="評論內容" prop="content">
          <el-input 
            v-model="commentForm.content" 
            type="textarea" 
            :rows="6"
            placeholder="請輸入您的評論(15,000個字元以內)"
            maxlength="15000"
            show-word-limit
          />
        </el-form-item>

                       <!-- 星數評分 -->
               <el-form-item label="環境評分" prop="environmentStar">
                 <el-rate
                   v-model="commentForm.environmentStar"
                   :max="5"
                   :allow-half="false"
                   show-score
                   score-template="{value} 分"
                 />
               </el-form-item>

               <el-form-item label="餐點評分" prop="foodStar">
                 <el-rate
                   v-model="commentForm.foodStar"
                   :max="5"
                   :allow-half="false"
                   show-score
                   score-template="{value} 分"
                 />
               </el-form-item>

               <el-form-item label="服務評分" prop="serviceStar">
                 <el-rate
                   v-model="commentForm.serviceStar"
                   :max="5"
                   :allow-half="false"
                   show-score
                   score-template="{value} 分"
                 />
               </el-form-item>

        <!-- 消費金額 -->
        <el-form-item label="消費金額" prop="moneyRange">
          <el-select v-model="commentForm.moneyRange" placeholder="請選擇消費金額">
            <el-option label="100-200" :value="1" />
            <el-option label="200-300" :value="2" />
            <el-option label="300-400" :value="3" />
            <el-option label="400-500" :value="4" />
            <el-option label="500+" :value="5" />
          </el-select>
        </el-form-item>

        <!-- 訪問日期 -->
        <el-form-item label="訪問日期" prop="visitDate">
          <el-date-picker
            v-model="commentForm.visitDate"
            type="date"
            placeholder="選擇訪問日期"
            format="YYYY-MM-DD"
            value-format="YYYY-MM-DD"
            :disabled-date="disabledDate"
          />
        </el-form-item>

        <!-- 照片上傳 -->
        <el-form-item label="添加照片">
          <el-upload
            ref="uploadRef"
            v-model:file-list="fileList"
            :action="uploadAction"
            :headers="uploadHeaders"
            :on-success="handleUploadSuccess"
            :on-error="handleUploadError"
            :before-upload="beforeUpload"
            list-type="picture-card"
            :limit="5"
            accept="image/*"
            name="file"
          >
            <el-icon><Plus /></el-icon>
          </el-upload>
        </el-form-item>

                       <!-- 選項 -->
               <el-form-item>
                 <el-checkbox v-model="commentForm.saveAsDraft">儲存為草稿</el-checkbox>
                 <el-button 
                   v-if="hasDraft"
                   type="text" 
                   @click="clearDraft"
                   style="margin-left: 10px;"
                 >
                   清除草稿
                 </el-button>
               </el-form-item>
      </el-form>

      <template #footer>
        <div class="dialog-footer">
          <el-button @click="handleClose">取消</el-button>
          <el-button 
            v-if="commentForm.saveAsDraft" 
            type="info" 
            @click="saveAsDraft"
            :loading="submitting"
          >
            儲存為草稿
          </el-button>
          <el-button 
            type="primary" 
            @click="submitComment"
            :loading="submitting"
          >
            同意並發布
          </el-button>
        </div>
      </template>
    </el-dialog>
  </div>
</template>

<script setup>
import { ref, reactive, computed } from 'vue'
import { ElMessage, ElMessageBox } from 'element-plus'
import { Plus } from '@element-plus/icons-vue'
import api from '@/api/api'
import { useAuthStore } from '@/stores/auth'

const props = defineProps({
  restaurantId: {
    type: Number,
    required: true
  },
  restaurantName: {
    type: String,
    default: '餐廳'
  }
})

const emit = defineEmits(['comment-added'])

// 認證 store
const authStore = useAuthStore()

// 表單引用
const commentFormRef = ref()
const uploadRef = ref()

// 對話框控制
const showDialog = ref(false)
const submitting = ref(false)

// 載入草稿
const loadDraft = () => {
  try {
    if (typeof window !== 'undefined' && window.localStorage) {
      const draftKey = `comment_draft_${props.restaurantId}`
      const draftData = localStorage.getItem(draftKey)
      
      if (draftData) {
        const draft = JSON.parse(draftData)
        
        // 檢查草稿是否為同一餐廳
        if (draft.restaurantId === props.restaurantId) {
          commentForm.title = draft.title || ''
          commentForm.content = draft.content || ''
          commentForm.environmentStar = draft.environmentStar || 0
          commentForm.foodStar = draft.foodStar || 0
          commentForm.serviceStar = draft.serviceStar || 0
          commentForm.moneyRange = draft.moneyRange || null
          commentForm.visitDate = draft.visitDate || ''
          commentForm.photos = draft.photos || []
          
          // 更新檔案列表
          fileList.value = draft.photos.map(photo => ({
            name: photo.fileName || 'image.jpg',
            url: photo.photoUrl
          }))
          
          ElMessage.info('已載入草稿')
        }
      }
    }
  } catch (error) {
    console.error('載入草稿失敗:', error)
  }
}

// 上傳相關
const fileList = ref([])
const uploadAction = '/api/member/comments/upload-photo'

// 計算屬性：動態獲取認證頭
const uploadHeaders = computed(() => ({
  Authorization: `Bearer ${authStore.user?.token || ''}`
}))

// 計算屬性：檢查是否有草稿
const hasDraft = computed(() => {
  try {
    if (typeof window !== 'undefined' && window.localStorage) {
      const draftKey = `comment_draft_${props.restaurantId}`
      return !!localStorage.getItem(draftKey)
    }
    return false
  } catch (error) {
    console.error('檢查草稿失敗:', error)
    return false
  }
})



// 表單數據
const commentForm = reactive({
  title: '',
  content: '',
  environmentStar: 0,
  foodStar: 0,
  serviceStar: 0,
  moneyRange: null,
  visitDate: '',
  saveAsDraft: false,
  photos: []
})

// 表單驗證規則
const rules = {
  title: [
    { required: true, message: '請輸入標題', trigger: 'blur' },
    { min: 1, max: 100, message: '標題長度在 1 到 100 個字符', trigger: 'blur' }
  ],
  content: [
    { required: true, message: '請輸入評論內容', trigger: 'blur' },
    { min: 1, max: 15000, message: '評論內容長度在 1 到 15000 個字符', trigger: 'blur' }
  ],
           environmentStar: [
           { required: true, message: '請評分環境', trigger: 'change' },
           { type: 'number', min: 1, max: 5, message: '評分範圍為 1-5', trigger: 'change' },
           { validator: (rule, value, callback) => {
             if (value && !Number.isInteger(value)) {
               callback(new Error('評分必須為整數'))
             } else {
               callback()
             }
           }, trigger: 'change' }
         ],
         foodStar: [
           { required: true, message: '請評分餐點', trigger: 'change' },
           { type: 'number', min: 1, max: 5, message: '評分範圍為 1-5', trigger: 'change' },
           { validator: (rule, value, callback) => {
             if (value && !Number.isInteger(value)) {
               callback(new Error('評分必須為整數'))
             } else {
               callback()
             }
           }, trigger: 'change' }
         ],
         serviceStar: [
           { required: true, message: '請評分服務', trigger: 'change' },
           { type: 'number', min: 1, max: 5, message: '評分範圍為 1-5', trigger: 'change' },
           { validator: (rule, value, callback) => {
             if (value && !Number.isInteger(value)) {
               callback(new Error('評分必須為整數'))
             } else {
               callback()
             }
           }, trigger: 'change' }
         ],
  moneyRange: [
    { required: true, message: '請選擇消費金額', trigger: 'change' }
  ],
  visitDate: [
    { required: true, message: '請選擇訪問日期', trigger: 'change' }
  ]
}

// 禁用未來日期
const disabledDate = (time) => {
  return time.getTime() > Date.now()
}

// 上傳前檢查
const beforeUpload = (file) => {
  console.log('Before upload file:', file)
  console.log('Upload headers:', uploadHeaders.value)
  console.log('Upload action:', uploadAction)
  
  const isImage = file.type.startsWith('image/')
  const isLt5M = file.size / 1024 / 1024 < 5

  if (!isImage) {
    ElMessage.error('只能上傳圖片文件!')
    return false
  }
  if (!isLt5M) {
    ElMessage.error('圖片大小不能超過 5MB!')
    return false
  }
  return true
}

// 上傳成功
const handleUploadSuccess = (response, file) => {
  console.log('Upload response:', response)
  if (response.success) {
    commentForm.photos.push({
      photoUrl: response.data.photoUrl,
      fileName: file.name,
      isPrimary: commentForm.photos.length === 0 // 第一張照片設為主圖
    })
    ElMessage.success('圖片上傳成功')
  } else {
    ElMessage.error(response.message || '圖片上傳失敗')
  }
}

// 上傳失敗
const handleUploadError = (error, file) => {
  console.error('Upload error:', error)
  ElMessage.error('圖片上傳失敗，請稍後再試')
}

// 提交評論
const submitComment = async () => {
  try {
    await commentFormRef.value.validate()
    
    submitting.value = true
    
               // 處理訪問日期：如果沒有選擇日期，設為 null 讓後端使用當前時間
               let visitDate = null;
               if (commentForm.visitDate) {
                   // 將字串日期轉換為 DateTime 物件
                   visitDate = new Date(commentForm.visitDate);
                   console.log('Selected visit date:', visitDate);
               }
               
               console.log('提交評論，餐廳ID:', props.restaurantId);
               console.log('餐廳名稱:', props.restaurantName);
               console.log('餐廳ID類型:', typeof props.restaurantId);
               
               const commentData = {
             restaurantId: props.restaurantId,
             title: commentForm.title,
             content: commentForm.content,
             environmentStar: Math.round(commentForm.environmentStar),
             foodStar: Math.round(commentForm.foodStar),
             serviceStar: Math.round(commentForm.serviceStar),
             moneyRange: commentForm.moneyRange,
             visitDate: visitDate,
             photos: commentForm.photos
           }
               
               console.log('完整提交資料:', JSON.stringify(commentData, null, 2));

    const response = await api.post('/member/comments', commentData)
    console.log('Submit response:', response)
    
               if (response.status === 200 || response.status === 201) {
             ElMessage.success('評論發布成功')
             emit('comment-added')
             // 清除草稿
             try {
               if (typeof window !== 'undefined' && window.localStorage) {
                 const draftKey = `comment_draft_${props.restaurantId}`
                 localStorage.removeItem(draftKey)
               }
             } catch (error) {
               console.error('清除草稿失敗:', error)
             }
             closeDialog()
           }
  } catch (error) {
    console.error('提交評論失敗:', error)
    ElMessage.error('評論發布失敗，請稍後再試')
  } finally {
    submitting.value = false
  }
}

// 儲存為草稿到 localStorage
const saveAsDraft = () => {
  try {
    if (typeof window !== 'undefined' && window.localStorage) {
      const draftData = {
        restaurantId: props.restaurantId,
        restaurantName: props.restaurantName,
        title: commentForm.title,
        content: commentForm.content,
        environmentStar: Math.round(commentForm.environmentStar),
        foodStar: Math.round(commentForm.foodStar),
        serviceStar: Math.round(commentForm.serviceStar),
        moneyRange: commentForm.moneyRange,
        visitDate: commentForm.visitDate,
        photos: commentForm.photos,
        savedAt: new Date().toISOString()
      }

      // 儲存到 localStorage
      const draftKey = `comment_draft_${props.restaurantId}`
      localStorage.setItem(draftKey, JSON.stringify(draftData))
      
      ElMessage.success('草稿儲存成功')
      closeDialog()
    }
  } catch (error) {
    console.error('儲存草稿失敗:', error)
    ElMessage.error('草稿儲存失敗，請稍後再試')
  }
}

// 直接關閉對話框（用於提交成功後）
const closeDialog = () => {
  showDialog.value = false
  resetForm()
}

// 關閉對話框（用於用戶手動關閉時顯示確認）
const handleClose = () => {
  ElMessageBox.confirm('確定要關閉嗎？未儲存的內容將會遺失', '提示', {
    confirmButtonText: '確定',
    cancelButtonText: '取消',
    type: 'warning'
  }).then(() => {
    closeDialog()
  }).catch(() => {
    // 用戶取消關閉
  })
}

// 重置表單
const resetForm = () => {
  commentForm.title = ''
  commentForm.content = ''
  commentForm.environmentStar = 0
  commentForm.foodStar = 0
  commentForm.serviceStar = 0
  commentForm.moneyRange = null
  commentForm.visitDate = ''
  commentForm.saveAsDraft = false
  commentForm.photos = []
  fileList.value = []
  
  if (commentFormRef.value) {
    commentFormRef.value.resetFields()
  }
}

// 清除草稿
const clearDraft = () => {
  try {
    if (typeof window !== 'undefined' && window.localStorage) {
      const draftKey = `comment_draft_${props.restaurantId}`
      localStorage.removeItem(draftKey)
      ElMessage.success('草稿已清除')
    }
  } catch (error) {
    console.error('清除草稿失敗:', error)
    ElMessage.error('清除草稿失敗')
  }
}

// 處理需要登入的情況
const handleLoginRequired = () => {
  ElMessage.warning('請先登入會員才能新增評論')
  // 這裡可以導向登入頁面
  // router.push('/member/auth/login')
}
</script>

<style scoped>
.add-comment-container {
  margin-bottom: 20px;
}

.add-comment-btn {
  width: 100%;
  height: 40px;
  font-size: 16px;
}



.dialog-footer {
  display: flex;
  justify-content: flex-end;
  gap: 12px;
}

:deep(.el-upload--picture-card) {
  width: 100px;
  height: 100px;
  line-height: 100px;
}

:deep(.el-rate) {
  display: inline-block;
}

:deep(.el-form-item__label) {
  font-weight: 500;
}
</style> 