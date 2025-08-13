<template>
  <el-card class="activity-summary" shadow="hover">
    <template #header>
      <div class="card-header">
        <h3>最近活動</h3>
        <el-button link style="float: right; padding: 3px 0">查看更多</el-button>
      </div>
    </template>
    
    <div v-if="isLoading" class="loading-container">
      <el-skeleton :rows="3" animated />
    </div>
    
    <div v-else-if="activities.length === 0" class="empty-container">
      <el-empty description="暫無活動記錄" :image-size="120">
        <el-button type="primary" @click="$emit('create-activity')">
          開始探索餐廳
        </el-button>
      </el-empty>
    </div>
    
    <div v-else class="activity-list">
      <el-timeline>
        <el-timeline-item 
          v-for="activity in displayActivities" 
          :key="activity.id"
          :timestamp="formatTime(activity.time)"
          placement="top"
        >
          <div class="activity-item">
            <div class="activity-icon">
              <el-icon :color="getActivityColor(activity.type)">
                <component :is="getActivityIcon(activity.type)" />
              </el-icon>
            </div>
            <div class="activity-content">
              <span class="activity-type">{{ getActivityTypeText(activity.type) }}</span>
              <p class="activity-description">{{ activity.description }}</p>
            </div>
          </div>
        </el-timeline-item>
      </el-timeline>
    </div>
  </el-card>
</template>

<script setup>
import { computed } from 'vue'
import { 
  Calendar, 
  ChatDotRound, 
  Trophy, 
  User,
  Star
} from '@element-plus/icons-vue'

const props = defineProps({
  activities: {
    type: Array,
    default: () => []
  },
  isLoading: {
    type: Boolean,
    default: false
  },
  maxDisplay: {
    type: Number,
    default: 5
  }
})

defineEmits(['view-all', 'create-activity'])

const displayActivities = computed(() => {
  return props.activities.slice(0, props.maxDisplay)
})

const getActivityIcon = (type) => {
  const iconMap = {
    reservation: Calendar,
    comment: ChatDotRound,
    points: Trophy,
    profile: User,
    rating: Star
  }
  return iconMap[type] || User
}

const getActivityColor = (type) => {
  const colorMap = {
    reservation: '#409eff',
    comment: '#67c23a',
    points: '#e6a23c',
    profile: '#909399',
    rating: '#f56c6c'
  }
  return colorMap[type] || '#909399'
}

const getActivityTypeText = (type) => {
  const textMap = {
    reservation: '預約',
    comment: '評論',
    points: '積分',
    profile: '個人資料',
    rating: '評分'
  }
  return textMap[type] || '活動'
}

const formatTime = (time) => {
  const date = new Date(time)
  const now = new Date()
  const diffInHours = Math.floor((now - date) / (1000 * 60 * 60))
  
  if (diffInHours < 1) {
    return '剛剛'
  } else if (diffInHours < 24) {
    return `${diffInHours} 小時前`
  } else if (diffInHours < 24 * 7) {
    const days = Math.floor(diffInHours / 24)
    return `${days} 天前`
  } else {
    return date.toLocaleDateString('zh-TW', {
      month: 'short',
      day: 'numeric'
    })
  }
}
</script>

<style scoped>
.activity-summary {
  margin-top: 24px;
}

.card-header {
  display: flex;
  justify-content: space-between;
  align-items: center;
}

.card-header h3 {
  margin: 0;
  font-size: 18px;
  font-weight: 600;
  color: #303133;
}

.loading-container,
.empty-container {
  padding: 20px 0;
}

.activity-list {
  padding: 8px 0;
}

.activity-item {
  display: flex;
  align-items: flex-start;
  gap: 12px;
}

.activity-icon {
  flex-shrink: 0;
  width: 32px;
  height: 32px;
  display: flex;
  align-items: center;
  justify-content: center;
  background: rgba(64, 158, 255, 0.1);
  border-radius: 50%;
}

.activity-content {
  flex: 1;
  min-width: 0;
}

.activity-type {
  font-size: 14px;
  font-weight: 600;
  color: #409eff;
}

.activity-description {
  margin: 4px 0 0 0;
  font-size: 14px;
  color: #606266;
  line-height: 1.4;
  word-break: break-word;
}

/* 覆蓋 Element Plus Timeline 樣式 */
:deep(.el-timeline-item__timestamp) {
  font-size: 12px;
  color: #909399;
}

:deep(.el-timeline-item__wrapper) {
  padding-left: 16px;
}

:deep(.el-timeline-item__tail) {
  border-left: 2px solid #e4e7ed;
}

:deep(.el-timeline-item__node) {
  background-color: #409eff;
  border-color: #409eff;
}

@media (max-width: 768px) {
  .activity-item {
    gap: 8px;
  }
  
  .activity-icon {
    width: 28px;
    height: 28px;
  }
  
  .activity-description {
    font-size: 13px;
  }
}
</style>