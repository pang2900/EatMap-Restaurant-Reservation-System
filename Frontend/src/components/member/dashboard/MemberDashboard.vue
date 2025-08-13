<template>
  <div class="member-dashboard-container">
    <!-- 載入狀態 -->
    <div v-if="isLoading" class="loading-container">
      <el-skeleton :rows="5" animated />
    </div>
    
    <!-- 錯誤狀態 -->
    <div v-else-if="hasError" class="error-container">
      <el-result icon="error" title="載入失敗" :sub-title="error">
        <template #extra>
          <el-button type="primary" @click="retry" :disabled="!canRetry">
            {{ canRetry ? '重新載入' : '重試次數已達上限' }}
          </el-button>
          <el-button @click="clearError">清除錯誤</el-button>
        </template>
      </el-result>
    </div>
    
    <!-- 儀表板內容 -->
    <div v-else class="member-dashboard">
      <!-- 歡迎區塊 -->
      <div class="welcome-section" role="banner">
        <h1 class="dashboard-title" id="dashboard-title">會員中心</h1>
        <p class="dashboard-subtitle" aria-describedby="dashboard-title">
          歡迎回來，{{ profile.nickname || '會員' }}！
          <span v-if="memberDataAnalytics.memberDays > 0" class="member-days">
            您已加入 {{ memberDataAnalytics.memberDays }} 天
          </span>
        </p>
      </div>

      <!-- 個人資料卡片 -->
      <MemberProfileCard 
        :user="profile" 
        :stats="memberStats"
        @edit-profile="$emit('edit-profile')"
      />

      <!-- 快速操作區 -->
      <section class="quick-actions-section" aria-labelledby="quick-actions-title">
        <h2 class="section-title" id="quick-actions-title">快速操作</h2>
        <div class="quick-actions-grid" role="grid" aria-label="會員功能快速操作">
          <QuickActionCard
            :icon="User"
            title="個人資料"
            :description="getProfileDescription"
            to="/member/profile"
            icon-color="#409eff"
          />
          <QuickActionCard
            :icon="Calendar"
            title="我的預約"
            :description="getReservationDescription"
            to="/member/reservations"
            icon-color="#67c23a"
          />
          <QuickActionCard
            :icon="ChatDotRound"
            title="我的評論"
            :description="getCommentDescription"
            to="/member/comments"
            icon-color="#e6a23c"
          />
          <!-- <QuickActionCard
            :icon="Trophy"
            title="積分記錄（暫停服務）"
            description="積分系統正在維護中"
            to="/member/points"
            icon-color="#f39c12"
          /> -->
        </div>
      </section>

      <!-- 最近活動摘要 -->
      <RecentActivitySummary 
        :activities="recentActivities"
        :is-loading="isLoadingActivities"
        @view-all="$emit('view-all-activities')"
        @create-activity="$emit('create-activity')"
      />
      
      <!-- 資料完整度提示 -->
      <div v-if="showProfileCompletionTip" class="profile-completion-tip">
        <el-alert
          title="完善您的個人資料，獲得更好的體驗"
          type="info"
          :closable="false"
          show-icon
        >
          <template #default>
            <div class="completion-progress">
              <span>資料完整度：{{ Math.round(memberDataAnalytics.completionRate) }}%</span>
              <el-progress 
                :percentage="memberDataAnalytics.completionRate" 
                :status="getCompletionStatus"
              />
            </div>
            <p>完善您的個人資料可以獲得更個人化的推薦和更好的使用體驗</p>
            <el-button 
              type="primary" 
              size="small" 
              @click="$router.push('/member/profile')"
            >
              立即完善
            </el-button>
          </template>
        </el-alert>
      </div>
      
      <!-- 自定義內容插槽 -->
      <slot></slot>
    </div>
  </div>
</template>

<script setup>
import { computed, watch } from 'vue'
import { useRouter } from 'vue-router'
import { 
  User, 
  Calendar, 
  ChatDotRound, 
  Trophy 
} from '@element-plus/icons-vue'
import { useMemberData } from '@/composables/useMemberData'
import { 
  MemberProfileCard, 
  QuickActionCard, 
  RecentActivitySummary 
} from '@/components/member/dashboard'

const props = defineProps({
  prefetchAll: {
    type: Boolean,
    default: true
  },
  autoRefresh: {
    type: Boolean,
    default: true
  },
  refreshInterval: {
    type: Number,
    default: 5 * 60 * 1000 // 5分鐘
  },
  showCompletionTip: {
    type: Boolean,
    default: true
  },
  completionThreshold: {
    type: Number,
    default: 80 // 80% 完整度閾值
  }
})

const emit = defineEmits([
  'edit-profile', 
  'view-all-activities', 
  'create-activity',
  'data-loaded',
  'data-error'
])

const router = useRouter()

// 使用會員數據 Composable
const { 
  isLoading, 
  hasError, 
  error, 
  canRetry,
  dataStatus,
  profile, 
  memberStats, 
  recentActivities,
  memberDataAnalytics,
  fetchMemberData,
  refreshData,
  retry,
  clearError,
  startAutoRefresh,
  stopAutoRefresh
} = useMemberData({
  autoFetch: true,
  showErrorMessage: true,
  prefetchAll: props.prefetchAll,
  autoRefresh: props.autoRefresh,
  refreshInterval: props.refreshInterval
})

// 計算屬性 - 是否顯示資料完整度提示
const showProfileCompletionTip = computed(() => {
  return props.showCompletionTip && 
    memberDataAnalytics.value.completionRate < props.completionThreshold
})

// 計算屬性 - 資料完整度狀態
const getCompletionStatus = computed(() => {
  const rate = memberDataAnalytics.value.completionRate
  if (rate < 40) return 'exception'
  if (rate < 80) return 'warning'
  return 'success'
})

// 計算屬性 - 個人資料描述
const getProfileDescription = computed(() => {
  const completionRate = Math.round(memberDataAnalytics.value.completionRate)
  if (completionRate < 100) {
    return `完成度 ${completionRate}%，點擊完善資料`
  }
  return '管理您的個人資訊和設定'
})

// 計算屬性 - 預約描述
const getReservationDescription = computed(() => {
  const upcomingCount = memberDataAnalytics.value.upcomingReservations
  if (upcomingCount > 0) {
    return `您有 ${upcomingCount} 筆即將到來的預約`
  }
  return '查看和管理您的餐廳預約'
})

// 計算屬性 - 評論描述
const getCommentDescription = computed(() => {
  const commentCount = memberStats.value.commentCount
  if (commentCount > 0) {
    return `您已發表 ${commentCount} 則評論`
  }
  return '管理您的餐廳評論和評分'
})

// 計算屬性 - 積分描述（已移除）
// const getPointsDescription = computed(() => {
//   const points = memberStats.value.totalPoints
//   if (points > 0) {
//     return `您目前有 ${points} 點可用積分`
//   }
//   return '查看您的積分獲得和使用記錄'
// })

// 計算屬性 - 活動載入狀態
const isLoadingActivities = computed(() => {
  return isLoading.value || 
    dataStatus.value.comments === 'loading' || 
    dataStatus.value.reservations === 'loading'
})

// 監聽數據載入狀態
watch(isLoading, (loading) => {
  if (!loading) {
    if (hasError.value) {
      emit('data-error', error.value)
    } else {
      emit('data-loaded', {
        profile: profile.value,
        stats: memberStats.value,
        activities: recentActivities.value
      })
    }
  }
})

// 暴露方法給父組件
defineExpose({
  fetchMemberData,
  refreshData,
  retry,
  clearError,
  startAutoRefresh,
  stopAutoRefresh
})
</script>

<style lang="scss" scoped>
@use '@/styles/variables' as vars;
@use '@/styles/mixins' as mx;
@use '@/styles/responsive' as resp;

.member-dashboard-container {
  max-width: 1200px;
  margin: 0 auto;
}

.loading-container,
.error-container {
  padding: 40px 20px;
  text-align: center;
}

.member-dashboard {
  max-width: 1200px;
  margin: 0 auto;
}

.welcome-section {
  margin-bottom: 32px;
  text-align: center;
}

.dashboard-title {
  margin: 0 0 8px 0;
  font-size: 32px;
  font-weight: 700;
  color: #303133;
  background: linear-gradient(135deg, #409eff 0%, #667eea 100%);
  -webkit-background-clip: text;
  -webkit-text-fill-color: transparent;
  background-clip: text;
}

.dashboard-subtitle {
  margin: 0;
  font-size: 16px;
  color: #606266;
}

.member-days {
  display: inline-block;
  margin-left: 8px;
  font-size: 14px;
  color: #909399;
}

.quick-actions-section {
  margin: 32px 0;
}

.section-title {
  margin: 0 0 20px 0;
  font-size: 20px;
  font-weight: 600;
  color: #303133;
}

.quick-actions-grid {
  @include resp.responsive-grid(2, vars.$spacing-lg);
  
  @include mx.media-down(sm) {
    grid-template-columns: 1fr;
    gap: vars.$spacing-md;
  }
}

.profile-completion-tip {
  margin-top: 32px;
}

.completion-progress {
  margin: 12px 0;
  
  span {
    display: block;
    margin-bottom: 8px;
    font-size: 14px;
    font-weight: 500;
  }
}

// 響應式標題調整
.dashboard-title {
  @include mx.media-down(md) {
    font-size: 24px;
  }
  
  @include mx.media-down(sm) {
    font-size: 20px;
  }
}

.dashboard-subtitle {
  @include mx.media-down(md) {
    font-size: 14px;
  }
  
  @include mx.media-down(sm) {
    font-size: 13px;
  }
}

.section-title {
  @include mx.media-down(md) {
    font-size: 18px;
  }
  
  @include mx.media-down(sm) {
    font-size: 16px;
    margin-bottom: 16px;
  }
}

// 響應式間距調整
.welcome-section {
  @include mx.media-down(sm) {
    margin-bottom: vars.$spacing-lg;
  }
}

.quick-actions-section {
  @include mx.media-down(sm) {
    margin: vars.$spacing-xl 0;
  }
}

/* Element Plus 組件樣式調整 */
:deep(.el-card) {
  border-radius: 12px;
  border: none;
  box-shadow: 0 2px 12px rgba(0, 0, 0, 0.08);
}

:deep(.el-skeleton) {
  padding: 20px;
}

:deep(.el-result) {
  padding: 40px 20px;
}
</style>