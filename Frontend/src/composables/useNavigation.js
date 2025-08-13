import { ref, computed, watch } from 'vue';
import { useRoute } from 'vue-router';
import { useAdminStore } from '@/stores/admin';
import { 
  navSections, 
  getVisibleNavSections, 
  findNavItemByRoute, 
  getNavItemPath,
  updateNavItemBadge,
  PageStatus 
} from '@/config/navigation';

/**
 * 導覽管理組合式函數
 * 提供導覽狀態管理和相關功能
 */
export function useNavigation() {
  const route = useRoute();
  const adminStore = useAdminStore();
  
  // 響應式狀態
  const sidebarCollapsed = ref(false);
  const activeSection = ref('');
  const activePath = ref([]);
  
  // 計算屬性
  const visibleSections = computed(() => getVisibleNavSections());
  
  const currentNavItem = computed(() => {
    return findNavItemByRoute(route.name);
  });
  
  const breadcrumbs = computed(() => {
    const path = getNavItemPath(route.name);
    return path.map((title, index) => ({
      text: title,
      to: index === path.length - 1 ? null : undefined // 最後一項不可點擊
    }));
  });
  
  const pageTitle = computed(() => {
    const item = currentNavItem.value;
    return item?.title || route.meta?.title || route.name || '系統管理';
  });
  
  // 獲取帶有動態徽章的導覽分組
  const sectionsWithBadges = computed(() => {
    return visibleSections.value.map(section => ({
      ...section,
      items: section.items.map(item => {
        // 為餐廳審核項目添加動態徽章
        if (item.name === 'AdminRestaurantApproval') {
          return {
            ...item,
            badge: adminStore.pendingApplicationsCount || 0
          };
        }
        return item;
      })
    }));
  });
  
  // 方法
  const toggleSidebar = () => {
    sidebarCollapsed.value = !sidebarCollapsed.value;
    // 保存到 localStorage
    localStorage.setItem('admin-sidebar-collapsed', sidebarCollapsed.value.toString());
  };
  
  const initializeSidebar = () => {
    // 從 localStorage 恢復側邊欄狀態
    const savedState = localStorage.getItem('admin-sidebar-collapsed');
    if (savedState !== null) {
      sidebarCollapsed.value = savedState === 'true';
    }
  };
  
  const updateActiveSection = () => {
    const item = currentNavItem.value;
    if (item) {
      // 找到當前項目所屬的分組
      for (const section of navSections) {
        if (section.items.some(sectionItem => 
          sectionItem.name === item.name || 
          (sectionItem.children && sectionItem.children.some(child => child.name === item.name))
        )) {
          activeSection.value = section.id;
          break;
        }
      }
    }
  };
  
  const isNavItemActive = (itemName) => {
    return route.name === itemName;
  };
  
  const isNavSectionActive = (sectionId) => {
    return activeSection.value === sectionId;
  };
  
  const getNavItemStatus = (itemName) => {
    const item = findNavItemByRoute(itemName);
    return item?.status || PageStatus.ACTIVE;
  };
  
  const isNavItemVisible = (itemName) => {
    const status = getNavItemStatus(itemName);
    return status !== PageStatus.HIDDEN;
  };
  
  const isNavItemDevelopment = (itemName) => {
    const status = getNavItemStatus(itemName);
    return status === PageStatus.DEVELOPMENT;
  };
  
  const updateBadgeCount = (routeName, count) => {
    updateNavItemBadge(routeName, count);
  };
  
  const getQuickActions = () => {
    // 根據當前用戶權限和可見項目生成快速操作
    const actions = [];
    
    // 用戶管理快速操作
    if (isNavItemVisible('AdminUserManagement')) {
      actions.push({
        group: '用戶管理',
        items: [
          {
            key: 'create-user',
            title: '新增用戶',
            icon: 'fas fa-user-plus',
            route: { name: 'AdminUserManagement', query: { action: 'create' } }
          },
          {
            key: 'member-management',
            title: '會員管理',
            icon: 'fas fa-user-cog',
            route: { name: 'AdminUserManagement' }
          },
          {
            key: 'role-management',
            title: '角色管理',
            icon: 'fas fa-user-shield',
            route: { name: 'AdminRoleManagement' }
          }
        ]
      });
    }
    
    // 餐廳管理快速操作
    if (isNavItemVisible('AdminRestaurantApproval')) {
      actions.push({
        group: '餐廳管理',
        items: [
          {
            key: 'approve-restaurant',
            title: '快速審核',
            icon: 'fas fa-check',
            route: { name: 'AdminRestaurantApproval' }
          }
        ]
      });
    }
    
    // 通知管理快速操作
    if (isNavItemVisible('AdminNotificationManagement')) {
      actions.push({
        group: '通知管理',
        items: [
          {
            key: 'send-notification',
            title: '發送通知',
            icon: 'fas fa-bell',
            route: { name: 'AdminNotificationManagement', query: { action: 'create' } }
          }
        ]
      });
    }
    
    // 系統管理快速操作
    actions.push({
      group: '系統管理',
      items: [
        {
          key: 'system-backup',
          title: '系統備份',
          icon: 'fas fa-database',
          action: 'system-backup'
        },
        {
          key: 'clear-cache',
          title: '清除快取',
          icon: 'fas fa-broom',
          action: 'clear-cache'
        }
      ]
    });
    
    return actions;
  };
  
  // 監聽路由變化
  watch(() => route.name, () => {
    updateActiveSection();
    activePath.value = getNavItemPath(route.name);
  }, { immediate: true });
  
  // 監聽待審核申請數量變化
  watch(() => adminStore.pendingApplicationsCount, (newCount) => {
    updateBadgeCount('AdminRestaurantApproval', newCount);
  });
  
  return {
    // 狀態
    sidebarCollapsed,
    activeSection,
    activePath,
    
    // 計算屬性
    visibleSections,
    sectionsWithBadges,
    currentNavItem,
    breadcrumbs,
    pageTitle,
    
    // 方法
    toggleSidebar,
    initializeSidebar,
    updateActiveSection,
    isNavItemActive,
    isNavSectionActive,
    getNavItemStatus,
    isNavItemVisible,
    isNavItemDevelopment,
    updateBadgeCount,
    getQuickActions,
    
    // 常量
    PageStatus
  };
}