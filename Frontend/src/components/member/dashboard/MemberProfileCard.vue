<template>
  <el-card class="profile-card" shadow="hover">
    <div class="profile-header">
      <el-avatar 
        :size="80" 
        :src="user.avatar || '/default-avatar.png'" 
        :alt="`${user.nickname}的頭像`"
      >
        <el-icon><User /></el-icon>
      </el-avatar>
      <div class="profile-info">
        <h3>{{ user.nickname || '未設定暱稱' }}</h3>
        <p class="user-level">{{ user.level || '一般會員' }} | {{ user.points || 0 }} 積分</p>
        <p class="user-email" v-if="user.email">{{ user.email }}</p>
        <p class="user-phone" v-if="user.phone">{{ user.phone }}</p>
      </div>
      <div class="profile-actions">
        <el-button 
          type="primary" 
          :icon="Edit" 
          circle 
          size="small" 
          @click="$emit('edit-profile')"
          aria-label="編輯個人資料"
        />
      </div>
    </div>
    
    <div class="profile-stats">
      <div class="stat-item">
        <span class="stat-value">{{ stats.reservationCount || 0 }}</span>
        <span class="stat-label">預約次數</span>
      </div>
      <div class="stat-item">
        <span class="stat-value">{{ stats.commentCount || 0 }}</span>
        <span class="stat-label">評論數量</span>
      </div>
      <div class="stat-item">
        <span class="stat-value">{{ user.points || 0 }}</span>
        <span class="stat-label">累積積分</span>
      </div>
    </div>
  </el-card>
</template>

<script setup>
import { User, Edit } from '@element-plus/icons-vue'

defineProps({
  user: {
    type: Object,
    required: true,
    default: () => ({})
  },
  stats: {
    type: Object,
    required: true,
    default: () => ({
      reservationCount: 0,
      commentCount: 0
    })
  }
})

defineEmits(['edit-profile'])
</script>

<style scoped>
.profile-card {
  margin-bottom: 24px;
}

.profile-header {
  display: flex;
  align-items: center;
  gap: 16px;
  padding-bottom: 16px;
  border-bottom: 1px solid #ebeef5;
  margin-bottom: 16px;
}

.profile-info {
  flex: 1;
}

.profile-info h3 {
  margin: 0 0 8px 0;
  font-size: 20px;
  font-weight: 600;
  color: #303133;
}

.user-level {
  margin: 0 0 4px 0;
  font-size: 14px;
  color: #409eff;
  font-weight: 500;
}

.user-email,
.user-phone {
  margin: 0;
  font-size: 14px;
  color: #909399;
}

.profile-actions {
  display: flex;
  gap: 8px;
}

.profile-stats {
  display: grid;
  grid-template-columns: repeat(3, 1fr);
  gap: 16px;
}

.stat-item {
  text-align: center;
  padding: 12px;
  background: #f8f9fa;
  border-radius: 8px;
}

.stat-value {
  display: block;
  font-size: 24px;
  font-weight: 600;
  color: #409eff;
  margin-bottom: 4px;
}

.stat-label {
  font-size: 12px;
  color: #909399;
}

@media (max-width: 768px) {
  .profile-header {
    flex-direction: column;
    text-align: center;
  }
  
  .profile-stats {
    grid-template-columns: 1fr;
    gap: 12px;
  }
  
  .stat-item {
    display: flex;
    justify-content: space-between;
    align-items: center;
    text-align: left;
  }
  
  .stat-value {
    margin-bottom: 0;
  }
}
</style>