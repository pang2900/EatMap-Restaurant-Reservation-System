<template>
  <div class="admin-layout">
    <!-- 側邊欄 -->
    <aside class="admin-sidebar" :class="{ 'sidebar-collapsed': sidebarCollapsed }">
      <!-- 側邊欄頭部 -->
      <div class="sidebar-header">
        <div class="logo-container">
          <img src="@/images/EatMap-NoBG.png" alt="EatMap" class="sidebar-logo" />
          <span v-if="!sidebarCollapsed" class="sidebar-title">會員中心</span>
        </div>
        <button 
          class="sidebar-toggle"
          @click="toggleSidebar"
          :title="sidebarCollapsed ? '展開側邊欄' : '收合側邊欄'"
        >
          <i :class="sidebarCollapsed ? 'fas fa-chevron-right' : 'fas fa-chevron-left'"></i>
        </button>
      </div>

      <!-- 用戶資訊 -->
      <div class="user-info" v-if="!sidebarCollapsed">
        <div class="user-avatar">
          <i class="fas fa-user-shield"></i>
        </div>
        <div class="user-details">
          <div class="user-name">{{ authStore.user?.nickname || '會員' }}</div>
          <div class="user-role">一般會員</div>
        </div>
      </div>

      <!-- 導航選單 -->
      <nav class="sidebar-nav">
        <!-- 儀表板 -->
        <div class="nav-section">
          <div class="nav-section-title" v-if="!sidebarCollapsed">總覽</div>
          <router-link 
            :to="{ name: 'MemberDashboard' }" 
            class="nav-link"
            :title="sidebarCollapsed ? '儀表板' : ''"
          >
            <i class="fas fa-tachometer-alt nav-icon"></i>
            <span v-if="!sidebarCollapsed" class="nav-text">儀表板</span>
          </router-link>
        </div>

        <!-- 個人資料 -->
        <div class="nav-section">
          <div class="nav-section-title" v-if="!sidebarCollapsed">個人設定</div>
          <router-link 
            :to="{ name: 'MemberProfile' }" 
            class="nav-link"
            :title="sidebarCollapsed ? '個人資料' : ''"
          >
            <i class="fas fa-user-edit nav-icon"></i>
            <span v-if="!sidebarCollapsed" class="nav-text">個人資料</span>
          </router-link>
        </div>

        <!-- 預約管理 -->
        <div class="nav-section">
          <div class="nav-section-title" v-if="!sidebarCollapsed">預約管理</div>
          <router-link 
            :to="{ name: 'MyReservations' }" 
            class="nav-link"
            :title="sidebarCollapsed ? '我的預約' : ''"
          >
            <i class="fas fa-calendar-alt nav-icon"></i>
            <span v-if="!sidebarCollapsed" class="nav-text">我的預約</span>
          </router-link>
        </div>

        <!-- 評論管理 -->
        <div class="nav-section">
          <div class="nav-section-title" v-if="!sidebarCollapsed">評論管理</div>
          <router-link 
            :to="{ name: 'MemberCommentManagement' }" 
            class="nav-link"
            :title="sidebarCollapsed ? '我的評論' : ''"
          >
            <i class="fas fa-comments nav-icon"></i>
            <span v-if="!sidebarCollapsed" class="nav-text">我的評論</span>
          </router-link>
        </div>

        <!-- 積分管理 - 功能暫停 -->
        <!-- <div class="nav-section">
          <div class="nav-section-title" v-if="!sidebarCollapsed">積分管理</div>
          <router-link 
            :to="{ name: 'MemberPoints' }" 
            class="nav-link"
            :title="sidebarCollapsed ? '我的積分（暫停服務）' : ''"
          >
            <i class="fas fa-coins nav-icon"></i>
            <span v-if="!sidebarCollapsed" class="nav-text">我的積分</span>
            <span v-if="!sidebarCollapsed" class="nav-badge">暫停</span>
          </router-link>
        </div> -->

        <!-- 通知中心 -->
        <div class="nav-section">
          <div class="nav-section-title" v-if="!sidebarCollapsed">通知中心</div>
          <router-link 
            :to="{ name: 'MemberNotificationCenter' }" 
            class="nav-link"
            :title="sidebarCollapsed ? '通知中心' : ''"
          >
            <i class="fas fa-bell nav-icon"></i>
            <span v-if="!sidebarCollapsed" class="nav-text">通知中心</span>
          </router-link>
        </div>
      </nav>

      <!-- 側邊欄底部 -->
      <div class="sidebar-footer">
        <button 
          @click="handleLogout" 
          class="logout-button"
          :title="sidebarCollapsed ? '登出' : ''"
        >
          <i class="fas fa-sign-out-alt"></i>
          <span v-if="!sidebarCollapsed">登出</span>
        </button>
      </div>
    </aside>

    <!-- 主要內容區域 -->
    <main class="admin-content">
      <!-- 頂部導航欄 -->
      <header class="content-header">
        <div class="header-content">
          <div class="header-left">
            <h1 class="page-title">{{ pageTitle }}</h1>
            <el-breadcrumb separator-class="el-icon-arrow-right">
              <el-breadcrumb-item v-for="item in breadcrumbs" :key="item.text" :to="item.to">
                {{ item.text }}
              </el-breadcrumb-item>
            </el-breadcrumb>
          </div>
          
          <div class="header-right">
            <!-- 快速操作 -->
            <div class="quick-actions">
              <el-button 
                type="primary" 
                size="small"
                @click="showQuickActions = !showQuickActions"
              >
                <i class="fas fa-plus"></i>
                快速操作
              </el-button>
            </div>
            
            <!-- 通知按鈕 -->
            <NotificationButton :show-preview="true" />
            
            <!-- 用戶選單 -->
            <el-dropdown @command="handleUserMenuCommand">
              <div class="user-menu-trigger">
                <el-avatar :size="32" class="user-avatar-small">
                  <i class="fas fa-user"></i>
                </el-avatar>
                <i class="fas fa-chevron-down"></i>
              </div>
              <template #dropdown>
                <el-dropdown-menu>
                  <el-dropdown-item command="profile">
                    <i class="fas fa-user me-2"></i>個人資料
                  </el-dropdown-item>
                  <el-dropdown-item command="settings">
                    <i class="fas fa-cog me-2"></i>設定
                  </el-dropdown-item>
                  <el-dropdown-item divided command="logout">
                    <i class="fas fa-sign-out-alt me-2"></i>登出
                  </el-dropdown-item>
                </el-dropdown-menu>
              </template>
            </el-dropdown>
          </div>
        </div>
      </header>

      <!-- 頁面內容 -->
      <div class="page-content">
        <router-view></router-view>
      </div>
    </main>

    <!-- 快速操作面板 -->
    <el-drawer
      v-model="showQuickActions"
      title="快速操作"
      direction="rtl"
      size="300px"
    >
      <div class="quick-actions-panel">
        <div class="action-group">
          <h6>快速預約</h6>
          <el-button link @click="quickAction('new-reservation')">
            <i class="fas fa-plus me-2"></i>立即預約餐廳
          </el-button>
          <el-button link @click="quickAction('find-restaurants')">
            <i class="fas fa-search me-2"></i>探索附近餐廳
          </el-button>
        </div>
        
        <div class="action-group">
          <h6>餐廳服務</h6>
          <el-button link @click="quickAction('apply-restaurant-admin')" v-if="!isRestaurantOwner">
            <i class="fas fa-store me-2"></i>申請成為餐廳管理員
          </el-button>
          <el-button link @click="quickAction('restaurant-feedback')">
            <i class="fas fa-comment-dots me-2"></i>餐廳意見回饋
          </el-button>
        </div>
        
        <div class="action-group">
          <h6>外部連結</h6>
          <el-button link @click="quickAction('help-center')">
            <i class="fas fa-question-circle me-2"></i>幫助中心
          </el-button>
          <el-button link @click="quickAction('contact-support')">
            <i class="fas fa-headset me-2"></i>聯絡客服
          </el-button>
        </div>
        
        <div class="action-group">
          <h6>系統功能</h6>
          <el-button link @click="quickAction('clear-cache')">
            <i class="fas fa-broom me-2"></i>清除瀏覽器快取
          </el-button>
          <el-button link @click="quickAction('download-app')">
            <i class="fas fa-mobile-alt me-2"></i>下載手機 APP
          </el-button>
        </div>
      </div>
    </el-drawer>
  </div>
</template>

<script setup>
import { ref, computed, onMounted, watch } from 'vue';
import { useRouter, useRoute } from 'vue-router';
import { useAuthStore } from '@/stores/auth';
import { NotificationButton } from '@/components/common';
import { ElButton, ElDropdown, ElDropdownMenu, ElDropdownItem, ElAvatar, ElDrawer, ElMessage } from 'element-plus';

const router = useRouter();
const route = useRoute();
const authStore = useAuthStore();

// 響應式資料
const sidebarCollapsed = ref(false);
const showQuickActions = ref(false);
const pendingApplications = ref(0);

// 計算屬性
const pageTitle = computed(() => {
  const routeMeta = route.meta;
  return routeMeta?.title || route.name || '會員中心';
});

const breadcrumbs = computed(() => {
  return route.matched
    .filter(item => item.meta && item.meta.title)
    .map(item => ({
      text: item.meta.title,
      to: item.path
    }));
});

const isRestaurantOwner = computed(() => {
  return authStore.user?.roles?.includes('RestaurantAdmin') || false;
});

// 方法
const toggleSidebar = () => {
  sidebarCollapsed.value = !sidebarCollapsed.value;
  // 保存到 localStorage
  localStorage.setItem('admin-sidebar-collapsed', sidebarCollapsed.value.toString());
};

const handleLogout = () => {
  authStore.logout();
  router.push({ name: 'Login' });
};

const handleUserMenuCommand = (command) => {
  switch (command) {
    case 'profile':
      router.push({ name: 'MemberProfile' });
      break;
    case 'settings':
      router.push({ name: 'MemberNotificationSettings' });
      break;
    case 'logout':
      handleLogout();
      break;
  }
};

const quickAction = (action) => {
  showQuickActions.value = false;
  
  switch (action) {
    case 'new-reservation':
      router.push('/restaurants');
      ElMessage.success('正在為您尋找最佳餐廳...');
      break;
    case 'find-restaurants':
      router.push('/restaurants');
      break;
    case 'apply-restaurant-admin':
      router.push({ name: 'MemberApplicationForm' });
      break;
    case 'restaurant-feedback':
      ElMessage.info('餐廳意見回饋功能開發中，您可以透過評論功能提供意見');
      break;
    case 'help-center':
      // 可以開啟外部連結或內部幫助頁面
      window.open('/help', '_blank');
      break;
    case 'contact-support':
      ElMessage.info('客服功能開發中，如有問題請聯絡 support@eatmap.com');
      break;
    case 'clear-cache':
      // 清除瀏覽器快取
      if ('caches' in window) {
        caches.keys().then(names => {
          names.forEach(name => {
            caches.delete(name);
          });
        });
      }
      // 清除 localStorage 中的快取資料（保留用戶設定）
      const keysToKeep = ['admin-sidebar-collapsed', 'user-preferences'];
      const allKeys = Object.keys(localStorage);
      allKeys.forEach(key => {
        if (!keysToKeep.includes(key)) {
          localStorage.removeItem(key);
        }
      });
      ElMessage.success('快取已清除，頁面將重新載入');
      setTimeout(() => {
        window.location.reload();
      }, 1500);
      break;
    case 'download-app':
      ElMessage.info('手機 APP 即將推出，敬請期待！');
      break;
    default:
      ElMessage.warning('功能開發中');
  }
};



// 生命週期
onMounted(() => {
  // 恢復側邊欄狀態
  const savedState = localStorage.getItem('admin-sidebar-collapsed');
  if (savedState !== null) {
    sidebarCollapsed.value = savedState === 'true';
  }
  
  // 獲取待審核申請數量
  // fetchPendingApplications();
});

// 監聽路由變化
watch(() => route.name, () => {
  // 路由變化時可以執行一些操作
});
</script>

<style scoped lang="scss">
@use '@/styles/variables' as vars;
@use '@/styles/mixins' as mixins;
@use '@/styles/dashboard-tokens' as dashboard;

.admin-layout {
  display: flex;
  height: 100vh;
  background-color: var(--dashboard-bg, #f5f7fa);
  --sidebar-width: 280px;
  --sidebar-collapsed-width: 70px;
}

/* 側邊欄樣式 */
.admin-sidebar {
  width: var(--sidebar-width);
  background: var(--dashboard-admin-sidebar-bg, linear-gradient(180deg, #2c3e50 0%, #34495e 100%));
  color: var(--dashboard-admin-sidebar-text, #ecf0f1);
  display: flex;
  flex-direction: column;
  transition: width 0.3s vars.$ease-out-quart;
  box-shadow: 1px 0 6px rgba(0, 0, 0, 0.08);
  z-index: 1000;

  &.sidebar-collapsed {
    width: var(--sidebar-collapsed-width);
  }
}

.sidebar-header {
  display: flex;
  align-items: center;
  justify-content: space-between;
  padding: 20px 16px;
  border-bottom: 1px solid var(--dashboard-admin-sidebar-border, rgba(255, 255, 255, 0.1));
}

.logo-container {
  display: flex;
  align-items: center;
  gap: 12px;
}

.sidebar-logo {
  width: 32px;
  height: 32px;
  object-fit: contain;
}

.sidebar-title {
  font-size: 18px;
  font-weight: 600;
  color: var(--dashboard-admin-sidebar-title, #ecf0f1);
}

.sidebar-toggle {
  background: none;
  border: none;
  color: var(--dashboard-admin-sidebar-icon, #bdc3c7);
  font-size: 14px;
  cursor: pointer;
  padding: 4px;
  border-radius: 4px;
  transition: all 0.2s ease;

  &:hover {
    background-color: var(--dashboard-admin-sidebar-hover-bg, rgba(255, 255, 255, 0.1));
    color: var(--dashboard-admin-sidebar-text, #ecf0f1);
  }
}

.user-info {
  display: flex;
  align-items: center;
  gap: 12px;
  padding: 16px;
  background-color: var(--dashboard-admin-sidebar-user-bg, rgba(255, 255, 255, 0.05));
  margin: 0 16px 16px 16px;
  border-radius: 8px;
}

.user-avatar {
  width: 40px;
  height: 40px;
  background: var(--dashboard-member-avatar-bg, linear-gradient(45deg, #409eff, #66b1ff));
  border-radius: 50%;
  display: flex;
  align-items: center;
  justify-content: center;
  font-size: 18px;
}

.user-details {
  flex: 1;
}

.user-name {
  font-weight: 600;
  font-size: 14px;
  margin-bottom: 2px;
}

.user-role {
  font-size: 12px;
  color: var(--dashboard-admin-sidebar-muted, #bdc3c7);
}

/* 導航樣式 */
.sidebar-nav {
  flex: 1;
  padding: 0 8px;
  overflow-y: auto;
}

.nav-section {
  margin-bottom: 24px;
}

.nav-section-title {
  font-size: 12px;
  font-weight: 600;
  color: var(--dashboard-admin-sidebar-section-title, #95a5a6);
  text-transform: uppercase;
  letter-spacing: 0.5px;
  padding: 0 16px 8px 16px;
  margin-bottom: 8px;
}

.nav-link {
  display: flex;
  align-items: center;
  gap: 12px;
  padding: 12px 16px;
  color: var(--dashboard-admin-sidebar-link, #bdc3c7);
  text-decoration: none;
  border-radius: 8px;
  margin-bottom: 4px;
  transition: all 0.2s ease;
  position: relative;

  &:hover {
    background-color: var(--dashboard-admin-sidebar-hover-bg, rgba(255, 255, 255, 0.1));
    color: var(--dashboard-admin-sidebar-text, #ecf0f1);
    transform: translateX(4px);
  }

  &.router-link-active {
    background: var(--dashboard-admin-sidebar-active-bg, linear-gradient(45deg, #3498db, #2980b9));
    color: var(--dashboard-admin-sidebar-active-text, #ffffff);
    box-shadow: 0 2px 8px rgba(52, 152, 219, 0.3);
  }
}

.nav-icon {
  width: 18px;
  text-align: center;
  font-size: 16px;
}

.nav-text {
  flex: 1;
  font-size: 14px;
  font-weight: 500;
}

.nav-badge {
  background-color: var(--dashboard-danger-color, #e74c3c);
  color: #ffffff;
  font-size: 11px;
  font-weight: 600;
  padding: 2px 6px;
  border-radius: 10px;
  min-width: 18px;
  text-align: center;
}

.nav-text + .nav-badge {
  margin-left: 8px;
  background-color: #f39c12;
  font-size: 10px;
  padding: 1px 4px;
}

.sidebar-footer {
  padding: 16px;
  border-top: 1px solid var(--dashboard-admin-sidebar-border, rgba(255, 255, 255, 0.1));
}

.logout-button {
  width: 100%;
  display: flex;
  align-items: center;
  justify-content: center;
  gap: 8px;
  padding: 12px;
  background: none;
  border: 1px solid var(--dashboard-admin-sidebar-border, rgba(255, 255, 255, 0.2));
  color: var(--dashboard-admin-sidebar-link, #bdc3c7);
  border-radius: 8px;
  cursor: pointer;
  transition: all 0.2s ease;
  font-size: 14px;

  &:hover {
    background-color: rgba(231, 76, 60, 0.2);
    border-color: var(--dashboard-danger-color, #e74c3c);
    color: var(--dashboard-danger-color, #e74c3c);
  }
}

.admin-main-container {
  flex: 1;
  display: flex;
  flex-direction: column;
  overflow: hidden;
  padding-top: 70px; /* 為 NavBar 留出空間 */
}

.admin-content {
  flex: 1;
  display: flex;
  flex-direction: column;
  overflow: hidden;
  padding-top: 70px; /* 為 NavBar 留出空間 */
}

.content-header {
  background: var(--dashboard-card-bg, #ffffff);
  padding: 16px 24px;
  border-bottom: 1px solid var(--dashboard-border-light, #e9ecef);
  display: flex;
  align-items: center;
  justify-content: space-between;
  box-shadow: var(--dashboard-shadow-light, 0 2px 4px rgba(0, 0, 0, 0.05));
  
  .header-content {
    max-width: 1400px;
    margin: 0 auto;
    width: 100%;
    display: flex;
    align-items: center;
    justify-content: space-between;
  }
}

.header-left {
  flex: 1;
}

.page-title {
  font-size: 24px;
  font-weight: 600;
  color: var(--dashboard-text-primary, #2c3e50);
  margin-bottom: 4px;
}

.breadcrumb {
  display: flex;
  align-items: center;
  gap: 8px;
  font-size: 14px;
}

.breadcrumb-item {
  display: flex;
  align-items: center;
  gap: 8px;
}

.breadcrumb-link {
  color: var(--dashboard-admin-primary, #3498db);
  text-decoration: none;

  &:hover {
    text-decoration: underline;
  }
}

.breadcrumb-separator {
  color: var(--dashboard-text-muted, #95a5a6);
  font-size: 12px;
}

.header-right {
  display: flex;
  align-items: center;
  gap: 16px;
}

.quick-actions {
  display: flex;
  align-items: center;
}

.user-menu-trigger {
  display: flex;
  align-items: center;
  gap: 8px;
  cursor: pointer;
  padding: 4px 8px;
  border-radius: 6px;
  transition: background-color 0.2s ease;

  &:hover {
    background-color: var(--dashboard-bg-light, #f8f9fa);
  }
}

.user-avatar-small {
  background: var(--dashboard-admin-avatar-bg, linear-gradient(45deg, #3498db, #2980b9));
}

.page-content {
  flex: 1;
  padding: 24px;
  overflow-y: auto;
  background-color: var(--dashboard-bg, #f8f9fa);
  
  max-width: 1400px;
  margin: 0 auto;
  width: 100%;
}

/* 快速操作面板 */
.quick-actions-panel {
  padding: 16px 0;
}

:deep(.el-breadcrumb) {
  .el-breadcrumb__item {
    .el-breadcrumb__inner {
      color: var(--dashboard-text-secondary, #606266);
      font-weight: 600;

      &:hover {
        color: var(--dashboard-admin-primary, #3498db);
      }
    }

    &:last-child .el-breadcrumb__inner {
      color: var(--dashboard-text-primary, #2c3e50);
    }
  }

  .el-breadcrumb__separator {
    color: var(--dashboard-text-muted, #95a5a6);
  }
}

.action-group {
  margin-bottom: 24px;
}

.action-group h6 {
  font-size: 14px;
  font-weight: 600;
  color: var(--dashboard-text-primary, #2c3e50);
  margin-bottom: 12px;
  padding: 0 16px;
}

.action-group .el-button {
  width: 100%;
  justify-content: flex-start;
  padding: 12px 16px;
  border: none;
  border-radius: 0;
  color: var(--dashboard-text-secondary, #5a6c7d);

  &:hover {
    background-color: var(--dashboard-bg-light, #f8f9fa);
    color: var(--dashboard-member-primary, #409eff);
  }
}

/* 響應式設計 */
@include mixins.media-down(lg) {
  .page-content {
    padding: 20px;
  }
}

@include mixins.media-down(md) {
  .admin-sidebar {
    position: fixed;
    left: 0;
    top: 0;
    height: 100vh;
    z-index: 1000;
    transform: translateX(-100%);
    
    &.sidebar-show {
      transform: translateX(0);
    }
  }
  
  .admin-content {
    margin-left: 0;
  }
  
  .content-header {
    padding: 12px 16px;
  }
  
  .page-title {
    font-size: 20px;
  }
  
  .page-content {
    padding: 16px;
  }
  
  .header-right {
    gap: 8px;
  }
}

@include mixins.media-down(sm) {
  .breadcrumb {
    display: none;
  }
  
  .header-left,
  .header-right {
    flex: none;
  }
  
  .quick-actions {
    display: none;
  }
  
  .page-content {
    padding: 12px;
  }
}

/* 滾動條樣式 */
.sidebar-nav::-webkit-scrollbar {
  width: 4px;
}

.sidebar-nav::-webkit-scrollbar-track {
  background: rgba(255, 255, 255, 0.1);
}

.sidebar-nav::-webkit-scrollbar-thumb {
  background: rgba(255, 255, 255, 0.3);
  border-radius: 2px;
}

.sidebar-nav::-webkit-scrollbar-thumb:hover {
  background: rgba(255, 255, 255, 0.5);
}

.page-content::-webkit-scrollbar {
  width: 6px;
}

.page-content::-webkit-scrollbar-track {
  background: #f1f1f1;
}

.page-content::-webkit-scrollbar-thumb {
  background: #c1c1c1;
  border-radius: 3px;
}

.page-content::-webkit-scrollbar-thumb:hover {
  background: #a8a8a8;
}
</style>
