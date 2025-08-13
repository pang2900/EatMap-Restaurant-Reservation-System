<template>
  <div class="apply-manager-container">
    <el-card class="apply-manager-card">
      <template #header>
        <div class="card-header">
          <h2>申請成為餐廳管理員</h2>
          <p>請填寫您的餐廳資訊</p>
        </div>
      </template>

      <el-form
        ref="formRef"
        :model="formData"
        :rules="rules"
        label-position="top"
        class="apply-form"
      >
        <el-form-item label="餐廳名稱" prop="restaurantName">
          <el-input
            v-model="formData.restaurantName"
            placeholder="請輸入餐廳名稱"
            clearable
            :maxlength="100"
            show-word-limit
          ></el-input>
        </el-form-item>

        <el-form-item label="餐廳地址" prop="address">
          <el-input
            v-model="formData.address"
            placeholder="請輸入餐廳地址"
            clearable
            :maxlength="150"
            show-word-limit
          ></el-input>
        </el-form-item>

        <el-form-item label="聯絡電話" prop="phone">
          <el-input
            v-model="formData.phone"
            placeholder="請輸入聯絡電話"
            clearable
            :maxlength="20"
          ></el-input>
        </el-form-item>

        <el-form-item>
          <el-button
            type="primary"
            @click="submitForm"
            :loading="isLoading"
            class="submit-button"
          >
            提交申請
          </el-button>
        </el-form-item>
      </el-form>
    </el-card>
  </div>
</template>

<script setup>
import { ref, reactive } from 'vue'
import { ElMessage } from 'element-plus'
import { useRouter } from 'vue-router'
import { applyForRestaurantManager } from '@/api/restaurant' // 引入新的API函數

const formRef = ref(null) // 表單實例引用
const router = useRouter() // 路由實例
const isLoading = ref(false) // 提交時的載入狀態

// 表單資料
const formData = reactive({
  restaurantName: '',
  address: '',
  phone: ''
})

// 表單驗證規則
const rules = reactive({
  restaurantName: [
    { required: true, message: '餐廳名稱為必填', trigger: 'blur' },
    { max: 100, message: '餐廳名稱不能超過100個字', trigger: 'blur' }
  ],
  address: [
    { required: true, message: '餐廳地址為必填', trigger: 'blur' },
    { max: 150, message: '餐廳地址不能超過150個字', trigger: 'blur' }
  ],
  phone: [
    { required: true, message: '聯絡電話為必填', trigger: 'blur' },
    { pattern: /^[\d\s\-\(\)\+]{6,20}$/, message: '電話號碼格式無效，請輸入 6-20 位有效電話號碼，允許特殊符號如空格、連字號 \'-\'、括號 \'()\'。', trigger: 'blur' }
  ]
})

// 提交表單

const submitForm = async () => {
  const isValid = await formRef.value.validate()
  if (!isValid) {
    ElMessage.error('請檢查表單填寫是否正確')
    return
  }

  isLoading.value = true
  try {
    await applyForRestaurantManager(formData)
    ElMessage.success('註冊後 請稍等系統管理員驗證')
    router.push('/member/dashboard')
  } catch (error) {
    console.error('申請餐廳管理員失敗:', error)
    ElMessage.error('申請過程中發生錯誤，請稍後再試。')
  } finally {
    isLoading.value = false
  }
}

</script>

<style scoped>
.apply-manager-container {
  min-height: 100vh;
  display: flex;
  align-items: center;
  justify-content: flex-start;
  padding: 20px;
  background: linear-gradient(135deg, #f5f5f5 0%, #e0eafc 100%);
}

.apply-manager-card {
  width: 100%;
  max-width: 500px;
  border-radius: 12px; /* 圓角 */
  box-shadow: 0 6px 20px rgba(0, 0, 0, 0.1);
  padding: 20px;
}

.card-header {
  text-align: center;
  padding-bottom: 15px;
  border-bottom: 1px solid #ebeef5;
  margin-bottom: 20px;
}

.card-header h2 {
  margin: 0;
  color: #409eff;
  font-size: 26px;
}

.card-header p {
  margin-top: 8px;
  color: #606266;
  font-size: 15px;
}

.apply-form .el-form-item {
  margin-bottom: 22px; /* 增加間距 */
}

.apply-form .el-input {
  border-radius: 8px; /* 輸入框圓角 */
}

.submit-button {
  width: 100%;
  border-radius: 8px; /* 按鈕圓角 */
  font-size: 16px;
  padding: 12px 0;
}

/* 響應式設計 */
@media (max-width: 768px) {
  .apply-manager-card {
    padding: 15px;
  }
  .card-header h2 {
    font-size: 22px;
  }
  .card-header p {
    font-size: 14px;
  }
}
</style>