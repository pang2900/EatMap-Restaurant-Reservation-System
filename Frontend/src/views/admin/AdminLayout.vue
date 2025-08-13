<template>
  <div class="admin-layout">
    <!-- 側邊欄 -->
    <aside 
      class="admin-sidebar" 
      :class="{ 
        'sidebar-collapsed': sidebarCollapsed && !isMobile,
        'sidebar-hidden': isMobile && !sidebarVisible,
        'sidebar-mobile': isMobile
      }"
    >
      <!-- 側邊欄頭部 -->
      <div class="sidebar-header">
        <div class="logo-container">
          <img src="@/images/EatMap-NoBG.png" alt="EatMap" class="sidebar-logo" />
          <span v-if="!sidebarCollapsed" class="sidebar-title">系統管理</span>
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
          <div class="user-name">{{ authStore.user?.nickname || '管理員' }}</div>
          <div class="user-role">系統管理員</div>
        </div>
      </div>

      <!-- 導航選單 -->
      <nav class="sidebar-nav">
        <NavSection 
          v-for="section in navigationStore.visibleSections" 
          :key="section.id"
          :section="section"
          :sidebar-collapsed="sidebarCollapsed"
          @item-click="handleNavItemClick"
          @section-toggle="handleSectionToggle"
        />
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

    <!-- 行動裝置側邊欄遮罩 -->
    <div 
      v-if="isMobile && sidebarVisible" 
      class="sidebar-overlay"
      @click="sidebarVisible = false"
    ></div>

    <!-- 主要內容區域 -->
    <main class="admin-content">
      <!-- 頂部導航欄 -->
      <header class="content-header">
        <div class="header-content">
          <div class="header-left">
            <!-- 行動裝置選單按鈕 -->
            <button 
              v-if="isMobile"
              class="mobile-menu-button"
              @click="toggleSidebar"
              :title="sidebarVisible ? '關閉選單' : '開啟選單'"
            >
              <i :class="sidebarVisible ? 'fas fa-times' : 'fas fa-bars'"></i>
            </button>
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
            
            <!-- 通知中心 -->
            <NotificationCenter />
            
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
          <h6>用戶管理</h6>
          <el-button link @click="quickAction('create-user')">
            <i class="fas fa-user-plus me-2"></i>新增用戶
          </el-button>
          <el-button link @click="quickAction('member-management')">
            <i class="fas fa-user-cog me-2"></i>會員管理
          </el-button>
          <el-button link @click="quickAction('role-management')">
            <i class="fas fa-user-shield me-2"></i>角色管理
          </el-button>
          <el-button link @click="quickAction('bulk-import')">
            <i class="fas fa-upload me-2"></i>批量匯入
          </el-button>
        </div>
        
        <div class="action-group">
          <h6>餐廳管理</h6>
          <el-button link @click="quickAction('approve-restaurant')">
            <i class="fas fa-check me-2"></i>快速審核
          </el-button>
          <el-button link @click="quickAction('restaurant-management')">
            <i class="fas fa-store me-2"></i>餐廳管理
          </el-button>
        </div>
        
        <div class="action-group">
          <h6>通知管理</h6>
          <el-button link @click="quickAction('send-notification')">
            <i class="fas fa-bell me-2"></i>發送通知
          </el-button>
          <el-button link @click="quickAction('notification-management')">
            <i class="fas fa-list me-2"></i>通知列表
          </el-button>
        </div>
        
        <div class="action-group">
          <h6>系統管理</h6>
          <el-button link @click="quickAction('system-backup')">
            <i class="fas fa-database me-2"></i>系統備份
          </el-button>
          <el-button type="primary" link @click="quickAction('clear-cache')">
            <i class="fas fa-broom me-2"></i>清除快取
          </el-button>
        </div>
      </div>
    </el-drawer>

    <!-- 性能監控器 - 暫時隱藏 -->
    <!-- <PerformanceMonitor /> -->
  </div>
</template>

<script setup>
import { ref, computed, onMounted, onUnmounted, watch } from 'vue';
import { useRouter, useRoute } from 'vue-router';
import { useAuthStore } from '@/stores/auth';
import { useAdminStore } from '@/stores/admin';
import { useNavigationStore } from '@/stores/navigation';
import NavSection from '@/components/admin/navigation/NavSection.vue';
import NotificationCenter from '@/components/admin/feedback/NotificationCenter.vue';
// import PerformanceMonitor from '@/components/admin/feedback/PerformanceMonitor.vue'; // 暫時隱藏
import { useFeedback } from '@/composables/useFeedback';
import { ElButton, ElDropdown, ElDropdownMenu, ElDropdownItem, ElAvatar, ElDrawer } from 'element-plus';

const router = useRouter();
const route = useRoute();
const authStore = useAuthStore();
const adminStore = useAdminStore();
const navigationStore = useNavigationStore();
const feedback = useFeedback();

// 響應式資料
const sidebarCollapsed = ref(false);
const showQuickActions = ref(false);
const isMobile = ref(false);
const sidebarVisible = ref(true);

// 計算屬性
const pageTitle = computed(() => {
  return navigationStore.pageTitle;
});

const breadcrumbs = computed(() => {
  return navigationStore.breadcrumbs;
});

// 方法
const toggleSidebar = () => {
  if (isMobile.value) {
    // 行動裝置：切換側邊欄顯示/隱藏
    sidebarVisible.value = !sidebarVisible.value;
  } else {
    // 桌面裝置：切換側邊欄展開/收合
    sidebarCollapsed.value = !sidebarCollapsed.value;
    // 同步到導覽 store
    navigationStore.setSidebarCollapsed(sidebarCollapsed.value);
    // 保存到 localStorage
    localStorage.setItem('admin-sidebar-collapsed', sidebarCollapsed.value.toString());
  }
  // 追蹤用戶行為
  feedback.trackClick('sidebar_toggle', { 
    collapsed: sidebarCollapsed.value,
    visible: sidebarVisible.value,
    isMobile: isMobile.value 
  });
};

const checkMobileView = () => {
  isMobile.value = window.innerWidth < 768;
  if (isMobile.value) {
    sidebarVisible.value = false; // 行動裝置預設隱藏側邊欄
  } else {
    sidebarVisible.value = true; // 桌面裝置預設顯示側邊欄
  }
};

const handleResize = () => {
  checkMobileView();
};

const handleLogout = async () => {
  feedback.trackClick('admin_logout');
  feedback.showInfo('正在登出...');
  try {
    await authStore.logout();
    feedback.showSuccess('登出成功');
    router.push({ name: 'Login' });
  } catch (error) {
    console.error('登出失敗:', error);
    feedback.showError('登出失敗，但已清除本地狀態');
    // 即使登出失敗，也要導向登入頁面
    router.push({ name: 'Login' });
  }
};

const handleUserMenuCommand = (command) => {
  switch (command) {
    case 'profile':
      router.push({ name: 'AdminProfile' });
      break;
    case 'settings':
      router.push({ name: 'AdminSettings' });
      break;
    case 'logout':
      handleLogout();
      break;
  }
};

const quickAction = (action) => {
  showQuickActions.value = false;
  feedback.trackClick('quick_action', { action });
  
  switch (action) {
    case 'create-user':
      router.push({ name: 'AdminUserManagement', query: { action: 'create' } });
      break;
    case 'member-management':
      router.push({ name: 'AdminUserManagement' });
      break;
    case 'role-management':
      router.push({ name: 'AdminRoleManagement' });
      break;
    case 'bulk-import':
      feedback.showWarning('批量匯入功能正在開發中，敬請期待！');
      break;
    case 'approve-restaurant':
      router.push({ name: 'AdminRestaurantApproval' });
      break;
    case 'restaurant-management':
      router.push({ name: 'AdminRestaurantManagement' });
      break;
    case 'send-notification':
      router.push({ name: 'AdminNotificationManagement', query: { action: 'create' } });
      break;
    case 'notification-management':
      router.push({ name: 'AdminNotificationManagement' });
      break;
    case 'system-backup':
      feedback.showWarning('系統備份功能正在開發中，敬請期待！');
      break;
    case 'clear-cache':
      feedback.showWarning('清除快取功能正在開發中，敬請期待！');
      break;
  }
};

const fetchPendingApplications = async () => {
  try {
    await adminStore.fetchPendingCount();
  } catch (error) {
    console.error('❌ AdminLayout: 獲取待審核申請數量失敗:', error);
  }
};

const handleNavItemClick = (item) => {
  // 導覽項目點擊處理
  console.log('Navigation item clicked:', item);
};

const handleSectionToggle = (sectionId, collapsed) => {
  // 分組折疊狀態變更處理
  console.log('Section toggle:', sectionId, collapsed);
};

// 生命週期
onMounted(() => {
  // 初始化反饋系統
  feedback.trackPageLoad('AdminLayout');
  feedback.monitorPerformance();
  
  // 初始化導覽系統
  navigationStore.initialize();
  
  // 檢查是否為行動裝置
  checkMobileView();
  
  // 恢復側邊欄狀態（僅桌面裝置）
  if (!isMobile.value) {
    const savedState = localStorage.getItem('admin-sidebar-collapsed');
    if (savedState !== null) {
      sidebarCollapsed.value = savedState === 'true';
    }
  }
  
  // 同步側邊欄狀態到導覽 store
  navigationStore.setSidebarCollapsed(sidebarCollapsed.value);
  
  // 根據當前路由更新導覽狀態
  navigationStore.updateActiveFromRoute(route.name);
  
  // 獲取待審核申請數量
  fetchPendingApplications();
  
  // 監聽視窗大小變化
  window.addEventListener('resize', handleResize);
});

// 清理事件監聽器
onUnmounted(() => {
  window.removeEventListener('resize', handleResize);
});

// 監聽路由變化
watch(() => route.name, (newRouteName) => {
  // 更新導覽狀態
  navigationStore.updateActiveFromRoute(newRouteName);
});

// 監聽待審核申請數量變化，更新徽章
watch(() => adminStore.pendingApplicationsCount, (newCount) => {
  navigationStore.setBadgeCount('AdminRestaurantApproval', newCount);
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
  background: var(--dashboard-admin-avatar-bg, linear-gradient(45deg, #3498db, #2980b9));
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
    color: var(--dashboard-admin-primary, #3498db);
  }
}

/* 行動裝置選單按鈕 */
.mobile-menu-button {
  display: flex;
  align-items: center;
  justify-content: center;
  width: 40px;
  height: 40px;
  background: none;
  border: 1px solid var(--dashboard-border-light, #e9ecef);
  border-radius: 8px;
  color: var(--dashboard-text-primary, #2c3e50);
  cursor: pointer;
  margin-right: 16px;
  transition: all 0.2s ease;

  &:hover {
    background-color: var(--dashboard-bg-light, #f8f9fa);
    border-color: var(--dashboard-admin-primary, #3498db);
    color: var(--dashboard-admin-primary, #3498db);
  }

  i {
    font-size: 16px;
  }
}

/* 側邊欄遮罩 */
.sidebar-overlay {
  position: fixed;
  top: 0;
  left: 0;
  right: 0;
  bottom: 0;
  background-color: rgba(0, 0, 0, 0.5);
  z-index: 999;
  backdrop-filter: blur(2px);
}

/* 側邊欄行動裝置樣式 */
.admin-sidebar {
  &.sidebar-mobile {
    position: fixed;
    left: 0;
    top: 0;
    height: 100vh;
    z-index: 1000;
    transition: transform 0.3s vars.$ease-out-quart;
    box-shadow: 2px 0 12px rgba(0, 0, 0, 0.15);
    
    &.sidebar-hidden {
      transform: translateX(-100%);
    }
  }
}

/* 響應式設計 */
@include mixins.media-down(lg) {
  .page-content {
    padding: 20px;
  }
  
  .header-right {
    gap: 12px;
  }
}

@include mixins.media-down(md) {
  .admin-content {
    margin-left: 0;
  }
  
  .content-header {
    padding: 12px 16px;
    
    .header-content {
      gap: 12px;
    }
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
  
  .user-menu-trigger {
    padding: 2px 4px;
  }
}

@include mixins.media-down(sm) {
  :deep(.el-breadcrumb) {
    display: none;
  }
  
  .header-left {
    flex: 1;
    display: flex;
    align-items: center;
  }
  
  .header-right {
    flex: none;
    gap: 4px;
  }
  
  .quick-actions {
    display: none;
  }
  
  .page-content {
    padding: 12px;
  }
  
  .page-title {
    font-size: 18px;
    margin-bottom: 0;
  }
  
  .mobile-menu-button {
    width: 36px;
    height: 36px;
    margin-right: 12px;
    
    i {
      font-size: 14px;
    }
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
