<template>
  <div class="document-upload-form">
    <h3>文件上傳</h3>
    <el-upload
      class="upload-demo"
      drag
      :action="uploadUrl"
      multiple
      :before-upload="beforeUpload"
      :on-success="handleSuccess"
      :on-error="handleError"
    >
      <i class="el-icon-upload"></i>
      <div class="el-upload__text">將文件拖到此處，或<em>點擊上傳</em></div>
      <div class="el-upload__tip" slot="tip">只能上傳jpg/png文件，且不超過500kb</div>
    </el-upload>
  </div>
</template>

<script setup>
import { ref } from 'vue'
import { ElMessage } from 'element-plus'

const uploadUrl = ref('/api/upload')

const beforeUpload = (file) => {
  const isJPG = file.type === 'image/jpeg' || file.type === 'image/png'
  const isLt2M = file.size / 1024 / 1024 < 2

  if (!isJPG) {
    ElMessage.error('上傳頭像圖片只能是 JPG/PNG 格式!')
  }
  if (!isLt2M) {
    ElMessage.error('上傳頭像圖片大小不能超過 2MB!')
  }
  return isJPG && isLt2M
}

const handleSuccess = (response, file) => {
  ElMessage.success('上傳成功!')
}

const handleError = (error) => {
  ElMessage.error('上傳失敗!')
}
</script>

<style scoped>
.document-upload-form {
  padding: 20px;
}
</style>