# 管理員導覽系統配置

本文件說明如何使用新的管理員導覽系統配置。

## 概述

新的導覽系統採用數據驅動的方式，將導覽結構從硬編碼的 HTML 模板中分離出來，提供更靈活和可維護的導覽管理方案。

## 核心文件

### 配置文件
- `navigation.js` - 主要的導覽配置文件
- `types/navigation.js` - 類型定義和驗證函數

### 組件
- `components/admin/navigation/NavSection.vue` - 導覽分組組件
- `components/admin/navigation/NavItem.vue` - 導覽項目組件

### 狀態管理
- `stores/navigation.js` - 導覽狀態管理 Store
- `composables/useNavigation.js` - 導覽組合式函數

## 數據結構

### NavSection（導覽分組）
```javascript
{
  id: 'users',                    // 唯一標識
  title: '用戶管理',              // 顯示標題
  icon: 'fas fa-users',          // 圖示類名
  order: 2,                      // 排序順序
  items: [...]                   // 導覽項目列表
}
```

### NavItem（導覽項目）
```javascript
{
  name: 'AdminUserManagement',   // 路由名稱
  title: '用戶列表',             // 顯示標題
  icon: 'fas fa-list',          // 圖示類名
  status: 'active',             // 項目狀態
  badge: 5,                     // 徽章數量（可選）
  meta: {                       // 元數據（可選）
    description: '管理系統用戶'
  }
}
```

### 項目狀態
- `active` - 功能完整可用
- `development` - 開發中
- `hidden` - 暫時隱藏

## 使用方法

### 1. 基本使用

```javascript
import { navSections, PageStatus } from '@/config/navigation';
import { useNavigationStore } from '@/stores/navigation';

// 在組件中使用
const navigationStore = useNavigationStore();
const visibleSections = navigationStore.visibleSections;
```

### 2. 使用組合式函數

```javascript
import { useNavigation } from '@/composables/useNavigation';

export default {
  setup() {
    const {
      visibleSections,
      currentNavItem,
      breadcrumbs,
      pageTitle,
      toggleSidebar,
      isNavItemActive
    } = useNavigation();
    
    return {
      visibleSections,
      currentNavItem,
      breadcrumbs,
      pageTitle,
      toggleSidebar,
      isNavItemActive
    };
  }
};
```

### 3. 在模板中使用

```vue
<template>
  <nav class="sidebar-nav">
    <NavSection 
      v-for="section in visibleSections" 
      :key="section.id"
      :section="section"
      :sidebar-collapsed="sidebarCollapsed"
      @item-click="handleItemClick"
    />
  </nav>
</template>
```

## 工具函數

### getVisibleNavSections()
獲取可見的導覽分組（排除隱藏項目）

```javascript
import { getVisibleNavSections } from '@/config/navigation';

const visibleSections = getVisibleNavSections();
```

### findNavItemByRoute(routeName)
根據路由名稱查找導覽項目

```javascript
import { findNavItemByRoute } from '@/config/navigation';

const item = findNavItemByRoute('AdminDashboard');
```

### getNavItemPath(routeName)
獲取導覽項目的完整路徑

```javascript
import { getNavItemPath } from '@/config/navigation';

const path = getNavItemPath('AdminDashboard');
// 返回: ['儀表板', '管理儀表板']
```

### updateNavItemBadge(routeName, count)
更新導覽項目的徽章數量

```javascript
import { updateNavItemBadge } from '@/config/navigation';

updateNavItemBadge('AdminRestaurantApproval', 5);
```

## 狀態管理

### 使用 Navigation Store

```javascript
import { useNavigationStore } from '@/stores/navigation';

const navigationStore = useNavigationStore();

// 初始化
navigationStore.initialize();

// 設置徽章數量
navigationStore.setBadgeCount('AdminRestaurantApproval', 3);

// 切換側邊欄
navigationStore.toggleSidebar();

// 更新當前路由
navigationStore.updateActiveFromRoute('AdminDashboard');
```

## 添加新的導覽項目

### 1. 在現有分組中添加項目

編輯 `navigation.js` 文件，在對應分組的 `items` 數組中添加新項目：

```javascript
{
  id: 'users',
  title: '用戶管理',
  icon: 'fas fa-users',
  items: [
    // 現有項目...
    {
      name: 'AdminNewFeature',
      title: '新功能',
      icon: 'fas fa-star',
      status: PageStatus.ACTIVE,
      meta: {
        description: '新功能描述'
      }
    }
  ]
}
```

### 2. 添加新的分組

```javascript
export const navSections = [
  // 現有分組...
  {
    id: 'new-section',
    title: '新分組',
    icon: 'fas fa-folder',
    order: 8,
    items: [
      {
        name: 'NewSectionItem',
        title: '新分組項目',
        icon: 'fas fa-file',
        status: PageStatus.ACTIVE
      }
    ]
  }
];
```

## 最佳實踐

### 1. 命名規範
- 分組 ID 使用 kebab-case：`user-management`
- 路由名稱使用 PascalCase：`AdminUserManagement`
- 圖示使用 FontAwesome 類名：`fas fa-users`

### 2. 狀態管理
- 使用 `active` 狀態表示完整可用的功能
- 使用 `development` 狀態表示開發中的功能
- 使用 `hidden` 狀態暫時隱藏功能

### 3. 徽章使用
- 只在需要顯示數量的項目上使用徽章
- 使用 Store 動態更新徽章數量
- 避免在配置中硬編碼徽章數量

### 4. 元數據
- 使用 `meta.description` 提供功能描述
- 使用 `meta.badgeSource` 標記徽章數據來源
- 保持元數據結構一致

## 測試

運行導覽配置測試：

```bash
npm test -- navigation.test.js
```

測試包括：
- 配置結構驗證
- 唯一性檢查
- 工具函數測試
- 數據完整性檢查

## 遷移指南

### 從舊版本遷移

1. **備份現有配置**
   ```bash
   cp src/views/admin/AdminLayout.vue src/views/admin/AdminLayout.vue.backup
   ```

2. **更新 AdminLayout 組件**
   - 移除硬編碼的導覽 HTML
   - 引入新的導覽組件
   - 使用 Navigation Store

3. **測試功能**
   - 確保所有路由正常工作
   - 檢查徽章顯示
   - 驗證權限控制

### 常見問題

**Q: 如何隱藏某個功能？**
A: 將項目的 `status` 設置為 `PageStatus.HIDDEN`

**Q: 如何添加徽章？**
A: 使用 `navigationStore.setBadgeCount(routeName, count)`

**Q: 如何自定義圖示？**
A: 修改項目的 `icon` 屬性，使用 FontAwesome 類名

**Q: 如何處理權限控制？**
A: 在 `meta` 中添加 `permissions` 字段，在組件中進行權限檢查

## 相關文件

- [Vue Router 文檔](https://router.vuejs.org/)
- [Pinia 狀態管理](https://pinia.vuejs.org/)
- [FontAwesome 圖示](https://fontawesome.com/icons)
- [Element Plus 組件](https://element-plus.org/)