/**
 * 管理員系統導覽配置
 * 
 * @typedef {Object} NavItem
 * @property {string} name - 路由名稱
 * @property {string} title - 顯示標題
 * @property {string} icon - 圖示類名
 * @property {string} [path] - 路由路徑（可選）
 * @property {number} [badge] - 徽章數字（可選）
 * @property {'active'|'development'|'hidden'} status - 項目狀態
 * @property {NavItem[]} [children] - 子項目（可選）
 * @property {Object} [meta] - 額外元數據（可選）
 */

/**
 * @typedef {Object} NavSection
 * @property {string} id - 分組唯一標識
 * @property {string} title - 分組標題
 * @property {string} icon - 分組圖示
 * @property {NavItem[]} items - 導覽項目列表
 * @property {boolean} [collapsed] - 是否折疊（可選）
 * @property {number} [order] - 排序順序（可選）
 */

/**
 * 頁面狀態枚舉
 */
export const PageStatus = {
  ACTIVE: 'active',           // 功能完整可用
  DEVELOPMENT: 'development', // 開發中
  HIDDEN: 'hidden'           // 暫時隱藏
};

/**
 * 管理員導覽分組配置
 * @type {NavSection[]}
 */
export const navSections = [
  {
    id: 'dashboard',
    title: '儀表板',
    icon: 'fas fa-tachometer-alt',
    order: 1,
    items: [
      {
        name: 'AdminDashboard',
        title: '管理儀表板',
        icon: 'fas fa-chart-line',
        status: PageStatus.ACTIVE,
        meta: {
          description: '系統總覽和關鍵指標'
        }
      }
    ]
  },
  {
    id: 'users',
    title: '用戶管理',
    icon: 'fas fa-users',
    order: 2,
    items: [
      {
        name: 'AdminUserManagement',
        title: '用戶管理',
        icon: 'fas fa-users',
        status: PageStatus.ACTIVE,
        meta: {
          description: '統一管理系統用戶和會員'
        }
      },
      {
        name: 'AdminRoleManagement',
        title: '角色權限管理',
        icon: 'fas fa-user-shield',
        status: PageStatus.ACTIVE,
        meta: {
          description: '管理用戶角色和權限'
        }
      }
    ]
  },
  {
    id: 'restaurants',
    title: '餐廳管理',
    icon: 'fas fa-store',
    order: 3,
    items: [
      {
        name: 'AdminRestaurantManagement',
        title: '餐廳列表',
        icon: 'fas fa-store',
        status: PageStatus.ACTIVE,
        meta: {
          description: '管理餐廳資訊'
        }
      },
      {
        name: 'AdminRestaurantApproval',
        title: '餐廳審核',
        icon: 'fas fa-clipboard-check',
        status: PageStatus.ACTIVE,
        badge: 0, // 將由 store 動態更新
        meta: {
          description: '審核餐廳申請',
          badgeSource: 'adminStore.pendingApplicationsCount'
        }
      }
    ]
  },
  {
    id: 'operations',
    title: '營運管理',
    icon: 'fas fa-cogs',
    order: 4,
    items: [
      {
        name: 'AdminReservationManagement',
        title: '預約管理',
        icon: 'fas fa-calendar-alt',
        status: PageStatus.ACTIVE,
        meta: {
          description: '管理餐廳預約'
        }
      },
      {
        name: 'AdminCommentManagement',
        title: '評論管理',
        icon: 'fas fa-comments',
        status: PageStatus.ACTIVE,
        meta: {
          description: '管理用戶評論'
        }
      },
      {
        name: 'AdminOrderManagement',
        title: '訂單管理',
        icon: 'fas fa-shopping-cart',
        status: PageStatus.HIDDEN, // 暫時隱藏
        meta: {
          description: '管理訂單（開發中）'
        }
      }
    ]
  },
  {
    id: 'notifications',
    title: '通知管理',
    icon: 'fas fa-bell',
    order: 5,
    items: [
      {
        name: 'AdminNotificationManagement',
        title: '通知管理',
        icon: 'fas fa-bell',
        status: PageStatus.ACTIVE,
        meta: {
          description: '統一管理系統通知和通知模板'
        }
      }
    ]
  },
  {
    id: 'reports',
    title: '報表統計',
    icon: 'fas fa-chart-bar',
    order: 6,
    items: [
      {
        name: 'AdminUserReports',
        title: '用戶報表',
        icon: 'fas fa-users',
        status: PageStatus.ACTIVE,
        meta: {
          description: '用戶統計報表'
        }
      },
      {
        name: 'AdminReservationReports',
        title: '預約報表',
        icon: 'fas fa-chart-line',
        status: PageStatus.HIDDEN, // 暫時隱藏
        meta: {
          description: '預約統計報表（開發中）'
        }
      },
      {
        name: 'AdminRevenueReports',
        title: '營收報表',
        icon: 'fas fa-chart-bar',
        status: PageStatus.HIDDEN, // 暫時隱藏
        meta: {
          description: '營收統計報表（開發中）'
        }
      },
      {
        name: 'AdminSystemReports',
        title: '系統報表',
        icon: 'fas fa-chart-pie',
        status: PageStatus.ACTIVE,
        meta: {
          description: '系統統計報表'
        }
      }
    ]
  },
  {
    id: 'system',
    title: '系統管理',
    icon: 'fas fa-cog',
    order: 7,
    items: [
      {
        name: 'AdminUnifiedMonitoring',
        title: '統一監控中心',
        icon: 'fas fa-users-cog',
        status: PageStatus.ACTIVE,
        meta: {
          description: '基於真實數據的統一用戶行為分析與系統性能監控'
        }
      },
      {
        name: 'AdminSystemSettings',
        title: '系統設定',
        icon: 'fas fa-cog',
        status: PageStatus.HIDDEN, // 暫時隱藏
        meta: {
          description: '系統配置設定（開發中）'
        }
      },
      {
        name: 'AdminSystemLogs',
        title: '操作日誌',
        icon: 'fas fa-file-alt',
        status: PageStatus.ACTIVE,
        meta: {
          description: '系統操作日誌'
        }
      },
      {
        name: 'AdminSystemMonitoring',
        title: '系統監控詳情',
        icon: 'fas fa-desktop',
        status: PageStatus.HIDDEN, // 已被統一監控中心取代
        meta: {
          description: '詳細的系統性能監控（已被統一監控中心取代）'
        }
      },
      {
        name: 'AdminSystemFeedback',
        title: '用戶反饋監控',
        icon: 'fas fa-chart-bar',
        status: PageStatus.HIDDEN, // 暫時隱藏
        meta: {
          description: '系統使用統計與用戶反饋分析（暫時隱藏）'
        }
      }
    ]
  }
];

/**
 * 獲取可見的導覽分組（排除隱藏的項目）
 * @returns {NavSection[]} 過濾後的導覽分組
 */
export function getVisibleNavSections() {
  return navSections.map(section => ({
    ...section,
    items: section.items.filter(item => item.status !== PageStatus.HIDDEN)
  })).filter(section => section.items.length > 0);
}

/**
 * 根據路由名稱查找導覽項目
 * @param {string} routeName - 路由名稱
 * @returns {NavItem|null} 找到的導覽項目或 null
 */
export function findNavItemByRoute(routeName) {
  for (const section of navSections) {
    for (const item of section.items) {
      if (item.name === routeName) {
        return item;
      }
      if (item.children) {
        for (const child of item.children) {
          if (child.name === routeName) {
            return child;
          }
        }
      }
    }
  }
  return null;
}

/**
 * 獲取導覽項目的完整路徑（包含父級）
 * @param {string} routeName - 路由名稱
 * @returns {string[]} 路徑數組
 */
export function getNavItemPath(routeName) {
  for (const section of navSections) {
    for (const item of section.items) {
      if (item.name === routeName) {
        return [section.title, item.title];
      }
      if (item.children) {
        for (const child of item.children) {
          if (child.name === routeName) {
            return [section.title, item.title, child.title];
          }
        }
      }
    }
  }
  return [];
}

/**
 * 更新導覽項目的徽章數量
 * @param {string} routeName - 路由名稱
 * @param {number} count - 徽章數量
 */
export function updateNavItemBadge(routeName, count) {
  const item = findNavItemByRoute(routeName);
  if (item) {
    item.badge = count;
  }
}

/**
 * 獲取開發中的功能列表
 * @returns {NavItem[]} 開發中的功能項目
 */
export function getDevelopmentItems() {
  const developmentItems = [];
  
  navSections.forEach(section => {
    section.items.forEach(item => {
      if (item.status === PageStatus.DEVELOPMENT) {
        developmentItems.push({
          ...item,
          sectionTitle: section.title
        });
      }
      if (item.children) {
        item.children.forEach(child => {
          if (child.status === PageStatus.DEVELOPMENT) {
            developmentItems.push({
              ...child,
              sectionTitle: section.title,
              parentTitle: item.title
            });
          }
        });
      }
    });
  });
  
  return developmentItems;
}

/**
 * 獲取隱藏的功能列表
 * @returns {NavItem[]} 隱藏的功能項目
 */
export function getHiddenItems() {
  const hiddenItems = [];
  
  navSections.forEach(section => {
    section.items.forEach(item => {
      if (item.status === PageStatus.HIDDEN) {
        hiddenItems.push({
          ...item,
          sectionTitle: section.title
        });
      }
      if (item.children) {
        item.children.forEach(child => {
          if (child.status === PageStatus.HIDDEN) {
            hiddenItems.push({
              ...child,
              sectionTitle: section.title,
              parentTitle: item.title
            });
          }
        });
      }
    });
  });
  
  return hiddenItems;
}