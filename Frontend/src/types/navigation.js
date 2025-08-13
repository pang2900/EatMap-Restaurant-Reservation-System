/**
 * 導覽系統類型定義
 * 使用 JSDoc 提供 TypeScript 風格的類型檢查
 */

/**
 * 導覽項目狀態枚舉
 * @readonly
 * @enum {string}
 */
export const NavItemStatus = {
  /** 功能完整可用 */
  ACTIVE: 'active',
  /** 開發中 */
  DEVELOPMENT: 'development',
  /** 暫時隱藏 */
  HIDDEN: 'hidden'
};

/**
 * 導覽項目元數據
 * @typedef {Object} NavItemMeta
 * @property {string} [description] - 項目描述
 * @property {string} [badgeSource] - 徽章數據來源
 * @property {string[]} [permissions] - 所需權限
 * @property {string} [group] - 所屬分組
 * @property {boolean} [external] - 是否外部連結
 * @property {string} [target] - 連結目標
 */

/**
 * 導覽項目定義
 * @typedef {Object} NavItem
 * @property {string} name - 路由名稱，必須與 Vue Router 中的路由名稱一致
 * @property {string} title - 顯示標題，用於導覽選單和麵包屑
 * @property {string} icon - 圖示類名，支援 FontAwesome 圖示
 * @property {string} [path] - 路由路徑，可選，通常由路由名稱推導
 * @property {number} [badge] - 徽章數字，用於顯示未讀數量等
 * @property {NavItemStatus} status - 項目狀態，決定是否顯示和如何顯示
 * @property {NavItem[]} [children] - 子項目列表，用於多層級導覽
 * @property {NavItemMeta} [meta] - 額外元數據
 * @property {string} [sectionTitle] - 所屬分組標題（查詢結果中使用）
 * @property {string} [parentTitle] - 父項目標題（查詢結果中使用）
 */

/**
 * 導覽分組定義
 * @typedef {Object} NavSection
 * @property {string} id - 分組唯一標識，用於狀態管理
 * @property {string} title - 分組標題，顯示在導覽中
 * @property {string} icon - 分組圖示，支援 FontAwesome 圖示
 * @property {NavItem[]} items - 導覽項目列表
 * @property {boolean} [collapsed] - 是否折疊，用於可折疊的分組
 * @property {number} [order] - 排序順序，數字越小越靠前
 * @property {NavSectionMeta} [meta] - 額外元數據
 */

/**
 * 導覽分組元數據
 * @typedef {Object} NavSectionMeta
 * @property {string} [description] - 分組描述
 * @property {string[]} [permissions] - 查看分組所需權限
 * @property {boolean} [collapsible] - 是否可折疊
 * @property {string} [color] - 主題色彩
 */

/**
 * 麵包屑項目
 * @typedef {Object} BreadcrumbItem
 * @property {string} text - 顯示文字
 * @property {Object|null} [to] - 路由對象，null 表示不可點擊
 */

/**
 * 快速操作項目
 * @typedef {Object} QuickActionItem
 * @property {string} key - 操作唯一標識
 * @property {string} title - 操作標題
 * @property {string} icon - 操作圖示
 * @property {Object} [route] - 路由對象
 * @property {string} [action] - 操作類型
 * @property {boolean} [disabled] - 是否禁用
 */

/**
 * 快速操作分組
 * @typedef {Object} QuickActionGroup
 * @property {string} group - 分組名稱
 * @property {QuickActionItem[]} items - 操作項目列表
 */

/**
 * 導覽狀態
 * @typedef {Object} NavigationState
 * @property {boolean} sidebarCollapsed - 側邊欄是否折疊
 * @property {string} activeSection - 當前活躍分組
 * @property {string[]} activePath - 當前路徑
 * @property {NavItem|null} currentNavItem - 當前導覽項目
 */

/**
 * 導覽配置選項
 * @typedef {Object} NavigationOptions
 * @property {boolean} [enableBadges] - 是否啟用徽章
 * @property {boolean} [enableCollapse] - 是否啟用折疊
 * @property {boolean} [enableQuickActions] - 是否啟用快速操作
 * @property {string} [defaultSection] - 預設分組
 * @property {NavItemStatus[]} [visibleStatuses] - 可見狀態列表
 */

/**
 * 導覽事件
 * @typedef {Object} NavigationEvents
 * @property {Function} onSectionChange - 分組變更事件
 * @property {Function} onItemClick - 項目點擊事件
 * @property {Function} onBadgeUpdate - 徽章更新事件
 * @property {Function} onSidebarToggle - 側邊欄切換事件
 */

/**
 * 導覽工具函數返回類型
 * @typedef {Object} NavigationUtils
 * @property {Function} getVisibleSections - 獲取可見分組
 * @property {Function} findNavItemByRoute - 根據路由查找項目
 * @property {Function} getNavItemPath - 獲取項目路徑
 * @property {Function} updateNavItemBadge - 更新項目徽章
 * @property {Function} getDevelopmentItems - 獲取開發中項目
 * @property {Function} getHiddenItems - 獲取隱藏項目
 */

/**
 * 導覽組合式函數返回類型
 * @typedef {Object} NavigationComposable
 * @property {import('vue').Ref<boolean>} sidebarCollapsed - 側邊欄折疊狀態
 * @property {import('vue').Ref<string>} activeSection - 活躍分組
 * @property {import('vue').Ref<string[]>} activePath - 活躍路徑
 * @property {import('vue').ComputedRef<NavSection[]>} visibleSections - 可見分組
 * @property {import('vue').ComputedRef<NavSection[]>} sectionsWithBadges - 帶徽章的分組
 * @property {import('vue').ComputedRef<NavItem|null>} currentNavItem - 當前項目
 * @property {import('vue').ComputedRef<BreadcrumbItem[]>} breadcrumbs - 麵包屑
 * @property {import('vue').ComputedRef<string>} pageTitle - 頁面標題
 * @property {Function} toggleSidebar - 切換側邊欄
 * @property {Function} initializeSidebar - 初始化側邊欄
 * @property {Function} updateActiveSection - 更新活躍分組
 * @property {Function} isNavItemActive - 檢查項目是否活躍
 * @property {Function} isNavSectionActive - 檢查分組是否活躍
 * @property {Function} getNavItemStatus - 獲取項目狀態
 * @property {Function} isNavItemVisible - 檢查項目是否可見
 * @property {Function} isNavItemDevelopment - 檢查項目是否開發中
 * @property {Function} updateBadgeCount - 更新徽章數量
 * @property {Function} getQuickActions - 獲取快速操作
 * @property {NavItemStatus} PageStatus - 頁面狀態常量
 */

// 導出類型常量供其他模組使用
export const NAVIGATION_TYPES = {
  NavItemStatus,
  // 可以在這裡添加其他常量
};

/**
 * 驗證導覽項目配置
 * @param {NavItem} item - 導覽項目
 * @returns {boolean} 是否有效
 */
export function validateNavItem(item) {
  if (!item || typeof item !== 'object') {
    return false;
  }
  
  // 必需字段檢查
  if (!item.name || typeof item.name !== 'string') {
    console.warn('NavItem missing required field: name');
    return false;
  }
  
  if (!item.title || typeof item.title !== 'string') {
    console.warn('NavItem missing required field: title');
    return false;
  }
  
  if (!item.icon || typeof item.icon !== 'string') {
    console.warn('NavItem missing required field: icon');
    return false;
  }
  
  // 狀態檢查
  if (item.status && !Object.values(NavItemStatus).includes(item.status)) {
    console.warn(`NavItem invalid status: ${item.status}`);
    return false;
  }
  
  // 子項目檢查
  if (item.children && Array.isArray(item.children)) {
    return item.children.every(child => validateNavItem(child));
  }
  
  return true;
}

/**
 * 驗證導覽分組配置
 * @param {NavSection} section - 導覽分組
 * @returns {boolean} 是否有效
 */
export function validateNavSection(section) {
  if (!section || typeof section !== 'object') {
    return false;
  }
  
  // 必需字段檢查
  if (!section.id || typeof section.id !== 'string') {
    console.warn('NavSection missing required field: id');
    return false;
  }
  
  if (!section.title || typeof section.title !== 'string') {
    console.warn('NavSection missing required field: title');
    return false;
  }
  
  if (!section.icon || typeof section.icon !== 'string') {
    console.warn('NavSection missing required field: icon');
    return false;
  }
  
  if (!Array.isArray(section.items)) {
    console.warn('NavSection missing required field: items (array)');
    return false;
  }
  
  // 項目檢查
  return section.items.every(item => validateNavItem(item));
}

/**
 * 驗證完整的導覽配置
 * @param {NavSection[]} sections - 導覽分組列表
 * @returns {boolean} 是否有效
 */
export function validateNavigationConfig(sections) {
  if (!Array.isArray(sections)) {
    console.warn('Navigation config must be an array');
    return false;
  }
  
  // 檢查每個分組
  const isValid = sections.every(section => validateNavSection(section));
  
  // 檢查 ID 唯一性
  const ids = sections.map(section => section.id);
  const uniqueIds = new Set(ids);
  if (ids.length !== uniqueIds.size) {
    console.warn('Navigation sections must have unique IDs');
    return false;
  }
  
  // 檢查路由名稱唯一性
  const routeNames = [];
  sections.forEach(section => {
    section.items.forEach(item => {
      routeNames.push(item.name);
      if (item.children) {
        item.children.forEach(child => {
          routeNames.push(child.name);
        });
      }
    });
  });
  
  const uniqueRouteNames = new Set(routeNames);
  if (routeNames.length !== uniqueRouteNames.size) {
    console.warn('Navigation items must have unique route names');
    return false;
  }
  
  return isValid;
}