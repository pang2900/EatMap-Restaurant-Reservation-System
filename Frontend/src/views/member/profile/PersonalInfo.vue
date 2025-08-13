<template>
  <div class="personal-info">
    <div class="page-header">
      <h2>個人資訊</h2>
      <p class="text-muted">管理您的個人基本資料</p>
    </div>

    <div class="info-form">
      <form @submit.prevent="updatePersonalInfo">
        <div class="row">
          <div class="col-md-6">
            <div class="form-group mb-3">
              <label for="firstName" class="form-label">姓氏</label>
              <input
                type="text"
                id="firstName"
                v-model="personalInfo.firstName"
                class="form-control"
                :disabled="!isEditing"
              />
            </div>
          </div>
          <div class="col-md-6">
            <div class="form-group mb-3">
              <label for="lastName" class="form-label">名字</label>
              <input
                type="text"
                id="lastName"
                v-model="personalInfo.lastName"
                class="form-control"
                :disabled="!isEditing"
              />
            </div>
          </div>
        </div>

        <div class="row">
          <div class="col-md-6">
            <div class="form-group mb-3">
              <label for="phone" class="form-label">聯絡電話</label>
              <input
                type="tel"
                id="phone"
                v-model="personalInfo.phone"
                class="form-control"
                :disabled="!isEditing"
              />
            </div>
          </div>
          <div class="col-md-6">
            <div class="form-group mb-3">
              <label for="birthday" class="form-label">生日</label>
              <input
                type="date"
                id="birthday"
                v-model="personalInfo.birthday"
                class="form-control"
                :disabled="!isEditing"
              />
            </div>
          </div>
        </div>

        <div class="row">
          <div class="col-md-6">
            <div class="form-group mb-3">
              <label for="gender" class="form-label">性別</label>
              <select
                id="gender"
                v-model="personalInfo.gender"
                class="form-control"
                :disabled="!isEditing"
              >
                <option value="">請選擇</option>
                <option value="male">男性</option>
                <option value="female">女性</option>
                <option value="other">其他</option>
              </select>
            </div>
          </div>
        </div>

        <div class="form-group mb-3">
          <label for="address" class="form-label">地址</label>
          <textarea
            id="address"
            v-model="personalInfo.address"
            class="form-control"
            rows="3"
            :disabled="!isEditing"
          ></textarea>
        </div>

        <div class="form-actions">
          <button
            v-if="!isEditing"
            type="button"
            class="btn btn-primary"
            @click="startEditing"
          >
            編輯資料
          </button>
          <template v-else>
            <button type="submit" class="btn btn-success">儲存變更</button>
            <button
              type="button"
              class="btn btn-secondary ms-2"
              @click="cancelEditing"
            >
              取消
            </button>
          </template>
        </div>
      </form>
    </div>
  </div>
</template>

<script setup>
import { ref, onMounted } from 'vue'
import { useAuthStore } from '@/stores/auth'

const authStore = useAuthStore()

const isEditing = ref(false)
const personalInfo = ref({
  firstName: '',
  lastName: '',
  phone: '',
  birthday: '',
  gender: '',
  address: ''
})

const originalInfo = ref({})

onMounted(() => {
  loadPersonalInfo()
})

const loadPersonalInfo = async () => {
  try {
    // TODO: 從 API 載入個人資訊
    const userInfo = authStore.user || {}
    personalInfo.value = {
      firstName: userInfo.firstName || '',
      lastName: userInfo.lastName || '',
      phone: userInfo.phone || '',
      birthday: userInfo.birthday || '',
      gender: userInfo.gender || '',
      address: userInfo.address || ''
    }
    originalInfo.value = { ...personalInfo.value }
  } catch (error) {
    console.error('載入個人資訊失敗:', error)
  }
}

const startEditing = () => {
  isEditing.value = true
  originalInfo.value = { ...personalInfo.value }
}

const cancelEditing = () => {
  isEditing.value = false
  personalInfo.value = { ...originalInfo.value }
}

const updatePersonalInfo = async () => {
  try {
    // TODO: 實作 API 更新
    const { email, ...updatePayload } = personalInfo.value;
    console.log('更新個人資訊:', updatePayload)
    
    // 模擬 API 調用
    await new Promise(resolve => setTimeout(resolve, 1000))
    
    isEditing.value = false
    alert('個人資訊更新成功！')
  } catch (error) {
    console.error('更新個人資訊失敗:', error)
    alert('更新失敗，請稍後再試')
  }
}
</script>

<style scoped>
.personal-info {
  padding: 20px;
}

.page-header {
  margin-bottom: 30px;
}

.info-form {
  background: white;
  padding: 30px;
  border-radius: 8px;
  box-shadow: 0 2px 4px rgba(0,0,0,0.1);
}

.form-actions {
  margin-top: 30px;
  padding-top: 20px;
  border-top: 1px solid #eee;
}

.form-control:disabled {
  background-color: #f8f9fa;
  opacity: 0.8;
}
</style>