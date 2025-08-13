<template>
  <div class="photo-upload-form">
    <el-form :model="form" :rules="rules" ref="formRef" label-width="100px">
      <!-- 照片上傳 -->
      <el-form-item label="選擇照片" prop="photos" required>
        <el-upload
          ref="uploadRef"
          :file-list="fileList"
          :on-change="handleFileChange"
          :on-remove="handleFileRemove"
          :before-upload="beforeUpload"
          :auto-upload="false"
          multiple
          accept="image/*"
          list-type="picture-card"
          :limit="5"
        >
          <el-icon><Plus /></el-icon>
          <template #tip>
            <div class="upload-tip">
              <p>支援 JPG、PNG 格式，單張不超過 5MB</p>
              <p>最多可上傳 5 張照片</p>
            </div>
          </template>
        </el-upload>
      </el-form-item>

      <!-- 照片分類 -->
      <el-form-item label="照片分類" prop="category" required>
        <el-select v-model="form.category" placeholder="請選擇照片分類">
          <el-option
            v-for="category in categories"
            :key="category.value"
            :label="category.label"
            :value="category.value"
          />
        </el-select>
      </el-form-item>

      <!-- 照片標題 -->
      <el-form-item label="照片標題" prop="title">
        <el-input
          v-model="form.title"
          placeholder="為您的照片添加標題（選填）"
          maxlength="50"
          show-word-limit
        />
      </el-form-item>

      <!-- 照片描述 -->
      <el-form-item label="照片描述" prop="description">
        <el-input
          v-model="form.description"
          type="textarea"
          :rows="3"
          placeholder="描述一下這張照片的內容（選填）"
          maxlength="200"
          show-word-limit
        />
      </el-form-item>

      <!-- 隱私設定 -->
      <el-form-item label="隱私設定">
        <el-radio-group v-model="form.privacy">
          <el-radio label="public">公開顯示</el-radio>
          <el-radio label="private">僅自己可見</el-radio>
        </el-radio-group>
        <div class="privacy-note">
          <el-text size="small" type="info">
            公開的照片將顯示在餐廳頁面，幫助其他用戶了解餐廳
          </el-text>
        </div>
      </el-form-item>

      <!-- 上傳進度 -->
      <div v-if="uploading" class="upload-progress">
        <el-progress :percentage="uploadProgress" :status="uploadStatus" />
        <p class="progress-text">{{ progressText }}</p>
      </div>
    </el-form>

    <!-- 操作按鈕 -->
    <div class="form-actions">
      <el-button @click="handleCancel">取消</el-button>
      <el-button 
        type="primary" 
        :loading="uploading"
        :disabled="fileList.length === 0"
        @click="handleSubmit"
      >
        {{ uploading ? '上傳中...' : '上傳照片' }}
      </el-button>
    </div>
  </div>
</template>

<script setup>
import { ref, reactive } from 'vue';
import { ElForm, ElFormItem, ElUpload, ElSelect, ElOption, ElInput, ElRadioGroup, ElRadio, ElButton, ElProgress, ElText, ElIcon, ElMessage } from 'element-plus';
import { Plus } from '@element-plus/icons-vue';

const props = defineProps({
  restaurantId: {
    type: [String, Number],
    required: true
  }
});

const emit = defineEmits(['success', 'cancel']);

// 響應式資料
const formRef = ref();
const uploadRef = ref();
const fileList = ref([]);
const uploading = ref(false);
const uploadProgress = ref(0);
const uploadStatus = ref('');
const progressText = ref('');

const form = reactive({
  photos: [],
  category: '',
  title: '',
  description: '',
  privacy: 'public'
});

const categories = ref([
  { label: '餐廳外觀', value: 'exterior' },
  { label: '用餐環境', value: 'interior' },
  { label: '料理美食', value: 'food' },
  { label: '菜單', value: 'menu' },
  { label: '其他', value: 'other' }
]);

const rules = {
  category: [
    { required: true, message: '請選擇照片分類', trigger: 'change' }
  ],
  title: [
    { max: 50, message: '標題不能超過50個字符', trigger: 'blur' }
  ],
  description: [
    { max: 200, message: '描述不能超過200個字符', trigger: 'blur' }
  ]
};

// 方法
const handleFileChange = (file, files) => {
  fileList.value = files;
  form.photos = files.map(f => f.raw).filter(Boolean);
};

const handleFileRemove = (file, files) => {
  fileList.value = files;
  form.photos = files.map(f => f.raw).filter(Boolean);
};

const beforeUpload = (file) => {
  // 檢查檔案類型
  const isImage = file.type.startsWith('image/');
  if (!isImage) {
    ElMessage.error('只能上傳圖片檔案！');
    return false;
  }

  // 檢查檔案大小
  const isLt5M = file.size / 1024 / 1024 < 5;
  if (!isLt5M) {
    ElMessage.error('圖片大小不能超過 5MB！');
    return false;
  }

  return false; // 阻止自動上傳
};

const handleSubmit = async () => {
  if (!formRef.value) return;

  try {
    await formRef.value.validate();
    
    if (fileList.value.length === 0) {
      ElMessage.error('請至少選擇一張照片');
      return;
    }

    uploading.value = true;
    uploadProgress.value = 0;
    uploadStatus.value = 'active';
    progressText.value = '準備上傳...';

    // 模擬上傳過程
    await simulateUpload();
    
    // 實際上傳邏輯
    // await uploadPhotos();
    
    uploading.value = false;
    uploadStatus.value = 'success';
    progressText.value = '上傳完成！';
    
    ElMessage.success('照片上傳成功！');
    emit('success');
    
  } catch (error) {
    uploading.value = false;
    uploadStatus.value = 'exception';
    progressText.value = '上傳失敗';
    
    if (error.message) {
      ElMessage.error(error.message);
    } else {
      ElMessage.error('照片上傳失敗，請重試');
    }
  }
};

const simulateUpload = () => {
  return new Promise((resolve) => {
    const totalFiles = fileList.value.length;
    let uploadedFiles = 0;
    
    const uploadFile = () => {
      if (uploadedFiles >= totalFiles) {
        uploadProgress.value = 100;
        progressText.value = '處理中...';
        setTimeout(resolve, 500);
        return;
      }
      
      uploadedFiles++;
      uploadProgress.value = Math.round((uploadedFiles / totalFiles) * 100);
      progressText.value = `正在上傳第 ${uploadedFiles} 張照片...`;
      
      setTimeout(uploadFile, 800);
    };
    
    uploadFile();
  });
};

const uploadPhotos = async () => {
  const formData = new FormData();
  
  // 添加照片檔案
  form.photos.forEach((photo, index) => {
    formData.append(`photos[${index}]`, photo);
  });
  
  // 添加其他資料
  formData.append('restaurantId', props.restaurantId);
  formData.append('category', form.category);
  formData.append('title', form.title);
  formData.append('description', form.description);
  formData.append('privacy', form.privacy);
  
  // 這裡應該調用實際的上傳 API
  // const response = await photoApi.uploadPhotos(formData, {
  //   onUploadProgress: (progressEvent) => {
  //     uploadProgress.value = Math.round(
  //       (progressEvent.loaded * 100) / progressEvent.total
  //     );
  //   }
  // });
  
  // return response.data;
};

const handleCancel = () => {
  emit('cancel');
};

const resetForm = () => {
  if (formRef.value) {
    formRef.value.resetFields();
  }
  fileList.value = [];
  form.photos = [];
  uploading.value = false;
  uploadProgress.value = 0;
  uploadStatus.value = '';
  progressText.value = '';
};

// 暴露方法給父組件
defineExpose({
  resetForm
});
</script>

<style scoped>
.photo-upload-form {
  padding: 20px 0;
}

.upload-tip {
  text-align: center;
  color: #666;
  font-size: 12px;
  margin-top: 8px;
}

.upload-tip p {
  margin: 4px 0;
}

.privacy-note {
  margin-top: 8px;
}

.upload-progress {
  margin: 20px 0;
  padding: 16px;
  background: #f5f7fa;
  border-radius: 8px;
}

.progress-text {
  text-align: center;
  margin-top: 8px;
  font-size: 14px;
  color: #666;
}

.form-actions {
  display: flex;
  justify-content: flex-end;
  gap: 12px;
  margin-top: 24px;
  padding-top: 20px;
  border-top: 1px solid #ebeef5;
}

:deep(.el-upload--picture-card) {
  width: 100px;
  height: 100px;
}

:deep(.el-upload-list--picture-card .el-upload-list__item) {
  width: 100px;
  height: 100px;
}

:deep(.el-form-item__label) {
  font-weight: 500;
}

@media (max-width: 768px) {
  .photo-upload-form {
    padding: 16px 0;
  }
  
  .form-actions {
    flex-direction: column-reverse;
  }
  
  .form-actions .el-button {
    width: 100%;
  }
}
</style>