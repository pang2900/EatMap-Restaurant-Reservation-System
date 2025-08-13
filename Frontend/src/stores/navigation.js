import { defineStore } from 'pinia';
import { ref, computed } from 'vue';
import { 
  navSections, 
  getVisibleNavSections, 
  findNavItemByRoute, 
  getNavItemPath,
  updateNavItemBadge,
  PageStatus 
} from '@/config/navigation';
import { validateNavigationConfig } from '@/types/navigation';

/**
 * 導覽狀態管理 Store
 */
export const useNavigationStore = defineStore('navigation', () => {
  // 狀態
  const sidebarCollapsed = ref(false);
  const activeSection = ref('');
  const activePath = ref([]);
  const badgeCounts = ref(new Map());
  const sectionCollapsedStates = ref(new Map());
  
  // 計算屬性
  const visibleSections = computed(() => {
    const sections = getVisibleNavSections();
    
    // 應用徽章數量
    return sections.map(section => ({
      ...section,
      items: section.items.map(item => ({
        ...item,
        badge: badgeCounts.value.get(item.name) || item.badge || 0
      }))
    }));
  });
  
  const currentNavItem = computed(() => {
    return findNavItemByRoute(activePath.value[activePath.value.length - 1]);
  });
  
  const breadcrumbs = computed(() => {
    if (activePath.value.length === 0) return [];
    
    const path = getNavItemPath(activePath.value[activePath.value.length - 1]);
    return path.map((title, index) => ({
      text: title,
      to: index === path.length - 1 ? null : undefined
    }));
  });
  
  const pageTitle = computed(() => {
    const item = currentNavItem.value;
    return item?.title || '系統管理';
  });
  
  const developmentItems = computed(() => {
    const items = [];
    navSections.forEach(section => {
      section.items.forEach(item => {
        if (item.status === PageStatus.DEVELOPMENT) {
          items.push({
            ...item,
            sectionTitle: section.title
          });
        }
        if (item.children) {
          item.children.forEach(child => {
            if (child.status === PageStatus.DEVELOPMENT) {
              items.push({
                ...child,
                sectionTitle: section.title,
                parentTitle: item.title
              });
            }
          });
        }
      });
    });
    return items;
  });
  
  const hiddenItems = computed(() => {
    const items = [];
    navSections.forEach(section => {
      section.items.forEach(item => {
        if (item.status === PageStatus.HIDDEN) {
          items.push({
            ...item,
            sectionTitle: section.title
          });
        }
        if (item.children) {
          item.children.forEach(child => {
            if (child.status === PageStatus.HIDDEN) {
              items.push({
                ...child,
                sectionTitle: section.title,
                parentTitle: item.title
              });
            }
          });
        }
      });
    });
    return items;
  });
  
  // Actions
  const toggleSidebar = () => {
    sidebarCollapsed.value = !sidebarCollapsed.value;
    saveSidebarState();
  };
  
  const setSidebarCollapsed = (collapsed) => {
    sidebarCollapsed.value = collapsed;
    saveSidebarState();
  };
  
  const saveSidebarState = () => {
    try {
      localStorage.setItem('admin-sidebar-collapsed', sidebarCollapsed.value.toString());
    } catch (error) {
      console.warn('Failed to save sidebar state to localStorage:', error);
    }
  };
  
  const loadSidebarState = () => {
    try {
      const savedState = localStorage.getItem('admin-sidebar-collapsed');
      if (savedState !== null) {
        sidebarCollapsed.value = savedState === 'true';
      }
    } catch (error) {
      console.warn('Failed to load sidebar state from localStorage:', error);
    }
  };
  
  const setActiveSection = (sectionId) => {
    activeSection.value = sectionId;
  };
  
  const setActivePath = (path) => {
    if (Array.isArray(path)) {
      activePath.value = [...path];
    } else if (typeof path === 'string') {
      activePath.value = [path];
    }
  };
  
  const updateActiveFromRoute = (routeName) => {
    if (!routeName) return;
    
    // 更新活躍路徑
    setActivePath([routeName]);
    
    // 找到對應的分組
    for (const section of navSections) {
      const hasItem = section.items.some(item => {
        if (item.name === routeName) return true;
        if (item.children) {
          return item.children.some(child => child.name === routeName);
        }
        return false;
      });
      
      if (hasItem) {
        setActiveSection(section.id);
        break;
      }
    }
  };
  
  const setBadgeCount = (routeName, count) => {
    if (typeof count === 'number' && count >= 0) {
      badgeCounts.value.set(routeName, count);
      // 同時更新配置中的徽章
      updateNavItemBadge(routeName, count);
    }
  };
  
  const getBadgeCount = (routeName) => {
    return badgeCounts.value.get(routeName) || 0;
  };
  
  const clearBadgeCount = (routeName) => {
    badgeCounts.value.delete(routeName);
    updateNavItemBadge(routeName, 0);
  };
  
  const clearAllBadges = () => {
    badgeCounts.value.clear();
  };
  
  const toggleSectionCollapsed = (sectionId) => {
    const currentState = sectionCollapsedStates.value.get(sectionId) || false;
    sectionCollapsedStates.value.set(sectionId, !currentState);
    saveSectionStates();
  };
  
  const setSectionCollapsed = (sectionId, collapsed) => {
    sectionCollapsedStates.value.set(sectionId, collapsed);
    saveSectionStates();
  };
  
  const isSectionCollapsed = (sectionId) => {
    return sectionCollapsedStates.value.get(sectionId) || false;
  };
  
  const saveSectionStates = () => {
    try {
      const states = Object.fromEntries(sectionCollapsedStates.value);
      localStorage.setItem('admin-section-collapsed-states', JSON.stringify(states));
    } catch (error) {
      console.warn('Failed to save section states to localStorage:', error);
    }
  };
  
  const loadSectionStates = () => {
    try {
      const saved = localStorage.getItem('admin-section-collapsed-states');
      if (saved) {
        const states = JSON.parse(saved);
        sectionCollapsedStates.value = new Map(Object.entries(states));
      }
    } catch (error) {
      console.warn('Failed to load section states from localStorage:', error);
    }
  };
  
  const isNavItemActive = (itemName) => {
    return activePath.value.includes(itemName);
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
  
  const getQuickActions = () => {
    const actions = [];
    
    // 用戶管理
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
    
    // 餐廳管理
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
    
    // 通知管理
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
    
    // 系統管理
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
  
  const initialize = () => {
    // 驗證導覽配置
    if (!validateNavigationConfig(navSections)) {
      console.error('Invalid navigation configuration detected');
    }
    
    // 載入保存的狀態
    loadSidebarState();
    loadSectionStates();
  };
  
  const reset = () => {
    sidebarCollapsed.value = false;
    activeSection.value = '';
    activePath.value = [];
    badgeCounts.value.clear();
    sectionCollapsedStates.value.clear();
    
    // 清除 localStorage
    try {
      localStorage.removeItem('admin-sidebar-collapsed');
      localStorage.removeItem('admin-section-collapsed-states');
    } catch (error) {
      console.warn('Failed to clear navigation state from localStorage:', error);
    }
  };
  
  // 調試方法
  const getDebugInfo = () => {
    return {
      sidebarCollapsed: sidebarCollapsed.value,
      activeSection: activeSection.value,
      activePath: activePath.value,
      badgeCounts: Object.fromEntries(badgeCounts.value),
      sectionCollapsedStates: Object.fromEntries(sectionCollapsedStates.value),
      visibleSectionsCount: visibleSections.value.length,
      developmentItemsCount: developmentItems.value.length,
      hiddenItemsCount: hiddenItems.value.length
    };
  };
  
  return {
    // 狀態
    sidebarCollapsed,
    activeSection,
    activePath,
    badgeCounts,
    sectionCollapsedStates,
    
    // 計算屬性
    visibleSections,
    currentNavItem,
    breadcrumbs,
    pageTitle,
    developmentItems,
    hiddenItems,
    
    // Actions
    toggleSidebar,
    setSidebarCollapsed,
    setActiveSection,
    setActivePath,
    updateActiveFromRoute,
    setBadgeCount,
    getBadgeCount,
    clearBadgeCount,
    clearAllBadges,
    toggleSectionCollapsed,
    setSectionCollapsed,
    isSectionCollapsed,
    isNavItemActive,
    isNavSectionActive,
    getNavItemStatus,
    isNavItemVisible,
    isNavItemDevelopment,
    getQuickActions,
    initialize,
    reset,
    getDebugInfo,
    
    // 常量
    PageStatus
  };
});