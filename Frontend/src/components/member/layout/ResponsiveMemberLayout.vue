<template>
  <div class="responsive-member-layout">
    <!-- 移動端頂部導航欄 -->
    <div class="mobile-header responsive-show-md-down">
      <div class="mobile-header-content">
        <button 
          class="mobile-nav-toggle"
          @click="toggleSidebar"
          :aria-label="sidebarOpen ? '關閉導航選單' : '開啟導航選單'"
          :aria-expanded="sidebarOpen"
        >
          <el-icon size="20">
            <Menu v-if="!sidebarOpen" />
            <Close v-else />
          </el-icon>
        </button>
        
        <h1 class="mobile-page-title">{{ pageTitle }}</h1>
        
        <div class="mobile-header-actions">
          <slot name="mobile-actions" />
        </div>
      </div>
    </div>

    <!-- 側邊欄遮罩 -->
    <div 
      class="sidebar-overlay"
      :class="{ 'is-visible': sidebarOpen }"
      @click="closeSidebar"
      v-show="sidebarOpen"
    />

    <!-- 主要佈局容器 -->
    <div class="layout-container">
      <!-- 側邊導航 -->
      <aside 
        class="member-sidebar"
        :class="{ 'is-open': sidebarOpen }"
        role="navigation"
        aria-label="會員功能導航"
      >
        <div class="sidebar-header responsive-show-md-down">
          <div class="sidebar-user-info">
            <el-avatar 
              :size="40" 
              :src="userAvatar" 
              class="user-avatar"
            />
            <div class="user-details">
              <div class="user-name">{{ userName }}</div>
              <div class="user-level">{{ userLevel }}</div>
            </div>
          </div>
          <button 
            class="sidebar-close-btn"
            @click="closeSidebar"
            aria-label="關閉導航選單"
          >
            <el-icon><Close /></el-icon>
          </button>
        </div>

        <nav class="sidebar-nav">
          <el-menu 
            :default-active="activeMenu"
            class="member-nav-menu"
            @select="handleMenuSelect"
          >
            <el-menu-item-group title="個人管理">
              <el-menu-item index="/member/dashboard">
                <el-icon><House /></el-icon>
                <span>會員中心</span>
              </el-menu-item>
              <el-menu-item index="/member/profile">
                <el-icon><User /></el-icon>
                <span>個人資料</span>
              </el-menu-item>
            </el-menu-item-group>
            
            <el-menu-item-group title="活動記錄">
              <el-menu-item index="/member/reservations">
                <el-icon><Calendar /></el-icon>
                <span>預約記錄</span>
              </el-menu-item>
              <el-menu-item index="/member/comments">
                <el-icon><ChatDotRound /></el-icon>
                <span>評論管理</span>
              </el-menu-item>
              <!-- <el-menu-item index="/member/points">
                <el-icon><Trophy /></el-icon>
                <span>積分記錄</span>
              </el-menu-item> -->
              <el-menu-item index="/member/notifications">
                <el-icon><Bell /></el-icon>
                <span>通知中心</span>
              </el-menu-item>
            </el-menu-item-group>
          </el-menu>
        </nav>
      </aside>

      <!-- 主內容區域 -->
      <main class="main-content" role="main">
        <!-- 桌面端頁面標題 -->
        <div class="desktop-header responsive-hide-md-down">
          <div class="breadcrumb-container">
            <el-breadcrumb separator="/">
              <el-breadcrumb-item to="/member/center">會員中心</el-breadcrumb-item>
              <el-breadcrumb-item v-if="breadcrumbs.length > 0">
                {{ breadcrumbs[breadcrumbs.length - 1] }}
              </el-breadcrumb-item>
            </el-breadcrumb>
          </div>
          
          <div class="page-header-content">
            <h1 class="page-title">{{ pageTitle }}</h1>
            <p v-if="pageDescription" class="page-description">{{ pageDescription }}</p>
          </div>
          
          <div class="page-actions">
            <slot name="page-actions" />
          </div>
        </div>

        <!-- 頁面內容 -->
        <div class="page-content-wrapper">
          <slot />
        </div>
      </main>
    </div>
  </div>
</template>

<script setup>
import { ref, computed, onMounted, onUnmounted } from 'vue'
import { useRoute, useRouter } from 'vue-router'
import { useAuthStore } from '@/stores/auth'
import { 
  Menu, 
  Close, 
  House, 
  User, 
  Calendar, 
  ChatDotRound, 
  Trophy, 
  Bell 
} from '@element-plus/icons-vue'

const props = defineProps({
  pageTitle: {
    type: String,
    default: '會員中心'
  },
  pageDescription: {
    type: String,
    default: ''
  },
  breadcrumbs: {
    type: Array,
    default: () => []
  }
})

const route = useRoute()
const router = useRouter()
const authStore = useAuthStore()

const sidebarOpen = ref(false)

// 計算屬性
const activeMenu = computed(() => route.path)
const userName = computed(() => authStore.user?.nickname || '會員')
const userLevel = computed(() => authStore.user?.level || '一般會員')
const userAvatar = computed(() => authStore.user?.avatar || '')

// 方法
const toggleSidebar = () => {
  sidebarOpen.value = !sidebarOpen.value
}

const closeSidebar = () => {
  sidebarOpen.value = false
}

const handleMenuSelect = (index) => {
  router.push(index)
  closeSidebar()
}

// 處理窗口大小變化
const handleResize = () => {
  if (window.innerWidth >= 992) {
    sidebarOpen.value = false
  }
}

// 處理 ESC 鍵關閉側邊欄
const handleKeydown = (event) => {
  if (event.key === 'Escape' && sidebarOpen.value) {
    closeSidebar()
  }
}

// 生命週期
onMounted(() => {
  window.addEventListener('resize', handleResize)
  document.addEventListener('keydown', handleKeydown)
})

onUnmounted(() => {
  window.removeEventListener('resize', handleResize)
  document.removeEventListener('keydown', handleKeydown)
})
</script>

<style lang="scss" scoped>
@use '@/styles/variables' as vars;
@use '@/styles/mixins' as mx;
@use '@/styles/responsive' as resp;

.responsive-member-layout {
  min-height: 100vh;
  background: vars.$member-background;
}

// 移動端頂部導航欄
.mobile-header {
  position: sticky;
  top: 0;
  z-index: vars.$z-index-sticky;
  background: white;
  border-bottom: 1px solid vars.$border-light;
  box-shadow: vars.$shadow-light;
  
  .mobile-header-content {
    display: flex;
    align-items: center;
    justify-content: space-between;
    padding: vars.$spacing-md;
    max-width: 100%;
  }
  
  .mobile-nav-toggle {
    background: none;
    border: none;
    color: vars.$text-primary;
    margin: 0;
    @include resp.touch-friendly-button();
    
    &:hover {
      background: vars.$bg-lighter;
      transform: none;
      box-shadow: none;
    }
  }
  
  .mobile-page-title {
    flex: 1;
    margin: 0 vars.$spacing-md;
    font-size: vars.$font-size-lg;
    font-weight: vars.$font-weight-medium;
    color: vars.$text-primary;
    text-align: center;
    @include mx.text-ellipsis();
  }
  
  .mobile-header-actions {
    display: flex;
    align-items: center;
    gap: vars.$spacing-sm;
  }
}

// 側邊欄遮罩
.sidebar-overlay {
  @include mx.media-down(lg) {
    position: fixed;
    top: 0;
    left: 0;
    width: 100vw;
    height: 100vh;
    background: rgba(0, 0, 0, 0.5);
    z-index: vars.$z-index-modal-backdrop;
    opacity: 0;
    visibility: hidden;
    transition: all 0.3s ease;
    
    &.is-visible {
      opacity: 1;
      visibility: visible;
    }
  }
}

// 主要佈局容器
.layout-container {
  display: flex;
  min-height: calc(100vh - 60px);
  
  @include mx.media-up(lg) {
    min-height: 100vh;
  }
}

// 側邊導航
.member-sidebar {
  width: 280px;
  background: white;
  border-right: 1px solid vars.$border-light;
  box-shadow: vars.$shadow-light;
  
  @include mx.media-down(lg) {
    position: fixed;
    top: 0;
    left: -280px;
    height: 100vh;
    z-index: vars.$z-index-modal;
    transition: left 0.3s ease;
    
    &.is-open {
      left: 0;
    }
  }
  
  .sidebar-header {
    padding: vars.$spacing-lg vars.$spacing-md;
    border-bottom: 1px solid vars.$border-light;
    display: flex;
    align-items: center;
    justify-content: space-between;
    
    .sidebar-user-info {
      display: flex;
      align-items: center;
      gap: vars.$spacing-sm;
      flex: 1;
      
      .user-avatar {
        flex-shrink: 0;
      }
      
      .user-details {
        flex: 1;
        min-width: 0;
        
        .user-name {
          font-weight: vars.$font-weight-medium;
          color: vars.$text-primary;
          @include mx.text-ellipsis();
        }
        
        .user-level {
          font-size: vars.$font-size-sm;
          color: vars.$text-secondary;
          @include mx.text-ellipsis();
        }
      }
    }
    
    .sidebar-close-btn {
      background: none;
      border: none;
      color: vars.$text-secondary;
      margin: 0;
      @include resp.touch-friendly-button();
      
      &:hover {
        background: vars.$bg-lighter;
        color: vars.$text-primary;
        transform: none;
        box-shadow: none;
      }
    }
  }
  
  .sidebar-nav {
    height: calc(100% - 80px);
    overflow-y: auto;
    
    .member-nav-menu {
      border: none;
      
      .el-menu-item-group__title {
        padding: vars.$spacing-md vars.$spacing-lg vars.$spacing-sm;
        font-size: vars.$font-size-sm;
        font-weight: vars.$font-weight-medium;
        color: vars.$text-secondary;
      }
      
      .el-menu-item {
        height: 48px;
        line-height: 48px;
        margin: 0 vars.$spacing-md vars.$spacing-xs;
        border-radius: vars.$border-radius-base;
        
        &:hover {
          background: vars.$member-secondary;
        }
        
        &.is-active {
          background: vars.$member-primary;
          color: white;
          
          .el-icon {
            color: white;
          }
        }
        
        .el-icon {
          margin-right: vars.$spacing-sm;
        }
      }
    }
  }
}

// 主內容區域
.main-content {
  flex: 1;
  display: flex;
  flex-direction: column;
  min-width: 0;
  
  @include mx.media-down(lg) {
    width: 100%;
  }
}

// 桌面端頁面標題
.desktop-header {
  background: white;
  border-bottom: 1px solid vars.$border-light;
  padding: vars.$spacing-lg;
  
  .breadcrumb-container {
    margin-bottom: vars.$spacing-md;
    
    :deep(.el-breadcrumb__item) {
      .el-breadcrumb__inner {
        color: vars.$text-secondary;
        font-size: vars.$font-size-sm;
        
        &:hover {
          color: vars.$member-primary;
        }
      }
      
      &:last-child .el-breadcrumb__inner {
        color: vars.$text-primary;
        font-weight: vars.$font-weight-medium;
      }
    }
  }
  
  .page-header-content {
    margin-bottom: vars.$spacing-md;
    
    .page-title {
      margin: 0 0 vars.$spacing-xs 0;
      font-size: vars.$h2-font-size;
      font-weight: vars.$font-weight-bold;
      color: vars.$member-primary;
    }
    
    .page-description {
      margin: 0;
      color: vars.$text-secondary;
      font-size: vars.$font-size-base;
    }
  }
  
  .page-actions {
    display: flex;
    gap: vars.$spacing-sm;
    flex-wrap: wrap;
  }
}

// 頁面內容包裝器
.page-content-wrapper {
  flex: 1;
  padding: vars.$spacing-lg;
  
  @include mx.media-down(md) {
    padding: vars.$spacing-md;
  }
  
  @include mx.media-down(sm) {
    padding: vars.$spacing-sm;
  }
}

// 響應式工具類應用
@include mx.media-down(md) {
  .responsive-hide-md-down {
    display: none !important;
  }
  
  .responsive-show-md-down {
    display: block !important;
  }
}

@include mx.media-up(md) {
  .responsive-show-md-down {
    display: none !important;
  }
}

// Element Plus 組件樣式調整
:deep(.el-menu-item-group) {
  .el-menu-item-group__title {
    padding: vars.$spacing-md vars.$spacing-lg vars.$spacing-sm;
  }
}

:deep(.el-breadcrumb) {
  .el-breadcrumb__separator {
    color: vars.$text-placeholder;
  }
}

// 可訪問性增強
@media (prefers-reduced-motion: reduce) {
  .member-sidebar,
  .sidebar-overlay {
    transition: none !important;
  }
}

// 焦點樣式
.mobile-nav-toggle:focus,
.sidebar-close-btn:focus {
  outline: 2px solid vars.$member-primary;
  outline-offset: 2px;
}
</style>