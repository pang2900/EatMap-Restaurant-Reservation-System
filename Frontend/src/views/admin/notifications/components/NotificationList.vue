<template>
  <div class="notification-list">
    <!-- 搜尋和篩選 -->
    <div class="filter-section">
      <el-row :gutter="20">
        <el-col :span="8">
          <el-input
            v-model="searchKeyword"
            placeholder="搜尋通知標題或內容"
            clearable
            @input="handleSearch"
          >
            <template #prefix>
              <el-icon><Search /></el-icon>
            </template>
          </el-input>
        </el-col>
        <el-col :span="6">
          <el-select v-model="filterType" placeholder="通知類型" clearable @change="fetchNotifications">
            <el-option label="全部類型" value="" />
            <el-option label="預約通知" value="Reservation" />
            <el-option label="系統通知" value="System" />
            <el-option label="積分通知" value="Points" />
          </el-select>
        </el-col>
        <el-col :span="6">
          <el-select v-model="filterRead" placeholder="讀取狀態" clearable @change="fetchNotifications">
            <el-option label="全部狀態" value="" />
            <el-option label="已讀" value="true" />
            <el-option label="未讀" value="false" />
          </el-select>
        </el-col>
        <el-col :span="4">
          <el-button type="info" @click="resetFilters">重置篩選</el-button>
        </el-col>
      </el-row>
    </div>

    <!-- 通知列表 -->
    <el-table
      :data="notifications"
      v-loading="loading"
      stripe
      style="width: 100%"
      @sort-change="handleSortChange"
    >
      <el-table-column prop="notificationId" label="ID" width="80" sortable />
      <el-table-column prop="title" label="標題" min-width="200" show-overflow-tooltip />
      <el-table-column prop="content" label="內容" min-width="300" show-overflow-tooltip />
      <el-table-column prop="targetType" label="類型" width="120">
        <template #default="{ row }">
          <el-tag :type="getNotificationTypeColor(row.targetType)" size="small">
            {{ getNotificationTypeText(row.targetType) }}
          </el-tag>
        </template>
      </el-table-column>
      <el-table-column prop="isRead" label="狀態" width="100">
        <template #default="{ row }">
          <el-tag :type="row.isRead ? 'info' : 'success'" size="small">
            {{ row.isRead ? '已讀' : '未讀' }}
          </el-tag>
        </template>
      </el-table-column>
      <el-table-column prop="createdDate" label="建立時間" width="180" sortable>
        <template #default="{ row }">
          {{ formatDate(row.createdDate) }}
        </template>
      </el-table-column>
      <el-table-column label="操作" width="120" fixed="right">
        <template #default="{ row }">
          <el-button type="primary" link size="small" @click="viewNotification(row)">
            查看
          </el-button>
          <el-button type="danger" link size="small" @click="deleteNotification(row.notificationId)">
            刪除
          </el-button>
        </template>
      </el-table-column>
    </el-table>

    <!-- 分頁 -->
    <div class="pagination-container">
      <el-pagination
        v-model:current-page="currentPage"
        v-model:page-size="pageSize"
        :page-sizes="[10, 20, 50, 100]"
        :total="totalCount"
        layout="total, sizes, prev, pager, next, jumper"
        @size-change="handleSizeChange"
        @current-change="handleCurrentChange"
      />
    </div>

    <!-- 查看通知詳情對話框 -->
    <el-dialog
      v-model="showViewDialog"
      title="通知詳情"
      width="500px"
    >
      <div v-if="selectedNotification" class="notification-detail">
        <el-descriptions :column="1" border>
          <el-descriptions-item label="ID">
            {{ selectedNotification.notificationId }}
          </el-descriptions-item>
          <el-descriptions-item label="標題">
            {{ selectedNotification.title }}
          </el-descriptions-item>
          <el-descriptions-item label="內容">
            {{ selectedNotification.content }}
          </el-descriptions-item>
          <el-descriptions-item label="類型">
            <el-tag :type="getNotificationTypeColor(selectedNotification.targetType)" size="small">
              {{ getNotificationTypeText(selectedNotification.targetType) }}
            </el-tag>
          </el-descriptions-item>
          <el-descriptions-item label="狀態">
            <el-tag :type="selectedNotification.isRead ? 'info' : 'success'" size="small">
              {{ selectedNotification.isRead ? '已讀' : '未讀' }}
            </el-tag>
          </el-descriptions-item>
          <el-descriptions-item label="目標ID">
            {{ selectedNotification.targetId || '無' }}
          </el-descriptions-item>
          <el-descriptions-item label="建立時間">
            {{ formatDate(selectedNotification.createdDate) }}
          </el-descriptions-item>
        </el-descriptions>
      </div>
    </el-dialog>
  </div>
</template>

<script setup>
import { ref, onMounted } from 'vue'
import { ElMessage, ElMessageBox } from 'element-plus'
import { Search } from '@element-plus/icons-vue'
import api from '@/api/api'

// 響應式數據
const loading = ref(false)
const notifications = ref([])
const totalCount = ref(0)
const currentPage = ref(1)
const pageSize = ref(20)

// 篩選條件
const searchKeyword = ref('')
const filterType = ref('')
const filterRead = ref('')

// 對話框控制
const showViewDialog = ref(false)
const selectedNotification = ref(null)

// 獲取通知列表
const fetchNotifications = async () => {
  loading.value = true
  try {
    const params = {
      pageNumber: currentPage.value,
      pageSize: pageSize.value
    }
    
    const response = await api.get('/admin/notifications', { params })
    if (response.data.success) {
      notifications.value = response.data.data.items
      totalCount.value = response.data.data.totalCount
    }
  } catch (error) {
    console.error('獲取通知列表失敗:', error)
    ElMessage.error('獲取通知列表失敗')
  } finally {
    loading.value = false
  }
}

// 查看通知詳情
const viewNotification = (notification) => {
  selectedNotification.value = notification
  showViewDialog.value = true
}

// 刪除通知
const deleteNotification = async (id) => {
  try {
    await ElMessageBox.confirm(
      '確定要刪除這則通知嗎？此操作無法復原。',
      '警告',
      {
        confirmButtonText: '確定',
        cancelButtonText: '取消',
        type: 'warning',
      }
    )
    
    await api.delete(`/api/Notification/${id}`)
    ElMessage.success('通知已刪除')
    fetchNotifications()
  } catch (error) {
    if (error !== 'cancel') {
      console.error('刪除通知失敗:', error)
      ElMessage.error('刪除通知失敗')
    }
  }
}

// 處理搜尋
const handleSearch = () => {
  currentPage.value = 1
  fetchNotifications()
}

// 重置篩選條件
const resetFilters = () => {
  searchKeyword.value = ''
  filterType.value = ''
  filterRead.value = ''
  currentPage.value = 1
  fetchNotifications()
}

// 處理排序
const handleSortChange = ({ prop, order }) => {
  console.log('排序:', prop, order)
}

// 處理分頁
const handleSizeChange = (val) => {
  pageSize.value = val
  currentPage.value = 1
  fetchNotifications()
}

const handleCurrentChange = (val) => {
  currentPage.value = val
  fetchNotifications()
}

// 格式化日期
const formatDate = (dateString) => {
  const date = new Date(dateString)
  return date.toLocaleString('zh-TW', {
    year: 'numeric',
    month: '2-digit',
    day: '2-digit',
    hour: '2-digit',
    minute: '2-digit'
  })
}

// 獲取通知類型顏色
const getNotificationTypeColor = (type) => {
  const colorMap = {
    'Reservation': 'success',
    'System': 'info',
    'Points': 'warning'
  }
  return colorMap[type] || 'info'
}

// 獲取通知類型文字
const getNotificationTypeText = (type) => {
  const textMap = {
    'Reservation': '預約通知',
    'System': '系統通知',
    'Points': '積分通知'
  }
  return textMap[type] || '一般通知'
}

// 暴露方法給父組件
defineExpose({
  fetchNotifications
})

onMounted(() => {
  fetchNotifications()
})
</script>

<style scoped>
.notification-list {
  background: white;
  border-radius: 8px;
  padding: 20px;
}

.filter-section {
  margin-bottom: 20px;
  padding: 20px;
  background-color: #f8f9fa;
  border-radius: 8px;
}

.pagination-container {
  margin-top: 20px;
  display: flex;
  justify-content: center;
}

.notification-detail {
  padding: 10px 0;
}

/* 響應式設計 */
@media (max-width: 768px) {
  .notification-list {
    padding: 10px;
  }
  
  .filter-section .el-row {
    flex-direction: column;
  }
  
  .filter-section .el-col {
    margin-bottom: 10px;
  }
}
</style>