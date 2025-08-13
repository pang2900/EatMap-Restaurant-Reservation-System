<template>
  <div class="restaurant-detail-admin">
    <div class="page-header">
      <h1>餐廳詳情管理</h1>
      <p class="text-muted">查看和管理餐廳詳細資訊</p>
    </div>

    <div class="restaurant-info-card">
      <div class="card">
        <div class="card-header">
          <h3>餐廳基本資訊</h3>
        </div>
        <div class="card-body">
          <div class="row">
            <div class="col-md-6">
              <p><strong>餐廳名稱:</strong> {{ restaurant.name || '載入中...' }}</p>
              <p><strong>聯絡電話:</strong> {{ restaurant.phone || '載入中...' }}</p>
              <p><strong>地址:</strong> {{ restaurant.address || '載入中...' }}</p>
            </div>
            <div class="col-md-6">
              <p><strong>營業狀態:</strong> 
                <span :class="getStatusClass(restaurant.status)">
                  {{ getStatusText(restaurant.status) }}
                </span>
              </p>
              <p><strong>註冊日期:</strong> {{ formatDate(restaurant.createdAt) }}</p>
              <p><strong>最後更新:</strong> {{ formatDate(restaurant.updatedAt) }}</p>
            </div>
          </div>
        </div>
      </div>
    </div>

    <div class="action-buttons">
      <button class="btn btn-primary" @click="editRestaurant">編輯餐廳</button>
      <button class="btn btn-warning" @click="suspendRestaurant">暫停營業</button>
      <button class="btn btn-danger" @click="deleteRestaurant">刪除餐廳</button>
      <button class="btn btn-secondary" @click="goBack">返回列表</button>
    </div>
  </div>
</template>

<script setup>
import { ref, onMounted } from 'vue'
import { useRoute, useRouter } from 'vue-router'

const route = useRoute()
const router = useRouter()

const restaurant = ref({})

const props = defineProps({
  id: {
    type: String,
    required: true
  }
})

onMounted(() => {
  loadRestaurantDetail()
})

const loadRestaurantDetail = async () => {
  try {
    // TODO: 實作 API 調用
    console.log('載入餐廳詳情:', props.id)
  } catch (error) {
    console.error('載入餐廳詳情失敗:', error)
  }
}

const getStatusClass = (status) => {
  const classes = {
    'active': 'badge bg-success',
    'inactive': 'badge bg-warning',
    'suspended': 'badge bg-danger'
  }
  return classes[status] || 'badge bg-secondary'
}

const getStatusText = (status) => {
  const texts = {
    'active': '營業中',
    'inactive': '暫停營業',
    'suspended': '已停業'
  }
  return texts[status] || '未知狀態'
}

const formatDate = (date) => {
  if (!date) return '無資料'
  return new Date(date).toLocaleDateString('zh-TW')
}

const editRestaurant = () => {
  console.log('編輯餐廳')
}

const suspendRestaurant = () => {
  console.log('暫停餐廳')
}

const deleteRestaurant = () => {
  console.log('刪除餐廳')
}

const goBack = () => {
  router.push({ name: 'AdminRestaurantManagement' })
}
</script>

<style scoped>
.restaurant-detail-admin {
  padding: 20px;
}

.page-header {
  margin-bottom: 30px;
}

.restaurant-info-card {
  margin-bottom: 30px;
}

.action-buttons {
  display: flex;
  gap: 10px;
}

.badge {
  padding: 5px 10px;
  border-radius: 4px;
  color: white;
}

.bg-success { background-color: #28a745; }
.bg-warning { background-color: #ffc107; color: #212529; }
.bg-danger { background-color: #dc3545; }
.bg-secondary { background-color: #6c757d; }
</style>