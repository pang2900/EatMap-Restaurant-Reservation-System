<template>
  <aside 
    class="member-sidebar" 
    :class="{ 'mobile-sidebar': isMobile }"
    @keydown="handleKeydown"
    tabindex="-1"
  >
    <!-- NEW: v-if to wait for user data -->
    <div v-if="authStore.user" class="sidebar-content">
      <!-- 側邊欄頭部 -->
      <div class="sidebar-header">
        <div class="user-info">
          <el-avatar 
            :size="isMobile ? 45 : 50" 
            :src="userAvatar" 
            class="user-avatar"
          >
            <el-icon><User /></el-icon>
          </el-avatar>
          <div class="user-details">
            <h3 class="user-name">{{ userName }}</h3>
            <p class="user-level">{{ userLevel }} | {{ userPoints }} 積分</p>
          </div>
        </div>
        
        <!-- 移動端關閉按鈕 -->
        <el-button 
          v-if="isMobile"
          :icon="Close" 
          circle 
          size="small"
          class="close-btn"
          @click="emit('close')"
        />
      </div>

      <!-- 導航菜單 -->
      <nav class="sidebar-nav" role="navigation" aria-label="會員功能導航">
        <el-menu 
          :default-active="activeMenu"
          class="sidebar-menu"
          @select="handleMenuSelect"
          :collapse="false"
          mode="vertical"
        >
          <!-- 個人管理 -->
          <el-menu-item-group title="個人管理">
            <el-menu-item 
              index="/member/dashboard"
              :class="{ 'is-active': activeMenu === '/member/dashboard' }"
            >
              <el-icon><House /></el-icon>
              <span>會員中心</span>
            </el-menu-item>
            <el-menu-item 
              index="/member/profile"
              :class="{ 'is-active': activeMenu === '/member/profile' }"
            >
              <el-icon><User /></el-icon>
              <span>個人資料</span>
            </el-menu-item>
          </el-menu-item-group>

          <!-- 活動記錄 -->
          <el-menu-item-group title="活動記錄">
            <el-menu-item 
              index="/member/reservations"
              :class="{ 'is-active': activeMenu === '/member/reservations' }"
            >
              <el-icon><Calendar /></el-icon>
              <span>預約記錄</span>
              <el-badge 
                v-if="reservationCount > 0" 
                :value="reservationCount" 
                class="nav-badge"
              />
            </el-menu-item>
            <el-menu-item 
              index="/member/comments"
              :class="{ 'is-active': activeMenu === '/member/comments' }"
            >
              <el-icon><ChatDotRound /></el-icon>
              <span>評論管理</span>
              <el-badge 
                v-if="commentCount > 0" 
                :value="commentCount" 
                class="nav-badge"
              />
            </el-menu-item>
            <!-- <el-menu-item 
              index="/member/points"
              :class="{ 'is-active': activeMenu === '/member/points' }"
            >
              <el-icon><Trophy /></el-icon>
              <span>積分記錄</span>
            </el-menu-item> -->
            <el-menu-item 
              index="/member/notifications"
              :class="{ 'is-active': activeMenu === '/member/notifications' }"
            >
              <el-icon><Bell /></el-icon>
              <span>通知中心</span>
              <el-badge 
                v-if="unreadNotificationCount > 0" 
                :value="unreadNotificationCount" 
                class="nav-badge"
                type="danger"
              />
            </el-menu-item>
          </el-menu-item-group>

          <!-- 其他功能 -->
          <el-menu-item-group title="其他功能" v-if="!isRestaurantOwner">
            <el-menu-item 
              index="/member/restaurant-application"
              :class="{ 'is-active': activeMenu === '/member/restaurant-application' }"
            >
              <el-icon><Shop /></el-icon>
              <span>申請餐廳管理</span>
            </el-menu-item>
          </el-menu-item-group>

          <!-- 餐廳管理功能 (僅餐廳管理員可見) -->
          <el-menu-item-group title="餐廳管理" v-if="isRestaurantOwner">
            <el-menu-item index="/restaurant-admin/overview">
              <el-icon><DataBoard /></el-icon>
              <span>餐廳總覽</span>
            </el-menu-item>
          </el-menu-item-group>
        </el-menu>
      </nav>

      <!-- 側邊欄底部 -->
      <div class="sidebar-footer">
        <el-button 
          type="danger" 
          :icon="SwitchButton"
          @click="handleLogout"
          class="logout-btn"
          size="small"
        >
          登出
        </el-button>
      </div>
    </div>
    <!-- NEW: Show a loading state -->
    <div v-else class="sidebar-loading">
      <p>載入中...</p>
    </div>
  </aside>
</template>

<script setup>
import { computed, inject } from 'vue'
import { useRouter, useRoute } from 'vue-router'
import { ElMessageBox, ElMessage } from 'element-plus'
import { 
  User, 
  House, 
  Calendar, 
  ChatDotRound, 
  Trophy, 
  Bell, 
  Shop, 
  SwitchButton,
  Close,
  DataBoard
} from '@element-plus/icons-vue'
import { ROLES } from '@/utils/permissions';

// Props & Emits
const props = defineProps({
  isMobile: {
    type: Boolean,
    default: false
  }
})

const emit = defineEmits(['close'])

// 依賴注入
const router = useRouter()
const route = useRoute()
const authStore = useAuthStore()

// 計算屬性
const activeMenu = computed(() => {
  // 確保正確匹配當前路由
  const currentPath = route.path
  
  // 處理子路由的高亮顯示
  if (currentPath.startsWith('/member/reservations')) {
    return '/member/reservations'
  }
  if (currentPath.startsWith('/member/comments')) {
    return '/member/comments'
  }
  // if (currentPath.startsWith('/member/points')) {
  //   return '/member/points'
  // }
  if (currentPath.startsWith('/member/notifications')) {
    return '/member/notifications'
  }
  if (currentPath.startsWith('/member/profile')) {
    return '/member/profile'
  }
  if (currentPath.startsWith('/member/apply-restaurant-manager')) {
    return '/member/apply-restaurant-manager'
  }
  
  return currentPath
})

const userName = computed(() => authStore.user?.name || '會員')
const userLevel = computed(() => {
  if (!authStore.user) return '載入中...'; // Add this guard
  const roles = authStore.user.roles || [];
  if (roles.includes('admin')) return '系統管理員';
  if (roles.includes(ROLES.RESTAURANT_ADMIN)) return '餐廳管理員';
  return '一般會員';
});
const userPoints = computed(() => authStore.user?.points || 0)
const userAvatar = computed(() => authStore.user?.avatar || null)
const isRestaurantOwner = computed(() => 
  authStore.user?.roles?.includes(ROLES.RESTAURANT_ADMIN) || false
)

// 導航徽章計數 (這些可以從相應的 stores 或 API 獲取)
const reservationCount = computed(() => {
  // 這裡可以從 reservation store 獲取未完成的預約數量
  // 暫時返回 0，後續可以整合實際數據
  return 0
})

const commentCount = computed(() => {
  // 這裡可以從相應的 store 獲取評論數量
  // 暫時返回 0，後續可以整合實際數據
  return 0
})

const unreadNotificationCount = computed(() => {
  // 這裡可以從 notification store 獲取未讀通知數量
  // 暫時返回 0，後續可以整合實際數據
  return 0
})

// 方法
const handleMenuSelect = (index) => {
  // 確保路由導航成功
  if (index && index !== route.path) {
    router.push(index).catch(err => {
      console.warn('Navigation failed:', err)
    })
  }
  
  // 移動端選擇後關閉側邊欄
  if (props.isMobile) {
    emit('close')
  }
}

// 鍵盤導航支援
const handleKeydown = (event) => {
  // ESC 鍵關閉移動端側邊欄
  if (event.key === 'Escape' && props.isMobile) {
    emit('close')
  }
}

const handleLogout = async () => {
  try {
    await ElMessageBox.confirm(
      '確定要登出嗎？',
      '確認登出',
      {
        confirmButtonText: '確定',
        cancelButtonText: '取消',
        type: 'warning',
      }
    )
    
    await authStore.logout()
    ElMessage.success('已成功登出')
    router.push('/')
  } catch (error) {
    if (error !== 'cancel') {
      console.error('登出失敗:', error)
      ElMessage.error('登出失敗，但已清除本地狀態')
      // 即使登出失敗，也要導向首頁
      router.push('/')
    }
  }
}
</script>

<style scoped lang="scss">
@use '@/styles/variables' as vars;
@use '@/styles/mixins' as mixins;

.member-sidebar {
  width: 260px;
  background: vars.$bg-white;
  border-right: 1px solid vars.$border-light;
  display: flex;
  flex-direction: column;
  /* 高度已在下面設置 */
  box-shadow: 2px 0 12px rgba(0, 0, 0, 0.08); // 優化右側陰影效果
  position: fixed;
  top: 70px; /* 為 NavBar 留出空間 */
  left: 0;
  z-index: vars.$z-index-modal;
  height: calc(100vh - 70px); /* 調整高度以適應 NavBar */

  // 移動端樣式
  &.mobile-sidebar {
    width: 280px;
    box-shadow: vars.$shadow-dark;
  }

  // 桌面端樣式
  @include mixins.media-up(md) {
    position: relative;
    z-index: auto;
    box-shadow: vars.$shadow-light;
  }

  // 側邊欄頭部
  .sidebar-header {
    padding: vars.$spacing-lg;
    border-bottom: 1px solid vars.$border-light;
    background: linear-gradient(135deg, vars.$member-secondary 0%, rgba(224, 234, 252, 0.3) 100%);
    position: relative;
    flex-shrink: 0;

    .user-info {
      display: flex;
      align-items: center;
      gap: vars.$spacing-md;

      .user-avatar {
        border: 2px solid vars.$member-primary;
        box-shadow: vars.$shadow-light;
        flex-shrink: 0;
      }

      .user-details {
        flex: 1;
        min-width: 0; // 防止文字溢出

        .user-name {
          margin: 0;
          font-size: vars.$font-size-lg;
          font-weight: vars.$font-weight-medium;
          color: vars.$text-primary;
          @include mixins.text-ellipsis();
        }

        .user-level {
          margin: 4px 0 0 0;
          font-size: vars.$font-size-sm;
          color: vars.$text-secondary;
          @include mixins.text-ellipsis();
        }
      }
    }

    .close-btn {
      position: absolute;
      top: vars.$spacing-md;
      right: vars.$spacing-md;
    }
  }

  // 導航區域
  .sidebar-nav {
    flex: 1;
    overflow-y: auto;
    
    .sidebar-menu {
      border-right: none;
      height: 100%;

      :deep(.el-menu-item-group__title) {
        padding: vars.$spacing-md vars.$spacing-lg vars.$spacing-sm;
        font-size: vars.$font-size-sm;
        font-weight: vars.$font-weight-medium;
        color: vars.$text-secondary;
        background: vars.$bg-lighter;
        margin-top: vars.$spacing-sm;
        
        &:first-child {
          margin-top: 0;
        }
      }

      :deep(.el-menu-item) {
        height: 48px;
        line-height: 48px;
        padding: 0 vars.$spacing-lg;
        margin: 2px vars.$spacing-sm;
        border-radius: vars.$border-radius-lg;
        transition: vars.$transition-base;
        position: relative;
        display: flex;
        align-items: center;

        &:hover {
          background: vars.$member-secondary;
          color: vars.$member-primary;
          transform: translateX(2px);
        }

        &.is-active {
          background: linear-gradient(90deg, vars.$member-primary 0%, vars.$member-accent 100%);
          color: white;
          font-weight: vars.$font-weight-medium;

          &::before {
            content: '';
            position: absolute;
            left: 0;
            top: 50%;
            transform: translateY(-50%);
            width: 3px;
            height: 20px;
            background: white;
            border-radius: 0 2px 2px 0;
          }
        }

        .el-icon {
          margin-right: vars.$spacing-sm;
          font-size: vars.$font-size-lg;
          flex-shrink: 0;
        }

        span {
          flex: 1;
          @include mixins.text-ellipsis();
        }

        // 導航徽章樣式
        .nav-badge {
          margin-left: auto;
          flex-shrink: 0;
          
          :deep(.el-badge__content) {
            font-size: vars.$font-size-xs;
            padding: 0 4px;
            height: 16px;
            line-height: 16px;
            min-width: 16px;
          }
        }
      }
    }
  }

  // 側邊欄底部
  .sidebar-footer {
    padding: vars.$spacing-lg;
    border-top: 1px solid vars.$border-light;
    background: vars.$bg-lighter;
    flex-shrink: 0;

    .logout-btn {
      width: 100%;
    }
  }
}

// 滾動條樣式
.sidebar-nav::-webkit-scrollbar {
  width: 4px;
}

.sidebar-nav::-webkit-scrollbar-track {
  background: vars.$bg-lighter;
}

.sidebar-nav::-webkit-scrollbar-thumb {
  background: vars.$border-base;
  border-radius: 2px;

  &:hover {
    background: vars.$border-dark;
  }
}

// 響應式調整
@include mixins.media-down(md) {
  .member-sidebar {
    .sidebar-header {
      padding: vars.$spacing-md;
      
      .user-details {
        .user-name {
          font-size: vars.$font-size-base;
        }
        
        .user-level {
          font-size: vars.$font-size-xs;
        }
      }
    }
    
    .sidebar-nav {
      .sidebar-menu {
        :deep(.el-menu-item-group__title) {
          padding: vars.$spacing-sm vars.$spacing-md vars.$spacing-xs;
          font-size: vars.$font-size-xs;
        }
        
        :deep(.el-menu-item) {
          height: 44px;
          line-height: 44px;
          padding: 0 vars.$spacing-md;
          
          .el-icon {
            font-size: vars.$font-size-base;
          }
          
          span {
            font-size: vars.$font-size-sm;
          }
        }
      }
    }
    
    .sidebar-footer {
      padding: vars.$spacing-md;
      
      .logout-btn {
        font-size: vars.$font-size-sm;
      }
    }
  }
}

// 超小屏幕優化
@include mixins.media-down(sm) {
  .member-sidebar {
    width: 100vw;
    
    &.mobile-sidebar {
      width: 100vw;
    }
    
    .sidebar-header {
      .user-info {
        gap: vars.$spacing-sm;
        
        .user-avatar {
          width: 40px;
          height: 40px;
        }
      }
    }
  }
}

// 觸控設備優化
@media (hover: none) and (pointer: coarse) {
  .member-sidebar {
    .sidebar-nav {
      .sidebar-menu {
        :deep(.el-menu-item) {
          height: 52px;
          line-height: 52px;
          
          &:hover {
            transform: none;
          }
          
          &:active {
            background: vars.$member-secondary;
            transform: scale(0.98);
          }
        }
      }
    }
  }
}
</style>